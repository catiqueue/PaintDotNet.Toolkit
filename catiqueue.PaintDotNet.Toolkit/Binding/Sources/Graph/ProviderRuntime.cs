using System;
using System.Collections.Generic;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.Binding;

/// <summary>
/// Model-owned evaluation state for a provider graph. Token applies evaluate property and
/// getter leaves and run reactions; render refreshes reuse cached token property values and
/// re-evaluate getter leaves without running reactions.
/// </summary>
internal sealed class ProviderRuntime {
  private readonly Dictionary<ProviderNode, object?> _current = new(ReferenceEqualityComparer.Instance);
  private readonly Dictionary<ProviderNode, object> _states = new(ReferenceEqualityComparer.Instance);
  private readonly HashSet<ProviderNode> _active = new(ReferenceEqualityComparer.Instance);
  private PropertyCollection? _properties;

  /// <summary>True while evaluating a Paint.NET configuration token.</summary>
  public bool IsTokenApply { get; private set; }

  /// <summary>The token property collection; available only during token apply.</summary>
  public PropertyCollection Properties
    => _properties
      ?? throw new InvalidOperationException("Provider property values are available only during token apply.");

  /// <summary>Begins a token-apply evaluation pass over the supplied property collection.</summary>
  public void BeginTokenApply(PropertyCollection properties) {
    ArgumentNullException.ThrowIfNull(properties);
    _properties = properties;
    IsTokenApply = true;
    _current.Clear();
    _active.Clear();
  }

  /// <summary>
  /// Begins a render-refresh pass. Property and opaque leaf nodes reuse their token-applied
  /// values; getter and derived nodes may recompute from current untracked values.
  /// </summary>
  public void BeginRenderRefresh() {
    _properties = null;
    IsTokenApply = false;
    _current.Clear();
    _active.Clear();
  }

  /// <summary>Evaluates a node once per pass and rejects dependency cycles.</summary>
  public T Evaluate<T>(ProviderNode<T> node) {
    if (_current.TryGetValue(node, out var current))
      return (T)current!;
    if (!_active.Add(node))
      throw new InvalidOperationException($"Provider cycle detected at '{node.Name}'.");

    try {
      var value = node.Evaluate(this);
      _current[node] = value;
      return value;
    } finally {
      _active.Remove(node);
    }
  }

  /// <summary>Evaluates a node through the non-generic graph path used for covariant adapters.</summary>
  public object? EvaluateUntyped(ProviderNode node) {
    if (_current.TryGetValue(node, out var current))
      return current;
    if (!_active.Add(node))
      throw new InvalidOperationException($"Provider cycle detected at '{node.Name}'.");

    try {
      var value = node.EvaluateUntyped(this);
      _current[node] = value;
      return value;
    } finally {
      _active.Remove(node);
    }
  }

  /// <summary>
  /// Stores a leaf value, returning the previous canonical value when equality says the
  /// value did not change so downstream nodes do not observe false changes.
  /// </summary>
  public T ReuseLeaf<T>(ProviderNode node, T current) {
    if (_states.TryGetValue(node, out var stateObject) && stateObject is LeafState<T> state) {
      if (state.HasValue && EqualityComparer<T>.Default.Equals(state.Value, current))
        return state.Value;
      state.Value = current;
      state.HasValue = true;
      return current;
    }

    _states[node] = new LeafState<T> { HasValue = true, Value = current };
    return current;
  }

  /// <summary>Returns the last token-applied leaf value for use during render refresh.</summary>
  public T GetLeafValue<T>(ProviderNode node) {
    if (_states.TryGetValue(node, out var stateObject) &&
        stateObject is LeafState<T> { HasValue: true } state) {
      return state.Value;
    }

    throw new InvalidOperationException(
      $"Provider '{node.Name}' has no token-applied value available for render refresh.");
  }

  /// <summary>Reads the cached input and output of a derived node, when one exists.</summary>
  public bool TryGetDerivedState<TIn, TOut>(ProviderNode node, out TIn input, out TOut output) {
    if (_states.TryGetValue(node, out var stateObject) &&
        stateObject is DerivedState<TIn, TOut> { HasValue: true } state) {
      input = state.Input;
      output = state.Output;
      return true;
    }

    input = default!;
    output = default!;
    return false;
  }

  /// <summary>Stores the latest input and canonical output of a derived node.</summary>
  public void SetDerivedState<TIn, TOut>(ProviderNode node, TIn input, TOut output) {
    if (_states.TryGetValue(node, out var stateObject) && stateObject is DerivedState<TIn, TOut> state) {
      state.Input = input;
      state.Output = output;
      state.HasValue = true;
      return;
    }

    _states[node] = new DerivedState<TIn, TOut> {
      HasValue = true,
      Input = input,
      Output = output
    };
  }

  /// <summary>Typed persistent cache state for a leaf node.</summary>
  private sealed class LeafState<T> {
    public bool HasValue;
    public T Value = default!;
  }

  /// <summary>Typed persistent cache state for a single-input derived node.</summary>
  private sealed class DerivedState<TIn, TOut> {
    public bool HasValue;
    public TIn Input = default!;
    public TOut Output = default!;
  }
}
