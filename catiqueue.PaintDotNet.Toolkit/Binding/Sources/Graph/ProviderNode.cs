namespace catiqueue.PaintDotNet.Toolkit.Binding;

/// <summary>
/// Non-generic identity for an internal provider graph node. Nodes are immutable definitions;
/// runtime caches live in <see cref="ProviderRuntime"/> owned by a model instance.
/// </summary>
internal abstract class ProviderNode {
  /// <summary>Creates a provider node with a diagnostic name.</summary>
  protected ProviderNode(string name) => Name = name;

  /// <summary>The diagnostic name of this provider node.</summary>
  public string Name { get; }

  /// <summary>Evaluates the node through the non-generic graph path used for covariant adapters.</summary>
  public abstract object? EvaluateUntyped(ProviderRuntime runtime);
}
