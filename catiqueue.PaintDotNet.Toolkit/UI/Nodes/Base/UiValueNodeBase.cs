using System;
using System.Collections.Generic;
using catiqueue.PaintDotNet.Toolkit.Binding;
using PaintDotNet.IndirectUI;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;

public abstract class UiValueNodeBase<T> : UiNodeBase, IUiValueNode<T> {
  public T Default { get; }
  public string? DisplayName { get; }
  protected ControlCustomizer<PropertyControlInfo> controlCustomizer = new();

  protected virtual Action<PropertyControlInfo, string> DisplayNameAction
    => (control, name) => control.ControlProperties[ControlInfoPropertyNames.DisplayName]!.Value = name;

  protected abstract Property Property { get; }
  public override IEnumerable<Property> Properties => [Property];

  public INamedBindSource<T> BindSource { get; }

  protected UiValueNodeBase(string key, T defaultValue, string? displayName = null) : base(key) {
    Default = defaultValue;
    DisplayName = displayName;
    if (displayName is not null)
      controlCustomizer.AddConfig(nameof(DisplayName), control => DisplayNameAction(control, displayName));
    BindSource = new NamedBindSource<T>(Key, BindSource<T>.ForPropertyName(Key));
  }

  public override ControlInfo BuildControl(PropertyCollection props)
    => controlCustomizer.ApplyConfig(PropertyControlInfo.CreateFor(props[Key]!));
}
