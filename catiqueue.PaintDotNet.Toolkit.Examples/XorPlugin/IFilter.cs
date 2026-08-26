using catiqueue.PaintDotNet.Toolkit.Math;

namespace catiqueue.PaintDotNet.Toolkit.Examples.XorPlugin;

public interface IFilter { bool Execute(int magic); }

public sealed class PrimeFilter : IFilter {
  public bool Execute(int magic) => MathHelpers.IsPrime(magic);
  private PrimeFilter() { }
  public static PrimeFilter Instance { get; } = new();
}

public sealed class DivisibleFilter(int divisor) : IFilter {
  public bool Execute(int magic) => magic % divisor == 0;
}