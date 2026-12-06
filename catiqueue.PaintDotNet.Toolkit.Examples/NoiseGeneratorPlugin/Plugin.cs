using catiqueue.PaintDotNet.Toolkit.Binding;
using catiqueue.PaintDotNet.Toolkit.Math;
using catiqueue.PaintDotNet.Toolkit.Plugins;
using catiqueue.PaintDotNet.Toolkit.Plugins.Rendering;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Tabs;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values.Sliders;
using PaintDotNet.Imaging;

namespace catiqueue.PaintDotNet.Toolkit.Examples.NoiseGeneratorPlugin;

public enum NoiseGenTabs { Default }

public sealed class Plugin() : CpuPluginBase<Options>(new Info()) {
  protected override void OnPixelRender(IRenderingContext<ColorBgra32> ctx, Options opts, Vector2<int> pos) {
    ctx.Draw(pos, opts.Generator.Execute(pos).WithPrecision((byte)opts.Precision));
  }

  protected override StateManager<Options> OnModelCreating() {
    var precision = new UiIntNode("precision", new(2, 255)) { Display = "Color depth" };
    var seed = new UiSeedNode("seed") { Display = "Reseed" };
    var colored = new UiCheckboxNode("colored", false) { Display = "Color?" };
    var defaultNoiseGenTab = new UiTabPageNode("defaultNoiseGenTab", seed, colored) { Display = "Default" };
    var noiseGen = new UiPageNode<NoiseGenTabs>("noiseGen", defaultNoiseGenTab);
    var panel = new UiPanelNode("root", precision, noiseGen);

    var stateMan = new StateManager<Options>(panel);

    stateMan.BindParam(precision, x => x.Precision);

    var defaultNoiseGen = stateMan.BindInternal((seed, colored), (s, c) => new NoiseGenerator(s, c));
    // no need to check the tab rn
    stateMan.BindParam(defaultNoiseGen, x => x.Generator);

    return stateMan;
  }
}

file static class Extensions {
  extension(ColorBgra32 color) {
    public ColorBgra32 WithPrecision(byte maxColors) => new
      ((byte)MathHelpers.Precision(color.R, byte.MaxValue, maxColors),
       (byte)MathHelpers.Precision(color.G, byte.MaxValue, maxColors),
       (byte)MathHelpers.Precision(color.B, byte.MaxValue, maxColors), 255);
  }
}