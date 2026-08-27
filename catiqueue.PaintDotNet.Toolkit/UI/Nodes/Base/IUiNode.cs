using System.Collections.Generic;
using catiqueue.PaintDotNet.Toolkit.Binding;
using PaintDotNet.IndirectUI;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;

public interface IControlBuilder { public ControlInfo BuildControl(PropertyCollection props); }
public interface IPropertyProvider { public IEnumerable<Property> Properties { get; } }
public interface IValueProvider<TValue, TSelf> : IBindSource<TValue> where TSelf : IValueProvider<TValue, TSelf> { 
  public IBindSource<TValue> BindSource { get; }
  // i don't really like it but i want it to be easier to use the nodes where i need an IBindSource instance
  TValue IBindSource<TValue>.Execute(PropertyCollection props) => BindSource.Execute(props);
  }

public interface IUiNode : IControlBuilder, IPropertyProvider;
public interface IUiValueNode<TValue, TSelf> : IUiNode, IValueProvider<TValue, TSelf> where TSelf : IUiValueNode<TValue, TSelf>;