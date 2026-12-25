using System;

namespace catiqueue.PaintDotNet.Toolkit.Examples.PaintDotGenPlugin;

/// <summary>
/// The four generated channel expressions. The HSV interpreter reuses R, G, and B as hue,
/// saturation, and value; grayscale uses the alpha expression. Trees are compiled once into
/// flat postfix streams so every sampler built from this set shares the same evaluation code.
/// </summary>
internal sealed class ExpressionSet {
  /// <summary>Creates a set from four validated channel trees and compiles each tree once.</summary>
  public ExpressionSet(
      IGeneratorExpression r,
      IGeneratorExpression g,
      IGeneratorExpression b,
      IGeneratorExpression a) {
    ArgumentNullException.ThrowIfNull(r);
    ArgumentNullException.ThrowIfNull(g);
    ArgumentNullException.ThrowIfNull(b);
    ArgumentNullException.ThrowIfNull(a);
    R = r;
    G = g;
    B = b;
    A = a;
    CompiledR = CompiledExpression.Compile(r);
    CompiledG = CompiledExpression.Compile(g);
    CompiledB = CompiledExpression.Compile(b);
    CompiledA = CompiledExpression.Compile(a);
  }

  /// <summary>Red channel expression tree, also hue for HSV output.</summary>
  public IGeneratorExpression R { get; }

  /// <summary>Green channel expression tree, also saturation for HSV output.</summary>
  public IGeneratorExpression G { get; }

  /// <summary>Blue channel expression tree, also value for HSV output.</summary>
  public IGeneratorExpression B { get; }

  /// <summary>Alpha channel expression tree, also grayscale intensity for grayscale output.</summary>
  public IGeneratorExpression A { get; }

  /// <summary>Compiled postfix stream for the red channel.</summary>
  public CompiledExpression CompiledR { get; }

  /// <summary>Compiled postfix stream for the green channel.</summary>
  public CompiledExpression CompiledG { get; }

  /// <summary>Compiled postfix stream for the blue channel.</summary>
  public CompiledExpression CompiledB { get; }

  /// <summary>Compiled postfix stream for the alpha channel.</summary>
  public CompiledExpression CompiledA { get; }
}
