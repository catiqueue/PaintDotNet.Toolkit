using System;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values;

namespace catiqueue.PaintDotNet.Toolkit.UI.Builders;

/// <summary>Builder for enum-backed choice lists that constructs its node directly.</summary>
/// <typeparam name="TEnum">The enum value type.</typeparam>
public sealed class UiEnumChoiceListValueBuilder<TEnum> : UiChoiceListBuilder<TEnum>
  where TEnum : struct, Enum {
  private readonly Func<TEnum, string>? _nameMapper;

  internal UiEnumChoiceListValueBuilder(
      UiBuildContext context, UiKey key, Func<TEnum, string>? nameMapper)
    : base(context, key) {
    _nameMapper = nameMapper;
  }

  /// <summary>Sets the description shown for this choice list.</summary>
  public override UiEnumChoiceListValueBuilder<TEnum> Description(string description) {
    base.Description(description);
    return this;
  }

  /// <summary>Sets whether Paint.NET shows this choice list's header line.</summary>
  public override UiEnumChoiceListValueBuilder<TEnum> ShowHeaderLine(bool showHeaderLine) {
    base.ShowHeaderLine(showHeaderLine);
    return this;
  }

  /// <summary>Sets whether dropdown choices are shown on multiple lines.</summary>
  public override UiEnumChoiceListValueBuilder<TEnum> Multiline(bool multiline) {
    base.Multiline(multiline);
    return this;
  }

  /// <summary>Sets the footnote shown with this choice list.</summary>
  public override UiEnumChoiceListValueBuilder<TEnum> Footnote(string footnote) {
    base.Footnote(footnote);
    return this;
  }

  /// <summary>Sets the label shown by Paint.NET for this choice list.</summary>
  public override UiEnumChoiceListValueBuilder<TEnum> Display(string displayName) {
    base.Display(displayName);
    return this;
  }

  /// <inheritdoc />
  protected override IUiNode CreateChoiceListNode()
    => UiChoiceListNode.FromEnum<TEnum>(Key, _nameMapper, DisplayName, ControlConfiguration);
}
