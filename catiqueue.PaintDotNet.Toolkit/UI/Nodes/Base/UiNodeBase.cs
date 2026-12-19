using System;
using System.Collections.Generic;
using PaintDotNet.IndirectUI;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;

/// <summary>
/// Common base for UI nodes: validates and stores the node key, and leaves property
/// enumeration and control construction to concrete node types.
/// </summary>
public abstract class UiNodeBase : IUiNode {
  /// <summary>The unique key for this node; also used as the property name for value nodes.</summary>
  public string Key { get; }

  protected UiNodeBase(string key) {
    if (string.IsNullOrWhiteSpace(key))
      throw new ArgumentException("A UI node key cannot be null, empty, or whitespace.", nameof(key));
    Key = key;
  }

  /// <summary>Properties contributed by this node and any children.</summary>
  public abstract IEnumerable<Property> Properties { get; }

  /// <summary>Builds the Paint.NET control represented by this node.</summary>
  public abstract ControlInfo BuildControl(PropertyCollection props);
}
