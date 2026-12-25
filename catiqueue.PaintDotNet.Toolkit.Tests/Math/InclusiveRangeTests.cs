using System;
using System.Numerics;
using catiqueue.PaintDotNet.Toolkit.Math;
using Xunit;

namespace catiqueue.PaintDotNet.Toolkit.Tests.Math;

/// <summary>Tests for <see cref="InclusiveRange{T}"/> construction, projection, midpoint, and operators.</summary>
public sealed class InclusiveRangeTests {
  /// <summary>Ascending and descending ranges expose ordered bounds and signed length.</summary>
  [Fact]
  public void ConstructionAndDescendingProperties() {
    var descending = new InclusiveRange<int>(10, 0);
    Assert.False(descending.Growing);
    Assert.Equal(0, descending.Min);
    Assert.Equal(10, descending.Max);
    Assert.Equal(-10, descending.LengthSigned);
    Assert.Equal(10, descending.LengthAbs);
    Assert.Equal(5, descending.Midpoint);
    Assert.True(descending.Contains(5));
    Assert.False(descending.Contains(11));
    Assert.Equal(10, descending.Clamp(11));
    Assert.Equal(0, descending.Clamp(-1));

    var ascending = new InclusiveRange<int>(0, 10);
    Assert.True(ascending.Growing);
    Assert.Equal(10, ascending.LengthSigned);
    Assert.Equal(0, ascending.Start);
    Assert.Equal(10, ascending.End);
    Assert.Equal(0, InclusiveRange<int>.UnitInterval.Min);
    Assert.Equal(1, InclusiveRange<int>.UnitInterval.Max);
    Assert.Equal(-1, InclusiveRange<int>.SymmetricUnitInterval.Min);
    Assert.Equal(1, InclusiveRange<int>.SymmetricUnitInterval.Max);
    Assert.Equal(new InclusiveRange<int>(-5, 5), InclusiveRange<int>.SymmetricInterval(5));
  }

  /// <summary>Equal endpoints and NaN endpoints are rejected with descriptive exceptions.</summary>
  [Fact]
  public void RejectsEqualAndNaNEndpoints() {
    Assert.Throws<ArgumentException>(() => new InclusiveRange<int>(5, 5));
    Assert.Throws<ArgumentException>(() => new InclusiveRange<double>(1, 1));
    foreach (var (start, end) in new[] {
      (float.NaN, 1f),
      (0f, float.NaN),
      (float.NaN, float.NaN)
    }) {
      var ex = Assert.Throws<ArgumentException>(() => new InclusiveRange<float>(start, end));
      Assert.Contains("NaN", ex.Message, StringComparison.Ordinal);
    }
    foreach (var (start, end) in new[] {
      (double.NaN, 1d),
      (0d, double.NaN),
      (double.NaN, double.NaN)
    }) {
      var ex = Assert.Throws<ArgumentException>(() => new InclusiveRange<double>(start, end));
      Assert.Contains("NaN", ex.Message, StringComparison.Ordinal);
    }
  }

