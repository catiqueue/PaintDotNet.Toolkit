using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values;

/// <summary>
/// A boolean checkbox node backed by a Paint.NET <see cref="BooleanProperty"/>.
/// </summary>
public sealed class UiCheckboxNode : UiValueNodeBase<bool> {
  public UiCheckboxNode(string key, bool defaultValue, string? displayName = null)
    : base(key, defaultValue, displayName) {
    Property = new BooleanProperty(key, defaultValue);
  }

  protected override Property Property { get; }
}
