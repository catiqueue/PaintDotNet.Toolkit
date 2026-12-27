using System;
using System.Numerics;
using catiqueue.PaintDotNet.Toolkit.Math;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;

namespace catiqueue.PaintDotNet.Toolkit.UI.Builders;

/// <summary>
/// Builder base for numeric slider value nodes. Range, default, control type, and safe control
/// property configuration are strongly typed and validated when the node is materialized.
/// </summary>
/// <typeparam name="TNode">The slider node type.</typeparam>
/// <typeparam name="TValue">The numeric value type.</typeparam>
public abstract class UiSliderValueBuilder<TNode, TValue> : UiControlValueBuilder<TNode, TValue>
  where TNode : IUiValueNode<TValue>
  where TValue : INumber<TValue> {
  private InclusiveRange<TValue>? _range;

  internal UiSliderValueBuilder(UiBuildContext context, UiKey key) : base(context, key) { }

  /// <summary>Sets the description shown for this slider.</summary>
  public override UiSliderValueBuilder<TNode, TValue> Description(string description) {
    base.Description(description);
    return this;
  }

  /// <summary>Sets whether Paint.NET shows the slider's header line.</summary>
  public override UiSliderValueBuilder<TNode, TValue> ShowHeaderLine(bool showHeaderLine) {
    base.ShowHeaderLine(showHeaderLine);
    return this;
  }

  /// <summary>Sets whether Paint.NET shows the slider's reset button.</summary>
  public virtual UiSliderValueBuilder<TNode, TValue> ShowResetButton(bool showResetButton) {
    ThrowIfBuilt();
    ControlConfiguration.SetShowResetButton(showResetButton);
    return this;
  }

  /// <summary>Sets the small-change amount for the slider.</summary>
  public virtual UiSliderValueBuilder<TNode, TValue> SliderSmallChange(TValue smallChange) {
    ThrowIfBuilt();
    ControlConfiguration.SetSliderSmallChange(ValidatePositiveChange(smallChange, nameof(smallChange)));
    return this;
  }

  /// <summary>Sets the large-change amount for the slider.</summary>
  public virtual UiSliderValueBuilder<TNode, TValue> SliderLargeChange(TValue largeChange) {
    ThrowIfBuilt();
    ControlConfiguration.SetSliderLargeChange(ValidatePositiveChange(largeChange, nameof(largeChange)));
    return this;
  }

  /// <summary>Sets the up/down increment amount for the slider's numeric box.</summary>
  public virtual UiSliderValueBuilder<TNode, TValue> UpDownIncrement(TValue increment) {
    ThrowIfBuilt();
    ControlConfiguration.SetUpDownIncrement(ValidatePositiveChange(increment, nameof(increment)));
    return this;
  }

  /// <summary>Sets whether the slider shows tick marks.</summary>
  public virtual UiSliderValueBuilder<TNode, TValue> SliderShowTickMarks(bool showTickMarks) {
    ThrowIfBuilt();
    ControlConfiguration.SetSliderShowTickMarks(showTickMarks);
    return this;
  }

  /// <summary>Sets whether the slider range wraps around at its endpoints.</summary>
  public virtual UiSliderValueBuilder<TNode, TValue> RangeWraps(bool rangeWraps) {
    ThrowIfBuilt();
    ControlConfiguration.SetRangeWraps(rangeWraps);
    return this;
  }

  /// <summary>Sets the safe slider style used by Paint.NET.</summary>
  public virtual UiSliderValueBuilder<TNode, TValue> SliderStyle(UiSliderStyle style) {
    ThrowIfBuilt();
    if (!Enum.IsDefined(style))
      throw new ArgumentOutOfRangeException(nameof(style), style, "Unknown slider style.");
    ControlConfiguration.SetSliderStyle((int)style);
    return this;
  }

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

  private static double ValidatePositiveChange(TValue value, string parameterName) {
    if (!TValue.IsFinite(value) || value <= TValue.Zero) {
      throw new ArgumentOutOfRangeException(
        parameterName, value, "Change values must be positive and finite.");
    }
    return double.CreateChecked(value);
  }

  /// <summary>Creates the concrete slider node from the validated range and default.</summary>
  protected abstract TNode CreateSliderNode(InclusiveRange<TValue> range, TValue defaultValue);
}
