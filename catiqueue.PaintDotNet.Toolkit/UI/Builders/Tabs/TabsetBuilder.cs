using System;
using System.Collections.Generic;
using catiqueue.PaintDotNet.Toolkit.Binding;
using catiqueue.PaintDotNet.Toolkit.UI;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Tabs;

namespace catiqueue.PaintDotNet.Toolkit.UI.Builders;

/// <summary>
/// Builder for an enum-valued tab set (<see cref="UiPageNode{TEnum}"/>). It accumulates
/// tab page builders, then materializes them together with the container when built.
/// </summary>
public sealed class TabsetBuilder<TEnum> : UiBuilderBase, IBindSourceProvider<TEnum>
  where TEnum : struct, Enum {
  private readonly List<TabPageBuilder> _tabs = new();

  internal TabsetBuilder(UiBuildContext context, UiKey key) : base(context, key) {
    // Resolve through the materialized node so the node remains the authority on value extraction.
    BindSource = new GraphBindSource<TEnum>(new BindName(key.Value), new CompositeNode<TEnum>(key.Value, runtime => {
      var node = GraphBindSource<TEnum>.ResolveNode(((UiPageNode<TEnum>)BuildNode()).BindSource);
      return runtime.Evaluate(node);
    }));
  }

  /// <summary>The enum-valued bind source exposed by this tab set builder.</summary>
  public INamedBindSource<TEnum> BindSource { get; }

  /// <summary>Adds a tab page using the next sequential child index.</summary>
  public TabPageBuilder Page() => PageCore(null);

  /// <summary>Adds a tab page with an explicit validated local key.</summary>
  public TabPageBuilder Page(UiLocalKey localKey) {
    Guard.ArgumentNull(localKey);
    return PageCore(localKey);
  }

  /// <summary>Adds a tab page with a local key string.</summary>
  public TabPageBuilder Page(string localKey)
    => Page(UiLocalKey.Create(localKey, nameof(localKey)));

  /// <summary>Shared tab-page allocation for implicit and explicit local keys.</summary>
  private TabPageBuilder PageCore(UiLocalKey? localKey) {
    var key = AllocateChildKey(localKey);
    var builder = new TabPageBuilder(Context, key);
    _tabs.Add(builder);
    return builder;
  }

  /// <summary>Materializes all tab pages and wraps them in the container node.</summary>
  protected override IUiNode CreateNode() {
    var tabs = _tabs.ConvertAll(tab => (UiTabPageNode)tab.BuildNode()).ToArray();
    return new UiPageNode<TEnum>(Key, tabs);
  }
}
