using System;
using System.Collections.Generic;
using System.Linq;
using catiqueue.PaintDotNet.Toolkit.Binding;
using catiqueue.PaintDotNet.Toolkit.UI;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;
using PaintDotNet.IndirectUI;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Tabs;

/// <summary>
/// A tool selector: a tab container where each tab is a tool that produces a result of
/// type <typeparamref name="TResult"/>. The selected tab's bind source determines the value
/// exposed by this node.
/// </summary>
public sealed class UiToolSelectNode<TResult> : UiNodeBase, IUiValueNode<TResult>, IUiNodeWithChildren {
  private readonly UiTabToolNodeBase<TResult>[] _tabs;
  private readonly TabContainerStateHelper stateHelper;
  private readonly ControlContainerBuilder<TabContainerControlInfo, TabPageControlInfo> containerBuilder;

  /// <summary>The ordered tool tabs available in this selector.</summary>
  public IReadOnlyList<UiTabToolNodeBase<TResult>> Tabs => _tabs;

  /// <summary>Exposes the tool tabs to the internal tree validator.</summary>
  IReadOnlyList<IUiNode> IUiNodeWithChildren.ChildNodes => _tabs;

  /// <summary>
  /// Reads the selected tab index, validates it against the tab count, and delegates to
  /// that tab's own bind source to obtain the selected tool's value.
  /// </summary>
  public INamedBindSource<TResult> BindSource { get; }

  /// <summary>Creates a tool selector with its key and ordered tool tabs.</summary>
  public UiToolSelectNode(UiKey key, params UiTabToolNodeBase<TResult>[] tabs) : base(key) {
    ArgumentNullException.ThrowIfNull(tabs);
    foreach (var tab in tabs)
      ArgumentNullException.ThrowIfNull(tab);
    Guard.State(tabs.Length > 0, $"Tool select '{key}' must contain at least one tool tab.");
    _tabs = [.. tabs];

    // The helper owns the one shared state property used by bindings, controls, and Properties.
    stateHelper = new TabContainerStateHelper(key, TabContainerNodeKind.ToolSelect, _tabs.Length);

    var indexNode = new TabIndexNode(key.Value, stateHelper);
    var tabNodes = new ProviderNode<TResult>[_tabs.Length];
    for (var index = 0; index < _tabs.Length; index++)
      tabNodes[index] = GraphBindSource<TResult>.ResolveNode(_tabs[index].BindSource);
    BindSource = new GraphBindSource<TResult>(
      new BindName(key.Value),
      new CompositeNode<TResult>(key.Value, runtime => {
        var selectedIndex = runtime.Evaluate(indexNode);
        return runtime.Evaluate(tabNodes[selectedIndex]);
      }));

    containerBuilder = new(
      // Bind the control to the property collection's validated state property instance.
      props => stateHelper.CreateControlInfo(props),
      props => _tabs.Select(tab => BuildTabControl(tab, props)),
      (parent, child) => parent.AddTab(child)
    );
  }

  /// <summary>Creates a tool selector using a full key string and ordered tool tabs.</summary>
  public UiToolSelectNode(string key, params UiTabToolNodeBase<TResult>[] tabs)
    : this(UiKey.Create(key, nameof(key)), tabs) { }

  /// <summary>
  /// Builds a tool tab page control and validates its type before it is added to the selector.
  /// Throws a descriptive exception naming the offending tab node when the type is wrong.
  /// </summary>
  private TabPageControlInfo BuildTabControl(UiTabToolNodeBase<TResult> tab, PropertyCollection props) {
    var control = tab.BuildControl(props);
    if (control is not TabPageControlInfo tabPage) {
      var actual = control is null ? "null" : $"'{control.GetType().Name}'";
      throw new InvalidOperationException(
        $"Tool select '{Key}' tool tab '{tab.Key}' ({tab.GetType().Name}) must build a " +
        $"{nameof(TabPageControlInfo)} control, but it built {actual}.");
    }
    return tabPage;
  }

  /// <summary>All tool tabs' properties plus the shared selection state property.</summary>
  public override IEnumerable<Property> Properties
    => _tabs.SelectMany(tab => tab.Properties).Append(stateHelper.StateProperty);

  /// <summary>Builds the tool-selection tab container.</summary>
  public override ControlInfo BuildControl(PropertyCollection props)
    => containerBuilder.BuildControl(props);
}
