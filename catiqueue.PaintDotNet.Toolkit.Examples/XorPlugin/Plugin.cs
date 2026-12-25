using catiqueue.PaintDotNet.Toolkit.Examples.Extensions;
using catiqueue.PaintDotNet.Toolkit.Math;
using catiqueue.PaintDotNet.Toolkit.Plugins;
using catiqueue.PaintDotNet.Toolkit.Plugins.Rendering;
using catiqueue.PaintDotNet.Toolkit.UI;
using catiqueue.PaintDotNet.Toolkit.UI.Builders;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;
using PaintDotNet.Imaging;

namespace catiqueue.PaintDotNet.Toolkit.Examples.XorPlugin;

/// <summary>
/// Example effect demonstrating the fluent UI builder, nested tool selectors, derived
/// bindings, and color-wheel usage. Each output pixel is mapped through the camera to a
/// world-space coordinate; the selected bitwise operation combines its components into a
/// pattern value, and the selected filter decides whether the painter replaces the pixel.
/// </summary>
public sealed partial class Plugin() : CpuPluginBase<Options>(new Info()) {
  /// <summary>
  /// Per-pixel render: map the output pixel to world space, compute the pattern value from the
  /// coordinate components, then paint the selected color or copy the source pixel unchanged.
  /// </summary>
  protected override void OnPixelRender(IRenderingContext<ColorBgra32> ctx, Options opts, Vector2<int> position) {
    var patternValue = opts.Operation.Apply(opts.Camera.ScreenToWorldInt(position));
    ctx.Draw(position,
      opts.Filter.Filter(patternValue)
        ? opts.Painter.Paint(patternValue)
        : ctx.Read(position));
  }

  /// <summary>
  /// Builds the complete UI tree with <see cref="UiBuilder"/> and binds its controls to
  /// the options properties. Demonstrates a root panel containing camera controls, a
  /// nested tool selector for filters, a choice list, and a nested tool selector for painters.
  /// </summary>
  protected override PluginModel<Options> OnModelCreating() {
    var ui = new UiBuilder();
    var root = ui.Panel();

    // Camera controls come from the reusable example extension.
    var camera = root.AddZeroBasedPixelCamera(ushort.MaxValue, ushort.MaxValue, 512);

    // Filter tool selector: one constant tool (Prime) and one configurable tool (Divisible).
    var filter = root.ToolSelect<IFilter>(new UiLocalKey("Filter"));
    filter.ConstantTool(new UiLocalKey("Prime"), PrimeFilter.Instance).Display("Prime");
    var divisibleTab = filter.Tool(new UiLocalKey("Divisible")).Display("Divisible");
    var divisor = divisibleTab.Int(new UiLocalKey("Divisor"), new InclusiveRange<int>(1, 512)).Display("Divisor");
    // Derived binding rebuilds the DivisibleFilter whenever the divisor value changes.
    divisibleTab.Value(divisor, d => new DivisibleFilter(d));

    // Enum-backed choice list for the bitwise operation.
    var operation = root.ChoiceListFromEnum<Operation>(new UiLocalKey("Operation")).Display("Operation");

    // Painter tool selector: constant HSV painter and a solid-color painter driven by a color wheel.
    var painter = root.ToolSelect<IPainter>(new UiLocalKey("Painter"));
    painter.ConstantTool(new UiLocalKey("HSV"), HsvPainter.Instance).Display("HSV");
    var solidTab = painter.Tool(new UiLocalKey("Solid")).Display("Solid Color");
    // The color wheel's value is ManagedColor; SolidPainter converts it to BGRA32 when created.
    var color = solidTab.Colorwheel(new UiLocalKey("Color"), ManagedColor.Create(SrgbColors.Black)).Display("Color");
    solidTab.Value(color, c => new SolidPainter(c));

    var model = new PluginModelBuilder<Options>(ui);
    model.BindPixelCamera(camera, () => DocumentSize, s => s.Camera);
    model.Bind(filter, s => s.Filter);
    model.Bind(operation, s => s.Operation);
    model.Bind(painter, s => s.Painter);
    return model.Build();
  }
}
