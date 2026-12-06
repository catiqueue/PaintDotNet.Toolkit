using System;
using catiqueue.PaintDotNet.Toolkit.Math;
using catiqueue.PaintDotNet.Toolkit.Plugins.Rendering;
using PaintDotNet;
using PaintDotNet.Effects;
using PaintDotNet.Imaging;
using PaintDotNet.IndirectUI;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.Plugins;

public abstract class CpuPluginBase<TOptions> : PropertyBasedBitmapEffect, IPluginSupportInfoProvider
  where TOptions : class, IPluginOptions<TOptions>, ICloneable, /* IEquatable<TParams>, */ new()
{
  private readonly PluginInfoBase _info;
  private readonly StateManager<TOptions> _stateManager;
  private readonly TOptions _options = new();

  protected Size<int> DynamicDocumentSize {
    get {
      var size = Environment.Document.Size;
      return new(size.Width, size.Height);
    }
  }

  protected CpuPluginBase(PluginInfoBase info) : base(info.DisplayName, info.Image!, info.SubMenu, BitmapEffectOptionsFactory.Create() with { IsConfigurable = true }) {
    _info = info;
    _stateManager = OnModelCreating();
  }

  protected abstract StateManager<TOptions> OnModelCreating();

  // TODO: maybe coming later
  protected virtual void OnRegenerationRequired(TOptions opts) { }


  protected virtual void OnRender(IRenderingContext<ColorBgra32> ctx, TOptions opts) {
    for (int y = ctx.DrawingArea.Top; y < ctx.DrawingArea.Bottom && !IsCancelRequested; y++)
      for (int x = ctx.DrawingArea.Left; x < ctx.DrawingArea.Right; x++)
        OnPixelRender(ctx, opts, new Vector2<int>(x, y));
  }

  protected virtual void OnPixelRender(IRenderingContext<ColorBgra32> ctx, TOptions opts, Vector2<int> pos) { }

  protected sealed override void OnRender(IBitmapEffectOutput output) {
    using var source = Environment.GetSourceBitmapBgra32();
    using var sourceLock = source.Lock(source.Bounds());
    var sourceRegion = sourceLock.AsRegionPtr();

    var outputLocation = output.Bounds.Location;
    using var outputLock = output.LockBgra32();
    var outputRegion = outputLock.AsRegionPtr();

    OnRender(new CpuRenderingContext<ColorBgra32>(
      sourceRegion,
      outputRegion,
      new Vector2<int>(outputLocation.X, outputLocation.Y)),
      _options.CloneT());
  }

  protected sealed override void OnSetToken(PropertyBasedEffectConfigToken? newToken) {
    if (newToken is not {} token) return;
    _stateManager?.Update(token.Properties, _options);

    // foreach (var binder in UiModel.Bindings)
    //   binder(_settings, newToken.Properties);
    // ChangeTracker.Update(newToken.Properties);
    // var regenerationRequired = ChangeTracker.Changes.Any();
    // if (regenerationRequired || !_settingsUpdateHappened)
    //   OnRegenerationRequired(_settings.CloneT());
    // if (!_settingsUpdateHappened) _settingsUpdateHappened = true;
  }

  protected sealed override PropertyCollection OnCreatePropertyCollection() => new(_stateManager?.Properties ?? []);
  protected sealed override ControlInfo OnCreateConfigUI(PropertyCollection props) => _stateManager?.BuildControl(props)!;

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