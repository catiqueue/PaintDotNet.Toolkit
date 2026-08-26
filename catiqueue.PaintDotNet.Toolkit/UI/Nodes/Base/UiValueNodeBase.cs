using System;
using System.Collections.Generic;
using catiqueue.PaintDotNet.Toolkit.Binding;
using PaintDotNet.IndirectUI;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;
public abstract record UiValueNodeBase<T>(string Name, T Default) : IUiValueNode<T, UiValueNodeBase<T>> {
  public required string Display { get; set { field = value; controlCustomizer.AddConfig(nameof(Display), (p) => NameAction(p, field)); } }

  protected ControlCustomizer<PropertyControlInfo> controlCustomizer = new();

  protected virtual Action<PropertyControlInfo, string> NameAction 
    => (control, name) => control.ControlProperties[ControlInfoPropertyNames.DisplayName]!.Value = name;
  protected abstract Property Property { get; }
  public IEnumerable<Property> Properties => [Property];

  // let's just not give a fuck now
  public BindSource<T> BindSource { get; } = BindSource<T>.Property.FromName(Name);
  public ControlInfo BuildControl(PropertyCollection props) 
    => controlCustomizer.ApplyConfig(PropertyControlInfo.CreateFor(props[Name]!));
  public static implicit operator BindSource<T>(UiValueNodeBase<T> node) => node.BindSource;
}