using catiqueue.PaintDotNet.Toolkit.Math;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values.Sliders;

public class UiIntNode : UiSliderNodeBase<int> {
  public UiIntNode(string key, int defaultValue, InclusiveRange<int> valueRange, string? displayName = null)
    : base(key, defaultValue, valueRange, displayName) {
    Property = new Int32Property(key, defaultValue, valueRange.Min, valueRange.Max);
  }

  public UiIntNode(string key, InclusiveRange<int> valueRange, string? displayName = null)
    : this(key, valueRange.Min, valueRange, displayName) { }

  protected override Property Property { get; }
}
