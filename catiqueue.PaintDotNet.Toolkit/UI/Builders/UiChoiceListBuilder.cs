using System;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values;

namespace catiqueue.PaintDotNet.Toolkit.UI.Builders;

/// <summary>
/// Common base for choice-list builders. Shared choice-list configuration is exposed here so
/// explicit-choice, value-based, and enum-backed lists support the same fluent API.
/// </summary>
/// <typeparam name="TValue">The choice value type.</typeparam>
public abstract class UiChoiceListBuilder<TValue> : UiControlValueBuilder<UiChoiceListNode<TValue>, TValue>
  where TValue : notnull {
  internal UiChoiceListBuilder(UiBuildContext context, UiKey key) : base(context, key) { }

  /// <summary>Sets the description shown for this choice list.</summary>
  public override UiChoiceListBuilder<TValue> Description(string description) {
    base.Description(description);
    return this;
  }

  /// <summary>Sets whether Paint.NET shows this choice list's header line.</summary>
  public override UiChoiceListBuilder<TValue> ShowHeaderLine(bool showHeaderLine) {
    base.ShowHeaderLine(showHeaderLine);
    return this;
  }

  /// <summary>Sets whether dropdown choices are shown on multiple lines.</summary>
  public virtual UiChoiceListBuilder<TValue> Multiline(bool multiline) {
    ThrowIfBuilt();
    ControlConfiguration.SetMultiline(multiline);
    return this;
  }

  /// <summary>Sets the footnote shown with this choice list.</summary>
  public virtual UiChoiceListBuilder<TValue> Footnote(string footnote) {
    ArgumentNullException.ThrowIfNull(footnote);
    ThrowIfBuilt();
    ControlConfiguration.SetFootnote(footnote);
    return this;
  }

  /// <summary>Sets the label shown by Paint.NET for this choice list.</summary>
  public override UiChoiceListBuilder<TValue> Display(string displayName) {
    base.Display(displayName);
    return this;
  }

  /// <summary>Creates the concrete choice-list node.</summary>
  protected sealed override IUiNode CreateNode() => CreateChoiceListNode();

  /// <summary>Creates the concrete choice-list node.</summary>
  protected abstract IUiNode CreateChoiceListNode();
}
