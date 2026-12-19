namespace catiqueue.PaintDotNet.Toolkit.Examples.PaintDotGenPlugin;

/// <summary>
/// Identifies the leaf expression kinds that can be selected by <see cref="ExpressionWeights"/>.
/// Keeping this as a small enum makes weighted leaf selection explicit and easy to extend.
/// </summary>
internal enum LeafKind {
  /// <summary>A random integer constant in the configured constant range.</summary>
  Constant,

  /// <summary>The current X coordinate.</summary>
  X,

  /// <summary>The current Y coordinate.</summary>
  Y,

  /// <summary>The mathematical constant pi.</summary>
  Pi,

  /// <summary>The mathematical constant e.</summary>
  E,

  /// <summary>The mathematical constant tau (2 * pi).</summary>
  Tau
}
