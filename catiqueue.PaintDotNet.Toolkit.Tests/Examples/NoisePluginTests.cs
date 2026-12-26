using System;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using catiqueue.PaintDotNet.Toolkit.Examples.NoiseGeneratorPlugin;
using catiqueue.PaintDotNet.Toolkit.Math;
using catiqueue.PaintDotNet.Toolkit.Plugins;
using PaintDotNet.Imaging;
using PaintDotNet.PropertySystem;
using Xunit;

namespace catiqueue.PaintDotNet.Toolkit.Tests.Examples;

/// <summary>Tests Noise example option validation and model construction.</summary>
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

  /// <summary>The Noise model binds its implicit-key controls to options.</summary>
  [Fact]
  public void ModelValidatesAndBinds() {
    var model = CreateModel();
    Assert.NotNull(model.Ui.BuildControl(model.Ui.CreatePropertyCollection()));

    var precisionName = Assert.Single(model.Ui.Properties.OfType<Int32Property>(),
      property => property.MinValue == 2 && property.MaxValue == 255).Name;
    var seedName = Assert.Single(model.Ui.Properties.OfType<Int32Property>(),
      property => property.MinValue == int.MinValue && property.MaxValue == int.MaxValue).Name;
    var coloredName = Assert.Single(model.Ui.Properties.OfType<BooleanProperty>()).Name;

    var properties = model.Ui.CreatePropertyCollection();
    var options = new Options();
    model.Apply(properties, options);
    Assert.Equal(2, options.Precision);
    Assert.IsType<NoiseGenerator>(options.Generator);
    var position = new Vector2<int>(3, 5);
    Assert.Equal(new NoiseGenerator(0, false).Execute(position), options.Generator.Execute(position));

    ((Int32Property) properties[precisionName]!).Value = 16;
    ((Int32Property) properties[seedName]!).Value = 123;
    ((BooleanProperty) properties[coloredName]!).Value = true;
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
