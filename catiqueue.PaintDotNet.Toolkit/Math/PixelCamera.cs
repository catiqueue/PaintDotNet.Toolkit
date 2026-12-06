using System;

namespace catiqueue.PaintDotNet.Toolkit.Math;

public sealed record PixelCamera : ICamera {
  private static InclusiveRange<float> IntolerableZoomRange { get; } = InclusiveRange<float>.SymmetricUnitInterval / 2;

  public static PixelCamera Default { get; } = new(new(0, 0), new(800, 600));

  public Vector2<float> Position { get; init; }
  public Radian Rotation { get; init; }
  public Size<int> Viewport { get; init; }
  public float Zoom { 
    get; 
    init => field = !IntolerableZoomRange.Contains(value) 
      ? value 
      : throw new ArgumentOutOfRangeException(nameof(Zoom), "Zoom cannot be zero (and i don't like it being near zero either)."); 
  }

  public PixelCamera(Vector2<float> position, Size<int> viewport) {
    Position = position;
    Viewport = viewport;
    Rotation = Radian.Zero;
    Zoom = 1f;
  }

  public Vector2<float> ScreenToWorld(Vector2<int> input) {
    var pixelFloat = input.ToType<float>();
    var viewportSize = Viewport.ToVector2().ToType<float>();
    var centered = pixelFloat - viewportSize * 0.5f;
    var (sin, cos) = MathF.SinCos((float) Rotation.Value);
    var rotated = new Vector2<float>() {
      X = centered.X * cos + centered.Y * sin,
      Y = -centered.X * sin + centered.Y * cos
    };
    var zoomed = rotated / Zoom;
    var shifted = zoomed + Position;
    return shifted;
  }
}