using System;
using System.Diagnostics;

namespace catiqueue.PaintDotNet.Toolkit.Binding;

public abstract record class BindTarget<T> {
  private BindTarget() { }

  public sealed record class ClassProperty<TClass>(Action<TClass, T> Setter) : BindTarget<T>;
  public sealed record class Resolved(Action<T> Setter) : BindTarget<T>;

  public Resolved Resolve<TClass>(TClass target) => this switch {
    Resolved r => r,
    ClassProperty<TClass> c => new((v) => c.Setter(target, v)),
    _ => throw new UnreachableException(),
  };

  public void Execute<TClass>(TClass target, T value)
  {
    switch(this) {
      case Resolved r: r.Setter(value); break;
      case ClassProperty<TClass> p: p.Setter(target, value); break;
      default: throw new UnreachableException();
    };
  }
}