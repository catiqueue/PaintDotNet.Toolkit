using System.Diagnostics;
// using System.Threading;
using catiqueue.PaintDotNet.Toolkit.Examples.Extensions;
using catiqueue.PaintDotNet.Toolkit.Math;
using catiqueue.PaintDotNet.Toolkit.Plugins;
using catiqueue.PaintDotNet.Toolkit.Plugins.Rendering;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Tabs;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values.Sliders;
using PaintDotNet.Imaging;
using static catiqueue.PaintDotNet.Toolkit.Examples.XorPlugin.Plugin.UiNames;

namespace catiqueue.PaintDotNet.Toolkit.Examples.XorPlugin;

public enum Operation { XOR, AND, OR }
public enum FilterTab { Prime, Divisible }
public enum PainterTab { HSV, Solid }

public sealed partial class Plugin() : CpuPluginBase<Options>(new Info()) {
  protected override void OnPixelRender(IRenderingContext<ColorBgra32> ctx, Options opts, Vector2<int> pos) 
  // because fuck you
    => ctx.Draw(pos, opts.Filter.Execute(opts.Operation.Apply(MathHelpers.Round(opts.Camera.ScreenToWorld(pos))) is { } magic ? magic : 0) ? opts.Painter.Execute(magic) : ctx.Read(pos));

  protected override StateManager<Options> OnModelCreating() {
    // var seed = new UiSeedNode("Root.Seed") { Display = "Seed" };
    
    var camera = PixelCameraUtils.ConstructNodes(new(0, ushort.MaxValue), new(0, ushort.MaxValue), new(1, 512));

    var primeTab = new UiTabToolNode<IFilter>(PrimeFilterName, PrimeFilter.Instance) { Display = "Prime" };

    var divisor = new UiIntNode(DivisibleFilterDivisorName, new(1, 512)) { Display = "Divisor" };
    var divisibleTab = new UiTabToolNode<int, IFilter>(DivisibleFilterName, divisor, d => new DivisibleFilter(d)) { Display = "Divisible" };

    var filter = new UiToolSelectNode<IFilter>(FilterName, primeTab, divisibleTab);

    var operation = UiChoiceListNode.FromEnum<Operation>(OperationName) with { Display = "Operation" };

    var hsvTab = new UiTabToolNode<IPainter>(HsvPainterName, HsvPainter.Instance) { Display = "HSV" };

    var color = new UiColorwheelNode(SolidPainterColorName, ManagedColor.Create(SrgbColors.Black)) { Display = "Color" };
    var colorTab = new UiTabToolNode<ManagedColor, IPainter>(SolidPainterName, color, (c) => new SolidPainter(c)) { Display = "Solid Color" };

    var painter = new UiToolSelectNode<IPainter>(PainterName, hsvTab, colorTab);

    var root = new UiPanelNode(RootName, camera.X, camera.Y, camera.Zoom, camera.Rotation, filter, operation, painter);

    var stateManager = new StateManager<Options>(root);

    stateManager.BindPixelCamera(camera, () => this.DynamicDocumentSize, s => s.Camera);
    stateManager.BindParam(filter, s => s.Filter);
    stateManager.BindParam(operation, s => s.Operation);
    stateManager.BindParam(painter, s => s.Painter);
    // let's imagine that it's expensive to do and we only want it to happen when the operation changes
    // stateManager.SetBinderCallback(bOperation, () => Thread.Sleep(2000));

    return stateManager;
  }

  // this makes me furious
  // the goal in the end is to get rid of the names completely - you don't need them, you have the binding source which knows the name
  internal static class UiNames {
    public const string RootName = "Root";
    public const string CameraOffsetXName = $"{RootName}.CameraX";
    public const string CameraOffsetYName = $"{RootName}.CameraY";
    public const string CameraZoomName = $"{RootName}.Zoom";
    public const string FilterName = $"{RootName}.Filter";
    public const string PrimeFilterName = $"{FilterName}.PrimeTab";
    public const string DivisibleFilterName = $"{FilterName}.DivisibleTab";
    public const string DivisibleFilterDivisorName = $"{DivisibleFilterName}.Divisor";
    public const string OperationName = $"{RootName}.Operation";
    public const string PainterName = $"{RootName}.Painter";
    public const string HsvPainterName = $"{PainterName}.HSV";
    public const string SolidPainterName = $"{PainterName}.Solid";
    public const string SolidPainterColorName = $"{SolidPainterName}.Color";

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