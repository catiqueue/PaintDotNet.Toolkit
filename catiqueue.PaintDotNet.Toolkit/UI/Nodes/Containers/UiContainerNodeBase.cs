using System;
using System.Collections.Generic;
using System.Linq;
using catiqueue.PaintDotNet.Toolkit.UI;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes;

/// <summary>
/// Base for nodes that contain child nodes. Children are materialized at construction time
/// so the node tree is immutable, and their properties/controls are aggregated recursively.
/// </summary>
public abstract class UiContainerNodeBase : UiNodeBase, IUiNodeWithChildren {
  private readonly IUiNode[] _nodes;

  /// <summary>The immutable list of child nodes passed to the constructor.</summary>
  protected IReadOnlyList<IUiNode> ChildNodes => _nodes;

  /// <summary>Exposes the direct children to the internal tree validator.</summary>
  IReadOnlyList<IUiNode> IUiNodeWithChildren.ChildNodes => _nodes;

  /// <summary>Creates a container node with its key and optional immutable child nodes.</summary>
  protected UiContainerNodeBase(UiKey key, IEnumerable<IUiNode>? nodes = null) : base(key) {
    if (nodes is null) {
      _nodes = [];
      return;
    }

    var materialized = nodes.ToArray();
    foreach (var node in materialized)
      ArgumentNullException.ThrowIfNull(node);
    _nodes = materialized;
  }

  /// <summary>Creates a container node with a full key string and optional child nodes.</summary>
  protected UiContainerNodeBase(string key, IEnumerable<IUiNode>? nodes = null)
    : this(UiKey.Create(key, nameof(key)), nodes) { }

  /// <summary>All properties from all children, in display order.</summary>
  public override IEnumerable<Property> Properties => _nodes.SelectMany(n => n.Properties);
}
