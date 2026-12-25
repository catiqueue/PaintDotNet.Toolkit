using System;

namespace catiqueue.PaintDotNet.Toolkit.Examples.XorPlugin;

/// <summary>Passes pattern values divisible by a configured divisor.</summary>
public sealed class DivisibleFilter : IFilter {
  private readonly int divisor;

  /// <summary>Creates a filter that passes pattern values divisible by a positive divisor.</summary>
  /// <exception cref="ArgumentOutOfRangeException">
  /// <paramref name="divisor"/> is less than 1.
  /// </exception>
  public DivisibleFilter(int divisor) {
    // Non-positive divisors would divide by zero or overflow on int.MinValue % -1 at render time.
    if (divisor < 1)
      throw new ArgumentOutOfRangeException(nameof(divisor), divisor, "The divisor must be at least 1.");
    this.divisor = divisor;
  }

  /// <summary>Returns true when <paramref name="patternValue"/> is divisible by this filter's divisor.</summary>
  public bool Filter(int patternValue) => patternValue % divisor == 0;
}
