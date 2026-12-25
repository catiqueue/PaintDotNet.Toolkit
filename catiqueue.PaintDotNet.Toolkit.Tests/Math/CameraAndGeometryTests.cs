using System;
using catiqueue.PaintDotNet.Toolkit.Math;
using Xunit;

namespace catiqueue.PaintDotNet.Toolkit.Tests.Math;

/// <summary>Tests for angles, <see cref="PixelCamera"/>, and geometry value types.</summary>
public sealed class CameraAndGeometryTests {
  /// <summary>Angles validate their domains, preserve value semantics, and convert.</summary>
  [Fact]
  public void AnglesValidateAndConvert() {
    var zero = new DegreeAngle(0);
    var right = new DegreeAngle(90);
    var half = new DegreeAngle(180);
    var full = new DegreeAngle(360);
    Assert.Equal(0d, zero.Value);
    Assert.Equal(90d, right.Value);
    Assert.Equal(180d, half.Value);
    Assert.Equal(360d, full.Value);
    Assert.Equal(0d, new DegreeAngle().Value);
    Assert.Equal(right, new DegreeAngle(90));
    var updated = right with { Value = 45d };
    Assert.Equal(45d, updated.Value);
    Assert.Equal(90d, right.Value);

    foreach (var bad in new[] {
      -0.0001d,
      360.0001d,
      double.NaN,
      double.PositiveInfinity,
      double.NegativeInfinity,
      double.MaxValue,
      double.MinValue
    }) {
      Assert.Equal("value", Assert.Throws<ArgumentOutOfRangeException>(() => new DegreeAngle(bad)).ParamName);
      Assert.Equal("value", Assert.Throws<ArgumentOutOfRangeException>(() => right with { Value = bad }).ParamName);
    }

    var pi = new Radian(System.Math.PI);
    var tau = new Radian(System.Math.Tau);
    Assert.Equal(0d, new Radian().Value);
    Assert.Equal(pi, new Radian(System.Math.PI));
    var halfRadians = pi with { Value = System.Math.PI / 2 };
    Assert.Equal(System.Math.PI / 2, halfRadians.Value);
    Assert.Equal(System.Math.PI, pi.Value);
    foreach (var bad in new[] {
      -0.0001d,
      System.Math.Tau + 0.0001d,
      double.NaN,
      double.PositiveInfinity,
      double.NegativeInfinity,
      double.MaxValue,
      double.MinValue
    }) {
      Assert.Equal("value", Assert.Throws<ArgumentOutOfRangeException>(() => new Radian(bad)).ParamName);
      Assert.Equal("value", Assert.Throws<ArgumentOutOfRangeException>(() => pi with { Value = bad }).ParamName);
    }

    Assert.Equal(0d, ((Radian) zero).Value);
    Assert.Equal(System.Math.PI, ((Radian) half).Value, 12);
    Assert.Equal(System.Math.Tau, ((Radian) full).Value, 12);
    Assert.Equal(0d, ((DegreeAngle) new Radian(0)).Value);
    Assert.Equal(180d, ((DegreeAngle) pi).Value, 9);
    Assert.Equal(360d, ((DegreeAngle) tau).Value, 9);
  }

  /// <summary>PixelCamera default, custom, and rotated transforms map screen coordinates to world space.</summary>
  [Fact]
  public void PixelCameraTransforms() {
    var defaultCamera = PixelCamera.Default;
    Assert.Equal(new Vector2<float>(0, 0), defaultCamera.Position);
    Assert.Equal(0d, defaultCamera.Rotation.Value);
    Assert.Equal(new Size<int>(800, 600), defaultCamera.Viewport);
    Assert.Equal(1f, defaultCamera.Zoom);
    Assert.Equal(new Vector2<float>(-400, -300), defaultCamera.ScreenToWorld(new Vector2<int>(0, 0)));
    Assert.Equal(new Vector2<float>(400, 300), defaultCamera.ScreenToWorld(new Vector2<int>(800, 600)));
    Assert.Equal(new Vector2<float>(0, 0), defaultCamera.ScreenToWorld(new Vector2<int>(400, 300)));

    var custom = new PixelCamera(new Vector2<float>(10, -5), new Size<int>(4, 2)) {
      Zoom = 2f,
      Position = new Vector2<float>(10, -5)
    };
    Assert.Equal(new Vector2<float>(9, -5.5f), custom.ScreenToWorld(new Vector2<int>(0, 0)));
    Assert.Equal(new Vector2<float>(11, -4.5f), custom.ScreenToWorld(new Vector2<int>(4, 2)));
    Assert.Equal(new Vector2<float>(10, -5), custom.ScreenToWorld(new Vector2<int>(2, 1)));

    var rotated = new PixelCamera(new Vector2<float>(0, 0), new Size<int>(2, 2)) {
      Rotation = (Radian) new DegreeAngle(90)
    };
    var result = rotated.ScreenToWorld(new Vector2<int>(2, 1));
    Assert.Equal(0d, result.X, 6);
    Assert.Equal(-1d, result.Y, 6);

    var updated = custom with { Zoom = 4f, Position = new Vector2<float>(-7, 8) };
    Assert.Equal(4f, updated.Zoom);
    Assert.Equal(new Vector2<float>(-7, 8), updated.Position);
    Assert.Equal(2f, custom.Zoom);
  }

