using System;
using System.Diagnostics;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.Binding;

public interface IBindSource<out T> { public T Execute(PropertyCollection props); }

public abstract record BindSource<T> : IBindSource<T> {
  private BindSource() { }
  internal sealed record class FromProperty(string Name, Func<PropertyCollection, T> Getter) : BindSource<T> {
    public static FromProperty FromName(string name) => new(name, (props) => (T) props[name]!.Value!);
  }
  internal sealed record class Resolved(Func<T> Getter) : BindSource<T>;
  internal sealed record class Mapped(Func<PropertyCollection, T> Getter) : BindSource<T>;

  public T Execute(PropertyCollection props) => this switch {
    Resolved r => r.Getter(),
    FromProperty p => p.Getter(props),
    Mapped m => m.Getter(props),
    _ => throw new UnreachableException()
  };
}