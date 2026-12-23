using System;
using System.Numerics;

namespace catiqueue.PaintDotNet.Toolkit.Math;

/// <summary>
/// A closed interval [start, end] with inclusive endpoints. The range may be descending,
/// which is useful for mapping values when a UI or math operation runs in reverse.
/// </summary>
public readonly record struct InclusiveRange<T> where T : INumber<T> {
  /// <summary>The normal unit interval [0, 1].</summary>
  public static InclusiveRange<T> UnitInterval { get; } = new(T.Zero, T.One);

  /// <summary>The signed unit interval [-1, 1].</summary>
  public static InclusiveRange<T> SymmetricUnitInterval { get; } = new(-T.One, T.One);

  /// <summary>Creates a symmetric interval [-value, value].</summary>
  public static InclusiveRange<T> SymmetricInterval(T value) => new(-value, value);

  /// <summary>Checks whether a value lies within the inclusive bounds.</summary>
  public bool Contains(T value) => (value >= Min) && (value <= Max);

  /// <summary>Clamps a value into this inclusive range, including for descending ranges.</summary>
  public T Clamp(T value) => value < Min ? Min : value > Max ? Max : value;

  /// <summary>
  /// Returns how far the value is from the range's starting endpoint, preserving
  /// direction for descending ranges (where <see cref="Start"/> is the larger value).
  /// Throws when the value is outside the range.
  /// </summary>
  public T ValueOffset(T value)
    => Contains(value) ? value - Start
                       : throw new ArgumentException($"The value {value} is not in range {this}", nameof(value));

  /// <summary>
  /// Maps a value from this range into <paramref name="to"/> while preserving relative
  /// position, including reversed/descending source or destination ranges.
  /// </summary>
  public T Project(T value, InclusiveRange<T> to)
    => Contains(value)
      ? to.LengthSigned * ValueOffset(value) / LengthSigned + to.Start
      : throw new ArgumentException($"The value {value} is not in range {this}", nameof(value));

  /// <summary>
  /// Projects a value into another range after clamping it to this range. This variant is
  /// safe for interpolation outputs that can drift slightly beyond their calculated bounds.
  /// </summary>
  public T ProjectClamped(T value, InclusiveRange<T> to)
    => Project(Clamp(value), to);

  /// <summary>The endpoint corresponding to the first parameter used when constructing the range.</summary>
  public T Start { get; private init; }

  /// <summary>The endpoint corresponding to the second parameter used when constructing the range.</summary>
  public T End { get; private init; }

  /// <summary>True when the range is ascending (Start &lt; End).</summary>
  public bool Growing => Start < End;

  /// <summary>
  /// Cached type-level check used by <see cref="Midpoint"/> to select exact integer
  /// quotient/remainder arithmetic while keeping decimal and floating-point types on
  /// the division-before-addition path.
  /// </summary>
  private static bool IsIntegerType { get; } = T.IsInteger(T.One / (T.One + T.One));

  /// <summary>
  /// The midpoint between the two endpoints. Integer ranges use quotient/remainder
  /// arithmetic and other numeric types divide before adding, so extreme endpoints
  /// cannot overflow during the calculation.
  /// </summary>
  public T Midpoint {
    get {
      T two = T.One + T.One;
      if (!IsIntegerType)
        return Start / two + End / two;

      // Split both endpoints into halves and remainders so Start + End never runs.
      // Round the remainder sum toward zero to preserve midpoint truncation semantics.
      T quotient = Start / two + End / two;
      T remainder = Start % two + End % two;
      if (remainder == two)
        return quotient + T.One;
      if (remainder > T.Zero)
        return quotient < T.Zero ? quotient + T.One : quotient;
      if (remainder < T.Zero) {
        // This branch only runs for signed integer types, so -T.One is representable.
        if (remainder == -T.One)
          return quotient > T.Zero ? quotient - T.One : quotient;
        return quotient - T.One;
      }
      return quotient;
    }
  }

  /// <summary>The numerically larger endpoint.</summary>
  public T Max => Growing ? End : Start;

  /// <summary>The numerically smaller endpoint.</summary>
  public T Min => Growing ? Start : End;

  /// <summary>The absolute distance between the endpoints.</summary>
  public T LengthAbs => Max - Min;

  /// <summary>The signed distance from Start to End (negative for descending ranges).</summary>
  public T LengthSigned => End - Start;

  /// <summary>
  /// Creates a range with distinct, non-NaN endpoints. Equal endpoints are rejected because a
  /// zero-length interval cannot be used for projection or offset calculations.
  /// </summary>
  public InclusiveRange(T start, T end) {
    if (T.IsNaN(start) || T.IsNaN(end))
      throw new ArgumentException($"Range endpoints cannot be NaN. [{start}, {end}]");
    if (start == end)
      throw new ArgumentException($"Range's starting and ending points cannot be equal to each other. [{start}, {end}]");
    Start = start;
    End = end;
  }

  // Potential future operators for growing/shrinking a range around its center, or
  // shifting Start/End by a scalar. Left commented for now to avoid committing to semantics.

  /// <summary>Multiplies both endpoints by a finite, non-zero scalar.</summary>
  /// <exception cref="ArgumentOutOfRangeException"><paramref name="right"/> is not finite.</exception>
  /// <exception cref="ArgumentException">
  /// <paramref name="right"/> is zero, or the result has non-finite or collapsed endpoints.
  /// </exception>
  /// <exception cref="OverflowException">Scaling overflows the numeric type.</exception>
  public static InclusiveRange<T> operator *(InclusiveRange<T> left, T right) {
    if (!T.IsFinite(right))
      throw new ArgumentOutOfRangeException(nameof(right), right, "The range scalar must be finite.");
    if (right == T.Zero)
      throw new ArgumentException("Multiplying a range by zero would collapse both endpoints to zero.", nameof(right));

    T start;
    T end;
    try {
      // Checked arithmetic catches integer overflow instead of silently wrapping endpoints.
      start = checked(left.Start * right);
      end = checked(left.End * right);
    } catch (OverflowException ex) {
      throw new OverflowException($"Multiplying range [{left.Start}, {left.End}] by {right} overflowed.", ex);
    }

    return CreateScaledRange(left, start, end, right, "multiplication");
  }

  /// <summary>Divides both endpoints by a finite, non-zero scalar.</summary>
  /// <exception cref="ArgumentOutOfRangeException"><paramref name="right"/> is not finite.</exception>
  /// <exception cref="DivideByZeroException"><paramref name="right"/> is zero.</exception>
  /// <exception cref="ArgumentException">
  /// The result has non-finite or collapsed endpoints.
  /// </exception>
  /// <exception cref="OverflowException">Division overflows the numeric type.</exception>
  public static InclusiveRange<T> operator /(InclusiveRange<T> left, T right) {
    if (!T.IsFinite(right))
      throw new ArgumentOutOfRangeException(nameof(right), right, "The range divisor must be finite.");
    if (right == T.Zero)
      throw new DivideByZeroException("Dividing a range by zero would collapse both endpoints to zero.");

    T start;
    T end;
    try {
      // Checked division catches extreme cases such as int.MinValue / -1.
      start = checked(left.Start / right);
      end = checked(left.End / right);
    } catch (OverflowException ex) {
      throw new OverflowException($"Dividing range [{left.Start}, {left.End}] by {right} overflowed.", ex);
    }

    return CreateScaledRange(left, start, end, right, "division");
  }

  /// <summary>
  /// Validates endpoints produced by a scaling operator and reports the operation context
  /// instead of letting a collapsed range fail with a generic equality message later.
  /// </summary>
  private static InclusiveRange<T> CreateScaledRange(
      InclusiveRange<T> source, T start, T end, T scalar, string operation) {
    if (!T.IsFinite(start) || !T.IsFinite(end))
      throw new ArgumentException(
        $"The range {operation} by {scalar} produced non-finite endpoints: [{start}, {end}] (source [{source.Start}, {source.End}]).");
    if (start == end)
      throw new ArgumentException(
        $"The range {operation} by {scalar} collapsed both endpoints to {start} (source [{source.Start}, {source.End}]); ranges must have distinct endpoints.");
    return new(start, end);
  }
}
