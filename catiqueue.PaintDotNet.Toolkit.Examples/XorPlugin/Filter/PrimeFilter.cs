using catiqueue.PaintDotNet.Toolkit.Math;

namespace catiqueue.PaintDotNet.Toolkit.Examples.XorPlugin;

/// <summary>Passes only prime results; exposed as a singleton because it is stateless.</summary>
public sealed class PrimeFilter : IFilter {
  public bool Filter(int magic) => MathHelpers.IsPrime(magic);
  private PrimeFilter() { }
  public static PrimeFilter Instance { get; } = new();
}
