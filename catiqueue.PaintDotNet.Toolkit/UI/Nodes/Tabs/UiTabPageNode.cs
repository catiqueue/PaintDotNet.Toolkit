using System;
using System.Collections.Generic;
using System.Linq;
using catiqueue.PaintDotNet.Toolkit.UI;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;
using PaintDotNet.IndirectUI;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Tabs;

/// <summary>
/// A page inside a tab set or tool selector. It acts as a container node whose control
/// is a <see cref="TabPageControlInfo"/>; its optional display name becomes the tab text.
/// </summary>
public class UiTabPageNode : UiContainerNodeBase {
  private readonly ControlContainerBuilder<TabPageControlInfo, ControlInfo> containerBuilder;
  private readonly ControlCustomizer<TabPageControlInfo> controlCustomizer = new();

  /// <summary>The text shown on this tab page, if any.</summary>
  public string? DisplayName { get; }

  /// <summary>Creates a tab page node with its key, optional display name, and child nodes.</summary>
  public UiTabPageNode(UiKey key, string? displayName, params IUiNode[] nodes) : base(key, nodes) {
    DisplayName = displayName;
    if (displayName is not null)
      controlCustomizer.AddConfig(nameof(DisplayName), control => control.Text = displayName);
    containerBuilder = new(
      props => new TabPageControlInfo(),
      props => ChildNodes.Select(child => BuildChildControl(child, props)),
      (parent, child) => parent.AddChildControl(child)
    );
  }

  /// <summary>Creates a tab page node with a full key string, optional display name, and child nodes.</summary>
  public UiTabPageNode(string key, string? displayName, params IUiNode[] nodes)
    : this(UiKey.Create(key, nameof(key)), displayName, nodes) { }

  /// <summary>Creates an unlabeled tab page node with its key and child nodes.</summary>
  public UiTabPageNode(UiKey key, params IUiNode[] nodes) : this(key, null, nodes) { }

  /// <summary>Creates an unlabeled tab page node with a full key string and child nodes.</summary>
  public UiTabPageNode(string key, params IUiNode[] nodes) : this(UiKey.Create(key, nameof(key)), nodes) { }

  /// <summary>
  /// Builds a child control and validates that it is a control type a tab page may contain.
  /// Rejects null and tab-page controls with a descriptive exception naming the child node.
  /// </summary>
  private ControlInfo BuildChildControl(IUiNode child, PropertyCollection props) {
    var control = child.BuildControl(props);
    if (control is not (PropertyControlInfo or PanelControlInfo or TabContainerControlInfo)) {
      var actual = control is null ? "null" : $"'{control.GetType().Name}'";
      throw new InvalidOperationException(
        $"Tab page '{Key}' child node '{child.Key}' ({child.GetType().Name}) must build a " +
        $"{nameof(PropertyControlInfo)}, {nameof(PanelControlInfo)}, or {nameof(TabContainerControlInfo)} control, " +
        $"but it built {actual}.");
    }
    return control;
  }

  /// <summary>Builds the tab page control with its display text and child controls.</summary>
  public override ControlInfo BuildControl(PropertyCollection props)
    => controlCustomizer.ApplyConfig(containerBuilder.BuildControl(props));
}
