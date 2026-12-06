using System;
using System.Collections.Generic;
using System.Linq;
using catiqueue.PaintDotNet.Toolkit.Binding;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;
using PaintDotNet.IndirectUI;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Tabs;

public sealed record UiPageNode<T>(string Name, params UiTabPageNode[] Tabs) : IUiValueNode<T>
  where T : struct, Enum 
{
  private readonly ControlContainerBuilder<TabContainerControlInfo, TabPageControlInfo> containerBuilder = new(
    (props) => new TabContainerControlInfo((props[Name] as TabContainerStateProperty)!),
    (props) => Tabs.Select(t => (t.BuildControl(props) as TabPageControlInfo)!),
    (parent, child) => parent.AddTab(child)
  );

  public IEnumerable<Property> Properties => Tabs.SelectMany(tab => tab.Properties).Append(new TabContainerStateProperty(Name));
  public INamedBindSource<T> BindSource { get; } = new NamedBindSource<T>(Name, new(props => (T) Enum.ToObject(typeof(T), ((TabContainerState) props[Name]!.Value!).SelectedTabIndex)));
  // public NamedBindSource<T> BindSource { get; } = BindSource<TabContainerState>.FromProperty.FromName(Name).Map(tcs => (T) Enum.ToObject(typeof(T), tcs.SelectedTabIndex));
  public ControlInfo BuildControl(PropertyCollection props) => containerBuilder.BuildControl(props);
}

public sealed record UiToolSelectNode<T>(string Name, params UiTabToolNode<T>[] Tabs) : IUiValueNode<T> {
  private readonly ControlContainerBuilder<TabContainerControlInfo, TabPageControlInfo> containerBuilder = new(
    (props) => new TabContainerControlInfo((props[Name] as TabContainerStateProperty)!),
    (props) => Tabs.Select(t => (t.BuildControl(props) as TabPageControlInfo)!),
    (parent, child) => parent.AddTab(child)
  );

  public IEnumerable<Property> Properties => Tabs.SelectMany(tab => tab.Properties).Append(new TabContainerStateProperty(Name));
  // i wonder if that's gonna break something somehow
  public INamedBindSource<T> BindSource { get; } = new NamedBindSource<T>(Name, new(props => {
    var index = ((TabContainerStateProperty)props[Name]!).Value.SelectedTabIndex;
    return Tabs[index].BindSource.Get(props);
  }));
  public ControlInfo BuildControl(PropertyCollection props) => containerBuilder.BuildControl(props);
}