using System;
using System.Collections.Generic;
using PaintDotNet.IndirectUI;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;

public abstract class UiNodeBase : IUiNode {
  public string Key { get; }

  protected UiNodeBase(string key) {
    if (string.IsNullOrWhiteSpace(key))
      throw new ArgumentException("A UI node key cannot be null, empty, or whitespace.", nameof(key));
    Key = key;
  }

  public abstract IEnumerable<Property> Properties { get; }
  public abstract ControlInfo BuildControl(PropertyCollection props);
}
