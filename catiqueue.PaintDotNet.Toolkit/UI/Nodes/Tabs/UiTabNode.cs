using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;
using PaintDotNet.IndirectUI;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Tabs;

public record UiTabNode(string Name, params UiNodeBase[] Nodes) : UiContainerNodeBase(Name, Nodes) {
  public override ControlInfo CreateControl(PropertyCollection props) {
    var control = new TabPageControlInfo();
    foreach(var node in Nodes)
      control.AddChildControl(node.BuildControl(props));
    return control;
  } 
  internal override ControlInfo OnCustomizeControl(ControlInfo control) {
    var tabControl = control as TabPageControlInfo;
    tabControl!.Text = Display;
    return control;
  }
}