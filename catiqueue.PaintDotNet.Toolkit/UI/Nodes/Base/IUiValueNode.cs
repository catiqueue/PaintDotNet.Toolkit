using catiqueue.PaintDotNet.Toolkit.Binding;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;

/// <summary>
/// A UI node that also exposes a value read from the property collection, allowing the
/// UI tree to drive a plugin's options model through the binding system.
/// </summary>
public interface IUiValueNode<TValue> : IUiNode, IBindSourceProvider<TValue>;
