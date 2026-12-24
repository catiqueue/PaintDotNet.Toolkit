using System;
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
/// <item>The model (UI tree, bindings, change tracker) is built once in the constructor.</item>
/// <item>Incoming configuration tokens update the internal options object.</item>
/// <item>Rendering runs over the drawing area, calling <see cref="OnPixelRender"/> per pixel by default.</item>
/// <item>The output pixel format is exposed to Paint.NET based on <typeparamref name="TPixel"/>.</item>
/// </list>
/// </summary>
public abstract class CpuPluginBase<TOptions, TPixel> : PropertyBasedBitmapEffect, IPluginSupportInfoProvider
  where TOptions : class, IPluginOptions<TOptions>, ICloneable, new()
  where TPixel : unmanaged, INaturalPixelInfo
{
  /// <summary>
  /// Extracts the Paint.NET pixel format from a default pixel value. <typeparamref name="TPixel"/>
  /// implements <see cref="IPixelInfo"/>, so the cast lets us report the effect's output format
  /// without hard-coding it in every plugin.
  /// </summary>
  private static readonly PixelFormat OutputPixelFormat = ((IPixelInfo)(object)default(TPixel)!).PixelFormat;

  private readonly PluginInfoBase _info;
  private readonly PluginModel<TOptions> _model;
  private readonly TOptions _options = new();

  /// <summary>The current document size as the toolkit's integer size type; useful for camera/viewport bindings.</summary>
  protected Size<int> DynamicDocumentSize {
    get {
      var size = Environment.Document.Size;
      return new(size.Width, size.Height);
    }
  }

  /// <summary>Creates the CPU plugin base with the supplied plugin metadata.</summary>
  protected CpuPluginBase(PluginInfoBase info) : base(info.DisplayName, info.Image!, info.SubMenu, BitmapEffectOptionsFactory.Create() with { IsConfigurable = true }) {
    _info = info;
    var model = OnModelCreating();
    ArgumentNullException.ThrowIfNull(model);
    _model = model;
  }

  /// <summary>
  /// Builds the plugin's UI, bindings, and change tracking model. Called once during construction;
  /// the returned model owns the options object's update pipeline.
  /// </summary>
  protected abstract PluginModel<TOptions> OnModelCreating();

  /// <summary>
  /// Called when the first configuration token is applied, and afterwards whenever at least one
  /// tracked UI property changes. <paramref name="changes"/> lets the plugin decide whether
  /// regeneration is actually needed; the hook still runs for every changed property, including
  /// camera-only changes, so unrelated controls changing should not trigger expensive rebuilds.
  /// </summary>
  /// <param name="changes">
  /// The change set produced by <see cref="PluginModel{TOptions}.Apply"/> for this token. On the
  /// first token <see cref="ChangeSet.IsInitial"/> is <see langword="true"/> and
  /// <see cref="ChangeSet.ChangedKeys"/> is empty; afterwards <see cref="ChangeSet.ChangedKeys"/>
  /// contains the keys of tracked properties whose canonical values changed. Use
  /// <see cref="ChangeSet.Contains"/> or inspect <see cref="ChangeSet.ChangedKeys"/> to skip work
  /// when unrelated controls (for example, only camera controls) changed.
  /// </param>
  /// <param name="opts">
  /// A clone of the live options after all bindings ran. The clone is provided so the hook can
  /// inspect or retain an immutable snapshot without mutating the live render options; the base
  /// class owns the live options object and repopulates it on the next token.
  /// </param>
  protected virtual void OnRegenerationRequired(ChangeSet changes, TOptions opts) { }

  /// <summary>
  /// Renders the whole drawing area by invoking <see cref="OnPixelRender"/> for each pixel.
  /// Stops early when Paint.NET requests cancellation. Override this for row-based or
  /// block-based rendering optimizations.
  /// </summary>
  protected virtual void OnRender(IRenderingContext<TPixel> ctx, TOptions opts) {
    // Capture the value-type bounds once instead of copying them on every loop condition check.
    var drawingArea = ctx.DrawingArea;
    for (int y = drawingArea.Top; y < drawingArea.Bottom && !IsCancelRequested; y++)
      for (int x = drawingArea.Left; x < drawingArea.Right; x++)
        OnPixelRender(ctx, opts, new Vector2<int>(x, y));
  }

  /// <summary>Renders a single absolute pixel coordinate. The default implementation does nothing.</summary>
  protected virtual void OnPixelRender(IRenderingContext<TPixel> ctx, TOptions opts, Vector2<int> pos) { }

  /// <summary>
  /// Paint.NET render entry point: locks the source bitmap and output surface, wraps them in
  /// a toolkit rendering context, and delegates to <see cref="OnRender(IRenderingContext{TPixel}, TOptions)"/>
  /// with a cloned options snapshot.
  /// </summary>
  protected sealed override void OnRender(IBitmapEffectOutput output) {
    using var source = Environment.GetSourceBitmap<TPixel>();
    using var sourceLock = source.Lock(source.Bounds());
    var sourceRegion = sourceLock.AsRegionPtr();

    var outputLocation = output.Bounds.Location;
    using var outputLock = output.Lock<TPixel>();
    var outputRegion = outputLock.AsRegionPtr();

    OnRender(new CpuRenderingContext<TPixel>(
      sourceRegion,
      outputRegion,
      new Vector2<int>(outputLocation.X, outputLocation.Y)),
      _options.CloneT());
  }

  /// <summary>
  /// Applies a new Paint.NET configuration token. Every UI source is copied into the live
  /// options object, change tracking is updated, and <see cref="OnRegenerationRequired"/> runs
  /// both on the first token (initial baseline) and whenever tracked properties differ.
  /// A null token is ignored defensively, leaving the current options and change-tracking baseline
  /// untouched: freshly constructed options still contain defaults, and the first non-null token is
  /// reported as <see cref="ChangeSet.IsInitial"/>. Paint.NET validates non-null tokens before
  /// calling this override for configurable effects (this base class always creates configurable
  /// effects), so null is only possible from a direct or non-configurable caller.
  /// </summary>
  protected sealed override void OnSetToken(PropertyBasedEffectConfigToken? newToken) {
    if (newToken is not { } token) return;
    var changes = _model.Apply(token.Properties, _options);
    if (changes.IsInitial || changes.HasChanges)
      OnRegenerationRequired(changes, _options.CloneT());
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
