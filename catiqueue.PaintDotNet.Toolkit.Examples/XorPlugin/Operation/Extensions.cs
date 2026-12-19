using System.Diagnostics;
using catiqueue.PaintDotNet.Toolkit.Math;

namespace catiqueue.PaintDotNet.Toolkit.Examples.XorPlugin;

/// <summary>Example-specific extension methods.</summary>
public static class Extensions {
  /// <summary>Applies the chosen bitwise operation to a pixel coordinate.</summary>
  public static int Apply(this Operation op, Vector2<int> pos) => op switch {
    Operation.XOR => pos.X ^ pos.Y,
    Operation.OR => pos.X | pos.Y,
    Operation.AND => pos.X & pos.Y,
    _ => throw new UnreachableException()
  };
}
