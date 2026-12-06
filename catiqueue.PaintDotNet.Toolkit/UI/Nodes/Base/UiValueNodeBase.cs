using System;
using System.Collections.Generic;
using catiqueue.PaintDotNet.Toolkit.Binding;
using PaintDotNet.IndirectUI;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;
public abstract record UiValueNodeBase<T>(string Name, T Default) : IUiValueNode<T> {
  public required string Display { get; set { field = value; controlCustomizer.AddConfig(nameof(Display), (p) => NameAction(p, field)); } }

  protected ControlCustomizer<PropertyControlInfo> controlCustomizer = new();

  protected virtual Action<PropertyControlInfo, string> NameAction 
    => (control, name) => control.ControlProperties[ControlInfoPropertyNames.DisplayName]!.Value = name;
  protected abstract Property Property { get; }
  public IEnumerable<Property> Properties => [Property];

  // let's just not give a fuck now
  public INamedBindSource<T> BindSource { get; } = new NamedBindSource<T>(Name, BindSource<T>.ForPropertyName(Name));
  public ControlInfo BuildControl(PropertyCollection props) 
    => controlCustomizer.ApplyConfig(PropertyControlInfo.CreateFor(props[Name]!));
}