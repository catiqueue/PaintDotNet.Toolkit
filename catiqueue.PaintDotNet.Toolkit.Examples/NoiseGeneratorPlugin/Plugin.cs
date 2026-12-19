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

  protected override PluginModel<Options> OnModelCreating() {
    // The same UI can be built directly from node constructors without using the builder layer.
    var precision = new UiIntNode("Root.Precision", new InclusiveRange<int>(2, 255), "Color depth");
    var seed = new UiSeedNode("Root.NoiseGen.Default.Seed", "Reseed");
    var colored = new UiCheckboxNode("Root.NoiseGen.Default.Colored", false, "Color?");
    var defaultNoiseGenTab = new UiTabPageNode("Root.NoiseGen.Default", "Default", seed, colored);
    var noiseGen = new UiPageNode<NoiseGenTabs>("Root.NoiseGen", defaultNoiseGenTab);
    var root = new UiPanelNode("Root", precision, noiseGen);

    var model = new PluginModelBuilder<Options>(root);
    model.Bind(precision, x => x.Precision);
    model.BindDerived(seed, colored, (s, c) => new NoiseGenerator(s, c), x => x.Generator);
    return model.Build();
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
