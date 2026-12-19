using System;
using catiqueue.PaintDotNet.Toolkit.Binding;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;

namespace catiqueue.PaintDotNet.Toolkit.UI.Builders;

public sealed class UiValueBuilder<TNode, TValue> : UiBuilderBase, IBindSourceProvider<TValue>
  where TNode : IUiValueNode<TValue> {
  private readonly Func<string, string?, TNode> _factory;
  private string? _displayName;

  internal UiValueBuilder(UiBuildContext context, string key, Func<string, string?, TNode> factory)
    : base(context, key) {
    ArgumentNullException.ThrowIfNull(factory);
    _factory = factory;
    // Defer to the node so node-specific value extraction stays in one place.
    BindSource = new NamedBindSource<TValue>(key, new(props =>
      ((IUiValueNode<TValue>)BuildNode()).BindSource.Get(props)));
  }

  public string? DisplayName => _displayName;

  public INamedBindSource<TValue> BindSource { get; }

  public UiValueBuilder<TNode, TValue> Display(string displayName) {
    ArgumentNullException.ThrowIfNull(displayName);
    ThrowIfBuilt();
    _displayName = displayName;
    return this;
  }

  protected override IUiNode CreateNode() => _factory(Key, _displayName);
}
