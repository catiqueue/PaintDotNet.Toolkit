using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.Binding;
internal interface IBinder<in TOptions> { public void Execute(PropertyCollection props, TOptions options); }

public sealed record Binder<TOptions, T>(IBindSource<T> Source, IBindTarget<T> Target) : IBinder<TOptions>, IBindSource<T>, IBindTarget<T> {
  public void Execute(PropertyCollection props, TOptions options) => Target.Execute(options, Source.Execute(props));
  public T Execute(PropertyCollection props) => Source.Execute(props);
  public void Execute<TClass>(TClass target, T value) => Target.Execute(target, value);
}

// public delegate void Binder<in TOptions, in T>(PropertyCollection props, TOptions options);