using System;

namespace catiqueue.PaintDotNet.Toolkit.Examples.MathGenPlugin;

/// <summary>
/// Curated <see cref="ExpressionWeights"/> presets for the MathGen example. Each preset validates
/// every category and keeps at least one positive weight in each category so it can be passed
/// directly to <see cref="ExpressionGenerator"/>. The profiles cover focused operation families
/// as well as combinations such as trigonometry + polynomials and polar waves.
/// </summary>
public static class ExpressionWeightPresets {
  private static readonly ExpressionWeights Default = ExpressionWeights.Default;

  private static readonly ExpressionWeights Linear = ExpressionWeights.Default
    .WithOperationKind(0f, 1f)
    .WithLeaves(constant: 1f, x: 5f, y: 5f, pi: 0f, e: 0f, tau: 0f)
    .WithBinary(add: 4f, subtract: 3f, multiply: 2f, divide: 1f, average: 1f);

  private static readonly ExpressionWeights Arithmetic = ExpressionWeights.Default
    .WithOperationKind(0f, 1f)
    .WithLeaves(constant: 2f, x: 3f, y: 3f, pi: 1f, e: 0f, tau: 0f)
    .WithBinary(
      add: 4f, subtract: 3f, multiply: 3f, divide: 1f,
      min: 1f, max: 1f, average: 1f, modulo: 1f);

  private static readonly ExpressionWeights Polynomial = ExpressionWeights.Default
    .WithOperationKind(1f, 2f)
    .WithLeaves(constant: 2f, x: 4f, y: 4f, pi: 0f, e: 0f, tau: 0f)
    .WithUnary(negate: 2f, abs: 1f, square: 3f, cube: 2f)
    .WithBinary(add: 3f, subtract: 3f, multiply: 4f, average: 1f);

  private static readonly ExpressionWeights Trigonometry = ExpressionWeights.Default
    .WithOperationKind(2f, 1f)
    .WithLeaves(constant: 1f, x: 3f, y: 3f, pi: 3f, e: 0f, tau: 1f)
    .WithUnary(sin: 4f, cos: 4f, tan: 2f, asin: 1f, acos: 1f, atan: 2f)
    .WithBinary(add: 2f, subtract: 2f, multiply: 2f, divide: 1f, average: 1f);

  private static readonly ExpressionWeights TrigPolynomial = ExpressionWeights.Default
    .WithOperationKind(1f, 2f)
    .WithLeaves(constant: 2f, x: 4f, y: 4f, pi: 2f, e: 0f, tau: 0f)
    .WithUnary(sin: 3f, cos: 3f, tan: 1f, negate: 1f, abs: 1f, square: 2f, cube: 1f)
    .WithBinary(add: 3f, subtract: 2f, multiply: 3f, average: 1f);

  private static readonly ExpressionWeights Waves = ExpressionWeights.Default
    .WithOperationKind(2f, 2f)
    .WithLeaves(constant: 1f, x: 4f, y: 4f, pi: 3f, e: 0f, tau: 2f)
    .WithUnary(sin: 4f, cos: 4f, tan: 2f, tanh: 2f)
    .WithBinary(add: 3f, subtract: 3f, multiply: 3f, average: 2f, min: 1f, max: 1f);

  private static readonly ExpressionWeights PolarWaves = ExpressionWeights.Default
    .WithOperationKind(2f, 2f)
    .WithLeaves(constant: 1f, x: 5f, y: 5f, pi: 2f, e: 0f, tau: 1f)
    .WithUnary(sin: 3f, cos: 3f, tanh: 2f, sqrt: 2f, abs: 1f, square: 1f)
    .WithBinary(atan2: 3f, hypot: 3f, divide: 2f, multiply: 2f, add: 2f, subtract: 1f);

  private static readonly ExpressionWeights Hyperbolic = ExpressionWeights.Default
    .WithOperationKind(2f, 1f)
    .WithLeaves(constant: 2f, x: 3f, y: 3f, pi: 0f, e: 3f, tau: 0f)
    .WithUnary(sinh: 3f, cosh: 3f, tanh: 3f, exp: 2f, log: 2f)
    .WithBinary(add: 2f, subtract: 2f, multiply: 2f, divide: 1f, average: 1f);

