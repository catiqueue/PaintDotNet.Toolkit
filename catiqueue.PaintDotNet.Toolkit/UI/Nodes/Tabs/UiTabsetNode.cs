using System;
using System.Collections.Generic;
using System.Linq;
using catiqueue.PaintDotNet.Toolkit.Binding;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;
using PaintDotNet.IndirectUI;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Tabs;

public sealed record UiTabsetNode<T>(string Name, params UiTabNode[] Tabs) : IUiValueNode<T, UiTabsetNode<T>>
  where T : struct, Enum 
{
  private readonly ControlContainerBuilder<TabContainerControlInfo, TabPageControlInfo> containerBuilder = new(
    (props) => new TabContainerControlInfo((props[Name] as TabContainerStateProperty)!),
    (props) => Tabs.Select(t => (t.BuildControl(props) as TabPageControlInfo)!),
    (parent, child) => parent.AddTab(child)
  );

  public IEnumerable<Property> Properties => Tabs.SelectMany(tab => tab.Properties).Append(new TabContainerStateProperty(Name));
  public IBindSource<T> BindSource { get; } = BindSource<TabContainerState>.FromProperty.FromName(Name).Map(tcs => (T) Enum.ToObject(typeof(T), tcs.SelectedTabIndex));
  public ControlInfo BuildControl(PropertyCollection props) => containerBuilder.BuildControl(props);
}