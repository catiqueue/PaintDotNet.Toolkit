using System;
using System.Collections.Generic;
using PaintDotNet.IndirectUI;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;

public sealed class ControlCustomizer<T>() where T : ControlInfo {
  private readonly Dictionary<string, Action<T>> _actions = new(2);
  public void AddConfig(string key, Action<T> configAction) => _actions[key] = configAction;
  public T ApplyConfig(T control) { foreach(var action in _actions.Values) action(control); return control; }
}