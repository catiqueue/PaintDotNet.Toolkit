using System;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;

namespace catiqueue.PaintDotNet.Toolkit.UI.Builders;

/// <summary>
/// Common base for built-in value builders that support safe control configuration.
/// Custom value nodes added through <c>AddNode</c> use the plain <see cref="UiValueBuilder{TNode, TValue}"/>
/// base instead.
/// </summary>
/// <typeparam name="TNode">The value node type.</typeparam>
/// <typeparam name="TValue">The value type.</typeparam>
public abstract class UiControlValueBuilder<TNode, TValue> : UiValueBuilder<TNode, TValue>
  where TNode : IUiValueNode<TValue> {
  private readonly UiControlConfiguration _controlConfiguration;

  internal UiControlValueBuilder(UiBuildContext context, UiKey key) : base(context, key) {
    _controlConfiguration = new UiControlConfiguration(key);
  }

  /// <summary>Control configuration accumulated before materialization.</summary>
  private protected UiControlConfiguration ControlConfiguration => _controlConfiguration;

  /// <summary>Sets the description shown for this control.</summary>
  public virtual UiControlValueBuilder<TNode, TValue> Description(string description) {
    ArgumentNullException.ThrowIfNull(description);
    ThrowIfBuilt();
    _controlConfiguration.SetDescription(description);
    return this;
  }

  /// <summary>Sets whether Paint.NET shows the control's header line.</summary>
  public virtual UiControlValueBuilder<TNode, TValue> ShowHeaderLine(bool showHeaderLine) {
    ThrowIfBuilt();
    _controlConfiguration.SetShowHeaderLine(showHeaderLine);
    return this;
  }
}
