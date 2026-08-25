using System.Collections.Generic;
using System.Linq;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;
using PaintDotNet.IndirectUI;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes;

public sealed record UiPanelNode(string Name, params IUiNode[] Nodes) : IUiNode {
  private readonly ControlContainerBuilder<PanelControlInfo, ControlInfo> containerBuilder = new(
    (props) => new PanelControlInfo(),
    (props) => Nodes.Select(n => n.BuildControl(props)),
    (panel, child) => panel.AddChildControl(child)
  );

  public IEnumerable<Property> Properties => Nodes.SelectMany(n => n.Properties);
  public ControlInfo BuildControl(PropertyCollection props) => containerBuilder.BuildControl(props);
}