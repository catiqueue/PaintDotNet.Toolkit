using System;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values;

namespace catiqueue.PaintDotNet.Toolkit.UI.Builders;

/// <summary>
/// Builder for choice-list nodes configured from explicit choices or raw values. Choices or
/// values can be supplied at creation or configured later before materialization.
/// </summary>
/// <typeparam name="TValue">The choice value type.</typeparam>
public sealed class UiChoiceListValueBuilder<TValue> : UiChoiceListBuilder<TValue>
  where TValue : notnull {
  private readonly bool _valuesBased;
  private UiChoiceListNodeChoice<TValue>[]? _choices;
  private TValue[]? _values;

  internal UiChoiceListValueBuilder(UiBuildContext context, UiKey key, bool valuesBased)
    : base(context, key) {
    _valuesBased = valuesBased;
  }

  /// <summary>Configures the explicit display/value choices for this list.</summary>
  public UiChoiceListValueBuilder<TValue> Choices(params UiChoiceListNodeChoice<TValue>[] choices) {
    ArgumentNullException.ThrowIfNull(choices);
    ThrowIfBuilt();
    ThrowIfConfigured();
    var copy = new UiChoiceListNodeChoice<TValue>[choices.Length];
    Array.Copy(choices, copy, choices.Length);
    _choices = copy;
    return this;
  }

  /// <summary>Configures the raw values used to build this list's choices.</summary>
  public UiChoiceListValueBuilder<TValue> Values(params TValue[] values) {
    ArgumentNullException.ThrowIfNull(values);
    ThrowIfBuilt();
    ThrowIfConfigured();
    var copy = new TValue[values.Length];
    Array.Copy(values, copy, values.Length);
    _values = copy;
    return this;
  }

  /// <summary>Sets the description shown for this choice list.</summary>
  public override UiChoiceListValueBuilder<TValue> Description(string description) {
    base.Description(description);
    return this;
  }

  /// <summary>Sets whether Paint.NET shows this choice list's header line.</summary>
  public override UiChoiceListValueBuilder<TValue> ShowHeaderLine(bool showHeaderLine) {
    base.ShowHeaderLine(showHeaderLine);
    return this;
  }

  /// <summary>Sets whether dropdown choices are shown on multiple lines.</summary>
  public override UiChoiceListValueBuilder<TValue> Multiline(bool multiline) {
    base.Multiline(multiline);
    return this;
  }

  /// <summary>Sets the footnote shown with this choice list.</summary>
  public override UiChoiceListValueBuilder<TValue> Footnote(string footnote) {
    base.Footnote(footnote);
    return this;
  }

  /// <summary>Sets the label shown by Paint.NET for this choice list.</summary>
  public override UiChoiceListValueBuilder<TValue> Display(string displayName) {
    base.Display(displayName);
    return this;
  }

  /// <summary>Creates the choice-list node from the configured choices or values.</summary>
  protected override IUiNode CreateChoiceListNode() {
    if (_choices is not null) {
      if (_choices.Length == 0)
        throw new InvalidOperationException(
          $"Choice list '{Key}' requires at least one choice.");
      return new UiChoiceListNode<TValue>(Key, _choices, DisplayName, ControlConfiguration);
    }
    if (_values is not null) {
      if (_values.Length == 0)
        throw new InvalidOperationException(
          $"Choice list '{Key}' requires at least one value.");
      return UiChoiceListNode.FromValues<TValue>(Key, _values, DisplayName, ControlConfiguration);
    }
    throw new InvalidOperationException(
      _valuesBased
        ? $"Choice list '{Key}' requires at least one value."
        : $"Choice list '{Key}' requires at least one choice.");
  }

  /// <summary>Rejects a second choices or values configuration on the same builder.</summary>
  private void ThrowIfConfigured() {
    if (_choices is not null || _values is not null)
      throw new InvalidOperationException(
        $"Choice list '{Key}' has already been configured.");
  }
}
