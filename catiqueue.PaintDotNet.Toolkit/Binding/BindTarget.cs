using System;

namespace catiqueue.PaintDotNet.Toolkit.Binding;

public readonly union BindTarget<TClass, T>(Action<TClass, T>, Action<T>, Action) {
  public void Set(TClass target, T value) {
    switch(this) {
      case Action<TClass, T> classPropSetter: classPropSetter(target, value); break;
      case Action<T> valueSetter: valueSetter(value); break;
      case Action noSetter: noSetter(); break;
    };
  }
}

public sealed record NamedBindTarget<TClass, T>(string Name, BindTarget<TClass, T> Target) {
  public void Set(TClass target, T value) => Target.Set(target, value);
  public override int GetHashCode() => Name.GetHashCode();
  public bool Equals(NamedBindSource<T>? other) => other is not null && Name == other.Name;
  public override string ToString() => Name;
}