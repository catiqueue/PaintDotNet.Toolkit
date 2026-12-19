namespace catiqueue.PaintDotNet.Toolkit.Examples.PaintDotGenPlugin;

/// <summary>
/// All unary mathematical operations available to the random expression generator. The
/// operations use safe domains (absolute value, clamped inputs, or bounded exponentials)
/// so generated trees remain finite for every pixel.
/// </summary>
internal enum UnaryOperation {
  /// <summary>Arithmetic negation.</summary>
  Negate,

  /// <summary>Absolute value.</summary>
  Abs,

  /// <summary>Square root of the absolute value.</summary>
  Sqrt,

  /// <summary>Bounded exponential function.</summary>
  Exp,

  /// <summary>Natural logarithm of one plus the absolute value.</summary>
  Log,

  /// <summary>Sine.</summary>
  Sin,

  /// <summary>Cosine.</summary>
  Cos,

  /// <summary>Tangent over a bounded input interval.</summary>
  Tan,

  /// <summary>Bounded hyperbolic sine.</summary>
  Sinh,

  /// <summary>Bounded hyperbolic cosine.</summary>
  Cosh,

  /// <summary>Hyperbolic tangent.</summary>
  Tanh,

  /// <summary>Arc sine over a clamped [-1, 1] input.</summary>
  Asin,

  /// <summary>Arc cosine over a clamped [-1, 1] input.</summary>
  Acos,

  /// <summary>Arc tangent.</summary>
  Atan,

  /// <summary>Fractional part, x - floor(x).</summary>
  Fract,

  /// <summary>Largest integer less than or equal to the value.</summary>
  Floor,

  /// <summary>Smallest integer greater than or equal to the value.</summary>
  Ceiling,

  /// <summary>Sign of the value: -1, 0, or 1.</summary>
  Sign,

  /// <summary>Square of the value.</summary>
  Square,

  /// <summary>Cube of the value.</summary>
  Cube
}
