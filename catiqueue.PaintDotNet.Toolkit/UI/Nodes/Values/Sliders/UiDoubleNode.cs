using catiqueue.PaintDotNet.Toolkit.Math;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values.Sliders;

public sealed class UiDoubleNode : UiSliderNodeBase<double> {
  public UiDoubleNode(string key, double defaultValue, InclusiveRange<double> valueRange, string? displayName = null)
    : base(key, defaultValue, valueRange, displayName) {
    Property = new DoubleProperty(key, defaultValue, valueRange.Min, valueRange.Max);
  }

  public UiDoubleNode(string key, InclusiveRange<double> valueRange, string? displayName = null)
    : this(key, valueRange.Min, valueRange, displayName) { }

  protected override Property Property { get; }
}
