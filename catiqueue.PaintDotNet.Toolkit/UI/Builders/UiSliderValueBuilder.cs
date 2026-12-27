using System;
using System.Numerics;
using catiqueue.PaintDotNet.Toolkit.Math;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;

namespace catiqueue.PaintDotNet.Toolkit.UI.Builders;

/// <summary>
/// Builder base for numeric slider value nodes. Range and default configuration are strongly
/// typed and validated when the node is materialized.
/// </summary>
/// <typeparam name="TNode">The slider node type.</typeparam>
/// <typeparam name="TValue">The numeric value type.</typeparam>
public abstract class UiSliderValueBuilder<TNode, TValue> : UiValueBuilder<TNode, TValue>
  where TNode : IUiValueNode<TValue>
  where TValue : INumber<TValue> {
  private InclusiveRange<TValue>? _range;

  internal UiSliderValueBuilder(UiBuildContext context, UiKey key) : base(context, key) { }

  /// <summary>Sets the inclusive range for the slider.</summary>
  public virtual UiSliderValueBuilder<TNode, TValue> Range(InclusiveRange<TValue> range) {
    ThrowIfBuilt();
    ThrowIfRangeConfigured();
    _range = range;
    return this;
  }

  /// <summary>Sets the inclusive min/max range for the slider.</summary>
  public virtual UiSliderValueBuilder<TNode, TValue> Range(TValue min, TValue max) {
    ThrowIfBuilt();
    ThrowIfRangeConfigured();
    return Range(new InclusiveRange<TValue>(min, max));
  }

  /// <summary>Sets the default value for the slider.</summary>
  public virtual UiSliderValueBuilder<TNode, TValue> Default(TValue defaultValue) {
    SetDefault(defaultValue);
    return this;
  }

  /// <summary>Sets the label shown by Paint.NET for this slider.</summary>
  public override UiSliderValueBuilder<TNode, TValue> Display(string displayName) {
    base.Display(displayName);
    return this;
  }

  /// <summary>Creates the slider node, failing when no range was configured.</summary>
  protected sealed override IUiNode CreateNode() {
    if (_range is not { } range)
      throw new InvalidOperationException(
        $"Slider '{Key}' requires a range. Call Range(...) before building.");
    var defaultValue = HasConfiguredDefault ? ConfiguredDefault : range.Min;
    return CreateSliderNode(range, defaultValue);
  }

  /// <summary>Rejects a second range configuration on the same builder.</summary>
  private void ThrowIfRangeConfigured() {
    if (_range is not null)
      throw new InvalidOperationException(
        $"Slider '{Key}' range has already been configured.");
  }

  /// <summary>Creates the concrete slider node from the validated range and default.</summary>
  protected abstract TNode CreateSliderNode(InclusiveRange<TValue> range, TValue defaultValue);
}
