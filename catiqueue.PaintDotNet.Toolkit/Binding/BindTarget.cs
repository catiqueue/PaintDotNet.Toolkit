using System;
using System.Diagnostics;

namespace catiqueue.PaintDotNet.Toolkit.Binding;

public interface IBindTarget<in T> { public void Execute<TClass>(TClass target, T value); }

public abstract record class BindTarget<T> : IBindTarget<T> {
  private BindTarget() { }

  internal sealed record class ClassProperty<TClass>(Action<TClass, T> Setter) : BindTarget<T>;
  internal sealed record class Resolved(Action<T> Setter) : BindTarget<T>;
  internal sealed record class None() : BindTarget<T> {
    public static None Instance { get; } = new();
  }

  public void Execute<TClass>(TClass target, T value) {
    switch(this) {
      case Resolved r: r.Setter(value); break;
      case ClassProperty<TClass> p: p.Setter(target, value); break;
      case None: break;
      default: throw new UnreachableException();
    };
  }
}