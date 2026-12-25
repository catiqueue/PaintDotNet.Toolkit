namespace catiqueue.PaintDotNet.Toolkit.Examples.MathGenPlugin;

/// <summary>
/// Selects how densely MathGen samples the expression field. Reduced modes evaluate one
/// sample per block and replicate it across the block, acting as a fast low-resolution proxy
/// for previewing expensive high-complexity expressions. A reduced mode is used only when the
/// full document is at least as large as its block in both dimensions; otherwise MathGen falls
/// back to full resolution so tiny documents are not collapsed into a single proxy sample.
/// </summary>
public enum RenderQuality {
  /// <summary>Evaluate every pixel independently at full document resolution.</summary>
  Full,

  /// <summary>Evaluate one sample per 2x2 block and replicate it (half resolution).</summary>
  Half,

  /// <summary>Evaluate one sample per 4x4 block and replicate it (quarter resolution).</summary>
  Quarter,

  /// <summary>Evaluate one sample per 8x8 block and replicate it (1/8 resolution).</summary>
  Eighth,

  /// <summary>Evaluate one sample per 16x16 block and replicate it (1/16 resolution).</summary>
  Sixteenth,

  /// <summary>Evaluate one sample per 32x32 block and replicate it (1/32 resolution).</summary>
  ThirtySecond
}
