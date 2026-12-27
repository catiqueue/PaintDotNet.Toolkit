using catiqueue.PaintDotNet.Toolkit.Math;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values.Sliders;

namespace catiqueue.PaintDotNet.Toolkit.UI.Builders;

/// <summary>Concrete double slider builder that constructs its immutable node directly.</summary>
public sealed class UiDoubleSliderValueBuilder : UiSliderValueBuilder<UiDoubleNode, double> {
  internal UiDoubleSliderValueBuilder(UiBuildContext context, UiKey key) : base(context, key) { }

  /// <summary>Sets the inclusive range for the slider.</summary>
  public override UiDoubleSliderValueBuilder Range(InclusiveRange<double> range) {
    base.Range(range);
    return this;
  }

  /// <summary>Sets the inclusive min/max range for the slider.</summary>
  public override UiDoubleSliderValueBuilder Range(double min, double max)
    => Range(new InclusiveRange<double>(min, max));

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
    => new(Key, defaultValue, range, DisplayName);
}