  /// <summary>Midpoint uses overflow-safe arithmetic for extreme integer and floating-point bounds.</summary>
  [Fact]
  public void MidpointHandlesExtremeValues() {
    foreach (var (start, end) in new[] {
      (int.MinValue, int.MaxValue),
      (int.MaxValue, int.MinValue),
      (int.MaxValue, int.MaxValue - 1),
      (int.MaxValue, int.MaxValue - 2),
      (int.MinValue, int.MinValue + 1),
      (int.MinValue, int.MinValue + 2),
      (int.MaxValue, 0),
      (int.MinValue, 0),
      (int.MaxValue, -1),
      (int.MinValue, 1),
      (2, 3),
      (-3, -2),
      (-3, 2),
      (-2, 3),
      (10, 0),
      (0, 10)
    }) {
      var range = new InclusiveRange<int>(start, end);
      var expected = (int) (((long) start + end) / 2);
      Assert.Equal(expected, range.Midpoint);
      Assert.Equal(range.Midpoint, new InclusiveRange<int>(end, start).Midpoint);
    }

    foreach (var (start, end) in new[] {
      (long.MinValue, long.MaxValue),
      (long.MaxValue, long.MinValue),
      (long.MaxValue, long.MaxValue - 1),
      (long.MinValue, long.MinValue + 1),
      (long.MaxValue, 0L),
      (long.MinValue, 0L),
      (-3L, -2L)
    }) {
      var range = new InclusiveRange<long>(start, end);
      var expected = (long) BigInteger.Divide(new BigInteger(start) + end, 2);
      Assert.Equal(expected, range.Midpoint);
      Assert.Equal(range.Midpoint, new InclusiveRange<long>(end, start).Midpoint);
    }

    foreach (var (start, end) in new[] {
      (ulong.MinValue, ulong.MaxValue),
      (ulong.MaxValue, ulong.MinValue),
      (ulong.MaxValue, ulong.MaxValue - 1),
      (ulong.MinValue, 1UL)
    }) {
      var range = new InclusiveRange<ulong>(start, end);
      var expected = (ulong) BigInteger.Divide(new BigInteger(start) + end, 2);
      Assert.Equal(expected, range.Midpoint);
      Assert.Equal(range.Midpoint, new InclusiveRange<ulong>(end, start).Midpoint);
    }

    Assert.Equal((byte) 127, new InclusiveRange<byte>(0, 255).Midpoint);
    Assert.Equal((byte) 128, new InclusiveRange<byte>(1, 255).Midpoint);

    var floatMax = float.MaxValue;
    Assert.Equal(0f, new InclusiveRange<float>(-floatMax, floatMax).Midpoint);
    Assert.Equal(floatMax / 4 + floatMax / 2, new InclusiveRange<float>(floatMax / 2, floatMax).Midpoint);
    Assert.Equal(
      floatMax / 4 + floatMax / 2,
      new InclusiveRange<float>(floatMax, floatMax / 2).Midpoint);
    Assert.Equal(
      -(floatMax / 4 + floatMax / 2),
      new InclusiveRange<float>(-floatMax, -floatMax / 2).Midpoint);

    var doubleMax = double.MaxValue;
    Assert.Equal(0d, new InclusiveRange<double>(-doubleMax, doubleMax).Midpoint);
    Assert.Equal(doubleMax / 4 + doubleMax / 2, new InclusiveRange<double>(doubleMax / 2, doubleMax).Midpoint);
    Assert.Equal(
      doubleMax / 4 + doubleMax / 2,
      new InclusiveRange<double>(doubleMax, doubleMax / 2).Midpoint);
    Assert.Equal(
      -(doubleMax / 4 + doubleMax / 2),
      new InclusiveRange<double>(-doubleMax, -doubleMax / 2).Midpoint);

    var decimalMax = decimal.MaxValue;
    Assert.Equal(
      decimalMax / 4 + decimalMax / 2,
      new InclusiveRange<decimal>(decimalMax / 2, decimalMax).Midpoint);
  }

  /// <summary>Projection, clamping, offsets, and descending ranges follow the documented contract.</summary>
  [Fact]
  public void ProjectionAndClamping() {
    var ascending = new InclusiveRange<int>(0, 10);
    Assert.Equal(0, ascending.Project(0, InclusiveRange<int>.UnitInterval));
    Assert.Equal(1, ascending.Project(10, InclusiveRange<int>.UnitInterval));
    Assert.Equal(0, ascending.Project(5, InclusiveRange<int>.UnitInterval));
    Assert.Equal(5, ascending.Project(5, new InclusiveRange<int>(10, 0)));
    Assert.Equal(1, ascending.ProjectClamped(20, InclusiveRange<int>.UnitInterval));
    Assert.Equal(0, ascending.ProjectClamped(-20, InclusiveRange<int>.UnitInterval));
    Assert.Equal(3, ascending.ValueOffset(3));
    Assert.Throws<ArgumentException>(() => ascending.ValueOffset(11));

    var descending = new InclusiveRange<float>(10f, 0f);
    Assert.InRange(descending.Project(5f, InclusiveRange<float>.UnitInterval), 0.499f, 0.501f);
    Assert.Equal(5f, new InclusiveRange<float>(0f, 10f).Project(5f, new InclusiveRange<float>(10f, 0f)));

    var negative = new InclusiveRange<int>(-10, -2);
    Assert.Equal(-10, negative.Clamp(-20));
    Assert.Equal(-2, negative.Clamp(0));
    Assert.Equal(-6, negative.Midpoint);
  }

