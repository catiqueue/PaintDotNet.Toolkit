using System;

namespace catiqueue.PaintDotNet.Toolkit.Examples.PaintDotGenPlugin;

/// <summary>Expression leaf that returns the current horizontal or vertical coordinate.</summary>
internal sealed class ParameterGeneratorExpression(ParameterAxis axis) : IGeneratorExpression {
  /// <inheritdoc />
  public ExpressionRange GetValueRange(ExpressionContext context) => axis switch {
    ParameterAxis.X => context.XRange,
    ParameterAxis.Y => context.YRange,
    _ => throw new ArgumentOutOfRangeException(nameof(axis), axis, "Unknown parameter axis.")
  };

  /// <inheritdoc />
  public float Evaluate(ExpressionContext context) => axis switch {
    ParameterAxis.X => context.Coordinates.X,
    ParameterAxis.Y => context.Coordinates.Y,
    _ => throw new ArgumentOutOfRangeException(nameof(axis), axis, "Unknown parameter axis.")
  };
}
