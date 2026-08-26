using System;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values.Sliders;
using PaintDotNet.IndirectUI;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values;

public sealed record UiSeedNode : UiIntNode {
  protected override Action<PropertyControlInfo, string> NameAction 
    => (control, name) => control.ControlProperties[ControlInfoPropertyNames.ButtonText]!.Value = name;
  public UiSeedNode(string Name) : base(Name, 0, new(int.MinValue, int.MaxValue)) {
    controlCustomizer.AddConfig("ButtonDisplay", (control) => { 
      control.ControlProperties[ControlInfoPropertyNames.DisplayName]!.Value = string.Empty;
      control.ControlType.Value = PropertyControlType.IncrementButton;
     });
  }
}