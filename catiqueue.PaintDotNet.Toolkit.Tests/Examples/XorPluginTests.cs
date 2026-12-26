using System;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using catiqueue.PaintDotNet.Toolkit.Examples.XorPlugin;
using catiqueue.PaintDotNet.Toolkit.Math;
using catiqueue.PaintDotNet.Toolkit.Plugins;
using catiqueue.PaintDotNet.Toolkit.UI;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Tabs;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values;
using PaintDotNet.Imaging;
using PaintDotNet.IndirectUI;
using PaintDotNet.PropertySystem;
using Xunit;

namespace catiqueue.PaintDotNet.Toolkit.Tests.Examples;

/// <summary>Tests Xor example enum/filter/painter behavior, clone semantics, and precision notes.</summary>
public sealed class XorPluginTests {
  /// <summary>Operation validates enum contiguity and rejects undefined values during apply.</summary>
  [Fact]
  public void OperationEnumValidationAndInvalidHandling() {
    var choiceList = UiChoiceListNode.FromEnum<Operation>(new UiKey("Root.Operation"));
    Assert.Equal([Operation.XOR, Operation.AND, Operation.OR], choiceList.Choices.Select(choice => choice.Value));
    Assert.Equal(["XOR", "AND", "OR"], choiceList.Choices.Select(choice => choice.Display));

    var position = new Vector2<int>(6, 3);
    Assert.Equal(6 ^ 3, Operation.XOR.Apply(position));
    Assert.Equal(6 & 3, Operation.AND.Apply(position));
    Assert.Equal(6 | 3, Operation.OR.Apply(position));

    foreach (var invalid in new[] { (Operation) (-1), (Operation) 3, (Operation) int.MaxValue }) {
      var ex = Assert.Throws<ArgumentOutOfRangeException>(() => invalid.Apply(position));
      Assert.Equal("op", ex.ParamName);
      Assert.Equal(invalid, ex.ActualValue);
      Assert.Contains("Unknown operation", ex.Message, StringComparison.Ordinal);
    }
  }

  /// <summary>HsvPainter documents float-conversion precision for large pattern values.</summary>
  [Fact]
  public void HsvPainterPrecisionAndDeterminism() {
    var painter = HsvPainter.Instance;
    // Pattern values above 2^24 collapse to the same float, so adjacent large values share a color.
    Assert.Equal(painter.Paint(1 << 24), painter.Paint((1 << 24) + 1));

    foreach (var patternValue in new[] { int.MinValue, -1, 0, 1, 1 << 24, int.MaxValue }) {
      var color = painter.Paint(patternValue);
      Assert.Equal((byte) 255, color.A);
      Assert.Equal(color, painter.Paint(patternValue));
    }
  }

  /// <summary>Options.Clone is shallow, sharing immutable camera/filter/painter references.</summary>
  [Fact]
  public void OptionsCloneSharesImmutableReferences() {
    var options = new Options();
    Assert.Equal(Operation.XOR, options.Operation);
    Assert.Same(PrimeFilter.Instance, options.Filter);
    Assert.Same(HsvPainter.Instance, options.Painter);

    var clone = Assert.IsType<Options>(options.Clone());
    Assert.NotSame(options, clone);
    Assert.Same(options.Camera, clone.Camera);
    Assert.Same(options.Filter, clone.Filter);
    Assert.Same(options.Painter, clone.Painter);
    Assert.Equal(options.Operation, clone.Operation);
  }

  /// <summary>The Xor model binds valid selections and rejects out-of-range tool selection state.</summary>
  [Fact]
  public void ModelBindsOperationFilterAndPainterSelections() {
    var model = CreateModel();
    var properties = model.Ui.CreatePropertyCollection();
    var options = new Options();
    model.Apply(properties, options);

    Assert.Equal(Operation.XOR, options.Operation);
    Assert.Same(PrimeFilter.Instance, options.Filter);
    Assert.Same(HsvPainter.Instance, options.Painter);
    Assert.IsType<PixelCamera>(options.Camera);

    ((StaticListChoiceProperty) properties["Root.Operation"]!).Value = Operation.AND;
    model.Apply(properties, options);
    Assert.Equal(Operation.AND, options.Operation);

    ((TabContainerStateProperty) properties["Root.Filter"]!).Value = new TabContainerState(1);
    ((Int32Property) properties["Root.Filter.Divisible.Divisor"]!).Value = 7;
    model.Apply(properties, options);
    var divisible = Assert.IsType<DivisibleFilter>(options.Filter);
    Assert.True(divisible.Filter(14));
    Assert.False(divisible.Filter(15));

    ((TabContainerStateProperty) properties["Root.Painter"]!).Value = new TabContainerState(1);
    ((ManagedColorProperty) properties["Root.Painter.Solid.Color"]!).Value = ManagedColor.Create(SrgbColors.White);
    model.Apply(properties, options);
    var solid = Assert.IsType<SolidPainter>(options.Painter);
    Assert.Equal(new ColorBgra32(255, 255, 255, 255), solid.Paint(123));

    ((TabContainerStateProperty) properties["Root.Painter"]!).Value = new TabContainerState(2);
    Assert.Throws<InvalidOperationException>(() => model.Apply(properties, options));
  }

  /// <summary>Builds the Xor plugin model without running Paint.NET effect base constructors.</summary>
  private static PluginModel<Options> CreateModel() {
    var plugin = RuntimeHelpers.GetUninitializedObject(typeof(Plugin));
    var documentSizeField = typeof(CpuPluginBase<Options, ColorBgra32>).GetField(
      "_renderDocumentSize", BindingFlags.Instance | BindingFlags.NonPublic)
      ?? throw new InvalidOperationException("CpuPluginBase._renderDocumentSize field not found.");
    var renderDocumentSize = new System.Threading.AsyncLocal<Size<int>?>();
    documentSizeField.SetValue(plugin, renderDocumentSize);
    renderDocumentSize.Value = new Size<int>(64, 64);

    var method = typeof(Plugin).GetMethod(
      "OnModelCreating", BindingFlags.Instance | BindingFlags.NonPublic)
      ?? throw new InvalidOperationException("Xor Plugin.OnModelCreating not found.");
    return (PluginModel<Options>) method.Invoke(plugin, null)!;
  }
}
