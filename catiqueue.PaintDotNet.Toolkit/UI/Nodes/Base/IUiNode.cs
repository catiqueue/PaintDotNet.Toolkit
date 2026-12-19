namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;

/// <summary>
/// A node in the declarative UI tree. Nodes are immutable after construction and only
/// carry data: their key, their properties, and enough information to build their control.
/// </summary>
public interface IUiNode : IControlBuilder, IPropertyProvider {
  /// <summary>Unique, dot-separated key identifying this node within the UI tree.</summary>
  public string Key { get; }
}
