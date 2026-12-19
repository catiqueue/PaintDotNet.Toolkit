using System;

namespace catiqueue.PaintDotNet.Toolkit.Binding;

public static partial class BindingExtensions {
  public static Binder<TOptions, T> BindTo<TOptions, T>(this IBindSourceProvider<T> provider, NamedBindTarget<TOptions, T> target)
    => new(provider.BindSource, target);

  public static IBindSourceProvider<TResult> Map<T, TResult>(this IBindSourceProvider<T> provider, Func<T, TResult> map) {
    ArgumentNullException.ThrowIfNull(provider);
    ArgumentNullException.ThrowIfNull(map);
    var resolved = provider.BindSource;
    return new NamedBindSource<TResult>(
      $"({resolved.Name} to {typeof(TResult).Name})",
      new(props => map(resolved.Get(props))));
  }

  public static Binder<TOptions, T> BindFrom<TOptions, T>(this NamedBindTarget<TOptions, T> target, IBindSourceProvider<T> source)
    => source.BindTo(target);
}
