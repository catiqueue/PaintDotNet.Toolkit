using System;
using catiqueue.PaintDotNet.Toolkit.Math;
using Xunit;

namespace catiqueue.PaintDotNet.Toolkit.Tests.Math;

/// <summary>Tests for <see cref="MathHelpers"/> numeric helpers.</summary>
public sealed class MathHelpersTests {
  /// <summary>Round uses nearest with halves away from zero and checks overflow.</summary>
  [Fact]
  public void RoundHandlesHalfwayValuesAndOverflow() {
    Assert.Equal(0, MathHelpers.Round(0.49f));
    Assert.Equal(1, MathHelpers.Round(0.5f));
    Assert.Equal(2, MathHelpers.Round(1.5f));
    Assert.Equal(3, MathHelpers.Round(2.5f));
    Assert.Equal(0, MathHelpers.Round(-0.49f));
    Assert.Equal(-1, MathHelpers.Round(-0.5f));
    Assert.Equal(-2, MathHelpers.Round(-1.5f));
    Assert.Equal(int.MaxValue - 127, MathHelpers.Round(2147483520f));
    Assert.Equal(int.MinValue, MathHelpers.Round(-2147483648f));

    foreach (var bad in new[] {
      float.NaN,
      float.PositiveInfinity,
      float.NegativeInfinity,
      2147483648f,
      -2147483904f,
      float.MaxValue,
      float.MinValue
    }) {
      Assert.Throws<OverflowException>(() => MathHelpers.Round(bad));
    }

    Assert.Equal(new Vector2<int>(2, -3), MathHelpers.Round(new Vector2<float>(1.5f, -2.5f)));
    Assert.Throws<OverflowException>(() => MathHelpers.Round(new Vector2<float>(1f, float.NaN)));
    Assert.Throws<OverflowException>(() => MathHelpers.Round(new Vector2<float>(float.PositiveInfinity, 1f)));

    static int ExpectedRound(float value) {
      double exact = value;
      return exact >= 0 ? (int) System.Math.Floor(exact + 0.5) : -(int) System.Math.Floor(-exact + 0.5);
    }

    foreach (var whole in new[] { -4097, -2, -1, 0, 1, 2, 4097 }) {
      foreach (var fraction in new[] { 0f, 0.125f, 0.49f, 0.5f, 0.51f, 0.875f }) {
        var positive = whole + fraction;
        Assert.Equal(ExpectedRound(positive), MathHelpers.Round(positive));
        Assert.Equal(ExpectedRound(-positive), MathHelpers.Round(-positive));
      }
    }
  }

