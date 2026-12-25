using System;
using catiqueue.PaintDotNet.Toolkit.Math;

namespace catiqueue.PaintDotNet.Toolkit.Examples.PaintDotGenPlugin;

/// <summary>
/// Generic immutable binary expression node. Division and modulo clamp the divisor's magnitude
/// to at least one and go through <see cref="MathHelpers.SafeDivide"/>, so a zero denominator
/// can never throw or produce an invalid channel value.
/// </summary>
internal sealed class BinaryGeneratorExpression(BinaryOperation operation, IGeneratorExpression left, IGeneratorExpression right) : IGeneratorExpression {
  /// <summary>The binary operation applied to <see cref="Left"/> and <see cref="Right"/>.</summary>
  internal BinaryOperation Operation { get; } = operation;

  /// <summary>The left operand expression.</summary>
  internal IGeneratorExpression Left { get; } = left;

  /// <summary>The right operand expression.</summary>
  internal IGeneratorExpression Right { get; } = right;

  /// <inheritdoc />
  public ExpressionRange GetValueRange(ExpressionContext context) {
    var leftRange = Left.GetValueRange(context);
    var rightRange = Right.GetValueRange(context);
    return Operation switch {
      BinaryOperation.Add => leftRange.Add(rightRange),
      BinaryOperation.Subtract => leftRange.Subtract(rightRange),
      BinaryOperation.Multiply => leftRange.Multiply(rightRange),
      BinaryOperation.Divide => ExpressionRange.Quotient(leftRange, SafeDivisorRange(rightRange)),
      BinaryOperation.Min => leftRange.MinWith(rightRange),
      BinaryOperation.Max => leftRange.MaxWith(rightRange),
      BinaryOperation.Atan2 => new ExpressionRange(-MathF.PI, MathF.PI),
      BinaryOperation.Hypot => HypotRange(leftRange, rightRange),
      BinaryOperation.Average => AverageRange(leftRange, rightRange),
      BinaryOperation.Modulo => ModuloRange(leftRange, SafeDivisorRange(rightRange)),
      _ => throw new ArgumentOutOfRangeException(nameof(operation), Operation, "Unknown binary operation.")
    };
  }

  /// <inheritdoc />
  public float Evaluate(ExpressionContext context)
    => Apply(Operation, Left.Evaluate(context), Right.Evaluate(context));

  /// <summary>
  /// Applies one binary operation to two values and sanitizes the result. Shared by recursive
  /// tree evaluation and the compiled postfix evaluator so both paths produce identical values.
  /// </summary>
  internal static float Apply(BinaryOperation operation, float leftValue, float rightValue) {
    var result = operation switch {
      BinaryOperation.Add => leftValue + rightValue,
      BinaryOperation.Subtract => leftValue - rightValue,
      BinaryOperation.Multiply => leftValue * rightValue,
      BinaryOperation.Divide => MathHelpers.SafeDivide(leftValue, SafeDivisor(rightValue)),
      BinaryOperation.Min => MathF.Min(leftValue, rightValue),
      BinaryOperation.Max => MathF.Max(leftValue, rightValue),
      BinaryOperation.Atan2 => MathF.Atan2(leftValue, rightValue),
      BinaryOperation.Hypot => Hypot(leftValue, rightValue),
      BinaryOperation.Average => (leftValue + rightValue) * 0.5f,
      BinaryOperation.Modulo => Modulo(leftValue, SafeDivisor(rightValue)),
      _ => throw new ArgumentOutOfRangeException(nameof(operation), operation, "Unknown binary operation.")
    };
    return ExpressionRange.Sanitize(result);
  }

  /// <summary>
  /// Keeps a divisor away from zero by clamping its magnitude to one while preserving sign.
  /// The transform is monotonic, so transforming range endpoints yields a safe range envelope.
  /// </summary>
  private static float SafeDivisor(float value) {
    if (MathF.Abs(value) >= 1f)
      return value;
    return value < 0f ? -1f : 1f;
  }

  /// <summary>Transforms a divisor range with the same magnitude clamp used during evaluation.</summary>
  private static ExpressionRange SafeDivisorRange(ExpressionRange range)
    => new(SafeDivisor(range.Min), SafeDivisor(range.Max));

  /// <summary>Computes the Euclidean hypotenuse range from absolute-value ranges.</summary>
  private static ExpressionRange HypotRange(ExpressionRange left, ExpressionRange right) {
    var a = left.Abs();
    var b = right.Abs();
    return new ExpressionRange(Hypot(a.Min, b.Min), Hypot(a.Max, b.Max));
  }

  /// <summary>Computes the average range of two independent intervals.</summary>
  private static ExpressionRange AverageRange(ExpressionRange left, ExpressionRange right) {
    var sum = left.Add(right);
    return new ExpressionRange(sum.Min * 0.5f, sum.Max * 0.5f);
  }

  /// <summary>
  /// Computes a conservative remainder range. Positive divisors produce non-negative
  /// remainders, negative divisors produce non-positive remainders, and mixed-sign divisors
  /// can produce either sign.
  /// </summary>
  private static ExpressionRange ModuloRange(ExpressionRange numerator, ExpressionRange divisor) {
    var maxMagnitude = MathF.Max(MathF.Abs(divisor.Min), MathF.Abs(divisor.Max));
    if (divisor.Min >= 0f)
      return new ExpressionRange(0f, maxMagnitude);
    if (divisor.Max <= 0f)
      return new ExpressionRange(-maxMagnitude, 0f);
    return new ExpressionRange(-maxMagnitude, maxMagnitude);
  }

  /// <summary>Computes sqrt(x^2 + y^2) in double precision to avoid intermediate overflow.</summary>
  private static float Hypot(float x, float y)
    => (float) System.Math.Sqrt((double) x * x + (double) y * y);

  /// <summary>Computes a remainder using a magnitude-clamped divisor and floor quotient.</summary>
  private static float Modulo(float value, float divisor)
    => value - divisor * MathF.Floor(value / divisor);
}
