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
  public UiColorwheelNode(string key, ManagedColor defaultValue, string? displayName = null)
    : base(key, defaultValue, displayName) {
    Property = new ManagedColorProperty(key, defaultValue);
  }

  protected override Property Property { get; }
}
