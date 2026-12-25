using System;
using catiqueue.PaintDotNet.Toolkit.Math;

namespace catiqueue.PaintDotNet.Toolkit.Examples.XorPlugin;

/// <summary>Example-specific extension methods.</summary>
public static class Extensions {
  /// <summary>Applies the selected bitwise operation to the components of a world-space coordinate.</summary>
  /// <param name="op">The bitwise operation to apply.</param>
  /// <param name="position">The world-space coordinate whose components are combined.</param>
  /// <returns>The coordinate-derived pattern value used by filters and painters.</returns>
  /// <exception cref="ArgumentOutOfRangeException"><paramref name="op"/> is not a defined operation.</exception>
  public static int Apply(this Operation op, Vector2<int> position) => op switch {
    Operation.XOR => position.X ^ position.Y,
    Operation.OR => position.X | position.Y,
    Operation.AND => position.X & position.Y,
    _ => throw new ArgumentOutOfRangeException(nameof(op), op, "Unknown operation.")
  };
}
