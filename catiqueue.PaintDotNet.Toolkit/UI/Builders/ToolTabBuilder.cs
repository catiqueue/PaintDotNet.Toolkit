using System;
using catiqueue.PaintDotNet.Toolkit.Binding;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Tabs;

namespace catiqueue.PaintDotNet.Toolkit.UI.Builders;

public sealed partial class ToolTabBuilder<TResult> : UiContainerBuilder, IBindSourceProvider<TResult>, IToolTabBuilder<TResult> {
  private string? _displayName;
  private IBindSourceProvider<TResult>? _source;

  internal ToolTabBuilder(UiBuildContext context, string key) : base(context, key) { }

  public string? DisplayName => _displayName;

  public INamedBindSource<TResult> BindSource
    => _source?.BindSource
      ?? throw new InvalidOperationException(
        $"Tool tab '{Key}' has no value source. Call Value(...) before using it.");

  public ToolTabBuilder<TResult> Display(string displayName) {
    ArgumentNullException.ThrowIfNull(displayName);
    ThrowIfBuilt();
    _displayName = displayName;
    return this;
  }

  internal ToolTabBuilder<TResult> ApplySource(IBindSourceProvider<TResult> source) {
    ArgumentNullException.ThrowIfNull(source);
    ThrowIfBuilt();
    _source = source;
    return this;
  }

  protected override IUiNode CreateNode() {
    if (_source is null)
      throw new InvalidOperationException(
        $"Tool tab '{Key}' has no value source. Call Value(...) before building the UI.");
    return new UiTabToolNode<TResult>(Key, _displayName, _source, BuildChildren());
  }

  UiTabToolNodeBase<TResult> IToolTabBuilder<TResult>.BuildToolNode()
    => (UiTabToolNodeBase<TResult>)BuildNode();
}
