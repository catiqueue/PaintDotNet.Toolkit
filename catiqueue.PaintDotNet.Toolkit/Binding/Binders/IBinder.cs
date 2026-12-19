using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.Binding;

/// <summary>
/// Non-generic view of a binding, allowing a model to store bindings with different value types
/// in a single collection and invoke them uniformly.
/// </summary>
internal interface IBinder<in TClass> {
  /// <summary>Reads the source value from the properties and writes it into the target options object.</summary>
  void Invoke(PropertyCollection props, TClass options);
}
