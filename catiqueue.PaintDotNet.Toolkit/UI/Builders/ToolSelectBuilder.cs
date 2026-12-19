using System;
using System.Collections.Generic;
using System.Linq;
using catiqueue.PaintDotNet.Toolkit.Binding;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Tabs;

namespace catiqueue.PaintDotNet.Toolkit.UI.Builders;

internal interface IToolTabBuilder<TResult> : IBindSourceProvider<TResult> {
  UiTabToolNodeBase<TResult> BuildToolNode();
}

public sealed class ToolSelectBuilder<TResult> : UiBuilderBase, IBindSourceProvider<TResult> {
  private readonly List<IToolTabBuilder<TResult>> _tabs = new();

  internal ToolSelectBuilder(UiBuildContext context, string key) : base(context, key) {
    BindSource = new NamedBindSource<TResult>(key, new(props =>
      ((UiToolSelectNode<TResult>)BuildNode()).BindSource.Get(props)));
  }

  public INamedBindSource<TResult> BindSource { get; }

  public ToolTabBuilder<TResult> Tool(string? localKey = null) {
    var key = AllocateChildKey(localKey);
    var builder = new ToolTabBuilder<TResult>(Context, key);
    _tabs.Add(builder);
    return builder;
  }

  public ConstantToolBuilder<TResult> ConstantTool(TResult constant) {
    var key = AllocateChildKey(null);
    var builder = new ConstantToolBuilder<TResult>(Context, key, constant);
    _tabs.Add(builder);
    return builder;
  }

  public ConstantToolBuilder<TResult> ConstantTool(string localKey, TResult constant) {
    var key = AllocateChildKey(localKey);
    var builder = new ConstantToolBuilder<TResult>(Context, key, constant);
    _tabs.Add(builder);
    return builder;
  }

  protected override IUiNode CreateNode() {
    var tabs = _tabs.Select(tab => tab.BuildToolNode()).ToArray();
    return new UiToolSelectNode<TResult>(Key, tabs);
  }
}
