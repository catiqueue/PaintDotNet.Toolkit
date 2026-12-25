namespace catiqueue.PaintDotNet.Toolkit.Binding;

/// <summary>
/// Leaf node that reads one canonical Paint.NET property value during token apply. Render
/// refresh reuses the last token-applied property value.
/// </summary>
internal sealed class PropertyNode<T> : ProviderNode<T> {
  private readonly BindSource<T> _reader;

  /// <summary>Creates a property leaf node for the supplied property key.</summary>
  public PropertyNode(BindName name, BindName key) : base(name.Value) {
    _reader = BindSource<T>.ForPropertyName(key);
  }

  /// <summary>Reads the property on token apply and reuses the cached value on render refresh.</summary>
  public override T Evaluate(ProviderRuntime runtime) {
    if (!runtime.IsTokenApply)
      return runtime.GetLeafValue<T>(this);

    var current = _reader.Get(runtime.Properties);
    return runtime.ReuseLeaf(this, current);
  }
}
