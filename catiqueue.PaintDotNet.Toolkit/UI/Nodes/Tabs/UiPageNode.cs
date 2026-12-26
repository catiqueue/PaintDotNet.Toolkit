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
/// A tab container whose selected tab index determines the value of an enum <typeparamref name="TEnum"/>.
/// Each tab page is built as a <see cref="TabPageControlInfo"/> inside one shared
/// <see cref="TabContainerStateProperty"/> keyed by this node's key.
/// </summary>
public sealed class UiPageNode<TEnum> : UiNodeBase, IUiValueNode<TEnum>, IUiNodeWithChildren
  where TEnum : struct, Enum {
  private readonly UiTabPageNode[] _tabs;
  private readonly TabContainerStateHelper stateHelper;
  private readonly ControlContainerBuilder<TabContainerControlInfo, TabPageControlInfo> containerBuilder;

  /// <summary>The ordered tab pages owned by this container.</summary>
  public IReadOnlyList<UiTabPageNode> Tabs => _tabs;

  /// <summary>Exposes the tab pages to the internal tree validator.</summary>
  IReadOnlyList<IUiNode> IUiNodeWithChildren.ChildNodes => _tabs;

  /// <summary>
  /// Reads the selected tab index from the tab container property and maps it to the
  /// enum value with that numeric value (i.e. enum value N selects tab N).
  /// </summary>
  public INamedBindSource<TEnum> BindSource { get; }

  /// <summary>
  /// Creates an enum-valued tab container. The enum must be non-empty and use contiguous
  /// numeric values starting at 0, with exactly one tab for each enum value in index order.
  /// </summary>
  public UiPageNode(UiKey key, params UiTabPageNode[] tabs) : base(key) {
    ArgumentNullException.ThrowIfNull(tabs);
    foreach (var tab in tabs)
      ArgumentNullException.ThrowIfNull(tab);
    Guard.State(tabs.Length > 0, $"Tab container '{key}' must contain at least one tab.");
    _tabs = [.. tabs];

    var enumValues = EnumValidation.GetContiguousValues<TEnum>($"tab container '{key}'");
    Guard.State(
      enumValues.Length == _tabs.Length,
      $"Tab container '{key}' has {_tabs.Length} tab(s), but enum type {typeof(TEnum).Name} has {enumValues.Length} value(s). " +
      "Each enum value must have exactly one tab in index order.");

    // The helper owns the one shared state property used by bindings, controls, and Properties.
    stateHelper = new TabContainerStateHelper(key, TabContainerNodeKind.TabContainer, _tabs.Length);

    var indexNode = new TabIndexNode(key.Value, stateHelper);
    BindSource = new GraphBindSource<TEnum>(
      new BindName(key.Value),
      new DerivedNode<int, TEnum>(key.Value, indexNode, index => enumValues[index]));

    containerBuilder = new(
      // Bind the control to the property collection's validated state property instance.
      props => stateHelper.CreateControlInfo(props),
      // Each tab builds its own TabPageControlInfo; only tab pages may be added here.
      props => _tabs.Select(tab => BuildTabControl(tab, props)),
      (parent, child) => parent.AddTab(child)
    );
  }

  /// <summary>Creates an enum-valued tab container using a full key string.</summary>
  public UiPageNode(string key, params UiTabPageNode[] tabs) : this(UiKey.Create(key, nameof(key)), tabs) { }

  /// <summary>
  /// Builds a tab page control and validates its type before it is added to the tab container.
  /// Throws a descriptive exception naming the offending tab node when the type is wrong.
  /// </summary>
  private TabPageControlInfo BuildTabControl(UiTabPageNode tab, PropertyCollection props) {
    var control = tab.BuildControl(props);
    if (control is not TabPageControlInfo tabPage) {
      var actual = control is null ? "null" : $"'{control.GetType().Name}'";
      throw new InvalidOperationException(
        $"Tab container '{Key}' tab node '{tab.Key}' ({tab.GetType().Name}) must build a " +
        $"{nameof(TabPageControlInfo)} control, but it built {actual}.");
    }
    return tabPage;
  }

  /// <summary>
  /// Owns all tab descendants' properties plus the shared tab-selection state property.
  /// </summary>
  public override IEnumerable<Property> Properties
    => _tabs.SelectMany(tab => tab.Properties).Append(stateHelper.StateProperty);

  /// <summary>Builds the tab container and its tab pages.</summary>
  public override ControlInfo BuildControl(PropertyCollection props)
    => containerBuilder.BuildControl(props);
}
