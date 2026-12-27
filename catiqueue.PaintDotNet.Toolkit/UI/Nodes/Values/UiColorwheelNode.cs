using catiqueue.PaintDotNet.Toolkit.UI;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;
using PaintDotNet.Imaging;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values;

/// <summary>
/// A color-wheel node backed by a Paint.NET <see cref="ManagedColorProperty"/>.
/// Its value type is <see cref="ManagedColor"/>: a color paired with the color context
/// needed to interpret/convert it, rather than a raw pixel format.
/// </summary>
public sealed class UiColorwheelNode : UiValueNodeBase<ManagedColor> {
  /// <summary>Creates a color-wheel node with its key, default color, and optional display name.</summary>
  public UiColorwheelNode(UiKey key, ManagedColor defaultValue, string? displayName = null)
    : this(key, defaultValue, displayName, null) { }

  internal UiColorwheelNode(
      UiKey key, ManagedColor defaultValue, string? displayName,
      UiControlConfiguration? controlConfiguration)
    : base(key, defaultValue, displayName, controlConfiguration) {
    Property = new ManagedColorProperty(key.Value, defaultValue);
  }

  /// <summary>Creates a color-wheel node with a full key string, default color, and optional display name.</summary>
  public UiColorwheelNode(string key, ManagedColor defaultValue, string? displayName = null)
    : this(UiKey.Create(key, nameof(key)), defaultValue, displayName) { }

  /// <inheritdoc />
  public override Property Property { get; }
}
