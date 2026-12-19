using System;
using System.Globalization;

using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;

namespace catiqueue.PaintDotNet.Toolkit.UI.Builders;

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
