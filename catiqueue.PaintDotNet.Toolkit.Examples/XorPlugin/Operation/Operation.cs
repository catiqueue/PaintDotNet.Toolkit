namespace catiqueue.PaintDotNet.Toolkit.Examples.XorPlugin;

/// <summary>Bitwise operations that turn a world-space coordinate into the "magic" value.</summary>
public enum Operation {
  /// <summary>Bitwise XOR of the coordinate components.</summary>
  XOR,
  /// <summary>Bitwise AND of the coordinate components.</summary>
  AND,
  /// <summary>Bitwise OR of the coordinate components.</summary>
  OR
}
