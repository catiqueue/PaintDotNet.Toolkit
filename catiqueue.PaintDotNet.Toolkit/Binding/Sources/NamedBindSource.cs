using System;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.Binding;

/// <summary>
/// Pairs a human-readable source name with the actual reader and implements both
/// the source-provider and named-source interfaces used throughout the toolkit.
/// This is an immutable class rather than a record because equality is intentionally
/// name-only identity: two instances with the same <see cref="Name"/> compare equal even
/// when their readers differ, and <see cref="GetHashCode"/> hashes only the name so
/// dictionaries and sets stay consistent with that contract.
/// </summary>
public sealed class NamedBindSource<T> : IBindSourceProvider<T>, INamedBindSource<T>, IEquatable<NamedBindSource<T>> {
  /// <summary>Creates an immutable named source wrapper around a reader.</summary>
  public NamedBindSource(BindName name, BindSource<T> source) {
    Guard.ArgumentNull(name);
    Guard.ArgumentNull(source);
    Name = name;
    Source = source;
  }

  /// <summary>Creates an immutable named source wrapper from a name string.</summary>
  public NamedBindSource(string name, BindSource<T> source)
    : this(BindName.Create(name, nameof(name)), source) { }

  /// <summary>The stable diagnostic and identity name of this source.</summary>
  public BindName Name { get; }

  /// <summary>The underlying reader; intentionally ignored by equality and hashing.</summary>
  public BindSource<T> Source { get; }

  /// <summary>Reads the value by delegating to the wrapped source representation.</summary>
  public T Get(PropertyCollection props) => Source.Get(props);

  /// <summary>Returns the hash code of the source name to match name-only equality.</summary>
  public override int GetHashCode() => Name.GetHashCode();

  /// <summary>Compares sources by name only, intentionally ignoring the reader delegate.</summary>
  public bool Equals(NamedBindSource<T>? other) => other is not null && Name == other.Name;

  /// <summary>Routes object equality through the typed name-only comparison.</summary>
  public override bool Equals(object? obj) => Equals(obj as NamedBindSource<T>);

  /// <summary>Name-only equality operator for convenience at call sites.</summary>
  public static bool operator ==(NamedBindSource<T>? left, NamedBindSource<T>? right)
    => ReferenceEquals(left, right) || (left is not null && left.Equals(right));

  /// <summary>Negation of <see cref="operator =="/>.</summary>
  public static bool operator !=(NamedBindSource<T>? left, NamedBindSource<T>? right)
    => !(left == right);

  /// <summary>Returns the source name for diagnostics and debugging.</summary>
  public override string ToString() => Name.Value;

  /// <summary>
  /// Convenience factory for a source backed by a single UI property. It delegates to
  /// <see cref="BindSource{T}.ForPropertyName"/> so both factories share the same lookup and
  /// diagnostic behavior.
  /// </summary>
  public static NamedBindSource<T> ForPropertyName(BindName name) {
    Guard.ArgumentNull(name);
    return new(name, BindSource<T>.ForPropertyName(name));
  }

  /// <summary>Convenience factory for a property-backed source from a name string.</summary>
  public static NamedBindSource<T> ForPropertyName(string name)
    => ForPropertyName(BindName.Create(name, nameof(name)));

  /// <summary>Allows the source to be passed around as a provider without extra wrapping.</summary>
  INamedBindSource<T> IBindSourceProvider<T>.BindSource => this;
}
