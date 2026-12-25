namespace catiqueue.PaintDotNet.Toolkit.Binding;

/// <summary>
/// Non-generic view of a graph-aware bind source. Because provider/source interfaces are
/// covariant, a <c>GraphBindSource&lt;Derived&gt;</c> can be exposed as a provider of a base
/// type; this interface lets the graph resolve the underlying typed node for an adapter.
/// </summary>
internal interface IGraphBindSource {
  /// <summary>The immutable provider node carried by this source.</summary>
  ProviderNode UntypedNode { get; }
}
