using System;

namespace catiqueue.PaintDotNet.Toolkit.Examples.PaintDotGenPlugin;

/// <summary>
/// Generic immutable unary expression node. A single node type handles every unary operation,
/// keeping random expression construction compact while still reporting operation-specific ranges.
/// </summary>
internal sealed class UnaryGeneratorExpression(UnaryOperation operation, IGeneratorExpression argument) : IGeneratorExpression {
  /// <summary>The unary operation applied to <see cref="Argument"/>.</summary>
  internal UnaryOperation Operation { get; } = operation;

  /// <summary>The operand expression evaluated before <see cref="Operation"/>.</summary>
  internal IGeneratorExpression Argument { get; } = argument;

  /// <inheritdoc />
  public ExpressionRange GetValueRange(ExpressionContext context) {
    var range = Argument.GetValueRange(context);
    return Operation switch {
      UnaryOperation.Negate => range.Negate(),
      UnaryOperation.Abs => range.Abs(),
      UnaryOperation.Sqrt => SqrtRange(range),
      UnaryOperation.Exp => ExpRange(range),
      UnaryOperation.Log => LogRange(range),
      UnaryOperation.Sin or UnaryOperation.Cos or UnaryOperation.Tanh => new ExpressionRange(-1f, 1f),
      UnaryOperation.Tan => TanRange(range),
      UnaryOperation.Sinh => SinhRange(range),
      UnaryOperation.Cosh => CoshRange(range),
      UnaryOperation.Asin or UnaryOperation.Atan => new ExpressionRange(-MathF.PI / 2f, MathF.PI / 2f),
      UnaryOperation.Acos => new ExpressionRange(0f, MathF.PI),
      UnaryOperation.Fract => FractRange(range),
      UnaryOperation.Floor => new ExpressionRange(MathF.Floor(range.Min), MathF.Floor(range.Max)),
      UnaryOperation.Ceiling => new ExpressionRange(MathF.Ceiling(range.Min), MathF.Ceiling(range.Max)),
      UnaryOperation.Sign => SignRange(range),
      UnaryOperation.Square => SquareRange(range),
      UnaryOperation.Cube => CubeRange(range),
      _ => throw new ArgumentOutOfRangeException(nameof(operation), Operation, "Unknown unary operation.")
    };
  }

  /// <inheritdoc />
  public float Evaluate(ExpressionContext context) => Apply(Operation, Argument.Evaluate(context));

  /// <summary>
  /// Applies one unary operation to a value and sanitizes the result. Shared by recursive tree
  /// evaluation and the compiled postfix evaluator so both paths produce identical values.
  /// </summary>
  internal static float Apply(UnaryOperation operation, float value) {
    var result = operation switch {
      UnaryOperation.Negate => -value,
      UnaryOperation.Abs => MathF.Abs(value),
      UnaryOperation.Sqrt => MathF.Sqrt(MathF.Abs(value)),
      UnaryOperation.Exp => MathF.Exp(System.Math.Clamp(value, -20f, 20f)),
      UnaryOperation.Log => MathF.Log(MathF.Abs(value) + 1f),
      UnaryOperation.Sin => MathF.Sin(value),
      UnaryOperation.Cos => MathF.Cos(value),
      UnaryOperation.Tan => MathF.Tan(System.Math.Clamp(value, -1.5f, 1.5f)),
      UnaryOperation.Sinh => MathF.Sinh(System.Math.Clamp(value, -20f, 20f)),
      UnaryOperation.Cosh => MathF.Cosh(System.Math.Clamp(value, -20f, 20f)),
      UnaryOperation.Tanh => MathF.Tanh(value),
      UnaryOperation.Asin => MathF.Asin(System.Math.Clamp(value, -1f, 1f)),
      UnaryOperation.Acos => MathF.Acos(System.Math.Clamp(value, -1f, 1f)),
      UnaryOperation.Atan => MathF.Atan(value),
      UnaryOperation.Fract => Fract(value),
      UnaryOperation.Floor => MathF.Floor(value),
      UnaryOperation.Ceiling => MathF.Ceiling(value),
      UnaryOperation.Sign => value > 0f ? 1f : value < 0f ? -1f : 0f,
      UnaryOperation.Square => Square(value),
      UnaryOperation.Cube => Cube(value),
      _ => throw new ArgumentOutOfRangeException(nameof(operation), operation, "Unknown unary operation.")
    };
    return ExpressionRange.Sanitize(result);
  }

