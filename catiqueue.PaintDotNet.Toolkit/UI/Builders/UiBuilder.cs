using System;
using System.Collections.Generic;
using System.Globalization;

using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;

namespace catiqueue.PaintDotNet.Toolkit.UI.Builders;

/// <summary>
/// Tracks every key allocated in a UI builder tree so duplicate keys are rejected
/// immediately rather than resulting in ambiguous property names later.
/// </summary>
internal sealed class UiBuildContext {
  private readonly HashSet<string> _keys = new(StringComparer.Ordinal);

  /// <summary>Registers a new key, throwing if it has already been used in this tree.</summary>
  public void Register(string key) {
    if (!_keys.Add(key))
      throw new InvalidOperationException(
        $"Duplicate UI node key '{key}'. Every node key in the UI tree must be unique.");
  }
}

/// <summary>
/// Shared base for every UI builder. Builders are the mutable construction layer: they own
/// keys, display names, children, and sources while building, then produce an immutable
/// <see cref="IUiNode"/> exactly once through <see cref="BuildNode"/>.
/// </summary>
public abstract class UiBuilderBase {
  private readonly UiBuildContext _context;
  private int _childCount;
  private IUiNode? _builtNode;

  internal UiBuildContext Context => _context;

  /// <summary>The full dot-separated key assigned to this builder's node.</summary>
  public string Key { get; }

  internal UiBuilderBase(UiBuildContext context, string key) {
    ArgumentNullException.ThrowIfNull(context);
    Key = ValidateKey(key);
    _context = context;
  }

  /// <summary>
  /// Allocates a child key. Without an explicit local key, the child index (0, 1, 2...)
  /// is appended to the parent key. With one, the validated local key is appended instead.
  /// The allocated key is registered globally to catch duplicates.
  /// </summary>
  protected string AllocateChildKey(string? localKey) {
    ThrowIfBuilt();
    string segment;
    if (localKey is null) {
      segment = _childCount.ToString(CultureInfo.InvariantCulture);
    } else {
      ValidateLocalKey(localKey);
      segment = localKey;
    }

    _childCount++;
    var childKey = $"{Key}.{segment}";
    _context.Register(childKey);
    return childKey;
  }

  /// <summary>Materializes the node once and caches it; later calls return the same node.</summary>
  internal IUiNode BuildNode() => _builtNode ??= CreateNode();

  /// <summary>Creates the immutable node using all state accumulated by this builder.</summary>
  protected abstract IUiNode CreateNode();

  /// <summary>Rejects mutations or child additions after the node has been materialized.</summary>
  protected void ThrowIfBuilt() {
    if (_builtNode is not null)
      throw new InvalidOperationException($"UI builder '{Key}' has already been materialized.");
  }

  /// <summary>Validates a full node key (non-empty, non-whitespace).</summary>
  internal static string ValidateKey(string key) {
    if (string.IsNullOrWhiteSpace(key))
      throw new ArgumentException("A UI node key cannot be null, empty, or whitespace.", nameof(key));
    return key;
  }

  /// <summary>
  /// A local key contributes one path segment, so it must be non-empty and cannot itself
  /// contain dots (which would create ambiguous key paths).
  /// </summary>
  private static void ValidateLocalKey(string localKey) {
    if (string.IsNullOrWhiteSpace(localKey))
      throw new ArgumentException("A local key cannot be null, empty, or whitespace.", nameof(localKey));
    if (localKey.Contains('.'))
      throw new ArgumentException($"A local key cannot contain '.': '{localKey}'.", nameof(localKey));
  }
}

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
