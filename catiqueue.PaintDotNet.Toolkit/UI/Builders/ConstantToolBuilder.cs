using System;
using catiqueue.PaintDotNet.Toolkit.Binding;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Tabs;

namespace catiqueue.PaintDotNet.Toolkit.UI.Builders;

public sealed class ConstantToolBuilder<TResult> : UiBuilderBase, IBindSourceProvider<TResult>, IToolTabBuilder<TResult> {
  private readonly TResult _constant;
  private readonly NamedBindSource<TResult> _source;
  private string? _displayName;

  internal ConstantToolBuilder(UiBuildContext context, string key, TResult constant) : base(context, key) {
    _constant = constant;
    _source = new NamedBindSource<TResult>(key, new(() => _constant));
  }

  public string? DisplayName => _displayName;

  public INamedBindSource<TResult> BindSource => _source;

  public ConstantToolBuilder<TResult> Display(string displayName) {
    ArgumentNullException.ThrowIfNull(displayName);
    ThrowIfBuilt();
    _displayName = displayName;
    return this;
  }

  protected override IUiNode CreateNode() => new UiConstantTabToolNode<TResult>(Key, _displayName, _constant);

  UiTabToolNodeBase<TResult> IToolTabBuilder<TResult>.BuildToolNode()
    => (UiTabToolNodeBase<TResult>)BuildNode();
}
