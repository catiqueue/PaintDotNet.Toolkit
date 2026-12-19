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

  /// <summary>
  /// Creates an enum-valued tab container. The enum must be non-empty and use contiguous
  /// numeric values starting at 0, with exactly one tab for each enum value in index order.
  /// </summary>
  public UiPageNode(string key, params UiTabPageNode[] tabs) : base(key) {
    ArgumentNullException.ThrowIfNull(tabs);
    foreach (var tab in tabs)
      ArgumentNullException.ThrowIfNull(tab);
    if (tabs.Length == 0)
      throw new InvalidOperationException($"Tab container '{key}' must contain at least one tab.");
    _tabs = [.. tabs];

    var enumValues = EnumValidation.GetContiguousValues<T>($"tab container '{key}'");
    if (enumValues.Length != _tabs.Length) {
      throw new InvalidOperationException(
        $"Tab container '{key}' has {_tabs.Length} tab(s), but enum type {typeof(T).Name} has {enumValues.Length} value(s). " +
        "Each enum value must have exactly one tab in index order.");
    }

    BindSource = new NamedBindSource<T>(key, new(props => {
      var index = ((TabContainerState)props[key]!.Value!).SelectedTabIndex;
      // Cast to uint so a negative index also fails the bounds check.
      return (uint)index >= (uint)enumValues.Length
        ? throw new InvalidOperationException($"Tab container '{key}' selected tab index {index}, which is out of range.")
        : enumValues[index];
    }));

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
