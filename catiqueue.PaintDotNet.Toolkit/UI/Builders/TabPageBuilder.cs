using System;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Tabs;

namespace catiqueue.PaintDotNet.Toolkit.UI.Builders;

public sealed class TabPageBuilder : UiContainerBuilder {
  private string? _displayName;

  internal TabPageBuilder(UiBuildContext context, string key) : base(context, key) { }

  public string? DisplayName => _displayName;

  public TabPageBuilder Display(string displayName) {
    ArgumentNullException.ThrowIfNull(displayName);
    ThrowIfBuilt();
    _displayName = displayName;
    return this;
  }

  protected override IUiNode CreateNode() => new UiTabPageNode(Key, _displayName, BuildChildren());
}
