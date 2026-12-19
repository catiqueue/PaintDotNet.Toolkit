using System;
using System.Collections.Generic;
using System.Linq;
using catiqueue.PaintDotNet.Toolkit.Binding;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Tabs;

namespace catiqueue.PaintDotNet.Toolkit.UI.Builders;

/// <summary>
/// Internal contract shared by the two kinds of tool tabs: source-backed tabs and
/// childless constant tabs. It lets <see cref="ToolSelectBuilder{TResult}"/> collect both
/// in one list and materialize them uniformly.
/// </summary>
internal interface IToolTabBuilder<TResult> : IBindSourceProvider<TResult> {
  UiTabToolNodeBase<TResult> BuildToolNode();
}

/// <summary>
/// Builder for a tool selector: a tab container where each tab is one selectable tool
/// producing a <typeparamref name="TResult"/> value.
/// </summary>
public sealed class ToolSelectBuilder<TResult> : UiBuilderBase, IBindSourceProvider<TResult> {
  private readonly List<IToolTabBuilder<TResult>> _tabs = new();

  internal ToolSelectBuilder(UiBuildContext context, string key) : base(context, key) {
    // Delegate value extraction to the materialized selector node.
    BindSource = new NamedBindSource<TResult>(key, new(props =>
      ((UiToolSelectNode<TResult>)BuildNode()).BindSource.Get(props)));
  }

  public INamedBindSource<TResult> BindSource { get; }

  /// <summary>
  /// Adds a source-backed tool tab with child controls. The eventual result is supplied
  /// by calling <c>Value(...)</c> (or one of the arity-generated overloads) on the returned builder.
  /// </summary>
  public ToolTabBuilder<TResult> Tool(string? localKey = null) {
    var key = AllocateChildKey(localKey);
    var builder = new ToolTabBuilder<TResult>(Context, key);
    _tabs.Add(builder);
    return builder;
  }

  /// <summary>Adds a childless constant tool tab using the next sequential child key.</summary>
  public ConstantToolBuilder<TResult> ConstantTool(TResult constant) {
    var key = AllocateChildKey(null);
    var builder = new ConstantToolBuilder<TResult>(Context, key, constant);
    _tabs.Add(builder);
    return builder;
  }

  /// <summary>Adds a childless constant tool tab with an explicit local key.</summary>
  public ConstantToolBuilder<TResult> ConstantTool(string localKey, TResult constant) {
    var key = AllocateChildKey(localKey);
    var builder = new ConstantToolBuilder<TResult>(Context, key, constant);
    _tabs.Add(builder);
    return builder;
  }

  /// <summary>Materializes every tool tab and wraps them in the selector node.</summary>
  protected override IUiNode CreateNode() {
    var tabs = _tabs.Select(tab => tab.BuildToolNode()).ToArray();
    return new UiToolSelectNode<TResult>(Key, tabs);
  }
}
