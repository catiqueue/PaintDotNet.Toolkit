using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values.Sliders;
using PaintDotNet.IndirectUI;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values;

public record UiSeedNode(string Name) : UiIntNode(Name, 0, new(int.MinValue, int.MaxValue)) {
  internal override ControlInfo OnCustomizeControl(ControlInfo control) {
    var propertyControl = (control as PropertyControlInfo)!;
    propertyControl.ControlProperties[ControlInfoPropertyNames.DisplayName]!.Value = "";
    propertyControl.ControlType.Value = PropertyControlType.IncrementButton;
    propertyControl.ControlProperties[ControlInfoPropertyNames.ButtonText]!.Value = "Reseed";
    return control;
  }
}