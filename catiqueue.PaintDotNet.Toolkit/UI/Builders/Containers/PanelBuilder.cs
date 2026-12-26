using catiqueue.PaintDotNet.Toolkit.UI;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;

namespace catiqueue.PaintDotNet.Toolkit.UI.Builders;

/// <summary>
/// Builder for the root panel. Panels are only legal as the UI root, so this builder is
/// created through <see cref="UiBuilder.Panel()"/> rather than exposed on container builders.
/// </summary>
public sealed class PanelBuilder : UiContainerBuilder {
  internal PanelBuilder(UiBuildContext context, UiKey key) : base(context, key) { }

  /// <summary>Materializes the panel node using the children added to this builder.</summary>
  protected override IUiNode CreateNode() => new UiPanelNode(Key, BuildChildren());
}
