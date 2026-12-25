using System;

namespace catiqueue.PaintDotNet.Toolkit.Binding;

/// <summary>
/// Provider node for a token-untracked getter. The getter is invoked on every token apply
/// and render refresh, so it observes live values such as document size or application colors.
/// </summary>
internal sealed class GetterNode<T> : ProviderNode<T> {
  private readonly Func<T> _getter;

  /// <summary>Creates a getter leaf node that captures the getter rather than a value.</summary>
  public GetterNode(string name, Func<T> getter) : base(name) {
    ArgumentNullException.ThrowIfNull(getter);
    _getter = getter;
  }

  /// <summary>Invokes the getter and reuses the previous value when it compares equal.</summary>
  public override T Evaluate(ProviderRuntime runtime) {
    var current = _getter();
    return runtime.ReuseLeaf(this, current);
  }
}
