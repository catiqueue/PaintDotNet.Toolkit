using catiqueue.PaintDotNet.Toolkit.Math;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values.Sliders;

public sealed record UiDoubleNode(string Name, double Default, Range<double> ValueRange) : UiSliderNodeBase<double>(Name, Default, ValueRange) {
  public UiDoubleNode(string Name, Range<double> ValueRange) : this(Name, ValueRange.Min, ValueRange) { }
  protected override Property Property { get; } = new DoubleProperty(Name, Default, ValueRange.Min, ValueRange.Max);
}