  private static readonly ExpressionWeights Exponential = ExpressionWeights.Default
    .WithOperationKind(2f, 1f)
    .WithLeaves(constant: 2f, x: 3f, y: 3f, pi: 1f, e: 3f, tau: 0f)
    .WithUnary(exp: 4f, log: 3f, sqrt: 2f, square: 2f, cube: 1f)
    .WithBinary(add: 2f, subtract: 2f, multiply: 2f, divide: 1f, average: 1f);

  private static readonly ExpressionWeights Roots = ExpressionWeights.Default
    .WithOperationKind(2f, 1f)
    .WithLeaves(constant: 2f, x: 3f, y: 3f, pi: 1f, e: 1f, tau: 0f)
    .WithUnary(sqrt: 4f, abs: 3f, negate: 1f, square: 3f, cube: 2f)
    .WithBinary(add: 2f, subtract: 2f, multiply: 2f, divide: 2f, average: 1f);

  private static readonly ExpressionWeights Reciprocal = ExpressionWeights.Default
    .WithOperationKind(1f, 2f)
    .WithLeaves(constant: 2f, x: 3f, y: 3f, pi: 1f, e: 0f, tau: 0f)
    .WithUnary(negate: 2f, abs: 2f, sqrt: 1f, fract: 1f)
    .WithBinary(add: 1f, subtract: 1f, multiply: 2f, divide: 5f, average: 1f, modulo: 2f);

  private static readonly ExpressionWeights Modular = ExpressionWeights.Default
    .WithOperationKind(1f, 1f)
    .WithLeaves(constant: 2f, x: 4f, y: 4f, pi: 0f, e: 0f, tau: 0f)
    .WithUnary(abs: 1f, sign: 1f, fract: 4f, floor: 2f, ceiling: 2f)
    .WithBinary(add: 2f, subtract: 2f, multiply: 1f, divide: 2f, min: 1f, max: 1f, modulo: 4f);

  private static readonly ExpressionWeights MinMax = ExpressionWeights.Default
    .WithOperationKind(1f, 1f)
    .WithLeaves(constant: 2f, x: 4f, y: 4f, pi: 1f, e: 0f, tau: 0f)
    .WithUnary(negate: 2f, abs: 3f, floor: 2f, ceiling: 2f, sign: 2f)
    .WithBinary(subtract: 1f, min: 4f, max: 4f, average: 2f);

  private static readonly ExpressionWeights Piecewise = ExpressionWeights.Default
    .WithOperationKind(1f, 1f)
    .WithLeaves(constant: 2f, x: 4f, y: 4f, pi: 0f, e: 0f, tau: 0f)
    .WithUnary(negate: 1f, abs: 2f, sign: 2f, fract: 4f, floor: 3f, ceiling: 3f)
    .WithBinary(add: 1f, subtract: 2f, divide: 1f, min: 3f, max: 3f, modulo: 4f);

  private static readonly ExpressionWeights Polar = ExpressionWeights.Default
    .WithOperationKind(1f, 2f)
    .WithLeaves(constant: 1f, x: 5f, y: 5f, pi: 2f, e: 0f, tau: 1f)
    .WithUnary(negate: 1f, abs: 2f, sqrt: 3f, square: 2f)
    .WithBinary(add: 1f, subtract: 1f, multiply: 2f, divide: 2f, atan2: 4f, hypot: 4f);

  private static readonly ExpressionWeights Geometry = ExpressionWeights.Default
    .WithOperationKind(1f, 2f)
    .WithLeaves(constant: 2f, x: 4f, y: 4f, pi: 1f, e: 0f, tau: 0f)
    .WithUnary(negate: 1f, abs: 2f, sqrt: 2f, square: 2f)
    .WithBinary(add: 1f, subtract: 1f, multiply: 1f, min: 2f, max: 2f, atan2: 1f, hypot: 4f, average: 2f);

