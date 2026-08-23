using System;
using catiqueue.PaintDotNet.Toolkit.Binding;
using PaintDotNet.IndirectUI;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;

public abstract record UiValueNodeBase<T>(string Name, T Default) : UiNodeBase(Name) {
  public bool ShowHeaderLine { get; init; } = false;
  internal override ControlInfo OnCustomizeControl(ControlInfo control) {
    control.ControlProperties[ControlInfoPropertyNames.ShowHeaderLine]!.Value = false;
    return base.OnCustomizeControl(control);
  }
  public virtual Func<PropertyCollection, T> PropertyGetter { get; } = (props) => (props[Name] as Property<T>)!.Value;
  public static implicit operator BindSource<T>(UiValueNodeBase<T> node) => new BindSource<T>.Property(node.Name, node.PropertyGetter);
}