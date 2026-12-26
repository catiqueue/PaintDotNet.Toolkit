using System;

namespace catiqueue.PaintDotNet.Toolkit.Binding;

/// <summary>
/// Immutable, one-time validated diagnostic/composed bind name. Bind names are not UI node
/// keys or persisted state, so only non-null/non-whitespace is required; dots and punctuation
/// are allowed for selector and composed names. Equality and hashing are ordinal on
/// <see cref="Value"/>.
/// </summary>
public sealed class BindName : IEquatable<BindName> {
  /// <summary>The validated raw name string used for diagnostics and property lookups.</summary>
  public string Value { get; }

  /// <summary>Validates and stores a non-empty, non-whitespace bind name.</summary>
  /// <exception cref="ArgumentException">The name is null, empty, or whitespace.</exception>
  public BindName(string value) {
    Guard.NotNullOrWhiteSpace(value, "A bind name cannot be null, empty, or whitespace.");
    Value = value;
  }

  private BindName(string value, string parameterName) {
    Guard.NotNullOrWhiteSpace(value, "A bind name cannot be null, empty, or whitespace.", parameterName);
    Value = value;
  }

  /// <summary>
  /// Creates a validated bind name for a public string overload, reporting the calling
  /// parameter name for null or invalid input.
  /// </summary>
  internal static BindName Create(string value, string parameterName) {
    Guard.ArgumentNull(value, parameterName);
    return new BindName(value, parameterName);
  }

  /// <summary>Returns the raw name string.</summary>
  public override string ToString() => Value;

  /// <summary>Compares bind names by ordinal value.</summary>
  public bool Equals(BindName? other) => other is not null && string.Equals(Value, other.Value, StringComparison.Ordinal);

  /// <summary>Routes object equality through the typed ordinal comparison.</summary>
  public override bool Equals(object? obj) => Equals(obj as BindName);

  /// <summary>Returns the ordinal hash code of the bind name.</summary>
  public override int GetHashCode() => StringComparer.Ordinal.GetHashCode(Value);

  /// <summary>Ordinal bind-name equality operator.</summary>
  public static bool operator ==(BindName? left, BindName? right)
    => ReferenceEquals(left, right) || (left is not null && left.Equals(right));

  /// <summary>Negation of <see cref="operator =="/>.</summary>
  public static bool operator !=(BindName? left, BindName? right) => !(left == right);
}
