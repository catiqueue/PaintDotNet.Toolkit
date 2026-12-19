namespace catiqueue.PaintDotNet.Toolkit.Examples.XorPlugin;

/// <summary>Passes results divisible by the configured divisor.</summary>
public sealed class DivisibleFilter(int divisor) : IFilter {
  public bool Filter(int magic) => magic % divisor == 0;
}
