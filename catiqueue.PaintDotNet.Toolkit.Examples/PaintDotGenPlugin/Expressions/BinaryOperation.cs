namespace catiqueue.PaintDotNet.Toolkit.Examples.PaintDotGenPlugin;

/// <summary>All binary mathematical operations available to the random expression generator.</summary>
internal enum BinaryOperation {
  /// <summary>Addition.</summary>
  Add,

  /// <summary>Subtraction.</summary>
  Subtract,

  /// <summary>Multiplication.</summary>
  Multiply,

  /// <summary>Safe division whose divisor is clamped to magnitude at least one.</summary>
  Divide,

  /// <summary>Smaller of two values.</summary>
  Min,

  /// <summary>Larger of two values.</summary>
  Max,

  /// <summary>Two-argument arc tangent.</summary>
  Atan2,

  /// <summary>Euclidean hypotenuse of two values.</summary>
  Hypot,

  /// <summary>Arithmetic average of two values.</summary>
  Average,

  /// <summary>Safe remainder after division with a magnitude-clamped divisor.</summary>
  Modulo
}
