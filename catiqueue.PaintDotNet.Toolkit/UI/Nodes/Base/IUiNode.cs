using System.Collections.Generic;
using catiqueue.PaintDotNet.Toolkit.Binding;
using PaintDotNet.IndirectUI;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;

/// <summary>Anything that can turn a property collection into a Paint.NET control.</summary>
public interface IControlBuilder {
  /// <summary>Builds the UI control using the supplied property collection.</summary>
  public ControlInfo BuildControl(PropertyCollection props);
}

/// <summary>Anything that contributes Paint.NET properties to the plugin's property collection.</summary>
public interface IPropertyProvider {
  /// <summary>All properties owned by this node and its descendants.</summary>
  public IEnumerable<Property> Properties { get; }
}

/// <summary>
/// A node in the declarative UI tree. Nodes are immutable after construction and only
/// carry data: their key, their properties, and enough information to build their control.
/// </summary>
public interface IUiNode : IControlBuilder, IPropertyProvider {
  /// <summary>Unique, dot-separated key identifying this node within the UI tree.</summary>
  public string Key { get; }
}

/// <summary>
/// A UI node that also exposes a value read from the property collection, allowing the
/// UI tree to drive a plugin's options model through the binding system.
/// </summary>
public interface IUiValueNode<TValue> : IUiNode, IBindSourceProvider<TValue>;
