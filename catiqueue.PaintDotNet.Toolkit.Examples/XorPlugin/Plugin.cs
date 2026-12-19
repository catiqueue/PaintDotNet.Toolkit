using System.Diagnostics;
using catiqueue.PaintDotNet.Toolkit.Examples.Extensions;
using catiqueue.PaintDotNet.Toolkit.Math;
using catiqueue.PaintDotNet.Toolkit.Plugins;
using catiqueue.PaintDotNet.Toolkit.Plugins.Rendering;
using catiqueue.PaintDotNet.Toolkit.UI.Builders;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;
using PaintDotNet.Imaging;

namespace catiqueue.PaintDotNet.Toolkit.Examples.XorPlugin;

/// <summary>Bitwise operations that turn a world-space coordinate into the "magic" value.</summary>
public enum Operation { XOR, AND, OR }

/// <summary>
/// Example effect demonstrating the fluent UI builder, nested tool selectors, derived
/// bindings, and color-wheel usage. For each output pixel it converts the pixel coordinate
/// through the camera, combines the coordinates, and conditionally paints based on the filter.
/// </summary>
public sealed partial class Plugin() : CpuPluginBase<Options>(new Info()) {
  /// <summary>
  /// Per-pixel render: compute the magic value from the camera-mapped position, then
  /// either paint the selected color or copy the source pixel unchanged.
  /// </summary>
  protected override void OnPixelRender(IRenderingContext<ColorBgra32> ctx, Options opts, Vector2<int> pos) {
    var magic = opts.Operation.Apply(opts.Camera.ScreenToWorldInt(pos));
    ctx.Draw(pos,
      opts.Filter.Filter(magic)
        ? opts.Painter.Paint(magic)
        : ctx.Read(pos));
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
    var camera = root.AddPixelCamera(new(0, ushort.MaxValue), new(0, ushort.MaxValue), new(1, 512));

    // Filter tool selector: one constant tool (Prime) and one configurable tool (Divisible).
    var filter = root.ToolSelect<IFilter>("Filter");
    filter.ConstantTool("Prime", PrimeFilter.Instance).Display("Prime");
    var divisibleTab = filter.Tool("Divisible").Display("Divisible");
    var divisor = divisibleTab.Int("Divisor", new InclusiveRange<int>(1, 512)).Display("Divisor");
    // Derived binding rebuilds the DivisibleFilter whenever the divisor value changes.
    divisibleTab.Value(divisor, d => new DivisibleFilter(d));

    // Enum-backed choice list for the bitwise operation.
    var operation = root.ChoiceListFromEnum<Operation>("Operation").Display("Operation");

    // Painter tool selector: constant HSV painter and a solid-color painter driven by a color wheel.
    var painter = root.ToolSelect<IPainter>("Painter");
    painter.ConstantTool("HSV", HsvPainter.Instance).Display("HSV");
    var solidTab = painter.Tool("Solid").Display("Solid Color");
    // The color wheel's value is ManagedColor; the painter converts it to BGRA32 at render setup.
    var color = solidTab.Colorwheel("Color", ManagedColor.Create(SrgbColors.Black)).Display("Color");
    solidTab.Value(color, c => new SolidPainter(c));

    var model = new PluginModelBuilder<Options>(ui);
    model.BindPixelCamera(camera, () => DynamicDocumentSize, s => s.Camera);
    model.Bind(filter, s => s.Filter);
    model.Bind(operation, s => s.Operation);
    model.Bind(painter, s => s.Painter);
    return model.Build();
  }
}

/// <summary>Example-specific extension methods.</summary>
public static class Extensions {
  /// <summary>Applies the chosen bitwise operation to a pixel coordinate.</summary>
  public static int Apply(this Operation op, Vector2<int> pos) => op switch {
    Operation.XOR => pos.X ^ pos.Y,
    Operation.OR => pos.X | pos.Y,
    Operation.AND => pos.X & pos.Y,
    _ => throw new UnreachableException()
  };
}
