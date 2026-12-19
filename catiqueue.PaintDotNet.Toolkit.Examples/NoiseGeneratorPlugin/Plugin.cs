using catiqueue.PaintDotNet.Toolkit.Math;
using catiqueue.PaintDotNet.Toolkit.Plugins;
using catiqueue.PaintDotNet.Toolkit.Plugins.Rendering;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Tabs;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values.Sliders;
using PaintDotNet.Imaging;

namespace catiqueue.PaintDotNet.Toolkit.Examples.NoiseGeneratorPlugin;

/// <summary>Enum values used by the noise example's tab set; one value per tab index.</summary>
public enum NoiseGenTabs { Default }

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
    var precision = new UiIntNode("Root.Precision", new InclusiveRange<int>(2, 255), "Color depth");
    var seed = new UiSeedNode("Root.NoiseGen.Default.Seed", "Reseed");
    var colored = new UiCheckboxNode("Root.NoiseGen.Default.Colored", false, "Color?");
    var defaultNoiseGenTab = new UiTabPageNode("Root.NoiseGen.Default", "Default", seed, colored);
    var noiseGen = new UiPageNode<NoiseGenTabs>("Root.NoiseGen", defaultNoiseGenTab);
    var root = new UiPanelNode("Root", precision, noiseGen);

    var model = new PluginModelBuilder<Options>(root);
    // Precision maps directly; seed + colored are combined into a new NoiseGenerator.
    model.Bind(precision, x => x.Precision);
    model.BindDerived(seed, colored, (s, c) => new NoiseGenerator(s, c), x => x.Generator);
    return model.Build();
  }
}

/// <summary>Extension helpers local to the noise example.</summary>
file static class Extensions {
  extension(ColorBgra32 color) {
    /// <summary>
    /// Quantizes each color channel to the given number of levels. Precision values are
    /// clamped through <c>MathHelpers.Precision</c>'s rounding formula.
    /// </summary>
    public ColorBgra32 WithPrecision(byte maxColors) => new
      ((byte)MathHelpers.Precision(color.R, byte.MaxValue, maxColors),
       (byte)MathHelpers.Precision(color.G, byte.MaxValue, maxColors),
       (byte)MathHelpers.Precision(color.B, byte.MaxValue, maxColors), 255);
  }
}
