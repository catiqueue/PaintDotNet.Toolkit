using System;
using System.Collections.Generic;
using PaintDotNet.IndirectUI;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;

/// <summary>
/// Stores named configuration actions for a Paint.NET control and applies them all
/// before the control is returned to the host. Nodes use this for optional display names
/// and other control-specific adjustments without subclassing every control type.
/// </summary>
public sealed class ControlCustomizer<T>() where T : ControlInfo {
  // Dictionary allows a later config with the same key to replace an earlier one.
  private readonly Dictionary<string, Action<T>> _actions = new(2);

  /// <summary>Registers (or replaces) a configuration action under a diagnostic key.</summary>
  public void AddConfig(string key, Action<T> configAction) => _actions[key] = configAction;

  /// <summary>Runs all registered configuration actions in insertion order and returns the control.</summary>
  public T ApplyConfig(T control) {
    foreach (var action in _actions.Values)
      action(control);
    return control;
  }
}
