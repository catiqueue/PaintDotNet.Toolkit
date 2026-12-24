using System.Collections.Generic;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;

/// <summary>
/// Internal view of a node's direct children used by tree validation. Only built-in
/// container and tab-container nodes implement this; leaf nodes and custom nodes without
/// child storage are validated as leaves.
/// </summary>
internal interface IUiNodeWithChildren {
  /// <summary>The direct child nodes in display order.</summary>
  IReadOnlyList<IUiNode> ChildNodes { get; }
}
