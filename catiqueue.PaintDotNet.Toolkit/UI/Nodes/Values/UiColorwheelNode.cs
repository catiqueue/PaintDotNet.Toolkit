using System.Collections.Generic;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;
using PaintDotNet.Imaging;
using PaintDotNet.IndirectUI;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values;

public record UiColorwheelNode(string Name, ManagedColor Default) : UiValueNodeBase<ManagedColor>(Name, Default) {
  public override IEnumerable<Property> GetProperties() => [ new ManagedColorProperty(Name, Default) ];
  public override ControlInfo CreateControl(PropertyCollection props) => PropertyControlInfo.CreateFor(props[Name]!);
}