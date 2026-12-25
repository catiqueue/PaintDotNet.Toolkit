using catiqueue.PaintDotNet.Toolkit.Math;
using catiqueue.PaintDotNet.Toolkit.Plugins;
using catiqueue.PaintDotNet.Toolkit.Plugins.Rendering;
using catiqueue.PaintDotNet.Toolkit.UI;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Tabs;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values.Sliders;
using PaintDotNet.Imaging;

namespace catiqueue.PaintDotNet.Toolkit.Examples.NoiseGeneratorPlugin;

/// <summary>
/// Example noise effect. It demonstrates constructing the UI directly from raw node
/// constructors (without <c>UiBuilder</c>) and binding those nodes to plugin options.
/// The rendering code outputs <see cref="ColorBgra32"/> pixels directly.
/// </summary>
public sealed class Plugin() : CpuPluginBase<Options>(new Info()) {
  /// <summary>Quantizes the generated pixel and writes it to the output.</summary>
  protected override void OnPixelRender(IRenderingContext<ColorBgra32> ctx, Options opts, Vector2<int> pos) {
    ctx.Draw(pos, opts.Generator.Execute(pos).WithPrecision((byte)opts.Precision));
  }

  /// <summary>Builds the raw node tree and binds its values to <see cref="Options"/>.</summary>
  protected override PluginModel<Options> OnModelCreating() {
    // The same UI can be built directly from node constructors without using the builder layer.
    // Keys mirror the hierarchy that the builder layer would have generated:
    // Root -> NoiseGen (tab set) -> Default (tab page) -> seed/colored, plus precision at Root.
    var precision = new UiIntNode(new UiKey("Root.Precision"), new InclusiveRange<int>(2, 255), "Color depth");
    var seed = new UiSeedNode(new UiKey("Root.NoiseGen.Default.Seed"), "Reseed");
    var colored = new UiCheckboxNode(new UiKey("Root.NoiseGen.Default.Colored"), false, "Color?");
    var defaultNoiseGenTab = new UiTabPageNode(new UiKey("Root.NoiseGen.Default"), "Default", seed, colored);
    var noiseGen = new UiPageNode<NoiseGenTabs>(new UiKey("Root.NoiseGen"), defaultNoiseGenTab);
    var root = new UiPanelNode(new UiKey("Root"), precision, noiseGen);

    var model = new PluginModelBuilder<Options>(root);
    // Precision maps directly; seed + colored are combined into a new NoiseGenerator.
    model.Bind(precision, x => x.Precision);
    model.BindDerived(seed, colored, (s, c) => new NoiseGenerator(s, c), x => x.Generator);
    return model.Build();
  }
}
