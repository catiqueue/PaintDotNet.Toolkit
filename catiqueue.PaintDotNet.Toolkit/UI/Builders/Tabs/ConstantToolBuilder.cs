using System;
using catiqueue.PaintDotNet.Toolkit.Binding;
using catiqueue.PaintDotNet.Toolkit.UI;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Tabs;

namespace catiqueue.PaintDotNet.Toolkit.UI.Builders;

/// <summary>
/// Builder for a constant tool tab: a tab with no children that always maps to the same
/// result value. Display names are stored here and passed to the immutable node only when
/// the UI is finally materialized.
/// </summary>
public sealed class ConstantToolBuilder<TResult> : UiBuilderBase, IBindSourceProvider<TResult>, IToolTabBuilder<TResult> {
  private readonly TResult _constant;
  private readonly INamedBindSource<TResult> _source;
  private string? _displayName;

  internal ConstantToolBuilder(UiBuildContext context, UiKey key, TResult constant) : base(context, key) {
    _constant = constant;
    // The source is available immediately because constants do not depend on properties.
    _source = new GraphBindSource<TResult>(new BindName(key.Value), new GetterNode<TResult>(key.Value, () => _constant));
  }

  /// <summary>The tab label configured via <see cref="Display"/>.</summary>
  public string? DisplayName => _displayName;

  /// <summary>The constant bind source exposed by this tool tab.</summary>
  public INamedBindSource<TResult> BindSource => _source;

  /// <summary>Sets the text shown on the tool tab.</summary>
  public ConstantToolBuilder<TResult> Display(string displayName) {
    ArgumentNullException.ThrowIfNull(displayName);
    ThrowIfBuilt();
    if (_displayName is not null)
      throw new InvalidOperationException(
        $"UI builder '{Key}' display name has already been configured.");
    _displayName = displayName;
    return this;
  }

  /// <summary>Materializes the childless constant tool tab node.</summary>
  protected override IUiNode CreateNode() => new UiConstantTabToolNode<TResult>(Key, _displayName, _constant);

  UiTabToolNodeBase<TResult> IToolTabBuilder<TResult>.BuildToolNode()
    => (UiTabToolNodeBase<TResult>)BuildNode();
}
