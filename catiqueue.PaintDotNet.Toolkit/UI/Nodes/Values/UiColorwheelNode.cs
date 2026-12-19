using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;
using PaintDotNet.Imaging;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values;

public sealed class UiColorwheelNode : UiValueNodeBase<ManagedColor> {
  public UiColorwheelNode(string key, ManagedColor defaultValue, string? displayName = null)
    : base(key, defaultValue, displayName) {
    Property = new ManagedColorProperty(key, defaultValue);
  }

  protected override Property Property { get; }
}
