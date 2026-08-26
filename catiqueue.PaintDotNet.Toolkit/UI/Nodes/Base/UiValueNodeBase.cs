using System;
using System.Collections.Generic;
using catiqueue.PaintDotNet.Toolkit.Binding;
using PaintDotNet.IndirectUI;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;
public abstract record UiValueNodeBase<T>(string Name, T Default) : IUiValueNode<T, UiValueNodeBase<T>> {
  public required string Display { get; set { field = value; controlCustomizer.AddConfig(nameof(Display), (p) => NameAction(p, field)); } }

  internal ControlCustomizer<PropertyControlInfo> controlCustomizer = new();

  internal virtual Action<PropertyControlInfo, string> NameAction 
    => (control, name) => control.ControlProperties[ControlInfoPropertyNames.DisplayName]!.Value = name;
  internal abstract Property Property { get; }
  public IEnumerable<Property> Properties => [Property];

  // let's just not give a fuck now
  public BindSource<T> BindSource { get; } = new BindSource<T>.Property(Name, (props) => (T) props[Name]!.Value!);
  public ControlInfo BuildControl(PropertyCollection props) 
    => controlCustomizer.ApplyConfig(PropertyControlInfo.CreateFor(props[Name]!));
  public static implicit operator BindSource<T>(UiValueNodeBase<T> node) => node.BindSource;
}