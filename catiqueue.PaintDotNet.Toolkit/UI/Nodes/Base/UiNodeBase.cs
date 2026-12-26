using System.Collections.Generic;
using catiqueue.PaintDotNet.Toolkit.UI;
using catiqueue.PaintDotNet.Toolkit.UI.Builders;
using PaintDotNet.IndirectUI;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;

/// <summary>
/// Common base for UI nodes: stores the validated node key and leaves property enumeration
/// and control construction to concrete node types.
/// </summary>
public abstract class UiNodeBase : IUiNode {
  /// <summary>The unique validated key for this node; also used as the property name for value nodes.</summary>
  public UiKey Key { get; }

  /// <summary>
  /// Stores an already-validated full node key. Raw node construction requires callers to
  /// create a <see cref="UiKey"/> explicitly; builders allocate keys at their public boundary.
  /// </summary>
  /// <remarks>
  /// Keys become Paint.NET property names for the current compiled UI and identify nodes in
  /// diagnostics; they are runtime identifiers, not a persisted schema or cross-version
  /// compatibility contract. Builders normally allocate keys implicitly from the hierarchy;
  /// raw node construction requires explicit keys.
  /// </remarks>
  protected UiNodeBase(UiKey key) {
    Guard.ArgumentNull(key);
    Key = key;
  }

  /// <summary>Properties contributed by this node and any children.</summary>
  public abstract IEnumerable<Property> Properties { get; }

  /// <summary>Builds the Paint.NET control represented by this node.</summary>
  public abstract ControlInfo BuildControl(PropertyCollection props);
}
