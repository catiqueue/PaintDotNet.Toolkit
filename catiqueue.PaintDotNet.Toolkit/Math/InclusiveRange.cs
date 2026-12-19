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

  /// <summary>The midpoint between the two endpoints.</summary>
  public T Midpoint => (Start + End) / (T.One + T.One);

  /// <summary>The numerically larger endpoint.</summary>
  public T Max => Growing ? End : Start;

  /// <summary>The numerically smaller endpoint.</summary>
  public T Min => Growing ? Start : End;

  /// <summary>The absolute distance between the endpoints.</summary>
  public T LengthAbs => Max - Min;

  /// <summary>The signed distance from Start to End (negative for descending ranges).</summary>
  public T LengthSigned => End - Start;

  /// <summary>
  /// Creates a range with distinct endpoints. Equal endpoints are rejected because a
  /// zero-length interval cannot be used for projection or offset calculations.
  /// </summary>
  public InclusiveRange(T start, T end) {
    if (start == end)
      throw new ArgumentException($"Range's starting and ending points cannot be equal to each other. [{start}, {end}]");
    Start = start;
    End = end;
  }

  // Potential future operators for growing/shrinking a range around its center, or
  // shifting Start/End by a scalar. Left commented for now to avoid committing to semantics.

  /// <summary>Multiplies both endpoints by a scalar.</summary>
  public static InclusiveRange<T> operator *(InclusiveRange<T> left, T right)
    => new(left.Start * right, left.End * right);

  /// <summary>Divides both endpoints by a scalar.</summary>
  public static InclusiveRange<T> operator /(InclusiveRange<T> left, T right)
    => new(left.Start / right, left.End / right);
}
