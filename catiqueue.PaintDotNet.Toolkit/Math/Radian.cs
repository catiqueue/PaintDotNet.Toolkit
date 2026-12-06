using System;

namespace catiqueue.PaintDotNet.Toolkit.Math;

public readonly record struct Radian {
  public static InclusiveRange<double> ValueRange { get; } = new(0.0, System.Math.Tau);
  public static Radian Zero { get; } = new(0);

  public double Value { get; init; }
  public Radian(double value) {
    Value = ValueRange.Contains(value) 
      ? value 
      : throw new ArgumentOutOfRangeException(nameof(value), "The value provided is outside the valid range for radians");
  }

  public static explicit operator DegreeAngle(Radian r) => new(ValueRange.Project(r.Value, DegreeAngle.ValueRange));
}