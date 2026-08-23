using System.Collections.Generic;
using catiqueue.PaintDotNet.Toolkit.Math;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values.Sliders;

public record UiIntNode(string Name, int Default, Range<int> ValueRange) : UiSliderNodeBase<int>(Name, Default, ValueRange) {
  public UiIntNode(string Name, Range<int> ValueRange) : this(Name, ValueRange.Min, ValueRange) { }
  public override IEnumerable<Property> GetProperties() => [ new Int32Property(Name, Default, ValueRange.Min, ValueRange.Max) ];
}