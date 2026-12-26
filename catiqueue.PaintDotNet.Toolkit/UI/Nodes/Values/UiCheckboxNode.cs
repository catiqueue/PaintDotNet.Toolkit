using catiqueue.PaintDotNet.Toolkit.UI;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values;

/// <summary>
/// A boolean checkbox node backed by a Paint.NET <see cref="BooleanProperty"/>.
/// </summary>
public sealed class UiCheckboxNode : UiValueNodeBase<bool> {
  /// <summary>Creates a checkbox node with its key, default value, and optional display name.</summary>
  public UiCheckboxNode(UiKey key, bool defaultValue, string? displayName = null)
    : base(key, defaultValue, displayName) {
    Property = new BooleanProperty(key.Value, defaultValue);
  }

  /// <summary>Creates a checkbox node with a full key string, default value, and optional display name.</summary>
  public UiCheckboxNode(string key, bool defaultValue, string? displayName = null)
    : this(UiKey.Create(key, nameof(key)), defaultValue, displayName) { }

  /// <inheritdoc />
  public override Property Property { get; }
}
