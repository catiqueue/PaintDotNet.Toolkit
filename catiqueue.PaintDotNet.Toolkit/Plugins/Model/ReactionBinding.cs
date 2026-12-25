using System;
using System.Collections.Generic;
using catiqueue.PaintDotNet.Toolkit.Binding;

namespace catiqueue.PaintDotNet.Toolkit.Plugins;

/// <summary>
/// Typed provider-output reaction. It fires on the initial token apply and whenever the
/// source output changes, passing the new value and a fresh cloned options snapshot.
/// </summary>
internal sealed class ReactionBinding<TOptions, T> : IReactionBinding<TOptions>
  where TOptions : ICloneable {
  private readonly ProviderNode<T> _source;
  private readonly Action<T, TOptions> _reaction;
  private bool _hasLastValue;
  private T _lastValue = default!;

  /// <summary>Creates a reaction binding for the supplied source and local action.</summary>
  public ReactionBinding(INamedBindSource<T> source, Action<T, TOptions> reaction) {
    ArgumentNullException.ThrowIfNull(source);
    ArgumentNullException.ThrowIfNull(reaction);
    _source = GraphBindSource<T>.ResolveNode(source);
    _reaction = reaction;
  }

  /// <summary>Evaluates the source and schedules the action when its output changed.</summary>
  public void Evaluate(ProviderRuntime runtime, TOptions options, List<Action> pendingActions) {
    var value = runtime.Evaluate(_source);
    if (_hasLastValue && EqualityComparer<T>.Default.Equals(_lastValue, value))
      return;

    _hasLastValue = true;
    _lastValue = value;
    var snapshot = (TOptions)options.Clone();
    pendingActions.Add(() => _reaction(value, snapshot));
  }
}
