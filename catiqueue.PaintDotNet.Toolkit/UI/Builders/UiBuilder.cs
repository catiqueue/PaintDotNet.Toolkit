using System;

using catiqueue.PaintDotNet.Toolkit.UI;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;

namespace catiqueue.PaintDotNet.Toolkit.UI.Builders;

/// <summary>
/// Entry point for building a UI tree. It creates the single root builder (panel, tab set,
/// or tool selector) and exposes the materialized root node once the builder is complete.
/// </summary>
/// <remarks>
/// <para>
/// Keys become Paint.NET property names for the current compiled UI and identify nodes in
/// diagnostics. They are runtime identifiers, not a persisted schema or cross-version
/// compatibility contract. Builders normally allocate keys implicitly from the hierarchy and
/// child positions, so inserting, removing, or reordering controls changes implicit positional
/// keys. Explicit local keys are optional readable naming overrides. Implicit suffixes count all
/// siblings, including explicit-key siblings.
/// </para>
/// <para>
/// The root key follows the same dot-free rule as a local key, so it must be non-empty,
/// non-whitespace, and cannot contain <c>.</c>.
/// </para>
/// </remarks>
public sealed class UiBuilder {
  private readonly UiBuildContext _context = new();
  private UiBuilderBase? _rootBuilder;

  /// <summary>Creates a panel with the default <c>Root</c> key. Panels are only allowed at the root.</summary>
  public PanelBuilder Panel() => Panel(UiLocalKey.Root);

  /// <summary>Creates a panel as the root node using a validated dot-free root key.</summary>
  public PanelBuilder Panel(UiLocalKey rootKey) {
    Guard.ArgumentNull(rootKey);
    EnsureRootNotCreated();
    var key = new UiKey(rootKey.Value);
    _context.Register(key);
    var builder = new PanelBuilder(_context, key);
    _rootBuilder = builder;
    return builder;
  }

  /// <summary>Creates a panel as the root node using a dot-free root key string.</summary>
  public PanelBuilder Panel(string rootKey)
    => Panel(UiLocalKey.Create(rootKey, nameof(rootKey)));

  /// <summary>Creates an enum-valued tab set with the default <c>Root</c> key.</summary>
  public TabsetBuilder<TEnum> Tabset<TEnum>() where TEnum : struct, Enum => Tabset<TEnum>(UiLocalKey.Root);

  /// <summary>Creates an enum-valued tab set as the root node using a validated dot-free root key.</summary>
  public TabsetBuilder<TEnum> Tabset<TEnum>(UiLocalKey rootKey) where TEnum : struct, Enum {
    Guard.ArgumentNull(rootKey);
    EnsureRootNotCreated();
    var key = new UiKey(rootKey.Value);
    _context.Register(key);
    var builder = new TabsetBuilder<TEnum>(_context, key);
    _rootBuilder = builder;
    return builder;
  }

  /// <summary>Creates an enum-valued tab set as the root node using a dot-free root key string.</summary>
  public TabsetBuilder<TEnum> Tabset<TEnum>(string rootKey) where TEnum : struct, Enum
    => Tabset<TEnum>(UiLocalKey.Create(rootKey, nameof(rootKey)));

  /// <summary>Creates a tool selector with the default <c>Root</c> key.</summary>
  public ToolSelectBuilder<TResult> ToolSelect<TResult>() => ToolSelect<TResult>(UiLocalKey.Root);

  /// <summary>Creates a tool selector as the root node using a validated dot-free root key.</summary>
  public ToolSelectBuilder<TResult> ToolSelect<TResult>(UiLocalKey rootKey) {
    Guard.ArgumentNull(rootKey);
    EnsureRootNotCreated();
    var key = new UiKey(rootKey.Value);
    _context.Register(key);
    var builder = new ToolSelectBuilder<TResult>(_context, key);
    _rootBuilder = builder;
    return builder;
  }

  /// <summary>Creates a tool selector as the root node using a dot-free root key string.</summary>
  public ToolSelectBuilder<TResult> ToolSelect<TResult>(string rootKey)
    => ToolSelect<TResult>(UiLocalKey.Create(rootKey, nameof(rootKey)));

  /// <summary>
  /// Materializes and returns the root UI node; fails if no root was created. Repeated access
  /// returns the same immutable node.
  /// </summary>
  public IUiNode RootNode
    => (_rootBuilder ?? throw new InvalidOperationException("No root UI node has been created. Call Panel(...), Tabset(...), or ToolSelect(...) first."))
      .BuildNode();

  /// <summary>
  /// Builds and returns the root UI node. This is an alias for <see cref="RootNode"/> for
  /// testing, diagnostics, and non-plugin consumers.
  /// </summary>
  public IUiNode Build() => RootNode;

  /// <summary>Guards against creating two roots in one <see cref="UiBuilder"/>.</summary>
  private void EnsureRootNotCreated() {
    if (_rootBuilder is not null)
      throw new InvalidOperationException("A root UI node has already been created for this builder.");
  }
}
