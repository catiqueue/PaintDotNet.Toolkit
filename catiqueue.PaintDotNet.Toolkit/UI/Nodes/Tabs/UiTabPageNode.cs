using System.Collections.Generic;
using System.Linq;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;
using PaintDotNet.IndirectUI;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Tabs;

/// <summary>
/// A page inside a tab set or tool selector. It acts as a container node whose control
/// is a <see cref="TabPageControlInfo"/>; its optional display name becomes the tab text.
/// </summary>
public class UiTabPageNode : UiContainerNodeBase {
  private readonly ControlContainerBuilder<TabPageControlInfo, ControlInfo> containerBuilder;
  private readonly ControlCustomizer<TabPageControlInfo> controlCustomizer = new();

  /// <summary>The text shown on this tab page, if any.</summary>
  public string? DisplayName { get; }

  public UiTabPageNode(string key, string? displayName, params IUiNode[] nodes) : base(key, nodes) {
    DisplayName = displayName;
    if (displayName is not null)
      controlCustomizer.AddConfig(nameof(DisplayName), control => control.Text = displayName);
    containerBuilder = new(
      props => new TabPageControlInfo(),
      props => ChildNodes.Select(n => n.BuildControl(props)),
      (parent, child) => parent.AddChildControl(child)
    );
  }

  public UiTabPageNode(string key, params IUiNode[] nodes) : this(key, null, nodes) { }

  /// <summary>Builds the tab page control with its display text and child controls.</summary>
  public override ControlInfo BuildControl(PropertyCollection props)
    => controlCustomizer.ApplyConfig(containerBuilder.BuildControl(props));
}
