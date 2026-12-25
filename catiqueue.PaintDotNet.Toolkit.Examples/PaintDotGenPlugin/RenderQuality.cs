namespace catiqueue.PaintDotNet.Toolkit.Examples.PaintDotGenPlugin;

/// <summary>
/// Selects how densely PaintDotGen samples the expression field. Reduced modes evaluate one
/// sample per block and replicate it across the block, acting as a fast low-resolution proxy
/// for previewing expensive high-complexity expressions.
/// </summary>
public enum RenderQuality {
  /// <summary>Evaluate every pixel independently at full document resolution.</summary>
  Full,

  /// <summary>Evaluate one sample per 2x2 block and replicate it (half resolution).</summary>
  Half,

  /// <summary>Evaluate one sample per 4x4 block and replicate it (quarter resolution).</summary>
  Quarter
}
