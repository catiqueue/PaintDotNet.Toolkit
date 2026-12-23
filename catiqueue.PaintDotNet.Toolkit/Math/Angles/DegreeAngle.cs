using System;

namespace catiqueue.PaintDotNet.Toolkit.Math;

/// <summary>
/// A validated angle measured in degrees. Values are constrained to the inclusive
/// range [0, 360] and can be projected into radians for math operations.
/// This immutable value type validates both construction and init-only updates.
/// </summary>
public readonly record struct DegreeAngle {
  /// <summary>The inclusive range of valid degree values.</summary>
  public static InclusiveRange<double> ValueRange { get; } = new(0, 360);

  /// <summary>A zero-degree angle.</summary>
  public static DegreeAngle Zero { get; } = new(0);

  /// <summary>The validated angle value in degrees.</summary>
  public double Value {
    get;
    init => field = ValueRange.Contains(value)
      ? value
      : throw new ArgumentOutOfRangeException(nameof(value), "The value provided is outside the valid range for degrees");
  }

  /// <summary>Creates a degree angle and rejects values outside the valid range.</summary>
  public DegreeAngle(double value) {
    Value = value;
  }

  /// <summary>
  /// Converts this degree angle to radians by scaling it from the degree range
  /// into the radian range.
  /// </summary>
  public static explicit operator Radian(DegreeAngle d)
    => new(ValueRange.Project(d.Value, Radian.ValueRange));
}
