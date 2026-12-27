using System;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;

namespace catiqueue.PaintDotNet.Toolkit.UI.Builders;

/// <summary>Builder for custom value nodes supplied through <c>AddNode</c>.</summary>
internal sealed class UiCustomValueBuilder<TNode, TValue> : UiValueBuilder<TNode, TValue>
  where TNode : IUiValueNode<TValue> {
  private readonly Func<UiKey, string?, TNode> _factory;

  public UiCustomValueBuilder(
      UiBuildContext context, UiKey key, Func<UiKey, string?, TNode> factory)
    : base(context, key) {
    ArgumentNullException.ThrowIfNull(factory);
    _factory = factory;
  }

  /// <inheritdoc />
  protected override IUiNode CreateNode() => _factory(Key, DisplayName);
}
