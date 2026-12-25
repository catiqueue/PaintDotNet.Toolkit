using System;

namespace catiqueue.PaintDotNet.Toolkit.Examples.MathGenPlugin;

/// <summary>
/// Editable weights controlling how often each expression kind is generated. Weights are
/// relative within their category: a weight of 2 makes an expression twice as likely as a
/// weight of 1, and a weight of 0 disables it. Edit the initializers below, or construct a
/// custom instance and pass it to <see cref="ExpressionGenerator"/>.
/// </summary>
public sealed record ExpressionWeights {
  /// <summary>The default weights used by the MathGen example.</summary>
  public static ExpressionWeights Default { get; } = new();

  // Leaf weights: leaves terminate a branch of the expression tree.

  /// <summary>Weight for random integer constants.</summary>
  public float Constant { get; init; } = 1f;

  /// <summary>Weight for the X coordinate.</summary>
  public float X { get; init; } = 2f;

  /// <summary>Weight for the Y coordinate.</summary>
  public float Y { get; init; } = 2f;

  /// <summary>Weight for pi.</summary>
  public float Pi { get; init; } = 1f;

  /// <summary>Weight for e.</summary>
  public float E { get; init; } = 1f;

  /// <summary>Weight for tau (2 * pi).</summary>
  public float Tau { get; init; } = 1f;

  // Operation-kind weights: choose whether a non-leaf node is unary or binary.

  /// <summary>Weight for choosing a unary operation node.</summary>
  public float Unary { get; init; } = 1f;

  /// <summary>Weight for choosing a binary operation node.</summary>
  public float Binary { get; init; } = 1f;

  // Unary operation weights.

  /// <summary>Weight for arithmetic negation.</summary>
  public float Negate { get; init; } = 1f;

  /// <summary>Weight for absolute value.</summary>
  public float Abs { get; init; } = 1f;

  /// <summary>Weight for square root of the absolute value.</summary>
  public float Sqrt { get; init; } = 1f;

  /// <summary>Weight for bounded exponential.</summary>
  public float Exp { get; init; } = 1f;

  /// <summary>Weight for logarithm of one plus the absolute value.</summary>
  public float Log { get; init; } = 1f;

  /// <summary>Weight for sine.</summary>
  public float Sin { get; init; } = 1f;

  /// <summary>Weight for cosine.</summary>
  public float Cos { get; init; } = 1f;

  /// <summary>Weight for bounded tangent.</summary>
  public float Tan { get; init; } = 1f;

  /// <summary>Weight for bounded hyperbolic sine.</summary>
  public float Sinh { get; init; } = 1f;

  /// <summary>Weight for bounded hyperbolic cosine.</summary>
  public float Cosh { get; init; } = 1f;

  /// <summary>Weight for hyperbolic tangent.</summary>
  public float Tanh { get; init; } = 1f;

  /// <summary>Weight for arc sine over a clamped input.</summary>
  public float Asin { get; init; } = 1f;

  /// <summary>Weight for arc cosine over a clamped input.</summary>
  public float Acos { get; init; } = 1f;

  /// <summary>Weight for arc tangent.</summary>
  public float Atan { get; init; } = 1f;

  /// <summary>Weight for fractional part (x - floor(x)).</summary>
  public float Fract { get; init; } = 1f;

  /// <summary>Weight for floor.</summary>
  public float Floor { get; init; } = 1f;

  /// <summary>Weight for ceiling.</summary>
  public float Ceiling { get; init; } = 1f;

  /// <summary>Weight for sign (-1, 0, or 1).</summary>
  public float Sign { get; init; } = 1f;

  /// <summary>Weight for squaring the input.</summary>
  public float Square { get; init; } = 1f;

  /// <summary>Weight for cubing the input.</summary>
  public float Cube { get; init; } = 1f;

  // Binary operation weights.

  /// <summary>Weight for addition.</summary>
  public float Add { get; init; } = 1f;

  /// <summary>Weight for subtraction.</summary>
  public float Subtract { get; init; } = 1f;

  /// <summary>Weight for multiplication.</summary>
  public float Multiply { get; init; } = 1f;

  /// <summary>Weight for safe division.</summary>
  public float Divide { get; init; } = 1f;

  /// <summary>Weight for binary minimum.</summary>
  public float Min { get; init; } = 1f;

  /// <summary>Weight for binary maximum.</summary>
  public float Max { get; init; } = 1f;

