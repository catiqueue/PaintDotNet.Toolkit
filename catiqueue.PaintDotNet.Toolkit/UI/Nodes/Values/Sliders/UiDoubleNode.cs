using System.Collections.Generic;
using catiqueue.PaintDotNet.Toolkit.Math;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values.Sliders;

public record UiDoubleNode(string Name, double Default, Range<double> ValueRange) : UiSliderNodeBase<double>(Name, Default, ValueRange) {
  public UiDoubleNode(string Name, Range<double> ValueRange) : this(Name, ValueRange.Min, ValueRange) { }
  public override IEnumerable<Property> GetProperties() => [ new DoubleProperty(Name, Default, ValueRange.Min, ValueRange.Max) ]; 
}