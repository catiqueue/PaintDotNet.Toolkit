using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.Binding;

internal interface IBinder<in TClass> { public void Invoke(PropertyCollection props, TClass options); }

public sealed record Binder<TClass, T>(INamedBindSource<T> Source, NamedBindTarget<TClass, T> Target) : IBinder<TClass>, IBindSourceProvider<T> { // , IBindSource<T>, IBindTarget<TClass, T> {
  public void Invoke(PropertyCollection props, TClass options) => Target.Set(options, Source.Get(props));
  public override string ToString() => $"{Source.Name} -> {Target.Name}";

  INamedBindSource<T> IBindSourceProvider<T>.BindSource => Source;
}