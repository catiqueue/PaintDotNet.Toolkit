using System;
using System.Globalization;

using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;

namespace catiqueue.PaintDotNet.Toolkit.UI.Builders;

/// <summary>
/// Shared base for every UI builder. Builders are the mutable construction layer: they own
/// keys, display names, children, and sources while building, then produce an immutable
/// <see cref="IUiNode"/> exactly once through <see cref="BuildNode"/>.
/// </summary>
/// <remarks>
/// <para>
/// Keys become Paint.NET property names and therefore define the configuration
/// token/serialization schema of the effect. Builders normally allocate keys implicitly
/// from the hierarchy and child positions so plugin authors do not need to write keys.
/// Because implicit keys depend on child order, inserting, removing, or reordering controls
/// can change the persisted schema. Explicit local keys are optional overrides when a
/// specific key is desired.
/// </para>
/// <para>
/// Implicit child keys use the child's zero-based position among all children of the same
/// parent, including siblings that were given explicit keys. An explicit-key sibling still
/// consumes its position: after <c>root.Int("Seed", ...)</c> at position 0, the next
/// implicit child is keyed <c>Root.1</c>, not <c>Root.0</c>.
/// </para>
/// </remarks>
public abstract class UiBuilderBase {
  private UiBuildContext? _context;
  private int _childCount;
  private IUiNode? _builtNode;

  internal UiBuildContext Context
    => _context
      ?? throw new InvalidOperationException(
        $"UI builder '{Key}' is not attached to a build context. Add custom builders through a container's AddBuilder(...) before allocating children.");

  /// <summary>The full dot-separated key assigned to this builder's node.</summary>
  public string Key { get; }

  /// <summary>
  /// Creates a custom builder with the supplied full key. Custom builders must be added
  /// through a container's <c>AddBuilder(...)</c> hook, which attaches the parent build
  /// context so child allocation and duplicate checks use the shared tree context.
  /// </summary>
  protected UiBuilderBase(string key) {
    Key = ValidateKey(key);
  }

  internal UiBuilderBase(UiBuildContext context, string key) : this(key) {
    ArgumentNullException.ThrowIfNull(context);
    _context = context;
  }

  /// <summary>
  /// Attaches a custom builder to the parent container's build context. Called by
  /// <c>UiContainerBuilder.AddBuilder</c> before the builder is exposed to callers.
  /// </summary>
  internal void AttachContext(UiBuildContext context) {
    ArgumentNullException.ThrowIfNull(context);
    ThrowIfBuilt();
    if (_context is not null && !ReferenceEquals(_context, context)) {
      throw new InvalidOperationException(
        $"UI builder '{Key}' is already attached to a different build context.");
    }
    _context = context;
  }

  /// <summary>
  /// Allocates a child key. Without an explicit local key, the child's zero-based position
  /// among all children of this builder (including siblings with explicit keys) is appended
  /// to the parent key. With one, the validated local key is appended instead. Every call
  /// advances the position counter, so an explicit-key sibling still consumes its position
  /// and later implicit siblings skip that index. The allocated key is registered globally
  /// to catch duplicates.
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
    Context.Register(childKey);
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

  /// <summary>
  /// Validates a full node key shared by builders and raw nodes. A full key is a
  /// dot-separated path whose segments must be non-empty, non-whitespace, and dot-free;
  /// leading, trailing, repeated, or whitespace-only segments are rejected.
  /// </summary>
  internal static string ValidateKey(string key) {
    if (string.IsNullOrWhiteSpace(key))
      throw new ArgumentException("A UI node key cannot be null, empty, or whitespace.", nameof(key));

    var segmentStart = 0;
    while (segmentStart <= key.Length) {
      var dotIndex = key.IndexOf('.', segmentStart);
      var segmentEnd = dotIndex < 0 ? key.Length : dotIndex;
      if (segmentEnd == segmentStart)
        throw new ArgumentException($"A UI node key cannot contain empty segments: '{key}'.", nameof(key));

      var segment = key[segmentStart..segmentEnd];
      if (string.IsNullOrWhiteSpace(segment))
        throw new ArgumentException($"A UI node key cannot contain whitespace-only segments: '{key}'.", nameof(key));

      if (dotIndex < 0)
        break;
      segmentStart = dotIndex + 1;
    }
    return key;
  }

  /// <summary>
  /// Validates a root key. The root is a single path segment, so it follows the same
  /// dot-free rule as a local key: non-null, non-whitespace, and no dots.
  /// </summary>
  internal static string ValidateRootKey(string key) {
    if (string.IsNullOrWhiteSpace(key))
      throw new ArgumentException("A root key cannot be null, empty, or whitespace.", nameof(key));
    if (key.Contains('.'))
      throw new ArgumentException($"A root key cannot contain '.': '{key}'.", nameof(key));
    return key;
  }

  /// <summary>
  /// A local key contributes one path segment, so it must be non-empty and cannot itself
  /// contain dots (which would create ambiguous key paths).
  /// </summary>
  internal static string ValidateLocalKey(string localKey) {
    if (string.IsNullOrWhiteSpace(localKey))
      throw new ArgumentException("A local key cannot be null, empty, or whitespace.", nameof(localKey));
    if (localKey.Contains('.'))
      throw new ArgumentException($"A local key cannot contain '.': '{localKey}'.", nameof(localKey));
    return localKey;
  }
}
