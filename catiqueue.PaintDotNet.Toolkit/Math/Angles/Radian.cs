using System;

namespace catiqueue.PaintDotNet.Toolkit.Math;

/// <summary>
/// A validated angle measured in radians. Values are constrained to the inclusive
/// range [0, Tau] and can be converted back to degrees.
/// </summary>
public readonly record struct Radian {
  /// <summary>The inclusive range of valid radian values.</summary>
  public static InclusiveRange<double> ValueRange { get; } = new(0.0, System.Math.Tau);

  /// <summary>A zero-radian angle.</summary>
  public static Radian Zero { get; } = new(0);

  /// <summary>The validated angle value in radians.</summary>
  public double Value {
    get;
    init => field = ValueRange.Contains(value)
      ? value
      : throw new ArgumentOutOfRangeException(nameof(value), "The value provided is outside the valid range for radians");
  }

  /// <summary>Creates a radian angle and rejects values outside the valid range.</summary>
  public Radian(double value) {
    Value = value;
  }

  /// <summary>
  /// Converts this radian angle to degrees by projecting it from the radian range
  /// into the degree range.
  /// </summary>
  public static explicit operator DegreeAngle(Radian r)
    => new(ValueRange.Project(r.Value, DegreeAngle.ValueRange));
}