  /// <summary>Scaling operators preserve range ordering, support descending results, and reject invalid scalars.</summary>
  [Fact]
  public void ScalingOperatorsHandleValidAndInvalidScalars() {
    Assert.Equal(new InclusiveRange<int>(3, 6), new InclusiveRange<int>(1, 2) * 3);
    Assert.Equal(new InclusiveRange<int>(-1, -2), new InclusiveRange<int>(1, 2) * -1);
    Assert.Equal(new InclusiveRange<int>(1, 2), new InclusiveRange<int>(3, 6) / 3);
    Assert.Equal(new InclusiveRange<int>(-1, -2), new InclusiveRange<int>(3, 6) / -3);
    Assert.Equal(new InclusiveRange<float>(2f, 4f), new InclusiveRange<float>(1f, 2f) * 2f);
    Assert.Equal(new InclusiveRange<double>(1d, 2d), new InclusiveRange<double>(2d, 4d) / 2d);
    Assert.Equal(new InclusiveRange<float>(-0.5f, 0.5f), InclusiveRange<float>.SymmetricUnitInterval / 2f);

    Assert.Throws<ArgumentException>(() => new InclusiveRange<int>(1, 2) * 0);
    Assert.Throws<DivideByZeroException>(() => new InclusiveRange<int>(1, 2) / 0);
    Assert.Throws<ArgumentException>(() => new InclusiveRange<float>(1f, 2f) * 0f);
    Assert.Throws<DivideByZeroException>(() => new InclusiveRange<float>(1f, 2f) / 0f);
    Assert.Throws<ArgumentException>(() => new InclusiveRange<double>(1d, 2d) * 0d);
    Assert.Throws<DivideByZeroException>(() => new InclusiveRange<double>(1d, 2d) / 0d);

    foreach (var bad in new[] { float.NaN, float.PositiveInfinity, float.NegativeInfinity }) {
      var multiply = Assert.Throws<ArgumentOutOfRangeException>(() => new InclusiveRange<float>(1f, 2f) * bad);
      Assert.Equal("right", multiply.ParamName);
      var divide = Assert.Throws<ArgumentOutOfRangeException>(() => new InclusiveRange<float>(1f, 2f) / bad);
      Assert.Equal("right", divide.ParamName);
    }

    Assert.Throws<OverflowException>(() => new InclusiveRange<int>(int.MaxValue - 1, int.MaxValue) * 2);
    Assert.Throws<OverflowException>(() => new InclusiveRange<int>(int.MinValue, int.MinValue + 2) * -1);
    Assert.Throws<OverflowException>(() => new InclusiveRange<int>(int.MinValue, 0) / -1);
    Assert.Throws<ArgumentException>(() => new InclusiveRange<float>(float.MaxValue / 2, float.MaxValue) * 2f);
    Assert.Throws<ArgumentException>(() => new InclusiveRange<double>(double.MaxValue / 2, double.MaxValue) * 2d);
    Assert.Throws<ArgumentException>(() => new InclusiveRange<float>(float.MaxValue / 2, float.MaxValue) / float.Epsilon);
    Assert.Throws<ArgumentException>(() => new InclusiveRange<int>(1, 2) / 3);
    Assert.Throws<ArgumentException>(() => new InclusiveRange<float>(float.Epsilon, float.Epsilon * 2f) * float.Epsilon);
    Assert.Throws<ArgumentException>(() => new InclusiveRange<float>(float.Epsilon, float.Epsilon * 2f) / float.MaxValue);
  }
}
