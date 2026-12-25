using System;
using System.Collections.Generic;

namespace catiqueue.PaintDotNet.Toolkit.Binding;

/// <summary>
/// Derived provider node that caches its last input and output. The mapping function is not
/// called again while the input remains equal, and an equal newly computed output reuses the
/// previous canonical instance.
/// </summary>
internal sealed class DerivedNode<TIn, TOut> : ProviderNode<TOut> {
  private readonly ProviderNode<TIn> _input;
  private readonly Func<TIn, TOut> _map;

  /// <summary>Creates a derived node over one typed input node and a pure mapping function.</summary>
  public DerivedNode(string name, ProviderNode<TIn> input, Func<TIn, TOut> map) : base(name) {
    ArgumentNullException.ThrowIfNull(input);
    ArgumentNullException.ThrowIfNull(map);
    _input = input;
    _map = map;
  }

  /// <summary>Evaluates the input and reuses the cached output when the input is unchanged.</summary>
  public override TOut Evaluate(ProviderRuntime runtime) {
    var input = runtime.Evaluate(_input);
    if (runtime.TryGetDerivedState<TIn, TOut>(this, out var previousInput, out var previousOutput) &&
        EqualityComparer<TIn>.Default.Equals(previousInput, input)) {
      return previousOutput;
    }

    var output = _map(input);
    if (runtime.TryGetDerivedState<TIn, TOut>(this, out _, out var cachedOutput) &&
        EqualityComparer<TOut>.Default.Equals(cachedOutput, output)) {
      output = cachedOutput;
    }

    runtime.SetDerivedState(this, input, output);
    return output;
  }
}
