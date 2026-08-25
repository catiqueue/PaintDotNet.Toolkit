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
  public BindSource<T> BindSource { get; } = new BindSource<T>.Property(Name, 
    (props) => (T) Enum.ToObject(typeof(T), (props[Name] as TabContainerStateProperty)!.Value.SelectedTabIndex));

  public ControlInfo BuildControl(PropertyCollection props) => containerBuilder.BuildControl(props);

  public static implicit operator BindSource<T>(UiTabsetNode<T> node) => node.BindSource;
}