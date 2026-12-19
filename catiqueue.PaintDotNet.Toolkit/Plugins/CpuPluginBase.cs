using System;
using catiqueue.PaintDotNet.Toolkit.Math;
using catiqueue.PaintDotNet.Toolkit.Plugins.Rendering;
using PaintDotNet;
using PaintDotNet.Effects;
using PaintDotNet.Imaging;
using PaintDotNet.IndirectUI;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.Plugins;

public abstract class CpuPluginBase<TOptions> : CpuPluginBase<TOptions, ColorBgra32>
  where TOptions : class, IPluginOptions<TOptions>, ICloneable, /* IEquatable<TParams>, */ new()
{
  protected CpuPluginBase(PluginInfoBase info) : base(info) { }
}

public abstract class CpuPluginBase<TOptions, TPixel> : PropertyBasedBitmapEffect, IPluginSupportInfoProvider
  where TOptions : class, IPluginOptions<TOptions>, ICloneable, /* IEquatable<TParams>, */ new()
  where TPixel : unmanaged, INaturalPixelInfo
{
  private static readonly PixelFormat OutputPixelFormat = ((IPixelInfo)(object)default(TPixel)!).PixelFormat;

  private readonly PluginInfoBase _info;
  private readonly PluginModel<TOptions> _model;
  private readonly TOptions _options = new();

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

  protected abstract PluginModel<TOptions> OnModelCreating();

  // TODO: maybe coming later
  /// <summary>
  /// Called when the first configuration token is applied, and afterwards whenever a tracked UI property changes.
  /// </summary>
  protected virtual void OnRegenerationRequired(TOptions opts) { }

  protected virtual void OnRender(IRenderingContext<TPixel> ctx, TOptions opts) {
    for (int y = ctx.DrawingArea.Top; y < ctx.DrawingArea.Bottom && !IsCancelRequested; y++)
      for (int x = ctx.DrawingArea.Left; x < ctx.DrawingArea.Right; x++)
        OnPixelRender(ctx, opts, new Vector2<int>(x, y));
  }

  protected virtual void OnPixelRender(IRenderingContext<TPixel> ctx, TOptions opts, Vector2<int> pos) { }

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

  protected sealed override void OnSetToken(PropertyBasedEffectConfigToken? newToken) {
    if (newToken is not { } token) return;
    var changes = _model.Apply(token.Properties, _options);
    if (changes.IsInitial || changes.HasChanges)
      OnRegenerationRequired(_options.CloneT());
  }

  protected override void OnInitializeRenderInfo(IBitmapEffectRenderInfo renderInfo) {
    base.OnInitializeRenderInfo(renderInfo);
    renderInfo.OutputPixelFormat = OutputPixelFormat;
  }

  protected sealed override PropertyCollection OnCreatePropertyCollection()
    => _model.Ui.CreatePropertyCollection();

  protected sealed override ControlInfo OnCreateConfigUI(PropertyCollection props)
    => _model.Ui.BuildControl(props);

  protected sealed override void OnCustomizeConfigUIWindowProperties(PropertyCollection props) {
    props[ControlInfoPropertyNames.WindowHelpContentType]!.Value = WindowHelpContentType.PlainText;
    props[ControlInfoPropertyNames.WindowHelpContent]!.Value = _info.HelpString ?? string.Format(
        _info.Culture,
        "{0}\n{1} v{2}\n{3}\nAll rights reserved.",
        _info.Copyright, _info.DisplayName, _info.VersionString, _info.Description);
    props[ControlInfoPropertyNames.WindowShowBottomSeparatorLine]!.Value = false;
    props[ControlInfoPropertyNames.WindowWidthScale]!.Value = 1.25;
  }

  public IPluginSupportInfo? GetPluginSupportInfo() => _info;
}
