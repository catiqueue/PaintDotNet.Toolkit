namespace catiqueue.PaintDotNet.Toolkit.Examples.PaintDotGenPlugin;

/// <summary>Expression leaf that returns one constant value everywhere.</summary>
internal sealed class ConstantGeneratorExpression(float value) : IGeneratorExpression {
  /// <summary>The sanitized constant stored by this leaf.</summary>
  internal float Value { get; } = ExpressionRange.Sanitize(value);

  /// <inheritdoc />
  public ExpressionRange GetValueRange(ExpressionContext context) => ExpressionRange.Single(Value);

  /// <inheritdoc />
  public float Evaluate(ExpressionContext context) => Value;
}
