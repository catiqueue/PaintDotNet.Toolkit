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

  /// <summary>Sets the label shown by Paint.NET for this choice list.</summary>
  public override UiEnumChoiceListValueBuilder<TEnum> Display(string displayName) {
    base.Display(displayName);
    return this;
  }

  /// <inheritdoc />
  protected override IUiNode CreateNode()
    => UiChoiceListNode.FromEnum<TEnum>(Key, _nameMapper, DisplayName);
}
