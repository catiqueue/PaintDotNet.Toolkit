using System;

namespace catiqueue.PaintDotNet.Toolkit.Math;

public sealed record DegreeAngle {
  public static InclusiveRange<double> ValueRange { get; } = new(0, 360);
  public static DegreeAngle Zero { get; } = new(0);

  public double Value { get; init; }
  public DegreeAngle(double value) {
    Value = ValueRange.Contains(value) 
      ? value 
      : throw new ArgumentOutOfRangeException(nameof(value), "The value provided is outside the valid range for degrees");
  }

  public static explicit operator Radian(DegreeAngle d) => new(ValueRange.Project(d.Value, Radian.ValueRange));
}