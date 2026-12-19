using System;
using System.Collections.Generic;
using System.Linq;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;
using PaintDotNet.IndirectUI;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes;

/// <summary>
/// Base for nodes that contain child nodes. Children are materialized at construction time
/// so the node tree is immutable, and their properties/controls are aggregated recursively.
/// </summary>
public abstract class UiContainerNodeBase : UiNodeBase {
  private readonly IUiNode[] _nodes;

  /// <summary>The immutable list of child nodes passed to the constructor.</summary>
  protected IReadOnlyList<IUiNode> ChildNodes => _nodes;

  protected UiContainerNodeBase(string key, IEnumerable<IUiNode>? nodes = null) : base(key) {
    if (nodes is null) {
      _nodes = [];
      return;
    }

    var materialized = nodes.ToArray();
    foreach (var node in materialized)
      ArgumentNullException.ThrowIfNull(node);
    _nodes = materialized;
  }

  /// <summary>All properties from all children, in display order.</summary>
  public override IEnumerable<Property> Properties => _nodes.SelectMany(n => n.Properties);
}

/// <summary>
/// The root panel node. It builds a Paint.NET panel control and appends the controls
/// of its children in order.
/// </summary>
public sealed class UiPanelNode : UiContainerNodeBase {
  private readonly ControlContainerBuilder<PanelControlInfo, ControlInfo> containerBuilder;

  public UiPanelNode(string key, params IUiNode[] nodes) : base(key, nodes) {
    containerBuilder = new(
      props => new PanelControlInfo(),
      props => ChildNodes.Select(n => n.BuildControl(props)),
      (panel, child) => panel.AddChildControl(child)
    );
  }

  /// <summary>Builds the panel and all descendant controls.</summary>
  public override ControlInfo BuildControl(PropertyCollection props) => containerBuilder.BuildControl(props);
}
