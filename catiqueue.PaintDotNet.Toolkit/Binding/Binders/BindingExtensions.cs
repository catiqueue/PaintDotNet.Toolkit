using System;

namespace catiqueue.PaintDotNet.Toolkit.Binding;

/// <summary>
/// Fluent helpers for connecting UI value sources to options properties and for
/// transforming a source's value before binding it.
/// </summary>
public static partial class BindingExtensions {
  /// <summary>Creates a binder from a value source and a named options target.</summary>
  public static Binder<TOptions, T> BindTo<TOptions, T>(this IBindSourceProvider<T> provider, NamedBindTarget<TOptions, T> target)
    => new(provider.BindSource, target);

  /// <summary>
  /// Wraps a source with a value transformation. The mapped source keeps a readable name for
  /// diagnostics, caches its output, and reruns the transform only when its input changes.
  /// </summary>
  public static IBindSourceProvider<TResult> Map<T, TResult>(this IBindSourceProvider<T> provider, Func<T, TResult> map) {
    ArgumentNullException.ThrowIfNull(provider);
    ArgumentNullException.ThrowIfNull(map);
    var resolved = provider.BindSource;
    var name = new BindName($"{resolved.Name.Value} -> {typeof(TResult).Name}");
    var input = GraphBindSource<T>.ResolveNode(resolved);
    return new GraphBindSource<TResult>(name, new DerivedNode<T, TResult>(name.Value, input, map));
  }

  /// <summary>Alternative call order for creating a binder from a target and a source.</summary>
  public static Binder<TOptions, T> BindFrom<TOptions, T>(this NamedBindTarget<TOptions, T> target, IBindSourceProvider<T> source)
    => source.BindTo(target);
}
