using System;
using System.Collections.Generic;
using System.Linq;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;
using PaintDotNet.IndirectUI;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes;

public abstract class UiContainerNodeBase : UiNodeBase {
  private readonly IUiNode[] _nodes;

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

  public override IEnumerable<Property> Properties => _nodes.SelectMany(n => n.Properties);
}

public sealed class UiPanelNode : UiContainerNodeBase {
  private readonly ControlContainerBuilder<PanelControlInfo, ControlInfo> containerBuilder;

  public UiPanelNode(string key, params IUiNode[] nodes) : base(key, nodes) {
    containerBuilder = new(
      props => new PanelControlInfo(),
      props => ChildNodes.Select(n => n.BuildControl(props)),
      (panel, child) => panel.AddChildControl(child)
    );
  }

  public override ControlInfo BuildControl(PropertyCollection props) => containerBuilder.BuildControl(props);
}
