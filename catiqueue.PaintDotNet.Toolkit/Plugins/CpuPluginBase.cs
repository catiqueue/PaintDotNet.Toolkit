using System;
using System.Threading;
using catiqueue.PaintDotNet.Toolkit.Math;
using catiqueue.PaintDotNet.Toolkit.Plugins.Rendering;
using PaintDotNet;
using PaintDotNet.Effects;
using PaintDotNet.Imaging;
using PaintDotNet.IndirectUI;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.Plugins;

/// <summary>
/// Base class for CPU-only property-based bitmap effects. It connects the toolkit's
/// UI/model pipeline to Paint.NET's effect lifecycle:
/// <list type="bullet">
/// <item>The model (UI tree, provider graph, bindings, and reactions) is built once in the constructor.</item>
/// <item>Incoming configuration tokens update the internal options object.</item>
/// <item>Rendering walks the drawing area row by row, using row spans when available and falling back to <see cref="OnPixelRender"/> otherwise.</item>
/// <item>The output pixel format is exposed to Paint.NET based on <typeparamref name="TPixel"/>.</item>
/// </list>
/// </summary>
public abstract class CpuPluginBase<TOptions, TPixel> : PropertyBasedBitmapEffect, IPluginSupportInfoProvider
  where TOptions : class, IPluginOptions<TOptions>, ICloneable, new()
  where TPixel : unmanaged, INaturalPixelInfo
{
  /// <summary>
  /// Maximum number of pixels processed between cancellation checks inside a row. Row hooks
  /// receive spans no larger than this so cancellation remains prompt even on wide images.
  /// </summary>
  private const int CancellationCheckInterval = 1024;

  /// <summary>
  /// Extracts the Paint.NET pixel format from a default pixel value. <typeparamref name="TPixel"/>
  /// implements <see cref="IPixelInfo"/>, so the cast lets us report the effect's output format
  /// without hard-coding it in every plugin.
  /// </summary>
  private static readonly PixelFormat OutputPixelFormat = ((IPixelInfo)(object)default(TPixel)!).PixelFormat;

  private readonly PluginInfoBase _info;
  private readonly PluginModel<TOptions> _model;
  private readonly TOptions _options = new();
  private readonly AsyncLocal<Size<int>?> _renderDocumentSize = new();

  /// <summary>
  /// The current document size as the toolkit's integer size type. During token apply this
  /// reads the Paint.NET environment document; during render snapshot refresh it reads the
  /// full source bounds from the active rendering context. Prefer capturing this getter in a
  /// provider rather than storing the value once.
  /// </summary>
  protected Size<int> DocumentSize {
    get {
      if (_renderDocumentSize.Value is { } renderSize)
        return renderSize;
      var size = Environment.Document.Size;
      return new(size.Width, size.Height);
    }
  }

  /// <summary>Returns the current document size; useful for capturing as a getter provider.</summary>
  protected Size<int> GetDocumentSize() => DocumentSize;

  /// <summary>Creates the CPU plugin base with the supplied plugin metadata.</summary>
  protected CpuPluginBase(PluginInfoBase info) : base(info.DisplayName, info.Image!, info.SubMenu, BitmapEffectOptionsFactory.Create() with { IsConfigurable = true }) {
    _info = info;
    var model = OnModelCreating();
    ArgumentNullException.ThrowIfNull(model);
    _model = model;
  }

  /// <summary>
  /// Builds the plugin's UI and model. Called once during construction; the returned model owns
  /// the provider graph, options bindings, and token-apply reactions.
  /// </summary>
  protected abstract PluginModel<TOptions> OnModelCreating();

  /// <summary>
  /// Renders the whole drawing area by fetching each destination row span and passing it to
  /// <see cref="OnRowRender"/> in segments of at most 1024 pixels. Cancellation is checked at
  /// every row and before every segment, stopping immediately when Paint.NET requests
  /// cancellation. Overrides must preserve prompt cancellation.
  /// </summary>
  protected virtual void OnRender(IRenderingContext<TPixel> ctx, TOptions opts) {
    var drawingArea = ctx.DrawingArea;
    if (drawingArea.Size.Width <= 0 || drawingArea.Size.Height <= 0)
      return;

    for (var y = drawingArea.Top; y < drawingArea.Bottom && !IsCancelRequested; y++) {
      var destinationRow = ctx.GetDestinationRowSpan(y);
      for (var offset = 0; offset < destinationRow.Length; ) {
        if (IsCancelRequested)
          return;
        var length = System.Math.Min(CancellationCheckInterval, destinationRow.Length - offset);
        OnRowRender(ctx, opts, y, drawingArea.Left + offset, destinationRow.Slice(offset, length));
        offset += length;
      }
    }
  }

  /// <summary>
  /// Renders one contiguous segment of a destination row directly into
  /// <paramref name="destinationRow"/>. Element <c>k</c> maps to absolute pixel
  /// <c>(startX + k, y)</c>. The base implementation calls <see cref="OnPixelRender"/> for each
  /// pixel; override this to write the span directly when the effect can compute pixels row-wise.
  /// The base renderer limits each call to at most 1024 pixels and checks cancellation between
  /// segments, so implementations must not perform unbounded work in a single call.
  /// </summary>
  protected virtual void OnRowRender(
      IRenderingContext<TPixel> ctx,
      TOptions opts,
      int y,
      int startX,
      Span<TPixel> destinationRow) {
    for (var offset = 0; offset < destinationRow.Length; offset++)
      OnPixelRender(ctx, opts, new Vector2<int>(startX + offset, y));
  }

  /// <summary>Renders a single absolute pixel coordinate. The default implementation does nothing.</summary>
  protected virtual void OnPixelRender(IRenderingContext<TPixel> ctx, TOptions opts, Vector2<int> pos) { }

  /// <summary>
  /// Paint.NET render entry point: locks the source bitmap and output surface, wraps them in
  /// a toolkit rendering context, refreshes token-untracked provider inputs into a cloned
  /// options snapshot, and delegates to <see cref="OnRender(IRenderingContext{TPixel}, TOptions)"/>.
  /// </summary>
  protected sealed override void OnRender(IBitmapEffectOutput output) {
    using var source = Environment.GetSourceBitmap<TPixel>();
    using var sourceLock = source.Lock(source.Bounds());
    var sourceRegion = sourceLock.AsRegionPtr();

    var outputLocation = output.Bounds.Location;
    using var outputLock = output.Lock<TPixel>();
    var outputRegion = outputLock.AsRegionPtr();

    var context = new CpuRenderingContext<TPixel>(
      sourceRegion,
      outputRegion,
      new Vector2<int>(outputLocation.X, outputLocation.Y));

    // Getter providers such as document size read the active render size while refreshing.
    var previousRenderDocumentSize = _renderDocumentSize.Value;
    _renderDocumentSize.Value = context.DocumentSize;
    try {
      OnRender(context, _model.CreateRenderOptions(_options));
    } finally {
      _renderDocumentSize.Value = previousRenderDocumentSize;
    }
  }

  /// <summary>
  /// Applies a new Paint.NET configuration token. Provider bindings and reactions update the
  /// live options object; reactions fire on the initial token and when a bound provider output
  /// changes. A null token is ignored defensively, leaving the current options and provider
  /// state untouched.
  /// </summary>
  protected sealed override void OnSetToken(PropertyBasedEffectConfigToken? newToken) {
    if (newToken is not { } token) return;
    _model.Apply(token.Properties, _options);
  }

  /// <summary>Tells Paint.NET which pixel format this effect writes.</summary>
  protected override void OnInitializeRenderInfo(IBitmapEffectRenderInfo renderInfo) {
    base.OnInitializeRenderInfo(renderInfo);
    renderInfo.OutputPixelFormat = OutputPixelFormat;
  }

  /// <summary>Creates the effect's property collection from the compiled UI model.</summary>
  protected sealed override PropertyCollection OnCreatePropertyCollection()
    => _model.Ui.CreatePropertyCollection();

  /// <summary>Builds the configuration UI control tree from the compiled UI model.</summary>
  protected sealed override ControlInfo OnCreateConfigUI(PropertyCollection props)
    => _model.Ui.BuildControl(props);

  /// <summary>Configures the dialog's help text and layout properties.</summary>
  protected sealed override void OnCustomizeConfigUIWindowProperties(PropertyCollection props) {
    RequireWindowProperty(props, ControlInfoPropertyNames.WindowHelpContentType).Value = WindowHelpContentType.PlainText;
    RequireWindowProperty(props, ControlInfoPropertyNames.WindowHelpContent).Value = _info.HelpString ?? string.Format(
        _info.Culture,
        "{0}\n{1} v{2}\n{3}\nAll rights reserved.",
        _info.Copyright, _info.DisplayName, _info.VersionString, _info.Description);
    RequireWindowProperty(props, ControlInfoPropertyNames.WindowShowBottomSeparatorLine).Value = false;
    RequireWindowProperty(props, ControlInfoPropertyNames.WindowWidthScale).Value = 1.25;
  }

  /// <summary>
  /// Looks up a required window property in the collection and throws a descriptive exception
  /// naming the missing property instead of dereferencing null.
  /// </summary>
  private static Property RequireWindowProperty(PropertyCollection props, ControlInfoPropertyNames name) {
    ArgumentNullException.ThrowIfNull(props);
    if (!props.TryGetProperty(name, out var property) || property is null) {
      throw new InvalidOperationException(
        $"Window customization requires a '{name}' property in the property collection, but it is missing.");
    }
    return property;
  }

  /// <summary>Releases the plugin metadata, including its lazily decoded icon image and stream.</summary>
  protected override void OnDispose(bool disposing) {
    base.OnDispose(disposing);
    if (disposing)
      _info.Dispose();
  }

  /// <summary>Exposes plugin metadata to Paint.NET's plugin loader.</summary>
  public IPluginSupportInfo? GetPluginSupportInfo() => _info;
}
