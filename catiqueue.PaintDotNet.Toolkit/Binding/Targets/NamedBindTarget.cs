namespace catiqueue.PaintDotNet.Toolkit.Binding;

/// <summary>Named wrapper around a bind target, mirroring NamedBindSource for diagnostics.</summary>
public sealed record NamedBindTarget<TClass, T>(string Name, BindTarget<TClass, T> Target) {
  /// <summary>Writes the value into the target.</summary>
  public void Set(TClass target, T value) => Target.Set(target, value);

  public override int GetHashCode() => Name.GetHashCode();

  public bool Equals(NamedBindSource<T>? other) => other is not null && Name == other.Name;

  public override string ToString() => Name;
}
