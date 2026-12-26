using catiqueue.PaintDotNet.Toolkit.Math;
using catiqueue.PaintDotNet.Toolkit.Plugins;
using catiqueue.PaintDotNet.Toolkit.Plugins.Rendering;
using catiqueue.PaintDotNet.Toolkit.UI.Builders;
using PaintDotNet.Imaging;

namespace catiqueue.PaintDotNet.Toolkit.Examples.NoiseGeneratorPlugin;

/// <summary>
/// Example noise effect demonstrating builder-allocated implicit keys, a tab set with seed
/// and color controls, and binding those controls to plugin options. The rendering code
/// outputs <see cref="ColorBgra32"/> pixels directly.
/// </summary>
public sealed partial class Plugin() : CpuPluginBase<Options>(new Info()) {
  /// <summary>Quantizes the generated pixel and writes it to the output.</summary>
  protected override void OnPixelRender(IRenderingContext<ColorBgra32> ctx, Options opts, Vector2<int> pos) {
    ctx.Draw(pos, opts.Generator.Execute(pos).WithPrecision((byte)opts.Precision));
  }

  /// <summary>Builds the UI tree with implicit builder keys and binds its values to <see cref="Options"/>.</summary>
  protected override PluginModel<Options> OnModelCreating() {
    var ui = new UiBuilder();
    var root = ui.Panel();

    var precision = root.Int(new InclusiveRange<int>(2, 255)).Display("Color depth");
    var noiseGen = root.Tabset<NoiseGenTabs>();
    var defaultNoiseGenTab = noiseGen.Page().Display("Default");
    var seed = defaultNoiseGenTab.Seed().Display("Reseed");
    var colored = defaultNoiseGenTab.Checkbox(false).Display("Color?");

    var model = new PluginModelBuilder<Options>(ui);
    // Precision maps directly; seed + colored are combined into a new NoiseGenerator.
    model.Bind(precision, x => x.Precision);
    model.BindDerived(seed, colored, (s, c) => new NoiseGenerator(s, c), x => x.Generator);
    return model.Build();
  }
}
