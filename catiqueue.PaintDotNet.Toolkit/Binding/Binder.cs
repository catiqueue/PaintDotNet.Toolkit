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

/// <summary>
/// A single connection from a UI bind source to a writable property on the options object.
/// Storing the source and target as a record makes bindings inspectable and easy to compose.
/// </summary>
public sealed record Binder<TClass, T>(
    // Reads the current value from the property collection (or a constant source).
    INamedBindSource<T> Source,
    // Describes the destination property on the options object.
    NamedBindTarget<TClass, T> Target) : IBinder<TClass>, IBindSourceProvider<T> {
  /// <summary>Copies the current source value into the target options property.</summary>
  public void Invoke(PropertyCollection props, TClass options) => Target.Set(options, Source.Get(props));

  /// <summary>Used for diagnostics and debugging binding graphs.</summary>
  public override string ToString() => $"{Source.Name} -> {Target.Name}";

  /// <summary>A binder can also act as a source, preserving its original source name and reader.</summary>
  INamedBindSource<T> IBindSourceProvider<T>.BindSource => Source;
}