  /// <summary>Computes the range after taking the square root of absolute values.</summary>
  private static ExpressionRange SqrtRange(ExpressionRange range) {
    var absolute = range.Abs();
    return new ExpressionRange(MathF.Sqrt(absolute.Min), MathF.Sqrt(absolute.Max));
  }

  /// <summary>Computes the range after clamping the input to the bounded exponential domain.</summary>
  private static ExpressionRange ExpRange(ExpressionRange range) {
    var min = System.Math.Clamp(range.Min, -20f, 20f);
    var max = System.Math.Clamp(range.Max, -20f, 20f);
    return new ExpressionRange(MathF.Exp(min), MathF.Exp(max));
  }

  /// <summary>Computes the range of log(|x| + 1), which is always at least zero.</summary>
  private static ExpressionRange LogRange(ExpressionRange range) {
    var absolute = range.Abs();
    return new ExpressionRange(MathF.Log(absolute.Min + 1f), MathF.Log(absolute.Max + 1f));
  }

  /// <summary>Computes the range of tangent over the bounded evaluation domain.</summary>
  private static ExpressionRange TanRange(ExpressionRange range) {
    var min = System.Math.Clamp(range.Min, -1.5f, 1.5f);
    var max = System.Math.Clamp(range.Max, -1.5f, 1.5f);
    return new ExpressionRange(MathF.Tan(min), MathF.Tan(max));
  }

  /// <summary>Computes the range of hyperbolic sine over the bounded evaluation domain.</summary>
  private static ExpressionRange SinhRange(ExpressionRange range) {
    var min = System.Math.Clamp(range.Min, -20f, 20f);
    var max = System.Math.Clamp(range.Max, -20f, 20f);
    return new ExpressionRange(MathF.Sinh(min), MathF.Sinh(max));
  }

  /// <summary>Computes the range of hyperbolic cosine, which increases with absolute input.</summary>
  private static ExpressionRange CoshRange(ExpressionRange range) {
    var absolute = range.Abs();
    return new ExpressionRange(
      MathF.Cosh(System.Math.Min(absolute.Min, 20f)),
      MathF.Cosh(System.Math.Min(absolute.Max, 20f)));
  }

  /// <summary>Computes the fractional-part range, exact for a single constant value.</summary>
  private static ExpressionRange FractRange(ExpressionRange range)
    => range.IsDegenerate
      ? ExpressionRange.Single(Fract(range.Min))
      : new ExpressionRange(0f, 1f);

  /// <summary>Computes the exact sign range from the input interval's position relative to zero.</summary>
  private static ExpressionRange SignRange(ExpressionRange range) {
    if (range.Min > 0f)
      return ExpressionRange.Single(1f);
    if (range.Max < 0f)
      return ExpressionRange.Single(-1f);
    if (range.IsDegenerate)
      return ExpressionRange.Single(0f);
    if (range.Min >= 0f)
      return new ExpressionRange(0f, 1f);
    if (range.Max <= 0f)
      return new ExpressionRange(-1f, 0f);
    return new ExpressionRange(-1f, 1f);
  }

  /// <summary>Computes the square range from the absolute-value range.</summary>
  private static ExpressionRange SquareRange(ExpressionRange range) {
    var absolute = range.Abs();
    return new ExpressionRange(Square(absolute.Min), Square(absolute.Max));
  }

  /// <summary>Computes the cube range from the monotonic endpoints.</summary>
  private static ExpressionRange CubeRange(ExpressionRange range)
    => new(Cube(range.Min), Cube(range.Max));

  /// <summary>Returns the fractional part of a value.</summary>
  private static float Fract(float value) => value - MathF.Floor(value);

  /// <summary>Squares using double precision before clamping back into the safe float range.</summary>
  private static float Square(float value) => (float) ((double) value * value);

  /// <summary>Cubes using double precision before clamping back into the safe float range.</summary>
  private static float Cube(float value) => (float) ((double) value * value * value);
}
