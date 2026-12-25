using System;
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
/// and renders them as HSV, RGB, or grayscale output. It demonstrates memoized provider
/// sources for a compiled generator and document-sized sampler using a document-size getter,
/// mapping pixels through a camera, block-sampled low-resolution proxies for reduced quality,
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
  /// Renders the drawing area. Full quality uses the per-pixel base path; reduced qualities
  /// evaluate one sample per block and fill the block, which is a low-resolution proxy whose
  /// cost drops with the block area. Blocks are aligned to absolute document coordinates so
  /// adjacent output tiles agree on every block value.
  /// </summary>
  protected override void OnRender(IRenderingContext<ColorBgra32> ctx, Options opts) {
    var blockSize = GetBlockSize(opts.Quality);
    if (blockSize == 1) {
      base.OnRender(ctx, opts);
      return;
    }

    var drawingArea = ctx.DrawingArea;
    var startX = AlignToBlockStart(drawingArea.Left, blockSize);
    var startY = AlignToBlockStart(drawingArea.Top, blockSize);
    for (var blockY = startY; blockY < drawingArea.Bottom && !IsCancelRequested; blockY += blockSize) {
      var fillTop = System.Math.Max(blockY, drawingArea.Top);
      var fillBottom = System.Math.Min(blockY + blockSize, drawingArea.Bottom);
      for (var blockX = startX; blockX < drawingArea.Right && !IsCancelRequested; blockX += blockSize) {
        var world = opts.Camera.ScreenToWorld(new Vector2<int>(blockX, blockY));
        var channels = opts.Sampler.Evaluate(world);
        var color = ExpressionColorizer.ToColor(channels, opts.Interpreter);
        var fillLeft = System.Math.Max(blockX, drawingArea.Left);
        var fillRight = System.Math.Min(blockX + blockSize, drawingArea.Right);
        for (var y = fillTop; y < fillBottom; y++)
          for (var x = fillLeft; x < fillRight; x++)
            ctx.Draw(new Vector2<int>(x, y), color);
      }
    }
  }

  /// <summary>Maps a quality setting to its block width/height in pixels.</summary>
  private static int GetBlockSize(RenderQuality quality) => quality switch {
    RenderQuality.Full => 1,
    RenderQuality.Half => 2,
    RenderQuality.Quarter => 4,
    _ => throw new ArgumentOutOfRangeException(nameof(quality), quality, "Unknown render quality.")
  };

  /// <summary>Finds the absolute block start at or below the supplied document coordinate.</summary>
  private static int AlignToBlockStart(int coordinate, int blockSize) {
    var remainder = coordinate % blockSize;
    return remainder < 0 ? coordinate - (blockSize + remainder) : coordinate - remainder;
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
    var seed = root.Int(0, int.MinValue, int.MaxValue).Display("Seed");
    // Higher depth grows the tree exponentially; the factory also enforces a node budget, but
    // the label warns users that high complexity settings are much slower per pixel.
    var complexity = root.Int(4, ExpressionGenerator.ComplexityRange)
      .Display("Complexity (tree depth; high values are exponentially slower)");
    var constantRange = root.Int(1024, 128, 16384).Display("Constant value range (-X, X)");
    var rescaleFactor = root.Double(1d, 1d, 128d).Display("Scale factor (doesn't affect performance)");
    var normalized = root.Checkbox(false).Display("Normalize input values (mostly smooth results)");
    var interpreter = root.ChoiceListFromEnum<InterpreterKind>(
      kind => kind switch {
        InterpreterKind.Hsv => "HSV",
        InterpreterKind.Rgb => "RGB",
        InterpreterKind.Grayscale => "Grayscale",
        _ => kind.ToString()
      }).Display("Interpreter (grayscale only reads the alpha channel)");

    // Capture the document-size getter; it is evaluated on token apply and render refresh.
    var documentSize = BindSource.From("DocumentSize", GetDocumentSize);
    // Reuse the same symmetric camera controls as the Xor example.
    var cameraNodes = root.AddSymmetricPixelCamera(ushort.MaxValue, ushort.MaxValue, 512);
    var cameraSource = cameraNodes.ToPixelCameraSource(documentSize);
    // Append quality after the existing controls so persisted implicit keys stay stable.
    var quality = root.ChoiceListFromEnum<RenderQuality>(
      value => value switch {
        RenderQuality.Full => "Full resolution",
        RenderQuality.Half => "Half resolution (2x2 block proxy)",
        RenderQuality.Quarter => "Quarter resolution (4x4 block proxy)",
        _ => value.ToString()
      }).Display("Quality (reduced quality samples blocks faster)");

    var model = new PluginModelBuilder<Options>(ui);
    model.Bind(cameraSource, options => options.Camera);

    // Group the five generator controls into one memoized source, then combine it with the
    // camera source and document size so the sampler knows both the document bounds and the
    // camera's world transform. The generator is reused across camera/document-size changes.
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
      documentSize,
      cameraSource,
      generatorSource,
      (size, cameraValue, generatorValue) => generatorValue.CreateSampler(size, cameraValue),
      options => options.Sampler);
    model.Bind(interpreter, options => options.Interpreter);
    model.Bind(quality, options => options.Quality);
    return model.Build();
  }
}
