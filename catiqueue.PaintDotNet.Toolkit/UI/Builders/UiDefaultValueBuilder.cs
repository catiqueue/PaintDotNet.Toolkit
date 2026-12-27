using System;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;

namespace catiqueue.PaintDotNet.Toolkit.UI.Builders;

/// <summary>
/// Builder base for value nodes that support a simple typed default value, such as checkboxes,
/// color wheels, and seed buttons.
/// </summary>
/// <typeparam name="TNode">The value node type.</typeparam>
/// <typeparam name="TValue">The value type.</typeparam>
public abstract class UiDefaultValueBuilder<TNode, TValue> : UiControlValueBuilder<TNode, TValue>
  where TNode : IUiValueNode<TValue> {
  internal UiDefaultValueBuilder(UiBuildContext context, UiKey key) : base(context, key) { }

  /// <summary>Sets the description shown for this control.</summary>
  public override UiDefaultValueBuilder<TNode, TValue> Description(string description) {
    base.Description(description);
    return this;
  }

  /// <summary>Sets whether Paint.NET shows this control's header line.</summary>
  public override UiDefaultValueBuilder<TNode, TValue> ShowHeaderLine(bool showHeaderLine) {
    base.ShowHeaderLine(showHeaderLine);
    return this;
  }

  /// <summary>Sets the default value for the node.</summary>
  public virtual UiDefaultValueBuilder<TNode, TValue> Default(TValue defaultValue) {
    if (defaultValue is null)
      throw new ArgumentNullException(nameof(defaultValue));
    SetDefault(defaultValue);
    return this;
  }

  /// <summary>Sets the label shown by Paint.NET for this control.</summary>
  public override UiDefaultValueBuilder<TNode, TValue> Display(string displayName) {
    base.Display(displayName);
    return this;
  }

  /// <summary>Creates the node using the configured default or the node's natural default.</summary>
  protected sealed override IUiNode CreateNode()
    => CreateDefaultNode(HasConfiguredDefault, ConfiguredDefault);

  /// <summary>Creates the concrete node from the configured or natural default value.</summary>
  protected abstract TNode CreateDefaultNode(bool hasConfiguredDefault, TValue configuredDefault);
}
