using System;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.Binding;

/// <summary>A source of a value that can produce itself from a Paint.NET property collection.</summary>
public interface INamedBindSource<out T> {
  /// <summary>Diagnostic name of this source, usually the UI property key or a composed name.</summary>
  string Name { get; }

  /// <summary>Reads the current value from the supplied property collection.</summary>
  T Get(PropertyCollection props);
}

/// <summary>Something that can expose a named bind source to the binding system.</summary>
public interface IBindSourceProvider<out TValue> {
  public INamedBindSource<TValue> BindSource { get; }
}

/// <summary>
/// The small set of implementations behind a bind source: either read from a property
/// collection or produce a value independently (for example, a constant tool).
/// </summary>
public readonly union BindSource<T>(Func<PropertyCollection, T>, Func<T>) {
  /// <summary>Evaluates whichever representation this source currently holds.</summary>
  public T Get(PropertyCollection props) => this switch {
    Func<PropertyCollection, T> propReader => propReader(props),
    Func<T> valueReader => valueReader()
  };

  /// <summary>Creates a source that reads and casts the property with the given name.</summary>
  public static BindSource<T> ForPropertyName(string name)
    => new(props => (T)props[name]!.Value!);
}

/// <summary>
/// Pairs a human-readable source name with the actual reader and implements both
/// the source-provider and named-source interfaces used throughout the toolkit.
/// </summary>
public sealed record NamedBindSource<T>(string Name, BindSource<T> Source) : IBindSourceProvider<T>, INamedBindSource<T> {
  /// <summary>Reads the value by delegating to the wrapped source representation.</summary>
  public T Get(PropertyCollection props) => Source.Get(props);

  /// <summary>Sources are identified by name for display and dictionary-style use.</summary>
  public override int GetHashCode() => Name.GetHashCode();

  public bool Equals(NamedBindSource<T>? other) => other is not null && Name == other.Name;

  public override string ToString() => Name;

  /// <summary>Convenience factory for a source backed by a single UI property.</summary>
  public static NamedBindSource<T> ForPropertyName(string name)
    => new(name, new(props => (T)props[name]!.Value!));

  /// <summary>Allows the source to be passed around as a provider without extra wrapping.</summary>
  INamedBindSource<T> IBindSourceProvider<T>.BindSource => this;
}
