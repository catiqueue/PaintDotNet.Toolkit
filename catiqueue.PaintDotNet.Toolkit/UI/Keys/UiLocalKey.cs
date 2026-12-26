using System;

namespace catiqueue.PaintDotNet.Toolkit.UI;

/// <summary>
/// Immutable, one-time validated local UI key (a single dot-free path segment) used by
/// builder root and explicit child-key parameters. It is intentionally not interchangeable
/// with <see cref="UiKey"/>. Local keys are optional readable naming overrides, not a
/// compatibility contract. Equality and hashing are ordinal on <see cref="Value"/>.
/// </summary>
public sealed class UiLocalKey : IEquatable<UiLocalKey> {
  /// <summary>The validated raw local key string.</summary>
  public string Value { get; }

  /// <summary>The conventional default root segment.</summary>
  public static UiLocalKey Root { get; } = new("Root");

  /// <summary>Validates and stores a dot-free local key.</summary>
  /// <exception cref="ArgumentException">The key is null, whitespace, or contains a dot.</exception>
  public UiLocalKey(string value) {
    Value = UiKeyValidation.ValidateLocalKey(value);
  }

  private UiLocalKey(string value, string parameterName) {
    Value = UiKeyValidation.ValidateLocalKey(value, parameterName);
  }

  /// <summary>
  /// Creates a validated local key for a public string overload, reporting the calling
  /// parameter name for null or invalid input.
  /// </summary>
  internal static UiLocalKey Create(string value, string parameterName) {
    Guard.ArgumentNull(value, parameterName);
    return new UiLocalKey(value, parameterName);
  }

  /// <summary>Returns the raw key string.</summary>
  public override string ToString() => Value;

  /// <summary>Compares local keys by ordinal value.</summary>
  public bool Equals(UiLocalKey? other) => other is not null && string.Equals(Value, other.Value, StringComparison.Ordinal);

  /// <summary>Routes object equality through the typed ordinal comparison.</summary>
  public override bool Equals(object? obj) => Equals(obj as UiLocalKey);

  /// <summary>Returns the ordinal hash code of the key value.</summary>
  public override int GetHashCode() => StringComparer.Ordinal.GetHashCode(Value);

  /// <summary>Ordinal key equality operator.</summary>
  public static bool operator ==(UiLocalKey? left, UiLocalKey? right)
    => ReferenceEquals(left, right) || (left is not null && left.Equals(right));

  /// <summary>Negation of <see cref="operator =="/>.</summary>
  public static bool operator !=(UiLocalKey? left, UiLocalKey? right) => !(left == right);
}
