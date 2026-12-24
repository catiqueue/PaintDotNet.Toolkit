using System;

using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;

namespace catiqueue.PaintDotNet.Toolkit.UI.Builders;

/// <summary>
/// Entry point for building a UI tree. It creates the single root builder (panel, tab set,
/// or tool selector) and exposes the materialized root node once the builder is complete.
/// </summary>
/// <remarks>
/// <para>
/// Keys become Paint.NET property names and therefore define the configuration
/// token/serialization schema of the effect. Builders normally allocate keys implicitly
/// from the hierarchy and child positions, so inserting, removing, or reordering controls
/// can change implicit positional keys. Explicit local keys are optional overrides when a
/// specific key is desired. Implicit suffixes count all siblings, including explicit-key
/// siblings.
/// </para>
/// <para>
/// The root key follows the same dot-free rule as a local key, so it must be non-empty,
/// non-whitespace, and cannot contain <c>.</c>.
/// </para>
/// </remarks>
public sealed class UiBuilder {
  private readonly UiBuildContext _context = new();
  private UiBuilderBase? _rootBuilder;

  /// <summary>Creates a panel as the root node. Panels are only allowed at the root.</summary>
  /// <param name="key">
  /// The root key. It must be non-empty, non-whitespace, and dot-free, matching the local-key
  /// rule. Use a stable root key because it prefixes every property name.
  /// </param>
  public PanelBuilder Panel(string key = "Root") {
    EnsureRootNotCreated();
    UiBuilderBase.ValidateRootKey(key);
    _context.Register(key);
    var builder = new PanelBuilder(_context, key);
    _rootBuilder = builder;
    return builder;
  }

  /// <summary>Creates an enum-valued tab set as the root node.</summary>
  /// <param name="key">
  /// The root key. It must be non-empty, non-whitespace, and dot-free, matching the local-key
  /// rule. Use a stable root key because it prefixes every property name.
  /// </param>
  public TabsetBuilder<TEnum> Tabset<TEnum>(string key = "Root") where TEnum : struct, Enum {
    EnsureRootNotCreated();
    UiBuilderBase.ValidateRootKey(key);
    _context.Register(key);
    var builder = new TabsetBuilder<TEnum>(_context, key);
    _rootBuilder = builder;
    return builder;
  }

  /// <summary>Creates a tool selector as the root node.</summary>
  /// <param name="key">
  /// The root key. It must be non-empty, non-whitespace, and dot-free, matching the local-key
  /// rule. Use a stable root key because it prefixes every property name.
  /// </param>
  public ToolSelectBuilder<TResult> ToolSelect<TResult>(string key = "Root") {
    EnsureRootNotCreated();
    UiBuilderBase.ValidateRootKey(key);
    _context.Register(key);
    var builder = new ToolSelectBuilder<TResult>(_context, key);
    _rootBuilder = builder;
    return builder;
  }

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
