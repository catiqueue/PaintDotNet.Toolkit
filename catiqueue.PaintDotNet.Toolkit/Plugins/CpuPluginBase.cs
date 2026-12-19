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
/// Convenience specialization for effects that render standard 32-bit BGRA colors
/// (<see cref="ColorBgra32"/>). Most plugins can derive from this and override
/// <see cref="CpuPluginBase{TOptions, TPixel}.OnPixelRender"/> or <see cref="OnRender"/>.
/// </summary>
public abstract class CpuPluginBase<TOptions> : CpuPluginBase<TOptions, ColorBgra32>
  where TOptions : class, IPluginOptions<TOptions>, ICloneable, /* IEquatable<TParams>, */ new()
{
  protected CpuPluginBase(PluginInfoBase info) : base(info) { }
}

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
  where TOptions : class, IPluginOptions<TOptions>, ICloneable, /* IEquatable<TParams>, */ new()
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

  // TODO: maybe coming later
  /// <summary>
  /// Called when the first configuration token is applied, and afterwards whenever a tracked UI property changes.
  /// Receives a clone so the hook can inspect or retain options without mutating the live render options.
  /// </summary>
  protected virtual void OnRegenerationRequired(TOptions opts) { }

  /// <summary>
  /// Renders the whole drawing area by invoking <see cref="OnPixelRender"/> for each pixel.
  /// Stops early when Paint.NET requests cancellation. Override this for row-based or
  /// block-based rendering optimizations.
  /// </summary>
  protected virtual void OnRender(IRenderingContext<TPixel> ctx, TOptions opts) {
    for (int y = ctx.DrawingArea.Top; y < ctx.DrawingArea.Bottom && !IsCancelRequested; y++)
      for (int x = ctx.DrawingArea.Left; x < ctx.DrawingArea.Right; x++)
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
  /// </summary>
  protected sealed override void OnSetToken(PropertyBasedEffectConfigToken? newToken) {
    if (newToken is not { } token) return;
    var changes = _model.Apply(token.Properties, _options);
    if (changes.IsInitial || changes.HasChanges)
      OnRegenerationRequired(_options.CloneT());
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
    props[ControlInfoPropertyNames.WindowHelpContentType]!.Value = WindowHelpContentType.PlainText;
    props[ControlInfoPropertyNames.WindowHelpContent]!.Value = _info.HelpString ?? string.Format(
        _info.Culture,
        "{0}\n{1} v{2}\n{3}\nAll rights reserved.",
        _info.Copyright, _info.DisplayName, _info.VersionString, _info.Description);
    props[ControlInfoPropertyNames.WindowShowBottomSeparatorLine]!.Value = false;
    props[ControlInfoPropertyNames.WindowWidthScale]!.Value = 1.25;
  }

  /// <summary>Exposes plugin metadata to Paint.NET's plugin loader.</summary>
  public IPluginSupportInfo? GetPluginSupportInfo() => _info;
}
