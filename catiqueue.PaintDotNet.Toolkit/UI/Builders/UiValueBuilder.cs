using System;
using catiqueue.PaintDotNet.Toolkit.Binding;
using catiqueue.PaintDotNet.Toolkit.UI;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;

namespace catiqueue.PaintDotNet.Toolkit.UI.Builders;

/// <summary>
/// Builder for a leaf value node. It postpones node creation until materialization so
/// callers can configure the display name after adding the node, while keeping all
/// construction state in the builder layer rather than mutating nodes.
/// </summary>
public sealed class UiValueBuilder<TNode, TValue> : UiBuilderBase, IBindSourceProvider<TValue>
  where TNode : IUiValueNode<TValue> {
  private readonly Func<UiKey, string?, TNode> _factory;
  private string? _displayName;

  internal UiValueBuilder(UiBuildContext context, UiKey key, Func<UiKey, string?, TNode> factory)
    : base(context, key) {
    ArgumentNullException.ThrowIfNull(factory);
    _factory = factory;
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

  /// <summary>Sets the label shown by Paint.NET for this value control.</summary>
  public UiValueBuilder<TNode, TValue> Display(string displayName) {
    ArgumentNullException.ThrowIfNull(displayName);
    ThrowIfBuilt();
    _displayName = displayName;
    return this;
  }

  /// <summary>Creates the value node with its final key and configured display name.</summary>
  protected override IUiNode CreateNode() => _factory(Key, _displayName);
}
