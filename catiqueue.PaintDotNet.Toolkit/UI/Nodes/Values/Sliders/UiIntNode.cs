using catiqueue.PaintDotNet.Toolkit.Math;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values.Sliders;

public record UiIntNode(string Name, int Default, InclusiveRange<int> ValueRange) : UiSliderNodeBase<int>(Name, Default, ValueRange) {
  public UiIntNode(string Name, InclusiveRange<int> ValueRange) : this(Name, ValueRange.Min, ValueRange) { }
  protected override Property Property { get; } = new Int32Property(Name, Default, ValueRange.Min, ValueRange.Max);
}