  private static readonly ExpressionWeights UnaryOnly = ExpressionWeights.Default
    .WithOperationKind(1f, 0f)
    .WithLeaves(constant: 2f, x: 3f, y: 3f, pi: 1f, e: 1f, tau: 1f)
    .WithUnary(
      negate: 1f, abs: 2f, sqrt: 2f, exp: 2f, log: 2f, sin: 2f, cos: 2f, tan: 1f,
      sinh: 1f, cosh: 1f, tanh: 2f, asin: 1f, acos: 1f, atan: 2f, fract: 2f,
      floor: 1f, ceiling: 1f, sign: 1f, square: 2f, cube: 1f);

  private static readonly ExpressionWeights BinaryOnly = ExpressionWeights.Default
    .WithOperationKind(0f, 1f)
    .WithLeaves(constant: 2f, x: 3f, y: 3f, pi: 1f, e: 1f, tau: 1f)
    .WithBinary(
      add: 2f, subtract: 2f, multiply: 2f, divide: 2f, min: 2f,
      max: 2f, atan2: 2f, hypot: 2f, average: 2f, modulo: 2f);

  private static readonly ExpressionWeights Constants = ExpressionWeights.Default
    .WithOperationKind(1f, 2f)
    .WithLeaves(constant: 6f, x: 1f, y: 1f, pi: 3f, e: 3f, tau: 3f);

  private static readonly ExpressionWeights Coordinates = ExpressionWeights.Default
    .WithOperationKind(1f, 2f)
    .WithLeaves(constant: 1f, x: 6f, y: 6f, pi: 1f, e: 0f, tau: 0f);

  private static readonly ExpressionWeights Chaos = ExpressionWeights.Default
    .WithOperationKind(2f, 2f)
    .WithLeaves(constant: 2f, x: 3f, y: 3f, pi: 2f, e: 2f, tau: 2f)
    .WithUnary(
      negate: 1f, abs: 1f, sqrt: 1f, exp: 2f, log: 2f, sin: 3f, cos: 3f, tan: 2f,
      sinh: 2f, cosh: 2f, tanh: 2f, asin: 1f, acos: 1f, atan: 1f, fract: 2f,
      floor: 1f, ceiling: 1f, sign: 1f, square: 2f, cube: 2f)
    .WithBinary(
      add: 2f, subtract: 2f, multiply: 2f, divide: 2f, min: 1f,
      max: 1f, atan2: 2f, hypot: 2f, average: 1f, modulo: 2f);

  /// <summary>Returns the immutable weights for the selected preset.</summary>
  /// <exception cref="ArgumentOutOfRangeException"><paramref name="preset"/> is not a defined preset.</exception>
  public static ExpressionWeights Get(ExpressionWeightPreset preset) => preset switch {
    ExpressionWeightPreset.Default => Default,
    ExpressionWeightPreset.Linear => Linear,
    ExpressionWeightPreset.Arithmetic => Arithmetic,
    ExpressionWeightPreset.Polynomial => Polynomial,
    ExpressionWeightPreset.Trigonometry => Trigonometry,
    ExpressionWeightPreset.TrigPolynomial => TrigPolynomial,
    ExpressionWeightPreset.Waves => Waves,
    ExpressionWeightPreset.PolarWaves => PolarWaves,
    ExpressionWeightPreset.Hyperbolic => Hyperbolic,
    ExpressionWeightPreset.Exponential => Exponential,
    ExpressionWeightPreset.Roots => Roots,
    ExpressionWeightPreset.Reciprocal => Reciprocal,
    ExpressionWeightPreset.Modular => Modular,
    ExpressionWeightPreset.MinMax => MinMax,
    ExpressionWeightPreset.Piecewise => Piecewise,
    ExpressionWeightPreset.Polar => Polar,
    ExpressionWeightPreset.Geometry => Geometry,
    ExpressionWeightPreset.UnaryOnly => UnaryOnly,
    ExpressionWeightPreset.BinaryOnly => BinaryOnly,
    ExpressionWeightPreset.Constants => Constants,
    ExpressionWeightPreset.Coordinates => Coordinates,
    ExpressionWeightPreset.Chaos => Chaos,
    _ => throw new ArgumentOutOfRangeException(nameof(preset), preset, "Unknown expression weight preset.")
  };
}
