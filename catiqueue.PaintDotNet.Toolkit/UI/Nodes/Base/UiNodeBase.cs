using System.Collections.Generic;
using PaintDotNet.IndirectUI;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;

public abstract record UiNodeBase(string Name) {
  public string Display { get; init; } = Name;

  public abstract IEnumerable<Property> GetProperties();
  internal virtual ControlInfo OnCustomizeControl(ControlInfo control)
  {
    control.ControlProperties[ControlInfoPropertyNames.DisplayName]!.Value = Display;
    return control;
  }
  public abstract ControlInfo CreateControl(PropertyCollection props);
  public ControlInfo BuildControl(PropertyCollection props) => OnCustomizeControl(CreateControl(props));
}