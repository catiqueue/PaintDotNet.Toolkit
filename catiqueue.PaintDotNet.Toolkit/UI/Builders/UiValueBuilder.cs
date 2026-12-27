using System;
using catiqueue.PaintDotNet.Toolkit.Binding;
using catiqueue.PaintDotNet.Toolkit.UI;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;

namespace catiqueue.PaintDotNet.Toolkit.UI.Builders;

/// <summary>
/// Common base for value-node builders. It owns mutable construction state (display name and
/// default value) and materializes the immutable node once during
/// <see cref="UiBuilderBase.BuildNode"/>. Typed builder subclasses add control-specific
/// configuration such as ranges or choice lists and construct their nodes directly.
/// </summary>
public abstract class UiValueBuilder<TNode, TValue> : UiBuilderBase, IBindSourceProvider<TValue>
  where TNode : IUiValueNode<TValue> {
  private string? _displayName;
  private TValue _configuredDefault = default!;
  private bool _hasConfiguredDefault;

  internal UiValueBuilder(UiBuildContext context, UiKey key) : base(context, key) {
    // Delegate to the node's bind source so node-specific value extraction stays in one place.
    BindSource = new GraphBindSource<TValue>(new BindName(key.Value), new CompositeNode<TValue>(key.Value, runtime => {
      var node = GraphBindSource<TValue>.ResolveNode(((IUiValueNode<TValue>)BuildNode()).BindSource);
      return runtime.Evaluate(node);
    }));
  }

  /// <summary>The label configured via <see cref="Display"/>.</summary>
  public string? DisplayName => _displayName;

  /// <summary>The value bind source that resolves through the materialized node.</summary>
  public INamedBindSource<TValue> BindSource { get; }

  /// <summary>Whether a default value was configured on this builder.</summary>
  protected bool HasConfiguredDefault => _hasConfiguredDefault;

  /// <summary>The configured default value; only meaningful when <see cref="HasConfiguredDefault"/> is true.</summary>
  protected TValue ConfiguredDefault => _configuredDefault;

  /// <summary>Sets the label shown by Paint.NET for this value control.</summary>
  public virtual UiValueBuilder<TNode, TValue> Display(string displayName) {
    ArgumentNullException.ThrowIfNull(displayName);
    ThrowIfBuilt();
    if (_displayName is not null)
      throw new InvalidOperationException(
        $"UI builder '{Key}' display name has already been configured.");
    _displayName = displayName;
    return this;
  }

  /// <summary>Stores a default value to use when the node is materialized.</summary>
  protected void SetDefault(TValue value) {
    ThrowIfBuilt();
    if (_hasConfiguredDefault)
      throw new InvalidOperationException(
        $"UI builder '{Key}' default value has already been configured.");
    _configuredDefault = value;
    _hasConfiguredDefault = true;
  }
}
