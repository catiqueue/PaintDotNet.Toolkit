using System;
using catiqueue.PaintDotNet.Toolkit.Binding;
using catiqueue.PaintDotNet.Toolkit.UI;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Tabs;

/// <summary>
/// A tool tab whose result is derived from its child UI properties through a source.
/// It can contain any child nodes, including the value nodes that the source reads.
/// </summary>
public sealed class UiTabToolNode<TResult> : UiTabToolNodeBase<TResult> {
  /// <summary>The source-derived bind source exposed by this tool tab.</summary>
  public override INamedBindSource<TResult> BindSource { get; }

  /// <summary>Creates a source-backed tool tab with optional display name, source, and child nodes.</summary>
  public UiTabToolNode(UiKey key, string? displayName, IBindSourceProvider<TResult> source, params IUiNode[] nodes)
    : base(key, displayName, nodes) {
    ArgumentNullException.ThrowIfNull(source);
    BindSource = source.BindSource;
  }

  /// <summary>Creates a source-backed tool tab using a full key string.</summary>
  public UiTabToolNode(string key, string? displayName, IBindSourceProvider<TResult> source, params IUiNode[] nodes)
    : this(UiKey.Create(key, nameof(key)), displayName, source, nodes) { }
}
