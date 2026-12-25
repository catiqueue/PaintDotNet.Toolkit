using System;
using catiqueue.PaintDotNet.Toolkit.Math;

namespace catiqueue.PaintDotNet.Toolkit.Examples.PaintDotGenPlugin;

/// <summary>
/// Immutable compiled expression generator built from the plugin's UI settings. Construction
/// is deterministic for a given seed, settings, and weight table. The generator is combined
/// with the current document size and camera in the plugin's binding, mirroring how the pixel
/// camera reads the document-size getter provider.
/// </summary>
public sealed class ExpressionGenerator {
  /// <summary>The default generator matching the example's initial UI settings.</summary>
  public static ExpressionGenerator Default { get; } = new(0, 4, 1024, 1f, false);

  /// <summary>The generated channel expressions.</summary>
  private readonly ExpressionSet _expressions;

  /// <summary>Multiplier applied to document coordinates during sampling.</summary>
  private readonly float _rescaleFactor;

  /// <summary>Whether document coordinates are normalized to the document extent before scaling.</summary>
  private readonly bool _normalized;

  /// <summary>
  /// Creates a validated expression generator from UI settings and an optional weight table.
  /// When <paramref name="weights"/> is omitted, <see cref="ExpressionWeights.Default"/> is used.
  /// </summary>
  public ExpressionGenerator(
      int seed,
      int complexity,
      int constantRange,
      float rescaleFactor,
      bool normalized,
      ExpressionWeights? weights = null) {
    if (complexity is < 1 or > 32)
      throw new ArgumentOutOfRangeException(nameof(complexity), complexity, "Complexity must be between 1 and 32.");
    if (constantRange is < 1 or > 1_000_000)
      throw new ArgumentOutOfRangeException(nameof(constantRange), constantRange, "Constant range must be between 1 and 1,000,000.");
    if (!float.IsFinite(rescaleFactor) || rescaleFactor <= 0f)
      throw new ArgumentOutOfRangeException(nameof(rescaleFactor), rescaleFactor, "Rescale factor must be positive and finite.");

    weights ??= ExpressionWeights.Default;
    weights.Validate();
    _expressions = ExpressionFactory.CreateSet(seed, complexity, constantRange, weights);
    _rescaleFactor = rescaleFactor;
    _normalized = normalized;
  }

  /// <summary>Creates a sampler whose channel ranges match the supplied document size and camera.</summary>
  internal ExpressionSampler CreateSampler(Size<int> documentSize, ICamera camera)
    => new(_expressions, documentSize, camera, _rescaleFactor, _normalized);
}
