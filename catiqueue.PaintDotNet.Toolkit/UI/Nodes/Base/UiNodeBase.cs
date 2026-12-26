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
  /// Stores an already-validated full node key. Raw node construction accepts either a full
  /// key string or an explicit <see cref="UiKey"/>; builders allocate keys at their public
  /// boundary.
  /// </summary>
  /// <remarks>
  /// Keys become Paint.NET property names for the current compiled UI and identify nodes in
  /// diagnostics; they are runtime identifiers, not a persisted schema or cross-version
  /// compatibility contract. Builders normally allocate keys implicitly from the hierarchy;
  /// raw node construction uses explicit full keys (string or <see cref="UiKey"/>).
  /// </remarks>
  protected UiNodeBase(UiKey key) {
    Guard.ArgumentNull(key);
    Key = key;
  }

  /// <summary>Stores a validated full node key created from a key string.</summary>
  protected UiNodeBase(string key) : this(UiKey.Create(key, nameof(key))) { }

  /// <summary>Properties contributed by this node and any children.</summary>
  public abstract IEnumerable<Property> Properties { get; }

  /// <summary>Builds the Paint.NET control represented by this node.</summary>
  public abstract ControlInfo BuildControl(PropertyCollection props);
}
