using System;
using catiqueue.PaintDotNet.Toolkit.Math;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values.Sliders;

namespace catiqueue.PaintDotNet.Toolkit.UI.Builders;

/// <summary>Concrete double slider builder that constructs its immutable node directly.</summary>
public sealed class UiDoubleSliderValueBuilder : UiSliderValueBuilder<UiDoubleNode, double> {
  internal UiDoubleSliderValueBuilder(UiBuildContext context, UiKey key) : base(context, key) { }

  /// <summary>Sets the description shown for this slider.</summary>
  public override UiDoubleSliderValueBuilder Description(string description) {
    base.Description(description);
    return this;
  }

  /// <summary>Sets whether Paint.NET shows the slider's header line.</summary>
  public override UiDoubleSliderValueBuilder ShowHeaderLine(bool showHeaderLine) {
    base.ShowHeaderLine(showHeaderLine);
    return this;
  }

  /// <summary>Sets whether Paint.NET shows the slider's reset button.</summary>
  public override UiDoubleSliderValueBuilder ShowResetButton(bool showResetButton) {
    base.ShowResetButton(showResetButton);
    return this;
  }

  /// <summary>Sets the small-change amount for the slider.</summary>
  public override UiDoubleSliderValueBuilder SliderSmallChange(double smallChange) {
    base.SliderSmallChange(smallChange);
    return this;
  }

  /// <summary>Sets the large-change amount for the slider.</summary>
  public override UiDoubleSliderValueBuilder SliderLargeChange(double largeChange) {
    base.SliderLargeChange(largeChange);
    return this;
  }

  /// <summary>Sets the up/down increment amount for the slider's numeric box.</summary>
  public override UiDoubleSliderValueBuilder UpDownIncrement(double increment) {
    base.UpDownIncrement(increment);
    return this;
  }

  /// <summary>Sets whether the slider shows tick marks.</summary>
  public override UiDoubleSliderValueBuilder SliderShowTickMarks(bool showTickMarks) {
    base.SliderShowTickMarks(showTickMarks);
    return this;
  }

  /// <summary>Sets whether the slider range wraps around at its endpoints.</summary>
  public override UiDoubleSliderValueBuilder RangeWraps(bool rangeWraps) {
    base.RangeWraps(rangeWraps);
    return this;
  }

  /// <summary>Sets the safe slider style used by Paint.NET.</summary>
  public override UiDoubleSliderValueBuilder SliderStyle(UiSliderStyle style) {
    base.SliderStyle(style);
    return this;
  }

  /// <summary>Sets the number of decimal places shown for this slider.</summary>
  public UiDoubleSliderValueBuilder DecimalPlaces(int decimalPlaces) {
    ThrowIfBuilt();
    if (decimalPlaces < 0 || decimalPlaces > 15) {
      throw new ArgumentOutOfRangeException(
        nameof(decimalPlaces), decimalPlaces, "Decimal places must be between 0 and 15.");
    }
    ControlConfiguration.SetDecimalPlaces(decimalPlaces);
    return this;
  }

  /// <summary>Sets whether the slider uses an exponential scale.</summary>
  public UiDoubleSliderValueBuilder UseExponentialScale(bool useExponentialScale) {
    ThrowIfBuilt();
    ControlConfiguration.SetUseExponentialScale(useExponentialScale);
    return this;
  }

  /// <summary>Sets the exponential scale factor used when exponential scaling is enabled.</summary>
  public UiDoubleSliderValueBuilder ExponentialScale(double exponentialScale) {
    ThrowIfBuilt();
    if (!double.IsFinite(exponentialScale) || exponentialScale <= 0) {
      throw new ArgumentOutOfRangeException(
        nameof(exponentialScale), exponentialScale, "Exponential scale must be positive and finite.");
    }
    ControlConfiguration.SetExponentialScale(exponentialScale);
    return this;
  }

  /// <summary>Sets the inclusive range for the slider.</summary>
  public override UiDoubleSliderValueBuilder Range(InclusiveRange<double> range) {
    base.Range(range);
    return this;
  }

  /// <summary>Sets the inclusive min/max range for the slider.</summary>
  public override UiDoubleSliderValueBuilder Range(double min, double max) {
    base.Range(min, max);
    return this;
  }

  /// <summary>Sets the default value for the slider.</summary>
  public override UiDoubleSliderValueBuilder Default(double defaultValue) {
    base.Default(defaultValue);
    return this;
  }

  /// <summary>Sets the label shown by Paint.NET for this slider.</summary>
  public override UiDoubleSliderValueBuilder Display(string displayName) {
    base.Display(displayName);
    return this;
  }

  /// <inheritdoc />
  protected override UiDoubleNode CreateSliderNode(InclusiveRange<double> range, double defaultValue)
    => new(Key, defaultValue, range, DisplayName, ControlConfiguration);
}
