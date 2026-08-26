using System;
using System.Diagnostics;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.Binding;

public abstract record BindSource<T> {
  private BindSource() { }
  public sealed record class Property(string Name, Func<PropertyCollection, T> Getter) : BindSource<T> {
    public static Property FromName(string name) => new(name, (props) => (T) props[name]!.Value!);
  }
  public sealed record class Resolved(Func<T> Getter) : BindSource<T>;

  public BindSource<U> Map<U>(Func<T, U> map) => this switch {
    Resolved r => new BindSource<U>.Resolved(() => map(r.Getter())),
    Property p => new BindSource<U>.Property(p.Name, (props) => map(p.Getter(props))),
    _ => throw new UnreachableException()
  };

  public Resolved Resolve(PropertyCollection props) => this switch {
    Resolved r => r,
    Property p => new(() => p.Getter(props)),
    _ => throw new UnreachableException()
  };

  public T Execute(PropertyCollection props) => this switch {
    Resolved r => r.Getter(),
    Property p => p.Getter(props),
    _ => throw new UnreachableException()
  };
}