using System;
using System.Collections.Generic;
using catiqueue.PaintDotNet.Toolkit.Binding;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Tabs;

namespace catiqueue.PaintDotNet.Toolkit.UI.Builders;

public sealed class TabsetBuilder<TEnum> : UiBuilderBase, IBindSourceProvider<TEnum>
  where TEnum : struct, Enum {
  private readonly List<TabPageBuilder> _tabs = new();

  internal TabsetBuilder(UiBuildContext context, string key) : base(context, key) {
    BindSource = new NamedBindSource<TEnum>(key, new(props =>
      ((UiPageNode<TEnum>)BuildNode()).BindSource.Get(props)));
  }

  public INamedBindSource<TEnum> BindSource { get; }

  public TabPageBuilder Page(string? localKey = null) {
    var key = AllocateChildKey(localKey);
    var builder = new TabPageBuilder(Context, key);
    _tabs.Add(builder);
    return builder;
  }

  protected override IUiNode CreateNode() {
    var tabs = _tabs.ConvertAll(tab => (UiTabPageNode)tab.BuildNode()).ToArray();
    return new UiPageNode<TEnum>(Key, tabs);
  }
}
