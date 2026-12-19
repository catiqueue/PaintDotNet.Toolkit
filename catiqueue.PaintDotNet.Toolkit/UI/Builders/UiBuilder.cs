using System;

using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;

namespace catiqueue.PaintDotNet.Toolkit.UI.Builders;

/// <summary>
/// Entry point for building a UI tree. It creates the single root builder (panel, tab set,
/// or tool selector) and exposes the materialized root node once the builder is complete.
/// </summary>
public sealed class UiBuilder {
  private readonly UiBuildContext _context = new();
  private UiBuilderBase? _rootBuilder;

  /// <summary>Creates a panel as the root node. Panels are only allowed at the root.</summary>
  public PanelBuilder Panel(string key = "Root") {
    EnsureRootNotCreated();
    UiBuilderBase.ValidateKey(key);
    _context.Register(key);
    var builder = new PanelBuilder(_context, key);
    _rootBuilder = builder;
    return builder;
  }

  /// <summary>Creates an enum-valued tab set as the root node.</summary>
  public TabsetBuilder<TEnum> Tabset<TEnum>(string key = "Root") where TEnum : struct, Enum {
    EnsureRootNotCreated();
    UiBuilderBase.ValidateKey(key);
    _context.Register(key);
    var builder = new TabsetBuilder<TEnum>(_context, key);
    _rootBuilder = builder;
    return builder;
  }

  /// <summary>Creates a tool selector as the root node.</summary>
  public ToolSelectBuilder<TResult> ToolSelect<TResult>(string key = "Root") {
    EnsureRootNotCreated();
    UiBuilderBase.ValidateKey(key);
    _context.Register(key);
    var builder = new ToolSelectBuilder<TResult>(_context, key);
    _rootBuilder = builder;
    return builder;
  }

  /// <summary>Materializes and returns the root UI node; fails if no root was created.</summary>
  internal IUiNode RootNode
    => (_rootBuilder ?? throw new InvalidOperationException("No root UI node has been created. Call Panel(...) or Tabset(...) first."))
      .BuildNode();

  /// <summary>Guards against creating two roots in one <see cref="UiBuilder"/>.</summary>
  private void EnsureRootNotCreated() {
    if (_rootBuilder is not null)
      throw new InvalidOperationException("A root UI node has already been created for this builder.");
  }
}
