using catiqueue.PaintDotNet.Toolkit.UI;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;

/// <summary>
/// A node in the declarative UI tree. Nodes are immutable after construction and only
/// carry data: their key, their properties, and enough information to build their control.
/// </summary>
public interface IUiNode : IControlBuilder, IPropertyProvider {
  /// <summary>Unique, dot-separated validated key identifying this node within the UI tree.</summary>
  public UiKey Key { get; }
}