  /// <summary>PixelCamera rejects invalid viewport, position, zoom, and rotation values.</summary>
  [Fact]
  public void PixelCameraRejectsInvalidValues() {
    var defaultCamera = PixelCamera.Default;
    foreach (var viewport in new[] {
      new Size<int>(0, 600),
      new Size<int>(800, 0),
      new Size<int>(-1, 600),
      new Size<int>(800, -1),
      new Size<int>(int.MinValue, 600),
      new Size<int>(800, int.MinValue)
    }) {
      Assert.Equal("Viewport", Assert.Throws<ArgumentOutOfRangeException>(
        () => new PixelCamera(new Vector2<float>(0, 0), viewport)).ParamName);
      Assert.Equal("Viewport", Assert.Throws<ArgumentOutOfRangeException>(
        () => defaultCamera with { Viewport = viewport }).ParamName);
    }

    foreach (var position in new[] {
      new Vector2<float>(float.NaN, 0),
      new Vector2<float>(0, float.NaN),
      new Vector2<float>(float.PositiveInfinity, 0),
      new Vector2<float>(0, float.NegativeInfinity),
      new Vector2<float>(float.NaN, float.PositiveInfinity)
    }) {
      Assert.Equal("Position", Assert.Throws<ArgumentOutOfRangeException>(
        () => new PixelCamera(position, new Size<int>(800, 600))).ParamName);
      Assert.Equal("Position", Assert.Throws<ArgumentOutOfRangeException>(
        () => defaultCamera with { Position = position }).ParamName);
    }

    foreach (var zoom in new[] {
      0f,
      -0f,
      -1f,
      -100f,
      0.5f,
      -0.5f,
      MathF.BitDecrement(0.5f),
      float.NaN,
      float.PositiveInfinity,
      float.NegativeInfinity
    }) {
      Assert.Equal("Zoom", Assert.Throws<ArgumentOutOfRangeException>(
        () => new PixelCamera(new Vector2<float>(0, 0), new Size<int>(800, 600)) { Zoom = zoom }).ParamName);
      Assert.Equal("Zoom", Assert.Throws<ArgumentOutOfRangeException>(
        () => defaultCamera with { Zoom = zoom }).ParamName);
    }

    Assert.Throws<ArgumentOutOfRangeException>(
      () => _ = defaultCamera with { Rotation = new Radian(double.NaN) });
    Assert.Equal(MathF.BitIncrement(0.5f), new PixelCamera(new Vector2<float>(0, 0), new Size<int>(1, 1)) {
      Zoom = MathF.BitIncrement(0.5f)
    }.Zoom);
  }

  /// <summary>Bounds, Size, and Vector2 value types expose the expected geometry behavior.</summary>
  [Fact]
  public void GeometryValueTypes() {
    var bounds = new Bounds<int>(new Vector2<int>(10, 20), new Size<int>(5, 7));
    Assert.Equal(10, bounds.Left);
    Assert.Equal(20, bounds.Top);
    Assert.Equal(15, bounds.Right);
    Assert.Equal(27, bounds.Bottom);
    Assert.True(bounds.Contains(new Vector2<int>(10, 20)));
    Assert.True(bounds.Contains(new Vector2<int>(14, 26)));
    Assert.False(bounds.Contains(new Vector2<int>(15, 20)));
    Assert.False(bounds.Contains(new Vector2<int>(10, 27)));
    Assert.False(bounds.Contains(new Vector2<int>(9, 20)));
    Assert.False(bounds.Contains(new Vector2<int>(10, 19)));
    Assert.Equal(bounds, new Bounds<int>(new Vector2<int>(10, 20), new Size<int>(5, 7)));
    Assert.NotEqual(bounds, bounds with { Size = new Size<int>(6, 7) });
    Assert.Equal(new Size<int>(0, 0), default(Bounds<int>).Size);
    Assert.Equal(16, (bounds with { Size = new Size<int>(6, 8) }).Right);

    var size = new Size<int>(5, 7);
    Assert.Equal(new Vector2<int>(5, 7), size.ToVector2());
    Assert.Equal(new Size<int>(6, 8), size + 1);
    Assert.Equal(new Size<int>(4, 6), size - 1);
    Assert.Equal(new Size<int>(10, 14), size * 2);
    Assert.Equal(new Size<int>(2, 3), size / 2);
    Assert.Equal(new Size<long>(5, 7), size.ToType<long>());

    var vector = new Vector2<int>(3, 4);
    Assert.Equal(new Vector2<int>(4, 5), vector + 1);
    Assert.Equal(new Vector2<int>(7, 9), vector + new Vector2<int>(4, 5));
    Assert.Equal(new Vector2<int>(0, 0), vector - new Vector2<int>(3, 4));
    Assert.Equal(new Vector2<int>(6, 8), vector * 2);
    Assert.Equal(new Vector2<int>(1, 2), vector / 2);
    Assert.Equal(new Vector2<int>(1, 0), vector % new Vector2<int>(2, 2));
    Assert.Equal(new Vector2<long>(3, 4), vector.ToType<long>());
  }
}
