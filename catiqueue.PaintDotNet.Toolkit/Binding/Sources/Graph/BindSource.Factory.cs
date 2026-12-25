using System;

namespace catiqueue.PaintDotNet.Toolkit.Binding;

/// <summary>Factory helpers for creating provider sources from getters or values.</summary>
public static class BindSource {
  /// <summary>
  /// Creates a provider backed by a token-untracked getter. The getter is evaluated on each
  /// token apply and render refresh; it should be pure and return an immutable/comparable value.
  /// </summary>
  public static IBindSourceProvider<T> From<T>(string name, Func<T> getter) {
    ArgumentException.ThrowIfNullOrWhiteSpace(name);
    ArgumentNullException.ThrowIfNull(getter);
    return new GraphBindSource<T>(name, new GetterNode<T>(name, getter));
  }

  /// <summary>
  /// Creates a provider backed by a token-untracked getter with an optional diagnostic name.
  /// </summary>
  public static IBindSourceProvider<T> From<T>(Func<T> getter, string? name = null)
    => From(name ?? "value", getter);
}
