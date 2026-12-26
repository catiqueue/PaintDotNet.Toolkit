using System;
using System.Globalization;

using catiqueue.PaintDotNet.Toolkit.UI;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;

namespace catiqueue.PaintDotNet.Toolkit.UI.Builders;

/// <summary>
/// Shared base for every UI builder. Builders are the mutable construction layer: they own
/// keys, display names, children, and sources while building, then produce an immutable
/// <see cref="IUiNode"/> exactly once through <see cref="BuildNode"/>.
/// </summary>
/// <remarks>
/// <para>
/// Keys become Paint.NET property names for the current compiled UI and identify nodes in
/// diagnostics. They are runtime identifiers, not a persisted schema or cross-version
/// compatibility contract. Builders normally allocate keys implicitly from the hierarchy and
/// child positions so plugin authors do not need to write keys; inserting, removing, or
/// reordering controls changes implicit positional keys. Explicit local keys are optional
/// readable naming overrides.
/// </para>
/// <para>
/// Implicit child keys use the child's zero-based position among all children of the same
/// parent, including siblings that were given explicit keys. An explicit-key sibling still
/// consumes its position: after <c>root.Int(new("Seed"), ...)</c> at position 0, the next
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

  /// <summary>The validated full dot-separated key assigned to this builder's node.</summary>
  public UiKey Key { get; }

  /// <summary>
  /// Creates a custom builder with the supplied validated full key. Custom builders must be
  /// added through a container's <c>AddBuilder(...)</c> hook, which attaches the parent build
  /// context so child allocation and duplicate checks use the shared tree context.
  /// </summary>
  protected UiBuilderBase(UiKey key) {
    Guard.ArgumentNull(key);
    Key = key;
  }

  /// <summary>Creates a custom builder with a validated full key string.</summary>
  protected UiBuilderBase(string key) : this(UiKey.Create(key, nameof(key))) { }

  internal UiBuilderBase(UiBuildContext context, UiKey key) : this(key) {
    Guard.ArgumentNull(context);
    _context = context;
  }

  /// <summary>
  /// Attaches a custom builder to the parent container's build context. Called by
  /// <c>UiContainerBuilder.AddBuilder</c> before the builder is exposed to callers.
  /// </summary>
  internal void AttachContext(UiBuildContext context) {
    Guard.ArgumentNull(context);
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
  protected UiKey AllocateChildKey(UiLocalKey? localKey) {
    ThrowIfBuilt();
    var segment = localKey is null
      ? _childCount.ToString(CultureInfo.InvariantCulture)
      : localKey.Value;
    _childCount++;
    var childKey = new UiKey($"{Key.Value}.{segment}");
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
}
