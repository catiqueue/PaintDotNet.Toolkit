using System.Diagnostics;
using catiqueue.PaintDotNet.Toolkit.Examples.Extensions;
using catiqueue.PaintDotNet.Toolkit.Math;
using catiqueue.PaintDotNet.Toolkit.Plugins;
using catiqueue.PaintDotNet.Toolkit.Plugins.Rendering;
using catiqueue.PaintDotNet.Toolkit.UI.Builders;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;
using PaintDotNet.Imaging;

namespace catiqueue.PaintDotNet.Toolkit.Examples.XorPlugin;

public enum Operation { XOR, AND, OR }

public sealed partial class Plugin() : CpuPluginBase<Options>(new Info()) {
  protected override void OnPixelRender(IRenderingContext<ColorBgra32> ctx, Options opts, Vector2<int> pos) {
    var magic = opts.Operation.Apply(opts.Camera.ScreenToWorldInt(pos));
    ctx.Draw(pos, 
      opts.Filter.Filter(magic)
        ? opts.Painter.Paint(magic)
        : ctx.Read(pos));
  }


  protected override PluginModel<Options> OnModelCreating() {
    var ui = new UiBuilder();
    var root = ui.Panel();

    var camera = root.AddPixelCamera(new(0, ushort.MaxValue), new(0, ushort.MaxValue), new(1, 512));

    var filter = root.ToolSelect<IFilter>("Filter");
    filter.ConstantTool("Prime", PrimeFilter.Instance).Display("Prime");
    var divisibleTab = filter.Tool("Divisible").Display("Divisible");
    var divisor = divisibleTab.Int("Divisor", new InclusiveRange<int>(1, 512)).Display("Divisor");
    divisibleTab.Value(divisor, d => new DivisibleFilter(d));

    var operation = root.ChoiceListFromEnum<Operation>("Operation").Display("Operation");

    var painter = root.ToolSelect<IPainter>("Painter");
    painter.ConstantTool("HSV", HsvPainter.Instance).Display("HSV");
    var solidTab = painter.Tool("Solid").Display("Solid Color");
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

public static class Extensions {
  public static int Apply(this Operation op, Vector2<int> pos) => op switch {
    Operation.XOR => pos.X ^ pos.Y,
    Operation.OR => pos.X | pos.Y,
    Operation.AND => pos.X & pos.Y,
    _ => throw new UnreachableException()
  };
}
