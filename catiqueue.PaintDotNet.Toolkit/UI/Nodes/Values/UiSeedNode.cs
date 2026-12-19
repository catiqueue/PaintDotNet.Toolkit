using System;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values.Sliders;
using PaintDotNet.IndirectUI;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values;

public sealed class UiSeedNode : UiIntNode {
  public UiSeedNode(string key, string? displayName = null)
    : base(key, 0, new(int.MinValue, int.MaxValue), displayName) {
    controlCustomizer.AddConfig("ButtonDisplay", control => {
      control.ControlProperties[ControlInfoPropertyNames.DisplayName]!.Value = string.Empty;
      control.ControlType.Value = PropertyControlType.IncrementButton;
    });
  }

  protected override Action<PropertyControlInfo, string> DisplayNameAction
    => (control, name) => control.ControlProperties[ControlInfoPropertyNames.ButtonText]!.Value = name;
}
