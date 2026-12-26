using System.Collections.Generic;
using System.Linq;
using catiqueue.PaintDotNet.Toolkit.Binding;
using catiqueue.PaintDotNet.Toolkit.UI;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Tabs;

namespace catiqueue.PaintDotNet.Toolkit.UI.Builders;

/// <summary>
/// Builder for a tool selector: a tab container where each tab is one selectable tool
/// producing a <typeparamref name="TResult"/> value.
/// </summary>
public sealed class ToolSelectBuilder<TResult> : UiBuilderBase, IBindSourceProvider<TResult> {
  private readonly List<IToolTabBuilder<TResult>> _tabs = new();

  internal ToolSelectBuilder(UiBuildContext context, UiKey key) : base(context, key) {
    // Delegate value extraction to the materialized selector node.
    BindSource = new GraphBindSource<TResult>(new BindName(key.Value), new CompositeNode<TResult>(key.Value, runtime => {
      var node = GraphBindSource<TResult>.ResolveNode(((UiToolSelectNode<TResult>)BuildNode()).BindSource);
      return runtime.Evaluate(node);
    }));
  }

  /// <summary>The result-valued bind source exposed by this tool selector builder.</summary>
  public INamedBindSource<TResult> BindSource { get; }

  /// <summary>
  /// Adds a source-backed tool tab with child controls using the next sequential child key.
  /// The eventual result is supplied by calling <c>Value(...)</c> on the returned builder.
  /// </summary>
  public ToolTabBuilder<TResult> Tool() => ToolCore(null);

  /// <summary>Adds a source-backed tool tab with an explicit validated local key.</summary>
  public ToolTabBuilder<TResult> Tool(UiLocalKey localKey) {
    Guard.ArgumentNull(localKey);
    return ToolCore(localKey);
  }

  /// <summary>Adds a source-backed tool tab with a local key string.</summary>
  public ToolTabBuilder<TResult> Tool(string localKey)
    => Tool(UiLocalKey.Create(localKey, nameof(localKey)));

  /// <summary>Shared tool-tab allocation for implicit and explicit local keys.</summary>
  private ToolTabBuilder<TResult> ToolCore(UiLocalKey? localKey) {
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

  /// <summary>Adds a childless constant tool tab with an explicit validated local key.</summary>
  public ConstantToolBuilder<TResult> ConstantTool(UiLocalKey localKey, TResult constant) {
    Guard.ArgumentNull(localKey);
    var key = AllocateChildKey(localKey);
    var builder = new ConstantToolBuilder<TResult>(Context, key, constant);
    _tabs.Add(builder);
    return builder;
  }

  /// <summary>Adds a childless constant tool tab with a local key string.</summary>
  public ConstantToolBuilder<TResult> ConstantTool(string localKey, TResult constant)
    => ConstantTool(UiLocalKey.Create(localKey, nameof(localKey)), constant);

  /// <summary>Materializes every tool tab and wraps them in the selector node.</summary>
  protected override IUiNode CreateNode() {
    var tabs = _tabs.Select(tab => tab.BuildToolNode()).ToArray();
    return new UiToolSelectNode<TResult>(Key, tabs);
  }
}