  /// <summary>Weight for atan2.</summary>
  public float Atan2 { get; init; } = 1f;

  /// <summary>Weight for the hypotenuse of two values.</summary>
  public float Hypot { get; init; } = 1f;

  /// <summary>Weight for the average of two values.</summary>
  public float Average { get; init; } = 1f;

  /// <summary>Weight for safe modulo.</summary>
  public float Modulo { get; init; } = 1f;

  /// <summary>Returns a copy with the leaf category replaced by the supplied weights.</summary>
  internal ExpressionWeights WithLeaves(
      float constant, float x, float y, float pi, float e, float tau)
    => this with {
      Constant = constant,
      X = x,
      Y = y,
      Pi = pi,
      E = e,
      Tau = tau
    };

  /// <summary>Returns a copy with the unary-versus-binary operation-kind weights replaced.</summary>
  internal ExpressionWeights WithOperationKind(float unary, float binary)
    => this with { Unary = unary, Binary = binary };

  /// <summary>Returns a copy with the unary operation weights replaced; omitted operations become zero.</summary>
  internal ExpressionWeights WithUnary(
      float negate = 0f,
      float abs = 0f,
      float sqrt = 0f,
      float exp = 0f,
      float log = 0f,
      float sin = 0f,
      float cos = 0f,
      float tan = 0f,
      float sinh = 0f,
      float cosh = 0f,
      float tanh = 0f,
      float asin = 0f,
      float acos = 0f,
      float atan = 0f,
      float fract = 0f,
      float floor = 0f,
      float ceiling = 0f,
      float sign = 0f,
      float square = 0f,
      float cube = 0f)
    => this with {
      Negate = negate,
      Abs = abs,
      Sqrt = sqrt,
      Exp = exp,
      Log = log,
      Sin = sin,
      Cos = cos,
      Tan = tan,
      Sinh = sinh,
      Cosh = cosh,
      Tanh = tanh,
      Asin = asin,
      Acos = acos,
      Atan = atan,
      Fract = fract,
      Floor = floor,
      Ceiling = ceiling,
      Sign = sign,
      Square = square,
      Cube = cube
    };

  /// <summary>Returns a copy with the binary operation weights replaced; omitted operations become zero.</summary>
  internal ExpressionWeights WithBinary(
      float add = 0f,
      float subtract = 0f,
      float multiply = 0f,
      float divide = 0f,
      float min = 0f,
      float max = 0f,
      float atan2 = 0f,
      float hypot = 0f,
      float average = 0f,
      float modulo = 0f)
    => this with {
      Add = add,
      Subtract = subtract,
      Multiply = multiply,
      Divide = divide,
      Min = min,
      Max = max,
      Atan2 = atan2,
      Hypot = hypot,
      Average = average,
      Modulo = modulo
    };

  /// <summary>
  /// Validates that every weight is finite and non-negative and that each category has at
  /// least one positive finite total. Called when an <see cref="ExpressionGenerator"/> is created.
  /// </summary>
  internal void Validate() {
    ValidateCategory(ExpressionWeightCategory.Leaf,
      [Constant, X, Y, Pi, E, Tau]);
    ValidateCategory(ExpressionWeightCategory.OperationKind,
      [Unary, Binary]);
    ValidateCategory(ExpressionWeightCategory.Unary,
      [Negate, Abs, Sqrt, Exp, Log, Sin, Cos, Tan, Sinh, Cosh, Tanh, Asin, Acos, Atan, Fract, Floor, Ceiling, Sign, Square, Cube]);
    ValidateCategory(ExpressionWeightCategory.Binary,
      [Add, Subtract, Multiply, Divide, Min, Max, Atan2, Hypot, Average, Modulo]);
  }

  /// <summary>Checks one weight category and rejects invalid values or empty selections.</summary>
  private static void ValidateCategory(ExpressionWeightCategory category, float[] weights) {
    var total = 0f;
    foreach (var weight in weights) {
      if (!float.IsFinite(weight) || weight < 0f)
        throw new ArgumentException(
          $"Expression weights for '{category}' must be finite and non-negative.", nameof(weights));
      total += weight;
    }
    if (!(total > 0f) || !float.IsFinite(total))
      throw new ArgumentException(
        $"Expression weights for '{category}' must contain at least one positive finite weight.", nameof(weights));
  }
}
