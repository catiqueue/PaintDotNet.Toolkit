using System.Collections.Generic;
using System.Linq;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;

public abstract record UiContainerNodeBase(string Name, params UiNodeBase[] Nodes) : UiNodeBase(Name) {
  public sealed override IEnumerable<Property> GetProperties() => Nodes.SelectMany(x => x.GetProperties());
}