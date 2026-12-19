using System;
using System.Collections.Generic;
using PaintDotNet.IndirectUI;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;

/// <summary>
/// Reusable helper for materializing a container control (panel, tab page, tab container)
/// from three callbacks: create the empty control, enumerate child controls, and append each child.
/// Keeps the actual node types focused on deciding what children and control type to use.
/// </summary>
public sealed class ControlContainerBuilder<TContainer, TChild>(
  Func<PropertyCollection, TContainer> Creator,
  Func<PropertyCollection, IEnumerable<TChild>> ChildProvider,
  Action<TContainer, TChild> Appender
)
where TContainer : ControlInfo where TChild : ControlInfo {
  /// <summary>Creates the container control and appends all of its child controls.</summary>
  public TContainer BuildControl(PropertyCollection props) {
    var c = Creator(props);
    foreach (var child in ChildProvider(props))
      Appender(c, child);
    return c;
  }
}
