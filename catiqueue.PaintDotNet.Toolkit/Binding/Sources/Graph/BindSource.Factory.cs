using System;

namespace catiqueue.PaintDotNet.Toolkit.Binding;

/// <summary>Factory helpers for creating provider sources from getters or values.</summary>
public static class BindSource {
  /// <summary>
  /// Creates a provider backed by a token-untracked getter. The getter is evaluated on each
  /// token apply and render refresh; it should be pure and return an immutable/comparable value.
  /// </summary>
  public static IBindSourceProvider<T> From<T>(BindName name, Func<T> getter) {
    Guard.ArgumentNull(name);
    Guard.ArgumentNull(getter);
    return new GraphBindSource<T>(name, new GetterNode<T>(name.Value, getter));
  }

  /// <summary>
  /// Creates a provider backed by a token-untracked getter with the default diagnostic name.
  /// </summary>
  public static IBindSourceProvider<T> From<T>(Func<T> getter)
    => From(new BindName("value"), getter);
}
