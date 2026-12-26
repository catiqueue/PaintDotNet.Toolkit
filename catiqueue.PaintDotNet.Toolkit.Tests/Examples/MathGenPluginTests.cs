using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using catiqueue.PaintDotNet.Toolkit.Examples.MathGenPlugin;
using catiqueue.PaintDotNet.Toolkit.Math;
using catiqueue.PaintDotNet.Toolkit.Plugins;
using PaintDotNet.Imaging;
using PaintDotNet.PropertySystem;
using Xunit;

namespace catiqueue.PaintDotNet.Toolkit.Tests.Examples;

/// <summary>Tests MathGen options binding state and sampler cache behavior.</summary>
public sealed class MathGenPluginTests {
  /// <summary>Standalone options have an invalid unbound sampler until model apply populates it.</summary>
  [Fact]
  public void UnboundSamplerThrowsUntilModelApplied() {
    var unbound = new Options();
    var ex = Assert.Throws<InvalidOperationException>(() => _ = unbound.Sampler);
    Assert.Contains("not been bound", ex.Message, StringComparison.Ordinal);
    var unboundClone = Assert.IsType<Options>(unbound.Clone());
    Assert.Throws<InvalidOperationException>(() => _ = unboundClone.Sampler);
  }

  /// <summary>Model bindings populate the sampler and reuse it for unchanged inputs.</summary>
  [Fact]
  public void ModelCachesSamplerForUnchangedInputs() {
    var (model, documentSize) = CreateModel();
    Assert.Contains("Root.ConstantSeed", model.Ui.PropertyNames);
    Assert.Contains("Root.Interpreter", model.Ui.PropertyNames);
    Assert.Contains("Root.Quality", model.Ui.PropertyNames);
    Assert.Contains("Root.CameraX", model.Ui.PropertyNames);

    var properties = model.Ui.CreatePropertyCollection();
    var options = new Options();
    model.Apply(properties, options);
    var initialSampler = options.Sampler;
    Assert.NotNull(initialSampler);

    model.Apply(properties, options);
    Assert.Same(initialSampler, options.Sampler);

    ((StaticListChoiceProperty) properties["Root.Interpreter"]!).Value = InterpreterKind.Rgb;
    ((StaticListChoiceProperty) properties["Root.Quality"]!).Value = RenderQuality.Half;
    model.Apply(properties, options);
    Assert.Same(initialSampler, options.Sampler);
    Assert.Equal(InterpreterKind.Rgb, options.Interpreter);
    Assert.Equal(RenderQuality.Half, options.Quality);

    ((Int32Property) properties["Root.CameraX"]!).Value = 5;
    model.Apply(properties, options);
    Assert.NotSame(initialSampler, options.Sampler);
    var cameraChangedSampler = options.Sampler;

    documentSize.Value = new Size<int>(32, 24);
    model.Apply(properties, options);
    Assert.NotSame(cameraChangedSampler, options.Sampler);

    var clone = Assert.IsType<Options>(options.Clone());
    Assert.Same(options.Sampler, clone.Sampler);
    Assert.Equal(options.Interpreter, clone.Interpreter);
    Assert.Equal(options.Quality, clone.Quality);
  }

  /// <summary>Builds the MathGen model without running Paint.NET effect base constructors.</summary>
  private static (PluginModel<Options> Model, System.Threading.AsyncLocal<Size<int>?> DocumentSize) CreateModel() {
    var plugin = RuntimeHelpers.GetUninitializedObject(typeof(Plugin));
    var documentSizeField = typeof(CpuPluginBase<Options, ColorBgra32>).GetField(
      "_renderDocumentSize", BindingFlags.Instance | BindingFlags.NonPublic)
      ?? throw new InvalidOperationException("CpuPluginBase._renderDocumentSize field not found.");
    var documentSize = new System.Threading.AsyncLocal<Size<int>?>();
    documentSizeField.SetValue(plugin, documentSize);
    documentSize.Value = new Size<int>(64, 48);

    var method = typeof(Plugin).GetMethod(
      "OnModelCreating", BindingFlags.Instance | BindingFlags.NonPublic)
      ?? throw new InvalidOperationException("MathGen Plugin.OnModelCreating not found.");
    return ((PluginModel<Options>) method.Invoke(plugin, null)!, documentSize);
  }
}
