using System;

namespace catiqueue.PaintDotNet.Toolkit.Binding;

/// <summary>
/// Provider node that evaluates a delegate over the runtime. Used for composite sources
/// such as tuple providers, deferred builders, and tool selectors; per-pass evaluation caching
/// is provided by <see cref="ProviderRuntime"/>.
/// </summary>
internal sealed class CompositeNode<T> : ProviderNode<T> {
  private readonly Func<ProviderRuntime, T> _evaluate;

  /// <summary>Creates a composite node from a runtime evaluation delegate.</summary>
  public CompositeNode(string name, Func<ProviderRuntime, T> evaluate) : base(name) {
    ArgumentNullException.ThrowIfNull(evaluate);
    _evaluate = evaluate;
  }

  /// <summary>Evaluates the composite node for the current pass.</summary>
  public override T Evaluate(ProviderRuntime runtime) => _evaluate(runtime);
}
