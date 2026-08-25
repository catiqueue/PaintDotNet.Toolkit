using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values;

public sealed record UiCheckboxNode(string Name, bool Default) : UiValueNodeBase<bool>(Name, Default) {
  internal override Property Property { get; } = new BooleanProperty(Name, Default);
}