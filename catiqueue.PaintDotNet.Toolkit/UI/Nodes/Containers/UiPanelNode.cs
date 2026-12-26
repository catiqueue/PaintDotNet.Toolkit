using System;
using System.Linq;
using catiqueue.PaintDotNet.Toolkit.UI;
using catiqueue.PaintDotNet.Toolkit.UI.Builders;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;
using PaintDotNet.IndirectUI;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes;

/// <summary>
/// The root panel node. It builds a Paint.NET panel control and appends the controls
/// of its children in order.
/// </summary>
public sealed class UiPanelNode : UiContainerNodeBase {
  private readonly ControlContainerBuilder<PanelControlInfo, ControlInfo> containerBuilder;

  /// <summary>
  /// Creates the root panel. Because panels are root-only, the key follows the dot-free
  /// root-key rule in addition to the full node-key rules.
  /// </summary>
  public UiPanelNode(UiKey key, params IUiNode[] nodes) : base(key, nodes) {
    UiKeyValidation.ValidateRootKey(key.Value);
    containerBuilder = new(
      props => new PanelControlInfo(),
      props => ChildNodes.Select(child => BuildChildControl(child, props)),
      (panel, child) => panel.AddChildControl(child)
    );
  }

  /// <summary>Creates the root panel using a dot-free root key string.</summary>
  public UiPanelNode(string key, params IUiNode[] nodes) : this(UiKey.Create(key, nameof(key)), nodes) { }

  /// <summary>
  /// Builds a child control and validates that it is a control type a panel may contain.
  /// Rejects null and tab-page controls with a descriptive exception naming the child node.
  /// </summary>
  private ControlInfo BuildChildControl(IUiNode child, PropertyCollection props) {
    var control = child.BuildControl(props);
    if (control is not (PropertyControlInfo or PanelControlInfo or TabContainerControlInfo)) {
      var actual = control is null ? "null" : $"'{control.GetType().Name}'";
      throw new InvalidOperationException(
        $"Panel '{Key}' child node '{child.Key}' ({child.GetType().Name}) must build a " +
        $"{nameof(PropertyControlInfo)}, {nameof(PanelControlInfo)}, or {nameof(TabContainerControlInfo)} control, " +
        $"but it built {actual}.");
    }
    return control;
  }

  /// <summary>Builds the panel and all descendant controls.</summary>
  public override ControlInfo BuildControl(PropertyCollection props) => containerBuilder.BuildControl(props);
}
