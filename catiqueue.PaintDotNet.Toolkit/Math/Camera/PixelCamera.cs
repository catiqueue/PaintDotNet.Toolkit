using System;

namespace catiqueue.PaintDotNet.Toolkit.Math;

/// <summary>
/// Default 2D camera used by the examples. It maps viewport pixels to world space by:
/// centering the viewport, applying rotation, dividing by zoom, then adding the camera position.
/// </summary>
public sealed record PixelCamera : ICamera {
  /// <summary>A sensible default camera looking at the origin with an 800x600 viewport.</summary>
  public static PixelCamera Default { get; } = new(new(0, 0), new(800, 600));

  /// <summary>The camera's world-space position (translation applied after zoom).</summary>
  public Vector2<float> Position {
    get;
    init => field = float.IsFinite(value.X) && float.IsFinite(value.Y)
      ? value
      : throw new ArgumentOutOfRangeException(nameof(Position), value, "Camera position components must be finite.");
  }

  /// <summary>The camera's rotation, applied before zoom and translation.</summary>
  public Radian Rotation { get; init; }

  /// <summary>The size of the screen viewport in pixels.</summary>
  public Size<int> Viewport {
    get;
    init => field = value.Width > 0 && value.Height > 0
      ? value
      : throw new ArgumentOutOfRangeException(nameof(Viewport), value, "Viewport width and height must be positive.");
  }

  /// <summary>
  /// Zoom factor. Validated on initialization so the camera's transform never divides by zero,
  /// accepts a non-finite value, or collapses near the origin.
  /// </summary>
  public float Zoom {
    get;
    init => field = float.IsFinite(value) && value > 0.5f
      ? value
      : throw new ArgumentOutOfRangeException(nameof(Zoom), value, "Zoom must be finite and greater than 0.5.");
  }

  /// <summary>Creates a camera with a position and viewport, defaulting to no rotation and zoom 1.</summary>
  public PixelCamera(Vector2<float> position, Size<int> viewport) {
    Position = position;
    Viewport = viewport;
    Rotation = Radian.Zero;
    Zoom = 1f;
  }

  /// <summary>
  /// Converts a screen pixel to world coordinates. The order of operations mirrors how
  /// a camera is usually described: center the image on screen, rotate it, scale by zoom,
  /// then move the camera in world space.
  /// </summary>
  public Vector2<float> ScreenToWorld(Vector2<int> input) {
    var pixelFloat = input.ToType<float>();
    var viewportSize = Viewport.ToVector2().ToType<float>();
    var centered = pixelFloat - viewportSize * 0.5f;
    var (sin, cos) = MathF.SinCos((float)Rotation.Value);
    var rotated = new Vector2<float>() {
      X = centered.X * cos + centered.Y * sin,
      Y = -centered.X * sin + centered.Y * cos
    };
    var zoomed = rotated / Zoom;
    var shifted = zoomed + Position;
    return shifted;
  }
}
