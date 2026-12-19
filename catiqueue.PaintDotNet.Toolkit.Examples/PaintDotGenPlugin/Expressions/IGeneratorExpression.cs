namespace catiqueue.PaintDotNet.Toolkit.Examples.PaintDotGenPlugin;

/// <summary>
/// An immutable mathematical expression that can evaluate at a coordinate and report a safe
/// estimated range for the current viewport. Ranges drive final channel normalization.
/// </summary>
internal interface IGeneratorExpression {
  /// <summary>Returns an interval containing all values the expression can produce in the context.</summary>
  ExpressionRange GetValueRange(ExpressionContext context);

  /// <summary>Evaluates the expression at the context's current coordinate.</summary>
  float Evaluate(ExpressionContext context);
}
