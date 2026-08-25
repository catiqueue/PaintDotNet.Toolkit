using System;
using System.Collections.Generic;
using PaintDotNet.IndirectUI;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;

public sealed class ControlContainerBuilder<TContainer, TChild> (
  Func<PropertyCollection, TContainer> Creator,
  Func<PropertyCollection, IEnumerable<TChild>> ChildProvider,
  Action<TContainer, TChild> Appender
)
where TContainer : ControlInfo where TChild : ControlInfo
{
  public TContainer BuildControl(PropertyCollection props) {
    var c = Creator(props);
    foreach(var child in ChildProvider(props)) 
      Appender(c, child);
    return c;
  }
}