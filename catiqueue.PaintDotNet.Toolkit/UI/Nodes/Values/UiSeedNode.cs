using System;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values.Sliders;
using PaintDotNet.IndirectUI;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values;

/// <summary>
/// A special integer node rendered as a clickable increment button. It is used by the
/// Noise example as a "reseed" button; clicking it increments the hidden counter, which
/// changes the property value and therefore triggers regeneration.
/// </summary>
public sealed class UiSeedNode : UiIntNode {
  public UiSeedNode(string key, string? displayName = null)
    : base(key, 0, new(int.MinValue, int.MaxValue), displayName) {
    // Replace the normal numeric control with an increment button and clear its label.
    controlCustomizer.AddConfig("ButtonDisplay", control => {
      control.ControlProperties[ControlInfoPropertyNames.DisplayName]!.Value = string.Empty;
      control.ControlType.Value = PropertyControlType.IncrementButton;
    });
  }

  /// <summary>
  /// Seed buttons show their label via ButtonText instead of the standard DisplayName.
  /// </summary>
  protected override Action<PropertyControlInfo, string> DisplayNameAction
    => (control, name) => control.ControlProperties[ControlInfoPropertyNames.ButtonText]!.Value = name;
}
