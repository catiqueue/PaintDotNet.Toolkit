using catiqueue.PaintDotNet.Toolkit.Math;

namespace catiqueue.PaintDotNet.Toolkit.Examples.XorPlugin;

/// <summary>Passes only prime pattern values; exposed as a singleton because it is stateless.</summary>
public sealed class PrimeFilter : IFilter {
  /// <summary>Returns true when <paramref name="patternValue"/> is prime.</summary>
  public bool Filter(int patternValue) => MathHelpers.IsPrime(patternValue);

  private PrimeFilter() { }

  /// <summary>The shared stateless prime filter instance.</summary>
  public static PrimeFilter Instance { get; } = new();
}
