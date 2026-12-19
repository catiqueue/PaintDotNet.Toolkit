using System;
using catiqueue.PaintDotNet.Toolkit.Binding;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Tabs;

/// <summary>
/// A tool tab whose result is derived from its child UI properties through a source.
/// It can contain any child nodes, including the value nodes that the source reads.
/// </summary>
public sealed class UiTabToolNode<TResult> : UiTabToolNodeBase<TResult> {
  public override INamedBindSource<TResult> BindSource { get; }

  public UiTabToolNode(string key, string? displayName, IBindSourceProvider<TResult> source, params IUiNode[] nodes)
    : base(key, displayName, nodes) {
    ArgumentNullException.ThrowIfNull(source);
    BindSource = source.BindSource;
  }
}
