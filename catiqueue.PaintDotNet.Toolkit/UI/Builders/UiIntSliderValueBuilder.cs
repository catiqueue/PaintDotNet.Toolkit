using catiqueue.PaintDotNet.Toolkit.Math;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values.Sliders;

namespace catiqueue.PaintDotNet.Toolkit.UI.Builders;

/// <summary>Concrete integer slider builder that constructs its immutable node directly.</summary>
internal sealed class UiIntSliderValueBuilder : UiSliderValueBuilder<UiIntNode, int> {
  public UiIntSliderValueBuilder(UiBuildContext context, UiKey key) : base(context, key) { }

  /// <inheritdoc />
  protected override UiIntNode CreateSliderNode(InclusiveRange<int> range, int defaultValue)
    => new(Key, defaultValue, range, DisplayName);
}
