using catiqueue.PaintDotNet.Toolkit.UI.Nodes;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;

namespace catiqueue.PaintDotNet.Toolkit.UI.Builders;

public sealed class PanelBuilder : UiContainerBuilder {
  internal PanelBuilder(UiBuildContext context, string key) : base(context, key) { }

  protected override IUiNode CreateNode() => new UiPanelNode(Key, BuildChildren());
}
