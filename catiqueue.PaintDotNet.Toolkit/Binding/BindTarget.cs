using System;

namespace catiqueue.PaintDotNet.Toolkit.Binding;

/// <summary>
/// Represents the different ways a binding can write a value: into a class property,
/// into a captured value, or as a no-op. This keeps destination shape erased in the
/// nested binding table.
/// </summary>
public readonly union BindTarget<TClass, T>(Action<TClass, T>, Action<T>, Action) {
  /// <summary>Applies a value using whichever target representation is active.</summary>
  public void Set(TClass target, T value) {
    switch (this) {
      // Normal case: assign a property on the options object.
      case Action<TClass, T> classPropSetter: classPropSetter(target, value); break;
      // Captured target, useful for internal/side-effect bindings.
      case Action<T> valueSetter: valueSetter(value); break;
      // Null target: deliberately ignored during update.
      case Action noSetter: noSetter(); break;
    };
  }
}

/// <summary>Named wrapper around a bind target, mirroring NamedBindSource for diagnostics.</summary>
public sealed record NamedBindTarget<TClass, T>(string Name, BindTarget<TClass, T> Target) {
  /// <summary>Writes the value into the target.</summary>
  public void Set(TClass target, T value) => Target.Set(target, value);

  public override int GetHashCode() => Name.GetHashCode();

  public bool Equals(NamedBindSource<T>? other) => other is not null && Name == other.Name;

  public override string ToString() => Name;
}
