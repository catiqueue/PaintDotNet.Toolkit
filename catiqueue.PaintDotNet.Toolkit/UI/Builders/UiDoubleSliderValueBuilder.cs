using catiqueue.PaintDotNet.Toolkit.Math;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values.Sliders;

namespace catiqueue.PaintDotNet.Toolkit.UI.Builders;

/// <summary>Concrete double slider builder that constructs its immutable node directly.</summary>
internal sealed class UiDoubleSliderValueBuilder : UiSliderValueBuilder<UiDoubleNode, double> {
  public UiDoubleSliderValueBuilder(UiBuildContext context, UiKey key) : base(context, key) { }

  /// <inheritdoc />
  protected override UiDoubleNode CreateSliderNode(InclusiveRange<double> range, double defaultValue)
    => new(Key, defaultValue, range, DisplayName);
}
