using System.Collections.Generic;
using catiqueue.PaintDotNet.Toolkit.Binding;
using PaintDotNet.IndirectUI;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;

public interface IControlBuilder { public ControlInfo BuildControl(PropertyCollection props); }
public interface IPropertyProvider { public IEnumerable<Property> Properties { get; } }
public interface IValueProvider<TValue, TSelf> where TSelf : IValueProvider<TValue, TSelf> { 
  public BindSource<TValue> BindSource { get; }
  public static abstract implicit operator BindSource<TValue>(TSelf self);
  }

public interface IUiNode : IControlBuilder, IPropertyProvider;
public interface IUiValueNode<TValue, TSelf> : IUiNode, IValueProvider<TValue, TSelf> where TSelf : IUiValueNode<TValue, TSelf>;