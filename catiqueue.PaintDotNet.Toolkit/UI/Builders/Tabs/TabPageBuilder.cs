using System;
using catiqueue.PaintDotNet.Toolkit.UI;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Tabs;

namespace catiqueue.PaintDotNet.Toolkit.UI.Builders;

/// <summary>
/// Builder for a tab page inside a tab set or tool selector. It can contain child
/// controls and holds an optional display name until the page node is materialized.
/// </summary>
public sealed class TabPageBuilder : UiContainerBuilder {
  private string? _displayName;

  internal TabPageBuilder(UiBuildContext context, UiKey key) : base(context, key) { }

  /// <summary>The tab label configured via <see cref="Display"/>.</summary>
  public string? DisplayName => _displayName;

  /// <summary>Sets the text shown on this tab page.</summary>
  public TabPageBuilder Display(string displayName) {
    ArgumentNullException.ThrowIfNull(displayName);
    ThrowIfBuilt();
    if (_displayName is not null)
      throw new InvalidOperationException(
        $"UI builder '{Key}' display name has already been configured.");
    _displayName = displayName;
    return this;
  }

  /// <summary>Materializes the tab page node with its configured children.</summary>
  protected override IUiNode CreateNode() => new UiTabPageNode(Key, _displayName, BuildChildren());
}
