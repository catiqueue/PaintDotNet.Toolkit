using System.Collections.Generic;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;

/// <summary>Anything that contributes Paint.NET properties to the plugin's property collection.</summary>
public interface IPropertyProvider {
  /// <summary>All properties owned by this node and its descendants.</summary>
  public IEnumerable<Property> Properties { get; }
}
