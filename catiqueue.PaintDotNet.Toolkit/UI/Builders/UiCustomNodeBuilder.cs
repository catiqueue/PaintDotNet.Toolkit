using System;
using catiqueue.PaintDotNet.Toolkit.UI;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;

namespace catiqueue.PaintDotNet.Toolkit.UI.Builders;

/// <summary>
/// Internal lazy builder wrapper for a custom raw <see cref="IUiNode"/> factory supplied
/// through <c>UiContainerBuilder.AddNode</c>. It preserves the builder's child ordering,
/// shared key context, and materialization-once behavior.
/// </summary>
internal sealed class UiCustomNodeBuilder<TNode> : UiBuilderBase
  where TNode : IUiNode {
  private readonly Func<UiKey, TNode> _factory;

  /// <summary>Creates a wrapper for the allocated key and node factory.</summary>
  public UiCustomNodeBuilder(UiBuildContext context, UiKey key, Func<UiKey, TNode> factory)
    : base(context, key) {
    ArgumentNullException.ThrowIfNull(factory);
    _factory = factory;
  }

  /// <summary>Creates the custom node once using its final allocated key.</summary>
  protected override IUiNode CreateNode() => _factory(Key);
}
