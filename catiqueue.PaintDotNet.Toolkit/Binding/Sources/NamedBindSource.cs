using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.Binding;

/// <summary>
/// Pairs a human-readable source name with the actual reader and implements both
/// the source-provider and named-source interfaces used throughout the toolkit.
/// </summary>
public sealed record NamedBindSource<T>(string Name, BindSource<T> Source) : IBindSourceProvider<T>, INamedBindSource<T> {
  /// <summary>Reads the value by delegating to the wrapped source representation.</summary>
  public T Get(PropertyCollection props) => Source.Get(props);

  /// <summary>Sources are identified by name for display and dictionary-style use.</summary>
  public override int GetHashCode() => Name.GetHashCode();

  public bool Equals(NamedBindSource<T>? other) => other is not null && Name == other.Name;

  public override string ToString() => Name;

  /// <summary>Convenience factory for a source backed by a single UI property.</summary>
  public static NamedBindSource<T> ForPropertyName(string name)
    => new(name, new(props => (T)props[name]!.Value!));

  /// <summary>Allows the source to be passed around as a provider without extra wrapping.</summary>
  INamedBindSource<T> IBindSourceProvider<T>.BindSource => this;
}
