using System.Linq;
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
