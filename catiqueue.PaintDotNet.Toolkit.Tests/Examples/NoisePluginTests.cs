using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using catiqueue.PaintDotNet.Toolkit.Examples.NoiseGeneratorPlugin;
using catiqueue.PaintDotNet.Toolkit.Math;
using catiqueue.PaintDotNet.Toolkit.Plugins;
using PaintDotNet.Imaging;
using PaintDotNet.PropertySystem;
using Xunit;

namespace catiqueue.PaintDotNet.Toolkit.Tests.Examples;

/// <summary>Tests Noise example option validation and raw-node model construction.</summary>
public sealed class NoisePluginTests {
  /// <summary>Options.Precision rejects values outside 2..255 on assignment.</summary>
  [Fact]
  public void PrecisionSetterValidatesRange() {
    foreach (var invalid in new[] { int.MinValue, -1, 0, 1, 256, int.MaxValue }) {
      var ex = Assert.Throws<ArgumentOutOfRangeException>(() => new Options { Precision = invalid });
      Assert.Equal("value", ex.ParamName);
      Assert.Contains("between 2 and 255", ex.Message, StringComparison.Ordinal);
    }

    Assert.Equal(255, new Options().Precision);
    foreach (var valid in new[] { 2, 3, 16, 128, 255 }) {
      var options = new Options { Precision = valid };
      Assert.Equal(valid, options.Precision);
    }
  }

  /// <summary>The raw-node Noise model validates its explicit key tree and binds options.</summary>
  [Fact]
  public void RawNodeModelValidatesAndBinds() {
    var model = CreateModel();
    Assert.Equal(
      ["Root.Precision", "Root.NoiseGen.Default.Seed", "Root.NoiseGen.Default.Colored", "Root.NoiseGen"],
      model.Ui.PropertyNames);
    Assert.NotNull(model.Ui.BuildControl(model.Ui.CreatePropertyCollection()));

    var properties = model.Ui.CreatePropertyCollection();
    var options = new Options();
    model.Apply(properties, options);
    Assert.Equal(2, options.Precision);
    Assert.IsType<NoiseGenerator>(options.Generator);
    var position = new Vector2<int>(3, 5);
    Assert.Equal(new NoiseGenerator(0, false).Execute(position), options.Generator.Execute(position));

    ((Int32Property) properties["Root.Precision"]!).Value = 16;
    ((Int32Property) properties["Root.NoiseGen.Default.Seed"]!).Value = 123;
    ((BooleanProperty) properties["Root.NoiseGen.Default.Colored"]!).Value = true;
    model.Apply(properties, options);
    Assert.Equal(16, options.Precision);
    Assert.Equal(new NoiseGenerator(123, true).Execute(position), options.Generator.Execute(position));

    var clone = Assert.IsType<Options>(options.Clone());
    Assert.NotSame(options, clone);
    Assert.Equal(options.Precision, clone.Precision);
    Assert.Same(options.Generator, clone.Generator);
  }

  /// <summary>Builds the Noise plugin model without running Paint.NET effect base constructors.</summary>
  private static PluginModel<Options> CreateModel() {
    var plugin = RuntimeHelpers.GetUninitializedObject(typeof(Plugin));
    var method = typeof(Plugin).GetMethod(
      "OnModelCreating", BindingFlags.Instance | BindingFlags.NonPublic)
      ?? throw new InvalidOperationException("Noise Plugin.OnModelCreating not found.");
    return (PluginModel<Options>) method.Invoke(plugin, null)!;
  }
}
