using System.Collections.Generic;
using System.Linq;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;
using PaintDotNet.IndirectUI;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Tabs;

public sealed record UiTabNode(string Name, params IUiNode[] Nodes) : IUiNode {
  public required string Display { get; set { field = value; controlCustomizer.AddConfig(nameof(Display), x => x.Text = field); } }

  private readonly ControlContainerBuilder<TabPageControlInfo, ControlInfo> containerBuilder = new(
    (props) => new(),
    (props) => Nodes.Select(n => n.BuildControl(props)),
    (parent, child) => parent.AddChildControl(child)
  );
  private readonly ControlCustomizer<TabPageControlInfo> controlCustomizer = new();

  public IEnumerable<Property> Properties => Nodes.SelectMany(x => x.Properties);
  public ControlInfo BuildControl(PropertyCollection props) => controlCustomizer.ApplyConfig(containerBuilder.BuildControl(props));
}