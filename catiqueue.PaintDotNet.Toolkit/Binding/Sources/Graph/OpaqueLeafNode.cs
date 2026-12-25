namespace catiqueue.PaintDotNet.Toolkit.Binding;

/// <summary>
/// Provider node that evaluates a custom or opaque bind source. Opaque sources have no
/// dependency metadata; they are evaluated on token apply and reuse their cached value during
/// render refresh.
/// </summary>
internal sealed class OpaqueLeafNode<T> : ProviderNode<T> {
  private readonly INamedBindSource<T> _source;

  /// <summary>Wraps an arbitrary named bind source as an opaque leaf node.</summary>
  public OpaqueLeafNode(INamedBindSource<T> source) : base(source.Name.Value) {
    _source = source;
  }

  /// <summary>Evaluates the source on token apply and reuses its last value on render refresh.</summary>
  public override T Evaluate(ProviderRuntime runtime) {
    if (!runtime.IsTokenApply)
      return runtime.GetLeafValue<T>(this);

    var current = _source.Get(runtime.Properties);
    return runtime.ReuseLeaf(this, current);
  }
}
