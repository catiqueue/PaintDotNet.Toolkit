using System;

namespace catiqueue.PaintDotNet.Toolkit.UI;

/// <summary>
/// Immutable, one-time validated full UI node key. A full key is a dot-separated path of
/// non-empty, non-whitespace, dot-free segments; it becomes the Paint.NET property name for
/// value nodes. Keys are runtime identifiers within one compiled UI model, not a persisted
/// schema or cross-version compatibility contract. Equality and hashing are ordinal on
/// <see cref="Value"/>.
/// </summary>
public sealed class UiKey : IEquatable<UiKey> {
  /// <summary>The validated raw key string used for Paint.NET property names and diagnostics.</summary>
  public string Value { get; }

  /// <summary>The conventional default root key.</summary>
  public static UiKey Root { get; } = new("Root");

  /// <summary>Validates and stores a full dot-separated node key.</summary>
  /// <exception cref="ArgumentException">The key is null, whitespace, or has invalid segments.</exception>
  public UiKey(string value) {
    Value = UiKeyValidation.ValidateFullKey(value);
  }

  private UiKey(string value, string parameterName) {
    Value = UiKeyValidation.ValidateFullKey(value, parameterName);
  }

  /// <summary>
  /// Creates a validated full key for a public string overload, reporting the calling
  /// parameter name for null or invalid input.
  /// </summary>
  internal static UiKey Create(string value, string parameterName) {
    Guard.ArgumentNull(value, parameterName);
    return new UiKey(value, parameterName);
  }

  /// <summary>Returns the raw key string.</summary>
  public override string ToString() => Value;

  /// <summary>Compares keys by ordinal value.</summary>
  public bool Equals(UiKey? other) => other is not null && string.Equals(Value, other.Value, StringComparison.Ordinal);

  /// <summary>Routes object equality through the typed ordinal comparison.</summary>
  public override bool Equals(object? obj) => Equals(obj as UiKey);

  /// <summary>Returns the ordinal hash code of the key value.</summary>
  public override int GetHashCode() => StringComparer.Ordinal.GetHashCode(Value);

  /// <summary>Ordinal key equality operator.</summary>
  public static bool operator ==(UiKey? left, UiKey? right)
    => ReferenceEquals(left, right) || (left is not null && left.Equals(right));

  /// <summary>Negation of <see cref="operator =="/>.</summary>
  public static bool operator !=(UiKey? left, UiKey? right) => !(left == right);
}
