using System.Collections.Generic;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;
using PaintDotNet.IndirectUI;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values;

public record UiCheckboxNode(string Name, bool Default) : UiValueNodeBase<bool>(Name, Default) {
  public override IEnumerable<Property> GetProperties() => [new BooleanProperty(Name, Default)];
  public override ControlInfo CreateControl(PropertyCollection props) => PropertyControlInfo.CreateFor(props[Name]!);
}