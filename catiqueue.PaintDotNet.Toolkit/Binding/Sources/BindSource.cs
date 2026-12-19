using System;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.Binding;

/// <summary>
/// The small set of implementations behind a bind source: either read from a property
/// collection or produce a value independently (for example, a constant tool).
/// </summary>
public readonly union BindSource<T>(Func<PropertyCollection, T>, Func<T>) {
  /// <summary>Evaluates whichever representation this source currently holds.</summary>
  public T Get(PropertyCollection props) => this switch {
    Func<PropertyCollection, T> propReader => propReader(props),
    Func<T> valueReader => valueReader()
  };

  /// <summary>Creates a source that reads and casts the property with the given name.</summary>
  public static BindSource<T> ForPropertyName(string name)
    => new(props => (T)props[name]!.Value!);
}
