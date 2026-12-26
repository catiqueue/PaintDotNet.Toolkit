using catiqueue.PaintDotNet.Toolkit.Binding;
using catiqueue.PaintDotNet.Toolkit.UI;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Tabs;

/// <summary>
/// Common base for tool tabs that produce a result value. A tool tab is a tab page with
/// an associated <see cref="BindSource"/>; concrete variants either read that value from
/// child properties or return a fixed constant.
/// </summary>
public abstract class UiTabToolNodeBase<TResult> : UiTabPageNode, IBindSourceProvider<TResult> {
  /// <summary>The source used to read this tool tab's selected result value.</summary>
  public abstract INamedBindSource<TResult> BindSource { get; }

  /// <summary>Creates a tool tab base with its key, optional display name, and child nodes.</summary>
  protected UiTabToolNodeBase(UiKey key, string? displayName, params IUiNode[] nodes)
    : base(key, displayName, nodes) { }

  /// <summary>Creates a tool tab base with a full key string, optional display name, and child nodes.</summary>
  protected UiTabToolNodeBase(string key, string? displayName, params IUiNode[] nodes)
    : this(UiKey.Create(key, nameof(key)), displayName, nodes) { }
}
