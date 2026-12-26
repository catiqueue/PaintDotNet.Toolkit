using System;
using catiqueue.PaintDotNet.Toolkit.UI;
using PaintDotNet.IndirectUI;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Tabs;

/// <summary>
/// Shared state and selection logic for tab-container nodes (<see cref="UiPageNode{TEnum}"/> and
/// <see cref="UiToolSelectNode{TResult}"/>). It owns the single
/// <see cref="TabContainerStateProperty"/> instance exposed by the node's properties and
/// validates collection lookups, property types, and selected-tab indexes before either node
/// reads a value or builds a control.
/// </summary>
internal sealed class TabContainerStateHelper {
  private readonly TabContainerNodeKind _nodeKind;
  private readonly int _tabCount;

  /// <summary>The canonical state property instance keyed by the owning node's key.</summary>
  public TabContainerStateProperty StateProperty { get; }

  /// <summary>The owning node key, which is also the state property's name.</summary>
  private string Key => StateProperty.Name;

  /// <summary>
  /// Creates shared tab-container state logic for a node with at least one tab.
  /// <paramref name="nodeKind"/> labels the node in diagnostics.
  /// </summary>
  public TabContainerStateHelper(UiKey key, TabContainerNodeKind nodeKind, int tabCount) {
    Guard.ArgumentNull(key);
    if (tabCount <= 0)
      throw new ArgumentOutOfRangeException(nameof(tabCount), tabCount, "A tab container must have at least one tab.");
    _nodeKind = nodeKind;
    _tabCount = tabCount;
    StateProperty = new TabContainerStateProperty(key.Value);
  }

  /// <summary>Maps the node kind to the human-readable label used in diagnostics.</summary>
  private string NodeKindName => _nodeKind switch {
    TabContainerNodeKind.TabContainer => "Tab container",
    TabContainerNodeKind.ToolSelect => "Tool select",
    _ => throw new ArgumentOutOfRangeException(nameof(_nodeKind), _nodeKind, null)
  };

  /// <summary>
  /// Looks up the tab-state property in the supplied collection and verifies its type.
  /// Missing or wrong-typed properties throw a descriptive
  /// <see cref="InvalidOperationException"/> naming the node key and expected type instead of
  /// failing later with a null dereference or invalid cast.
  /// </summary>
  public TabContainerStateProperty GetStateProperty(PropertyCollection props) {
    ArgumentNullException.ThrowIfNull(props);
    if (!props.TryGetProperty(Key, out var property)) {
      throw new InvalidOperationException(
        $"{NodeKindName} '{Key}' requires a '{nameof(TabContainerStateProperty)}' property named '{Key}', " +
        "but the property collection does not contain that property.");
    }
    if (property is not TabContainerStateProperty stateProperty) {
      throw new InvalidOperationException(
        $"{NodeKindName} '{Key}' requires a '{nameof(TabContainerStateProperty)}' property named '{Key}', " +
        $"but the property collection contains '{property.GetType().Name}'.");
    }
    return stateProperty;
  }

  /// <summary>
  /// Reads the selected tab index from the collection's state property and verifies that it
  /// falls within this node's tab count. Throws a descriptive
  /// <see cref="InvalidOperationException"/> when the property is missing/wrong-typed or the
  /// index is negative or at least the tab count.
  /// </summary>
  public int GetSelectedTabIndex(PropertyCollection props) {
    var stateProperty = GetStateProperty(props);
    var index = stateProperty.Value.SelectedTabIndex;
    // Cast to uint so negative indexes also fail the upper-bound check.
    if ((uint)index >= (uint)_tabCount) {
      throw new InvalidOperationException(
        $"{NodeKindName} '{Key}' selected tab index {index}, which is out of range for {_tabCount} tab(s); " +
        $"valid indexes are 0..{_tabCount - 1}.");
    }
    return index;
  }

  /// <summary>
  /// Builds the tab-container control bound to the collection's validated state property.
  /// Property collections clone their source properties, so the control must receive the
  /// collection's own instance looked up from <paramref name="props"/> rather than the
  /// canonical template exposed by <see cref="StateProperty"/>.
  /// </summary>
  public TabContainerControlInfo CreateControlInfo(PropertyCollection props)
    => new(GetStateProperty(props));
}
