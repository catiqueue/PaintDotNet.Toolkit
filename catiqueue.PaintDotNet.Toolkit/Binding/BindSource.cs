using System;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.Binding;

public interface INamedBindSource<out T> {
  string Name { get; }
  T Get(PropertyCollection props); 
}
public interface IBindSourceProvider<out TValue> { public INamedBindSource<TValue> BindSource { get; } }

public readonly union BindSource<T>(Func<PropertyCollection, T>, Func<T>) { // : INamedBindSource<T> {
  public T Get(PropertyCollection props) => this switch {
    Func<PropertyCollection, T> propReader => propReader(props),
    Func<T> valueReader => valueReader()
  };
  public static BindSource<T> ForPropertyName(string name) => new(props => (T) props[name]!.Value!);
}

public sealed record NamedBindSource<T>(string Name, BindSource<T> Source) : IBindSourceProvider<T>, INamedBindSource<T> { // : INamedBindSource<T> {
  public T Get(PropertyCollection props) => Source.Get(props);
  public override int GetHashCode() => Name.GetHashCode();
  public bool Equals(NamedBindSource<T>? other) => other is not null && this.Name == other.Name;
  public override string ToString() => Name;
  public static NamedBindSource<T> ForPropertyName(string name) => new(name, new(props => (T) props[name]!.Value!));
  INamedBindSource<T> IBindSourceProvider<T>.BindSource => this;
}