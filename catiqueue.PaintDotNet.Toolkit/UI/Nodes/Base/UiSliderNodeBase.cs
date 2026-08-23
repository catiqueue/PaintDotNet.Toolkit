using System.Numerics;
using catiqueue.PaintDotNet.Toolkit.Math;
using PaintDotNet.IndirectUI;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;

public abstract record UiSliderNodeBase<T>(string Name, T? Default, Range<T> ValueRange) : UiValueNodeBase<T>(Name, Default ?? ValueRange.Min) where T : INumber<T> {
  public override ControlInfo CreateControl(PropertyCollection props) => PropertyControlInfo.CreateFor(props[Name]!);
  internal override ControlInfo OnCustomizeControl(ControlInfo control)
  {
    control.ControlProperties[ControlInfoPropertyNames.DisplayName]!.Value = Display;
    return base.OnCustomizeControl(control);
  }
}