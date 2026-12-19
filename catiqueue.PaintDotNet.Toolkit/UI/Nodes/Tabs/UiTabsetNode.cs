using System;
using System.Collections.Generic;
using System.Linq;
using catiqueue.PaintDotNet.Toolkit.Binding;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;
using PaintDotNet.IndirectUI;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Tabs;

/// <summary>
/// A tab container whose selected tab index determines the value of an enum <typeparamref name="T"/>.
/// Each tab page is built as a <see cref="TabPageControlInfo"/> inside one shared
/// <see cref="TabContainerStateProperty"/> keyed by this node's key.
/// </summary>
public sealed class UiPageNode<T> : UiNodeBase, IUiValueNode<T>
  where T : struct, Enum {
  private readonly UiTabPageNode[] _tabs;
  private readonly ControlContainerBuilder<TabContainerControlInfo, TabPageControlInfo> containerBuilder;

  /// <summary>The ordered tab pages owned by this container.</summary>
  public IReadOnlyList<UiTabPageNode> Tabs => _tabs;

  /// <summary>
  /// Reads the selected tab index from the tab container property and maps it to the
  /// enum value with that numeric value (i.e. enum value N selects tab N).
  /// </summary>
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
      // The property collection already contains the state property created by Properties.
      props => new TabContainerControlInfo((props[key] as TabContainerStateProperty)!),
      // Each tab builds its own TabPageControlInfo; only tab pages may be added here.
      props => _tabs.Select(tab => (tab.BuildControl(props) as TabPageControlInfo)!),
      (parent, child) => parent.AddTab(child)
    );
  }

  /// <summary>
  /// Owns all tab descendants' properties plus the shared tab-selection state property.
  /// </summary>
  public override IEnumerable<Property> Properties
    => _tabs.SelectMany(tab => tab.Properties).Append(new TabContainerStateProperty(Key));

  /// <summary>Builds the tab container and its tab pages.</summary>
  public override ControlInfo BuildControl(PropertyCollection props)
    => containerBuilder.BuildControl(props);
}

/// <summary>
/// A tool selector: a tab container where each tab is a tool that produces a result of
/// type <typeparamref name="T"/>. The selected tab's bind source determines the value
/// exposed by this node.
/// </summary>
public sealed class UiToolSelectNode<T> : UiNodeBase, IUiValueNode<T> {
  private readonly UiTabToolNodeBase<T>[] _tabs;
  private readonly ControlContainerBuilder<TabContainerControlInfo, TabPageControlInfo> containerBuilder;

  /// <summary>The ordered tool tabs available in this selector.</summary>
  public IReadOnlyList<UiTabToolNodeBase<T>> Tabs => _tabs;

  /// <summary>
  /// Reads the selected tab index, validates it against the tab count, and delegates to
  /// that tab's own bind source to obtain the selected tool's value.
  /// </summary>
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
      // Cast to uint so a negative index also fails the bounds check.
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

  /// <summary>All tool tabs' properties plus the shared selection state property.</summary>
  public override IEnumerable<Property> Properties
    => _tabs.SelectMany(tab => tab.Properties).Append(new TabContainerStateProperty(Key));

  /// <summary>Builds the tool-selection tab container.</summary>
  public override ControlInfo BuildControl(PropertyCollection props)
    => containerBuilder.BuildControl(props);
}
