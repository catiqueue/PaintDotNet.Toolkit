using System;
using catiqueue.PaintDotNet.Toolkit.Binding;
using catiqueue.PaintDotNet.Toolkit.UI;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Tabs;

namespace catiqueue.PaintDotNet.Toolkit.UI.Builders;

/// <summary>
/// Builder for a source-backed tool tab. Unlike a constant tool tab, this builder can
/// hold child controls and requires a value source before it can be built. The partial
/// declaration is completed by arity-generated <c>Value</c> overloads that combine
/// multiple child bind sources into one result.
/// </summary>
public sealed partial class ToolTabBuilder<TResult> : UiContainerBuilder, IBindSourceProvider<TResult>, IToolTabBuilder<TResult> {
  private string? _displayName;
  private IBindSourceProvider<TResult>? _source;

  internal ToolTabBuilder(UiBuildContext context, UiKey key) : base(context, key) { }

  /// <summary>The tab label configured via <see cref="Display"/>.</summary>
  public string? DisplayName => _displayName;

  /// <summary>
  /// The configured value source, or an exception if <c>Value(...)</c> has not been called.
  /// </summary>
  public INamedBindSource<TResult> BindSource
    => _source?.BindSource
      ?? throw new InvalidOperationException(
        $"Tool tab '{Key}' has no value source. Call Value(...) before using it.");

  /// <summary>Sets the text shown on the tool tab.</summary>
  public ToolTabBuilder<TResult> Display(string displayName) {
    ArgumentNullException.ThrowIfNull(displayName);
    ThrowIfBuilt();
    if (_displayName is not null)
      throw new InvalidOperationException(
        $"UI builder '{Key}' display name has already been configured.");
    _displayName = displayName;
    return this;
  }

  /// <summary>
  /// Stores the source produced by the generated <c>Value(...)</c> overloads. The source is
  /// kept as a provider so it can be resolved lazily when values are read.
  /// </summary>
  /// <exception cref="InvalidOperationException">
  /// A value source was already assigned to this tool tab; sources are never overwritten.
  /// </exception>
  internal ToolTabBuilder<TResult> ApplySource(IBindSourceProvider<TResult> source) {
    ArgumentNullException.ThrowIfNull(source);
    ThrowIfBuilt();
    if (_source is not null) {
      throw new InvalidOperationException(
        $"Tool tab '{Key}' already has a value source. Value(...) can only be called once.");
    }
    _source = source;
    return this;
  }

  /// <summary>Materializes the tool tab node, failing if no value source was configured.</summary>
  protected override IUiNode CreateNode() {
    if (_source is null)
      throw new InvalidOperationException(
        $"Tool tab '{Key}' has no value source. Call Value(...) before building the UI.");
    return new UiTabToolNode<TResult>(Key, _displayName, _source, BuildChildren());
  }

  UiTabToolNodeBase<TResult> IToolTabBuilder<TResult>.BuildToolNode()
    => (UiTabToolNodeBase<TResult>)BuildNode();
}
