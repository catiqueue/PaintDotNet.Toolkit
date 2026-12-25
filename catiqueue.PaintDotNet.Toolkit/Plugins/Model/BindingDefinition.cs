using System;
using catiqueue.PaintDotNet.Toolkit.Binding;

namespace catiqueue.PaintDotNet.Toolkit.Plugins;

/// <summary>
/// Typed graph-aware binding from a provider source to a writable options property. Resolves
/// the provider node once at model build time and evaluates it through the model runtime.
/// </summary>
internal sealed class BindingDefinition<TOptions, T> : IBinding<TOptions> {
  private readonly ProviderNode<T> _source;
  private readonly NamedBindTarget<TOptions, T> _target;

  /// <summary>Creates a binding definition for the supplied source and target.</summary>
  public BindingDefinition(INamedBindSource<T> source, NamedBindTarget<TOptions, T> target) {
    ArgumentNullException.ThrowIfNull(source);
    ArgumentNullException.ThrowIfNull(target);
    _source = GraphBindSource<T>.ResolveNode(source);
    _target = target;
  }

  /// <summary>The options property name targeted by this binding (the target name).</summary>
  public string TargetProperty => _target.Name.Value;

  /// <summary>Evaluates the source node and writes the result into the options target.</summary>
  public void Apply(ProviderRuntime runtime, TOptions options)
    => _target.Set(options, runtime.Evaluate(_source));
}
