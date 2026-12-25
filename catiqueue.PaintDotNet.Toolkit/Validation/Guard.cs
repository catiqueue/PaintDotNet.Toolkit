using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using catiqueue.PaintDotNet.Toolkit.Math;

namespace catiqueue.PaintDotNet.Toolkit;

/// <summary>
/// Small internal validation guards for repeated argument/state checks. These are ordinary
/// runtime checks (never stripped in Release) that keep exception contracts and messages
/// concise without hiding multi-step domain validation.
/// </summary>
internal static class Guard {
  /// <summary>Throws <see cref="ArgumentException"/> when <paramref name="condition"/> is false.</summary>
  public static void Argument(
      bool condition,
      string message,
      [CallerArgumentExpression(nameof(condition))] string? parameterName = null) {
    if (!condition)
      throw new ArgumentException(message, parameterName);
  }

  /// <summary>Throws <see cref="ArgumentNullException"/> when <paramref name="value"/> is null.</summary>
  public static void ArgumentNull(
      [NotNull] object? value,
      [CallerArgumentExpression(nameof(value))] string? parameterName = null) {
    if (value is null)
      throw new ArgumentNullException(parameterName);
  }

  /// <summary>Throws <see cref="ArgumentException"/> when <paramref name="value"/> is null, empty, or whitespace.</summary>
  public static void NotNullOrWhiteSpace(
      [NotNull] string? value,
      string message,
      [CallerArgumentExpression(nameof(value))] string? parameterName = null) {
    if (string.IsNullOrWhiteSpace(value))
      throw new ArgumentException(message, parameterName);
  }

  /// <summary>Throws <see cref="InvalidOperationException"/> when <paramref name="condition"/> is false.</summary>
  public static void State(bool condition, string message) {
    if (!condition)
      throw new InvalidOperationException(message);
  }

  /// <summary>Throws <see cref="ArgumentOutOfRangeException"/> when <paramref name="value"/> is outside <paramref name="range"/>.</summary>
  public static void InRange(
      int value,
      InclusiveRange<int> range,
      string message,
      [CallerArgumentExpression(nameof(value))] string? parameterName = null) {
    if (!range.Contains(value))
      throw new ArgumentOutOfRangeException(parameterName, value, message);
  }
}
