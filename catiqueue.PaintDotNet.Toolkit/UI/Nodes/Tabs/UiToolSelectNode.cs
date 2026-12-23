using System;
using System.Collections.Generic;
using System.Linq;
using catiqueue.PaintDotNet.Toolkit.Binding;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;
using PaintDotNet.IndirectUI;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Tabs;

/// <summary>
/// A tool selector: a tab container where each tab is a tool that produces a result of
/// type <typeparamref name="T"/>. The selected tab's bind source determines the value
/// exposed by this node.
/// </summary>
public sealed class UiToolSelectNode<T> : UiNodeBase, IUiValueNode<T> {
  private readonly UiTabToolNodeBase<T>[] _tabs;
  private readonly TabContainerStateHelper stateHelper;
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

    // The helper owns the one shared state property used by bindings, controls, and Properties.
    stateHelper = new TabContainerStateHelper(key, TabContainerNodeKind.ToolSelect, _tabs.Length);

    BindSource = new NamedBindSource<T>(key, new(props => {
      var index = stateHelper.GetSelectedTabIndex(props);
      return _tabs[index].BindSource.Get(props);
    }));

    containerBuilder = new(
      // Bind the control to the property collection's validated state property instance.
      props => stateHelper.CreateControlInfo(props),
      props => _tabs.Select(tab => (tab.BuildControl(props) as TabPageControlInfo)!),
      (parent, child) => parent.AddTab(child)
    );
  }

  /// <summary>All tool tabs' properties plus the shared selection state property.</summary>
  public override IEnumerable<Property> Properties
    => _tabs.SelectMany(tab => tab.Properties).Append(stateHelper.StateProperty);

  /// <summary>Builds the tool-selection tab container.</summary>
  public override ControlInfo BuildControl(PropertyCollection props)
    => containerBuilder.BuildControl(props);
}
