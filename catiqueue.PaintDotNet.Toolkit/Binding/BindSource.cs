using System;
using System.Diagnostics;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.Binding;


public abstract record BindSource<T> {
  private BindSource() { }
  public sealed record class Property(string Name, Func<PropertyCollection, T> Getter) : BindSource<T>;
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


// bro
/* 
public union BindSource<T>(PropertyGetter<T>, ResolvedGetter<T>);


public static partial class Extensions {
  extension<T>(BindSource<T> source) {
    public BindSource<U> Map<U>(Transformation<T, U> transform) => source switch {
      PropertyGetter<T> propGetter => propGetter.Map(transform),
      ResolvedGetter<T> internGetter => internGetter.Map(transform)
    };
    
    public ResolvedGetter<T> BindFrom(PropertyCollection props) => source switch {
      PropertyGetter<T> propGetter => propGetter.Resolve(props),
      ResolvedGetter<T> resolvedGetter => resolvedGetter
    };

    public Binder<TSettings, T> BindTo<TSettings>(BindTarget<TSettings, T> target) 
      => (props, settings) => target.BindTo(settings).BindFrom(source.BindFrom(props)).Invoke();
  }
} 
*/