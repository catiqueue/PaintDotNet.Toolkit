namespace catiqueue.PaintDotNet.Toolkit.Binding;

/// <summary>Typed provider graph node that produces a value for one evaluation pass.</summary>
internal abstract class ProviderNode<T> : ProviderNode {
  /// <summary>Creates a typed provider node with a diagnostic name.</summary>
  protected ProviderNode(string name) : base(name) { }

  /// <summary>Evaluates this node against the supplied model-owned runtime.</summary>
  public abstract T Evaluate(ProviderRuntime runtime);

  /// <summary>Routes non-generic graph evaluation through the typed node implementation.</summary>
  public sealed override object? EvaluateUntyped(ProviderRuntime runtime) => Evaluate(runtime);
}
