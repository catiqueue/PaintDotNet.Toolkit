using System;
using catiqueue.PaintDotNet.Toolkit.Math;
using catiqueue.PaintDotNet.Toolkit.Plugins;

namespace catiqueue.PaintDotNet.Toolkit.Examples.MathGenPlugin;

/// <summary>
/// Runtime options for MathGen. The sampler is rebuilt by a derived binding whenever one
/// of the generation settings, document size, or camera controls changes, while the selected
/// interpreter and quality are bound directly from their choice lists. Standalone options are
/// unbound until the model populates the sampler; accessing it before binding throws.
/// </summary>
public sealed class Options : IPluginOptions<Options>, ICloneable {
  private ExpressionSampler? sampler;

  /// <summary>Camera mapping screen pixels into expression world coordinates.</summary>
  public ICamera Camera { get; internal set; } = PixelCamera.Default;

  /// <summary>
  /// Prepared expression sampler for the current settings, document size, and camera.
  /// </summary>
  /// <exception cref="InvalidOperationException">
  /// The model bindings have not populated the sampler yet.
  /// </exception>
  internal ExpressionSampler Sampler {
    get => sampler ?? throw new InvalidOperationException(
      "Options.Sampler has not been bound. Apply the plugin model before rendering.");
    set => sampler = value ?? throw new ArgumentNullException(nameof(value));
  }

  /// <summary>Output interpretation applied after channel normalization.</summary>
  public InterpreterKind Interpreter { get; internal set; } = InterpreterKind.Hsv;

  /// <summary>
  /// Sampling quality. Reduced modes evaluate one sample per block and replicate it as a
  /// low-resolution proxy, cutting expression evaluation cost by the block area.
  /// </summary>
  public RenderQuality Quality { get; internal set; } = RenderQuality.Full;

  /// <summary>Creates a new snapshot for rendering and regeneration hooks, preserving bound state.</summary>
  public object Clone() {
    var clone = new Options {
      Camera = Camera,
      Interpreter = Interpreter,
      Quality = Quality
    };
    clone.sampler = sampler;
    return clone;
  }
}
