using System.Collections.Generic;
using catiqueue.PaintDotNet.Toolkit.Binding;
using PaintDotNet.IndirectUI;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;

public interface IControlBuilder { public ControlInfo BuildControl(PropertyCollection props); }
public interface IPropertyProvider { public IEnumerable<Property> Properties { get; } }

public interface IUiNode : IControlBuilder, IPropertyProvider {
  public string Key { get; }
}

public interface IUiValueNode<TValue> : IUiNode, IBindSourceProvider<TValue>;
