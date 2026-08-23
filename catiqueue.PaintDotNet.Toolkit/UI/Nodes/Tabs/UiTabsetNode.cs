using System;
using System.Collections.Generic;
using System.Linq;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;
using PaintDotNet.IndirectUI;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Tabs;

public record UiTabsetNode<T>(string Name, params UiTabNode[] Tabs) : UiValueNodeBase<T>(Name, default) where T : struct, Enum {
  public override IEnumerable<Property> GetProperties() => Tabs.SelectMany(tab => tab.GetProperties()).Append(new TabContainerStateProperty(Name));
  public override ControlInfo CreateControl(PropertyCollection props) {
    var control = new TabContainerControlInfo((props[Name] as TabContainerStateProperty)!);
    foreach(var tab in Tabs)
      control.AddTab((tab.BuildControl(props) as TabPageControlInfo)!);
    return control;
  }
  internal override ControlInfo OnCustomizeControl(ControlInfo control) => control;
  public override Func<PropertyCollection, T> PropertyGetter
    => (props) => (T) Enum.ToObject(typeof(T), (props[Name] as TabContainerStateProperty)!.Value.SelectedTabIndex);
}