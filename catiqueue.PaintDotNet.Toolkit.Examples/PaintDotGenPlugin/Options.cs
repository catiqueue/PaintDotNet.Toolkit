using System;
using catiqueue.PaintDotNet.Toolkit.Math;
using catiqueue.PaintDotNet.Toolkit.Plugins;

namespace catiqueue.PaintDotNet.Toolkit.Examples.PaintDotGenPlugin;

/// <summary>
/// Runtime options for PaintDotGen. The sampler is rebuilt by a derived binding whenever one
/// of the generation settings or camera controls changes, while the selected interpreter is
/// bound directly from its choice list.
/// </summary>
public sealed class Options : IPluginOptions<Options>, ICloneable {
  /// <summary>Camera mapping screen pixels into expression world coordinates.</summary>
  public ICamera Camera { get; internal set; } = PixelCamera.Default;

  /// <summary>Prepared expression sampler for the current settings, document size, and camera.</summary>
  internal ExpressionSampler Sampler { get; set; } =
    ExpressionGenerator.Default.CreateSampler(new Size<int>(1, 1), PixelCamera.Default);

  /// <summary>Output interpretation applied after channel normalization.</summary>
  public InterpreterKind Interpreter { get; internal set; } = InterpreterKind.Hsv;

  /// <summary>
  /// Sampling quality. Reduced modes evaluate one sample per block and replicate it as a
  /// low-resolution proxy, cutting expression evaluation cost by the block area.
  /// </summary>
  public RenderQuality Quality { get; internal set; } = RenderQuality.Full;

  /// <summary>Creates an independent snapshot for rendering and regeneration hooks.</summary>
  public object Clone() => new Options {
    Camera = Camera,
    Sampler = Sampler,
    Interpreter = Interpreter,
    Quality = Quality
  };
}
