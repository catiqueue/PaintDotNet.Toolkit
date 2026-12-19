namespace catiqueue.PaintDotNet.Toolkit.Examples.PaintDotGenPlugin;

/// <summary>
/// Identifies a category of <see cref="ExpressionWeights"/> for validation and weighted
/// selection diagnostics without constructing category strings during generation.
/// </summary>
internal enum ExpressionWeightCategory {
  /// <summary>Leaf expression weights.</summary>
  Leaf,

  /// <summary>Unary-versus-binary node-kind weights.</summary>
  OperationKind,

  /// <summary>Unary operation weights.</summary>
  Unary,

  /// <summary>Binary operation weights.</summary>
  Binary
}
