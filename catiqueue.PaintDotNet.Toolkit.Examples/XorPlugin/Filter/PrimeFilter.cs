using catiqueue.PaintDotNet.Toolkit.Math;

namespace catiqueue.PaintDotNet.Toolkit.Examples.XorPlugin;

/// <summary>Passes only prime results; exposed as a singleton because it is stateless.</summary>
public sealed class PrimeFilter : IFilter {
  /// <summary>Returns true when <paramref name="magic"/> is prime.</summary>
  public bool Filter(int magic) => MathHelpers.IsPrime(magic);

  private PrimeFilter() { }

  /// <summary>The shared stateless prime filter instance.</summary>
  public static PrimeFilter Instance { get; } = new();
}
