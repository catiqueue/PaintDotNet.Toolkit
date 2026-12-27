using System;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values;

namespace catiqueue.PaintDotNet.Toolkit.UI.Builders;

/// <summary>Builder for enum-backed choice lists that constructs its node directly.</summary>
internal sealed class UiEnumChoiceListValueBuilder<TEnum> : UiValueBuilder<UiChoiceListNode<TEnum>, TEnum>
  where TEnum : struct, Enum {
  private readonly Func<TEnum, string>? _nameMapper;

  public UiEnumChoiceListValueBuilder(
      UiBuildContext context, UiKey key, Func<TEnum, string>? nameMapper)
    : base(context, key) {
    _nameMapper = nameMapper;
  }

  /// <inheritdoc />
  protected override IUiNode CreateNode()
    => UiChoiceListNode.FromEnum<TEnum>(Key, _nameMapper, DisplayName);
}
