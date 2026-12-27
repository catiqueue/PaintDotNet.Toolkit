using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values;

namespace catiqueue.PaintDotNet.Toolkit.UI.Builders;

/// <summary>
/// Common base for choice-list builders. Shared choice-list configuration is exposed here so
/// explicit-choice, value-based, and enum-backed lists support the same fluent API.
/// </summary>
/// <typeparam name="TValue">The choice value type.</typeparam>
public abstract class UiChoiceListBuilder<TValue> : UiValueBuilder<UiChoiceListNode<TValue>, TValue>
  where TValue : notnull {
  internal UiChoiceListBuilder(UiBuildContext context, UiKey key) : base(context, key) { }

  /// <summary>Sets the label shown by Paint.NET for this choice list.</summary>
  public override UiChoiceListBuilder<TValue> Display(string displayName) {
    base.Display(displayName);
    return this;
  }
}
