namespace catiqueue.PaintDotNet.Toolkit.Examples.MathGenPlugin;

/// <summary>
/// Selects one of the curated <see cref="ExpressionWeights"/> presets exposed in the MathGen UI.
/// Presets emphasize specific leaf categories, unary/binary operation families, or combinations
/// so users can explore different visual styles without editing weights in source.
/// </summary>
public enum ExpressionWeightPreset {
  /// <summary>Balanced default weights across all leaves and operations.</summary>
  Default,

  /// <summary>Coordinate-heavy linear combinations using basic arithmetic.</summary>
  Linear,

  /// <summary>Binary arithmetic only: add, subtract, multiply, divide, min/max, average, modulo.</summary>
  Arithmetic,

  /// <summary>Polynomial-style expressions with powers and arithmetic.</summary>
  Polynomial,

  /// <summary>Trigonometric functions with light arithmetic mixing.</summary>
  Trigonometry,

  /// <summary>Trigonometric functions combined with polynomial powers and arithmetic.</summary>
  TrigPolynomial,

  /// <summary>Sine/cosine/tangent/tanh waves combined with arithmetic interference.</summary>
  Waves,

  /// <summary>Polar-style atan2/hypot expressions combined with waves and arithmetic.</summary>
  PolarWaves,

  /// <summary>Hyperbolic functions and bounded exponentials/logarithms.</summary>
  Hyperbolic,

  /// <summary>Exponential, logarithmic, root, and power operations.</summary>
  Exponential,

  /// <summary>Square roots, absolute values, and powers.</summary>
  Roots,

  /// <summary>Division, modulo, and reciprocal-style unary operations.</summary>
  Reciprocal,

  /// <summary>Modulo, fractional parts, floor/ceiling, and sign piecewise patterns.</summary>
  Modular,

  /// <summary>Minimum, maximum, clipping, and averaging operations.</summary>
  MinMax,

  /// <summary>Floor, ceiling, fractional, sign, min/max, and modulo piecewise combinations.</summary>
  Piecewise,

  /// <summary>Polar coordinates via atan2/hypot with radial arithmetic.</summary>
  Polar,

  /// <summary>Distance and geometry-style combinations of hypot, average, min/max, and arithmetic.</summary>
  Geometry,

  /// <summary>Unary operation chains only (binary node selection disabled).</summary>
  UnaryOnly,

  /// <summary>Binary operations only (unary node selection disabled).</summary>
  BinaryOnly,

  /// <summary>Constant-heavy expressions using random integers and named constants.</summary>
  Constants,

  /// <summary>Coordinate-heavy expressions with less emphasis on constants.</summary>
  Coordinates,

  /// <summary>Broad mixed profile across all operation families for chaotic exploration.</summary>
  Chaos
}
