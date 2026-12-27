using catiqueue.PaintDotNet.Toolkit.Math;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values.Sliders;

namespace catiqueue.PaintDotNet.Toolkit.UI.Builders;

/// <summary>Concrete integer slider builder that constructs its immutable node directly.</summary>
public sealed class UiIntSliderValueBuilder : UiSliderValueBuilder<UiIntNode, int> {
  internal UiIntSliderValueBuilder(UiBuildContext context, UiKey key) : base(context, key) { }

  /// <summary>Sets the description shown for this slider.</summary>
  public override UiIntSliderValueBuilder Description(string description) {
    base.Description(description);
    return this;
  }

  /// <summary>Sets whether Paint.NET shows the slider's header line.</summary>
  public override UiIntSliderValueBuilder ShowHeaderLine(bool showHeaderLine) {
    base.ShowHeaderLine(showHeaderLine);
    return this;
  }

  /// <summary>Sets whether Paint.NET shows the slider's reset button.</summary>
  public override UiIntSliderValueBuilder ShowResetButton(bool showResetButton) {
    base.ShowResetButton(showResetButton);
    return this;
  }

  /// <summary>Sets the small-change amount for the slider.</summary>
  public override UiIntSliderValueBuilder SliderSmallChange(int smallChange) {
    base.SliderSmallChange(smallChange);
    return this;
  }

  /// <summary>Sets the large-change amount for the slider.</summary>
  public override UiIntSliderValueBuilder SliderLargeChange(int largeChange) {
    base.SliderLargeChange(largeChange);
    return this;
  }

  /// <summary>Sets the up/down increment amount for the slider's numeric box.</summary>
  public override UiIntSliderValueBuilder UpDownIncrement(int increment) {
    base.UpDownIncrement(increment);
    return this;
  }

  /// <summary>Sets whether the slider shows tick marks.</summary>
  public override UiIntSliderValueBuilder SliderShowTickMarks(bool showTickMarks) {
    base.SliderShowTickMarks(showTickMarks);
    return this;
  }

  /// <summary>Sets whether the slider range wraps around at its endpoints.</summary>
  public override UiIntSliderValueBuilder RangeWraps(bool rangeWraps) {
    base.RangeWraps(rangeWraps);
    return this;
  }

  /// <summary>Sets the safe slider style used by Paint.NET.</summary>
  public override UiIntSliderValueBuilder SliderStyle(UiSliderStyle style) {
    base.SliderStyle(style);
    return this;
  }

  /// <summary>Sets the inclusive range for the slider.</summary>
  public override UiIntSliderValueBuilder Range(InclusiveRange<int> range) {
    base.Range(range);
    return this;
  }

  /// <summary>Sets the inclusive min/max range for the slider.</summary>
  public override UiIntSliderValueBuilder Range(int min, int max) {
    base.Range(min, max);
    return this;
  }

  /// <summary>Sets the default value for the slider.</summary>
  public override UiIntSliderValueBuilder Default(int defaultValue) {
    base.Default(defaultValue);
    return this;
  }

  /// <summary>Sets the label shown by Paint.NET for this slider.</summary>
  public override UiIntSliderValueBuilder Display(string displayName) {
    base.Display(displayName);
    return this;
  }

  /// <inheritdoc />
  protected override UiIntNode CreateSliderNode(InclusiveRange<int> range, int defaultValue)
    => new(Key, defaultValue, range, DisplayName, ControlConfiguration);
}
