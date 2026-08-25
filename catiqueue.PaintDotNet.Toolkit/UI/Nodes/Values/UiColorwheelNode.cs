using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;
using PaintDotNet.Imaging;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values;

public sealed record UiColorwheelNode(string Name, ManagedColor Default) : UiValueNodeBase<ManagedColor>(Name, Default) {
  internal override Property Property { get; } = new ManagedColorProperty(Name, Default);
}