using catiqueue.PaintDotNet.Toolkit.Math;

namespace catiqueue.PaintDotNet.Toolkit.Examples.XorPlugin;

/// <summary>Decides whether a given XOR/AND/OR result should use the painter's color or keep the source pixel.</summary>
public interface IFilter {
  /// <summary>Returns true when the computed magic value passes the filter.</summary>
  bool Filter(int magic);
}

/// <summary>Passes only prime results; exposed as a singleton because it is stateless.</summary>
public sealed class PrimeFilter : IFilter {
  public bool Filter(int magic) => MathHelpers.IsPrime(magic);
  private PrimeFilter() { }
  public static PrimeFilter Instance { get; } = new();
}

/// <summary>Passes results divisible by the configured divisor.</summary>
public sealed class DivisibleFilter(int divisor) : IFilter {
  public bool Filter(int magic) => magic % divisor == 0;
}
