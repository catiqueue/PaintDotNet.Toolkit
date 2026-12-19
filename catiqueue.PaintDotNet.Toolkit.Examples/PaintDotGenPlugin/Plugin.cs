using catiqueue.PaintDotNet.Toolkit.Binding;
using catiqueue.PaintDotNet.Toolkit.Examples.Extensions;
using catiqueue.PaintDotNet.Toolkit.Math;
using catiqueue.PaintDotNet.Toolkit.Plugins;
using catiqueue.PaintDotNet.Toolkit.Plugins.Rendering;
using catiqueue.PaintDotNet.Toolkit.UI.Builders;
using PaintDotNet.Imaging;

namespace catiqueue.PaintDotNet.Toolkit.Examples.PaintDotGenPlugin;

/// <summary>
/// PaintDotGen example: generates deterministic mathematical expression trees for four channels
/// and renders them as HSV, RGB, or grayscale output. It demonstrates deriving a compiled
/// generator and document-sized sampler in a binding using the same
/// <c>DynamicDocumentSize</c> approach as the pixel camera, mapping pixels through a camera,
/// and rendering per pixel with safe divide and normalized color conversion.
/// </summary>
public sealed partial class Plugin() : CpuPluginBase<Options>(new Info()) {
  /// <summary>
  /// Per-pixel render: map the screen position through the camera, sample the prepared
  /// expression channels at that world position, and convert them to the selected output color.
  /// </summary>
  protected override void OnPixelRender(IRenderingContext<ColorBgra32> ctx, Options opts, Vector2<int> pos) {
    var world = opts.Camera.ScreenToWorld(pos);
    var channels = opts.Sampler.Evaluate(world);
    ctx.Draw(pos, ExpressionColorizer.ToColor(channels, opts.Interpreter));
  }

  /// <summary>
  /// Builds the configuration UI and binds its controls. The five expression-generation
  /// settings and camera controls feed an immutable <see cref="ExpressionSampler"/>; the
  /// interpreter choice list selects the final pixel conversion.
  /// </summary>
  protected override PluginModel<Options> OnModelCreating() {
    var ui = new UiBuilder();
    var root = ui.Panel();

    // A regular integer slider is friendlier for the seed than the increment button.
    var seed = root.Int("Seed", 0, int.MinValue, int.MaxValue).Display("Seed");
    var complexity = root.Int("Complexity", 4, 2, 16).Display("Complexity (tree depth)");
    var constantRange = root.Int("ConstantRange", 1024, 128, 16384).Display("Constant value range (-X, X)");
    var rescaleFactor = root.Double("RescaleFactor", 1d, 1d, 128d).Display("Scale factor (doesn't affect performance)");
    var normalized = root.Checkbox("Normalized", false).Display("Normalize input values (mostly smooth results)");
    var interpreter = root.ChoiceListFromEnum<InterpreterKind>(
        "Interpreter",
        kind => kind switch {
          InterpreterKind.Hsv => "HSV",
          InterpreterKind.Rgb => "RGB",
          InterpreterKind.Grayscale => "Grayscale",
          _ => kind.ToString()
        })
      .Display("Interpreter (grayscale only reads the alpha channel)");

    // Reuse the same camera controls and DynamicDocumentSize hack as the Xor example.
    var camera = root.AddPixelCamera(new(-ushort.MaxValue, ushort.MaxValue), new(-ushort.MaxValue, ushort.MaxValue), new(1, 512));

    var model = new PluginModelBuilder<Options>(ui);
    var cameraSource = camera.ToPixelCameraSource(() => DynamicDocumentSize);
    model.Bind(cameraSource, options => options.Camera);

    // Group the five generator controls into one source, then combine it with the camera
    // source so the sampler knows both the document bounds and the camera's world transform.
    // Edit ExpressionWeights.cs or pass a custom ExpressionWeights instance as the final
    // ExpressionGenerator argument to tune how often each expression appears.
    var generatorSource = BindSourceGroup.FromProviders(seed, complexity, constantRange, rescaleFactor, normalized)
      .Map((seedValue, complexityValue, constantRangeValue, rescaleValue, normalizedValue) =>
        new ExpressionGenerator(
          seedValue,
          complexityValue,
          constantRangeValue,
          (float) rescaleValue,
          normalizedValue,
          ExpressionWeights.Default));
    model.BindDerived(
      cameraSource,
      generatorSource,
      (cameraValue, generatorValue) => generatorValue.CreateSampler(DynamicDocumentSize, cameraValue),
      options => options.Sampler);
    model.Bind(interpreter, options => options.Interpreter);
    return model.Build();
  }
}