  /// <summary>Precision validates its bounds and maps endpoints and levels safely.</summary>
  [Fact]
  public void PrecisionValidatesAndQuantizes() {
    Assert.Equal("precision", Assert.Throws<ArgumentOutOfRangeException>(() => MathHelpers.Precision(0, 255, 1)).ParamName);
    Assert.Equal("precision", Assert.Throws<ArgumentOutOfRangeException>(() => MathHelpers.Precision(0, 255, 0)).ParamName);
    Assert.Equal("precision", Assert.Throws<ArgumentOutOfRangeException>(() => MathHelpers.Precision(0, 255, -5)).ParamName);
    Assert.Equal("maxValue", Assert.Throws<ArgumentOutOfRangeException>(() => MathHelpers.Precision(0, 0, 2)).ParamName);
    Assert.Equal("maxValue", Assert.Throws<ArgumentOutOfRangeException>(() => MathHelpers.Precision(0, -1, 2)).ParamName);
    Assert.Equal("value", Assert.Throws<ArgumentOutOfRangeException>(() => MathHelpers.Precision(-1, 255, 2)).ParamName);
    Assert.Equal("value", Assert.Throws<ArgumentOutOfRangeException>(() => MathHelpers.Precision(256, 255, 2)).ParamName);

    for (var maxValue = 1; maxValue <= 8; maxValue++) {
      for (var precision = 2; precision <= 8; precision++) {
        for (var value = 0; value <= maxValue; value++) {
          var result = MathHelpers.Precision(value, maxValue, precision);
          Assert.InRange(result, 0, maxValue);
        }
      }
    }

    Assert.Equal(0, MathHelpers.Precision(0, 255, 2));
    Assert.Equal(255, MathHelpers.Precision(255, 255, 2));
    Assert.Equal(0, MathHelpers.Precision(0, 255, 255));
    Assert.Equal(255, MathHelpers.Precision(255, 255, 255));
    Assert.Equal(0, MathHelpers.Precision(0, 1, 2));
    Assert.Equal(1, MathHelpers.Precision(1, 1, 2));
    Assert.Equal(0, MathHelpers.Precision(0, int.MaxValue, 2));
    Assert.Equal(int.MaxValue, MathHelpers.Precision(int.MaxValue, int.MaxValue, 2));
    Assert.Equal(int.MaxValue, MathHelpers.Precision(int.MaxValue, int.MaxValue, int.MaxValue));
    Assert.Equal(0, MathHelpers.Precision(0, int.MaxValue, int.MaxValue));

    foreach (var (value, maxValue, precision) in new[] {
      (1, int.MaxValue, int.MaxValue),
      (int.MaxValue / 2, int.MaxValue, 2),
      (int.MaxValue / 2 + 1, int.MaxValue, 2),
      (int.MaxValue - 1, int.MaxValue, 255),
      (123456789, int.MaxValue, 1024)
    }) {
      Assert.InRange(MathHelpers.Precision(value, maxValue, precision), 0, maxValue);
    }
  }

  /// <summary>Scale, ScaleClamped, and SafeDivide handle normal and edge cases.</summary>
  [Fact]
  public void ScaleAndSafeDivide() {
    Assert.Equal(5f, MathHelpers.Scale(5f, new InclusiveRange<float>(0f, 10f), new InclusiveRange<float>(0f, 10f)));
    Assert.Equal(0.5f, MathHelpers.Scale(5f, new InclusiveRange<float>(0f, 10f), InclusiveRange<float>.UnitInterval));
    Assert.Equal(1f, MathHelpers.ScaleClamped(15f, new InclusiveRange<float>(0f, 10f), InclusiveRange<float>.UnitInterval));
    Assert.Equal(0f, MathHelpers.ScaleClamped(-5f, new InclusiveRange<float>(0f, 10f), InclusiveRange<float>.UnitInterval));

    Assert.Equal(2.5f, MathHelpers.SafeDivide(5f, 2f));
    Assert.Equal(0f, MathHelpers.SafeDivide(5f, 0f));
    Assert.Equal(0f, MathHelpers.SafeDivide(5f, float.Epsilon));
    Assert.Equal(-3f, MathHelpers.SafeDivide(5f, 0f, -3f));
    Assert.Equal(0f, MathHelpers.SafeDivide(float.PositiveInfinity, 2f));
    Assert.Equal(0f, MathHelpers.SafeDivide(float.NaN, 2f));
  }

  /// <summary>Array indexing and primality helpers handle boundaries and known values.</summary>
  [Fact]
  public void ArrayIndexAndPrimality() {
    Assert.Equal(0, MathHelpers.Array2DAccessTo1D(new Vector2<int>(0, 0), 7));
    Assert.Equal(7, MathHelpers.Array2DAccessTo1D(new Vector2<int>(0, 1), 7));
    Assert.Equal(7 * 3 + 4, MathHelpers.Array2DAccessTo1D(new Vector2<int>(4, 3), 7));

    Assert.False(MathHelpers.IsPrime(-5));
    Assert.False(MathHelpers.IsPrime(0));
    Assert.False(MathHelpers.IsPrime(1));
    Assert.True(MathHelpers.IsPrime(2));
    Assert.True(MathHelpers.IsPrime(3));
    Assert.False(MathHelpers.IsPrime(4));
    Assert.True(MathHelpers.IsPrime(5));
    Assert.False(MathHelpers.IsPrime(9));
    Assert.True(MathHelpers.IsPrime(97));
    Assert.False(MathHelpers.IsPrime(100));
  }
}
