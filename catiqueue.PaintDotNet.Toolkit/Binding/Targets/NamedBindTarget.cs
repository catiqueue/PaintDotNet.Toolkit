using System;

namespace catiqueue.PaintDotNet.Toolkit.Binding;

/// <summary>
/// Immutable named wrapper around a bind target, mirroring <see cref="NamedBindSource{T}"/>
/// for diagnostics. Equality is intentionally name-only identity: targets with the same name
/// compare equal and hash by name only, ignoring the setter delegate.
/// </summary>
public sealed class NamedBindTarget<TClass, T> : IEquatable<NamedBindTarget<TClass, T>> {
  /// <summary>Creates an immutable named target wrapper around a setter.</summary>
  public NamedBindTarget(BindName name, BindTarget<TClass, T> target) {
    Guard.ArgumentNull(name);
    Guard.ArgumentNull(target);
    Name = name;
    Target = target;
  }

  /// <summary>Creates an immutable named target wrapper from a name string.</summary>
  public NamedBindTarget(string name, BindTarget<TClass, T> target)
    : this(BindName.Create(name, nameof(name)), target) { }

  /// <summary>The stable diagnostic and identity name of this target.</summary>
  public BindName Name { get; }

  /// <summary>The underlying setter; intentionally ignored by equality and hashing.</summary>
  public BindTarget<TClass, T> Target { get; }

  /// <summary>Writes the value into the target.</summary>
  public void Set(TClass target, T value) => Target.Set(target, value);

  /// <summary>Returns the hash code of the target name to match name-only equality.</summary>
  public override int GetHashCode() => Name.GetHashCode();

  /// <summary>Compares targets by name only, intentionally ignoring the setter delegate.</summary>
  public bool Equals(NamedBindTarget<TClass, T>? other) => other is not null && Name == other.Name;

  /// <summary>Routes object equality through the typed name-only comparison.</summary>
  public override bool Equals(object? obj) => Equals(obj as NamedBindTarget<TClass, T>);

  /// <summary>Name-only equality operator for convenience at call sites.</summary>
  public static bool operator ==(NamedBindTarget<TClass, T>? left, NamedBindTarget<TClass, T>? right)
    => ReferenceEquals(left, right) || (left is not null && left.Equals(right));

  /// <summary>Negation of <see cref="operator =="/>.</summary>
  public static bool operator !=(NamedBindTarget<TClass, T>? left, NamedBindTarget<TClass, T>? right)
    => !(left == right);

  /// <summary>Returns the target name for diagnostics and debugging.</summary>
  public override string ToString() => Name.Value;
}
