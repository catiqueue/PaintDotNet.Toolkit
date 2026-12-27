using catiqueue.PaintDotNet.Toolkit.Math;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values.Sliders;

namespace catiqueue.PaintDotNet.Toolkit.UI.Builders;

/// <summary>Concrete integer slider builder that constructs its immutable node directly.</summary>
public sealed class UiIntSliderValueBuilder : UiSliderValueBuilder<UiIntNode, int> {
  internal UiIntSliderValueBuilder(UiBuildContext context, UiKey key) : base(context, key) { }

  /// <summary>Sets the inclusive range for the slider.</summary>
  public override UiIntSliderValueBuilder Range(InclusiveRange<int> range) {
    base.Range(range);
    return this;
  }

  /// <summary>Sets the inclusive min/max range for the slider.</summary>
  public override UiIntSliderValueBuilder Range(int min, int max)
    => Range(new InclusiveRange<int>(min, max));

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
    => new(Key, defaultValue, range, DisplayName);
}
