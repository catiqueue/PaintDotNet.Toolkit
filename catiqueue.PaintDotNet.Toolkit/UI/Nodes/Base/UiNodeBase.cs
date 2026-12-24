using System.Collections.Generic;
using catiqueue.PaintDotNet.Toolkit.UI.Builders;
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

  /// <summary>
  /// Validates and stores the node key using the same full-key rules as builders: a
  /// dot-separated path of non-empty, non-whitespace, dot-free segments.
  /// </summary>
  /// <remarks>
  /// Keys become Paint.NET property names and therefore affect configuration
  /// token/serialization compatibility. Builders normally allocate keys implicitly from
  /// the hierarchy; raw node construction requires explicit keys, so callers choose the
  /// persisted names directly.
  /// </remarks>
  protected UiNodeBase(string key) {
    Key = UiBuilderBase.ValidateKey(key);
  }

  /// <summary>Properties contributed by this node and any children.</summary>
  public abstract IEnumerable<Property> Properties { get; }

  /// <summary>Builds the Paint.NET control represented by this node.</summary>
  public abstract ControlInfo BuildControl(PropertyCollection props);
}
