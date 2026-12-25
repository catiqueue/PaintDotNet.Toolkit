using System;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Tabs;

namespace catiqueue.PaintDotNet.Toolkit.Binding;

/// <summary>
/// Leaf node that reads a tab container's selected tab index from its state property on token
/// apply. Render refresh reuses the last token-applied index.
/// </summary>
internal sealed class TabIndexNode : ProviderNode<int> {
  private readonly TabContainerStateHelper _stateHelper;

  /// <summary>Creates a selected-tab-index node backed by the shared tab state helper.</summary>
  public TabIndexNode(string name, TabContainerStateHelper stateHelper) : base(name) {
    ArgumentNullException.ThrowIfNull(stateHelper);
    _stateHelper = stateHelper;
  }

  /// <summary>Reads the validated selected index on token apply and reuses it on render refresh.</summary>
  public override int Evaluate(ProviderRuntime runtime) {
    if (!runtime.IsTokenApply)
      return runtime.GetLeafValue<int>(this);

    var index = _stateHelper.GetSelectedTabIndex(runtime.Properties);
    return runtime.ReuseLeaf(this, index);
  }
}
