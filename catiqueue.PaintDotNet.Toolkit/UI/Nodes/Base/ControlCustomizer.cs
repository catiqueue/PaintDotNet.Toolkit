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
  // Ordered (key, action) pairs make insertion order part of the contract while still
  // letting a later config with the same key replace the action in its original slot.
  private readonly List<(string Key, Action<T> Action)> _actions = new(2);

  /// <summary>Registers (or replaces) a configuration action under a diagnostic key.</summary>
  /// <exception cref="ArgumentNullException"><paramref name="key"/> or <paramref name="configAction"/> is null.</exception>
  public void AddConfig(string key, Action<T> configAction) {
    ArgumentNullException.ThrowIfNull(key);
    ArgumentNullException.ThrowIfNull(configAction);
    for (var index = 0; index < _actions.Count; index++) {
      if (string.Equals(_actions[index].Key, key, StringComparison.Ordinal)) {
        _actions[index] = (key, configAction);
        return;
      }
    }
    _actions.Add((key, configAction));
  }

  /// <summary>Runs all registered configuration actions in insertion order and returns the control.</summary>
  public T ApplyConfig(T control) {
    ArgumentNullException.ThrowIfNull(control);
    foreach (var (_, action) in _actions)
      action(control);
    return control;
  }
}
