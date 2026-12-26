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

  /// <summary>
  /// Creates a source that reads the property with the given name and validates that the
  /// property exists and its value can be represented as <typeparamref name="T"/>.
  /// </summary>
  /// <remarks>
  /// Paint.NET's <see cref="Property.Value"/> is declared nullable. A null value is returned
  /// as <see langword="default"/> only when <typeparamref name="T"/> can represent null
  /// (a reference type or <see cref="Nullable{T}"/>); otherwise it is reported like any other
  /// wrong-typed value. Missing properties and wrong-typed values throw a descriptive
  /// <see cref="InvalidOperationException"/> naming this source, the property key, the expected
  /// type, and the actual type.
  /// </remarks>
  public static BindSource<T> ForPropertyName(BindName name) {
    Guard.ArgumentNull(name);
    return new(props => ReadPropertyValue(props, name));
  }

  /// <summary>Creates a property-reading source from a property name string.</summary>
  public static BindSource<T> ForPropertyName(string name)
    => ForPropertyName(BindName.Create(name, nameof(name)));

  /// <summary>
  /// Looks up the named property in the collection and returns its validated value.
  /// Existence is checked before reading <see cref="Property.Value"/> so missing keys fail
  /// with a diagnostic instead of a null dereference or invalid cast.
  /// </summary>
  private static T ReadPropertyValue(PropertyCollection props, BindName name) {
    ArgumentNullException.ThrowIfNull(props);
    var key = name.Value;
    var sourceName = name.Value;
    if (!props.TryGetProperty(key, out var property) || property is null) {
      throw new InvalidOperationException(
        $"Bind source '{sourceName}' requires a property named '{key}' with a value of type '{typeof(T)}', " +
        "but the property collection does not contain that property.");
    }

    var value = property.Value;
    if (value is T typedValue)
      return typedValue;
    // Property.Value is nullable by contract; only T types that can hold null accept a null value.
    if (value is null && default(T) is null)
      return default!;

    var actualType = value is null ? "null" : value.GetType().ToString();
    throw new InvalidOperationException(
      $"Bind source '{sourceName}' requires property '{key}' to have a value of type '{typeof(T)}', " +
      $"but the '{property.GetType().Name}' property provided a value of type '{actualType}'.");
  }
}
