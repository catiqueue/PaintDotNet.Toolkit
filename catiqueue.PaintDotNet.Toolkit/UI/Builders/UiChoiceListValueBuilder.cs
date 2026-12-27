using System;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values;

namespace catiqueue.PaintDotNet.Toolkit.UI.Builders;

/// <summary>
/// Builder for choice-list nodes. Choices or raw values can be supplied at creation or configured
/// later before materialization.
/// </summary>
/// <typeparam name="TValue">The choice value type.</typeparam>
public sealed class UiChoiceListValueBuilder<TValue> : UiValueBuilder<UiChoiceListNode<TValue>, TValue>
  where TValue : notnull {
  private UiChoiceListNodeChoice<TValue>[]? _choices;
  private TValue[]? _values;

  internal UiChoiceListValueBuilder(UiBuildContext context, UiKey key) : base(context, key) { }

  /// <summary>Configures the explicit display/value choices for this list.</summary>
  public UiChoiceListValueBuilder<TValue> Choices(params UiChoiceListNodeChoice<TValue>[] choices) {
    ArgumentNullException.ThrowIfNull(choices);
    ThrowIfBuilt();
    var copy = new UiChoiceListNodeChoice<TValue>[choices.Length];
    Array.Copy(choices, copy, choices.Length);
    _choices = copy;
    _values = null;
    return this;
  }

  /// <summary>Configures the raw values used to build this list's choices.</summary>
  public UiChoiceListValueBuilder<TValue> Values(params TValue[] values) {
    ArgumentNullException.ThrowIfNull(values);
    ThrowIfBuilt();
    var copy = new TValue[values.Length];
    Array.Copy(values, copy, values.Length);
    _values = copy;
    _choices = null;
    return this;
  }

  /// <summary>Sets the label shown by Paint.NET for this choice list.</summary>
  public override UiChoiceListValueBuilder<TValue> Display(string displayName) {
    base.Display(displayName);
    return this;
  }

  /// <summary>Creates the choice-list node from the configured choices or values.</summary>
  protected override IUiNode CreateNode() {
    if (_choices is not null) {
      if (_choices.Length == 0)
        throw new InvalidOperationException(
          $"Choice list '{Key}' requires at least one choice.");
      return new UiChoiceListNode<TValue>(Key, _choices, DisplayName);
    }
    if (_values is not null) {
      if (_values.Length == 0)
        throw new InvalidOperationException(
          $"Choice list '{Key}' requires at least one value.");
      return UiChoiceListNode.FromValues<TValue>(Key, _values, DisplayName);
    }
    throw new InvalidOperationException(
      $"Choice list '{Key}' requires choices or values. Call Choices(...) or Values(...) before building.");
  }
}
