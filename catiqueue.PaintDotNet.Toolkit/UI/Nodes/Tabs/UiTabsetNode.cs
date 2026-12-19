using System;
using System.Collections.Generic;
using System.Linq;
using catiqueue.PaintDotNet.Toolkit.Binding;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;
using PaintDotNet.IndirectUI;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Tabs;

public sealed class UiPageNode<T> : UiNodeBase, IUiValueNode<T>
  where T : struct, Enum {
  private readonly UiTabPageNode[] _tabs;
  private readonly ControlContainerBuilder<TabContainerControlInfo, TabPageControlInfo> containerBuilder;

  public IReadOnlyList<UiTabPageNode> Tabs => _tabs;
  public INamedBindSource<T> BindSource { get; }

  public UiPageNode(string key, params UiTabPageNode[] tabs) : base(key) {
    ArgumentNullException.ThrowIfNull(tabs);
    foreach (var tab in tabs)
      ArgumentNullException.ThrowIfNull(tab);
    if (tabs.Length == 0)
      throw new InvalidOperationException($"Tab container '{key}' must contain at least one tab.");
    _tabs = [.. tabs];

    BindSource = new NamedBindSource<T>(key, new(props =>
      (T)Enum.ToObject(typeof(T), ((TabContainerState)props[key]!.Value!).SelectedTabIndex)));

    containerBuilder = new(
      props => new TabContainerControlInfo((props[key] as TabContainerStateProperty)!),
      props => _tabs.Select(tab => (tab.BuildControl(props) as TabPageControlInfo)!),
      (parent, child) => parent.AddTab(child)
    );
  }

  public override IEnumerable<Property> Properties
    => _tabs.SelectMany(tab => tab.Properties).Append(new TabContainerStateProperty(Key));

  public override ControlInfo BuildControl(PropertyCollection props)
    => containerBuilder.BuildControl(props);
}

public sealed class UiToolSelectNode<T> : UiNodeBase, IUiValueNode<T> {
  private readonly UiTabToolNodeBase<T>[] _tabs;
  private readonly ControlContainerBuilder<TabContainerControlInfo, TabPageControlInfo> containerBuilder;

  public IReadOnlyList<UiTabToolNodeBase<T>> Tabs => _tabs;
  public INamedBindSource<T> BindSource { get; }

  public UiToolSelectNode(string key, params UiTabToolNodeBase<T>[] tabs) : base(key) {
    ArgumentNullException.ThrowIfNull(tabs);
    foreach (var tab in tabs)
      ArgumentNullException.ThrowIfNull(tab);
    if (tabs.Length == 0)
      throw new InvalidOperationException($"Tool select '{key}' must contain at least one tool tab.");
    _tabs = [.. tabs];

    BindSource = new NamedBindSource<T>(key, new(props => {
      var index = ((TabContainerStateProperty)props[key]!).Value.SelectedTabIndex;
      return (uint)index >= (uint)_tabs.Length
        ? throw new InvalidOperationException($"Tool select '{key}' selected tab index {index}, which is out of range.")
        : _tabs[index].BindSource.Get(props);
    }));

    containerBuilder = new(
      props => new TabContainerControlInfo((props[key] as TabContainerStateProperty)!),
      props => _tabs.Select(tab => (tab.BuildControl(props) as TabPageControlInfo)!),
      (parent, child) => parent.AddTab(child)
    );
  }

  public override IEnumerable<Property> Properties
    => _tabs.SelectMany(tab => tab.Properties).Append(new TabContainerStateProperty(Key));

  public override ControlInfo BuildControl(PropertyCollection props)
    => containerBuilder.BuildControl(props);
}
