using System;
using catiqueue.PaintDotNet.Toolkit.UI;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values.Sliders;
using PaintDotNet.IndirectUI;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values;

/// <summary>
/// A special integer node rendered as a clickable increment button. It is used by the
/// Noise example as a "reseed" button; clicking it increments the hidden counter, which
/// changes the property value and therefore triggers regeneration.
/// </summary>
public sealed class UiSeedNode : UiIntNode {
  /// <summary>Creates a seed increment-button node with its key and optional button label.</summary>
  public UiSeedNode(UiKey key, string? displayName = null)
    : this(key, 0, displayName) { }

  /// <summary>Creates a seed increment-button node with its key, initial value, and optional button label.</summary>
  public UiSeedNode(UiKey key, int defaultValue, string? displayName = null)
    : this(key, defaultValue, displayName, null) { }

  internal UiSeedNode(
      UiKey key, int defaultValue, string? displayName,
      UiControlConfiguration? controlConfiguration)
    : base(key, defaultValue, new(int.MinValue, int.MaxValue), displayName, controlConfiguration) {
    controlConfiguration?.SetControlType(PropertyControlType.IncrementButton);
    // Replace the normal numeric control with an increment button. This customization
    // runs after DisplayNameAction; the display-name action handles labeled buttons itself,
    // while this config ensures unlabeled seed buttons still become increment buttons.
    controlCustomizer.AddConfig("ButtonDisplay", control => ConfigureButton(control, null));
  }

  /// <summary>Creates a seed increment-button node with a full key string and optional button label.</summary>
  public UiSeedNode(string key, string? displayName = null)
    : this(UiKey.Create(key, nameof(key)), displayName) { }

  /// <summary>Creates a seed increment-button node with a full key string, initial value, and optional button label.</summary>
  public UiSeedNode(string key, int defaultValue, string? displayName = null)
    : this(UiKey.Create(key, nameof(key)), defaultValue, displayName) { }

  /// <summary>
  /// Seed buttons show their label via ButtonText instead of the standard DisplayName.
  /// </summary>
  protected override Action<PropertyControlInfo, string> DisplayNameAction
    => (control, name) => ConfigureButton(control, name);

  /// <summary>
  /// Switches the property control to an increment button and applies its labels. The
  /// control type must change first because Paint.NET replaces the control-properties bag
  /// for each control type, so ButtonText only exists after the switch.
  /// </summary>
  private static void ConfigureButton(PropertyControlInfo control, string? buttonText) {
    if (!Equals(control.ControlType.Value, PropertyControlType.IncrementButton))
      control.ControlType.Value = PropertyControlType.IncrementButton;
    RequireControlProperty(control, ControlInfoPropertyNames.DisplayName).Value = string.Empty;
    if (buttonText is not null)
      RequireControlProperty(control, ControlInfoPropertyNames.ButtonText).Value = buttonText;
  }
}
