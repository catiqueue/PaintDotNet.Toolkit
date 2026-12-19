namespace catiqueue.PaintDotNet.Toolkit.Examples.PaintDotGenPlugin;

/// <summary>
/// The four generated channel expressions. The HSV interpreter reuses R, G, and B as hue,
/// saturation, and value; grayscale uses the alpha expression.
/// </summary>
internal sealed class ExpressionSet(
    IGeneratorExpression r,
    IGeneratorExpression g,
    IGeneratorExpression b,
    IGeneratorExpression a) {
  /// <summary>Red channel expression, also hue for HSV output.</summary>
  public IGeneratorExpression R { get; } = r;

  /// <summary>Green channel expression, also saturation for HSV output.</summary>
  public IGeneratorExpression G { get; } = g;

  /// <summary>Blue channel expression, also value for HSV output.</summary>
  public IGeneratorExpression B { get; } = b;

  /// <summary>Alpha channel expression, also grayscale intensity for grayscale output.</summary>
  public IGeneratorExpression A { get; } = a;
}
