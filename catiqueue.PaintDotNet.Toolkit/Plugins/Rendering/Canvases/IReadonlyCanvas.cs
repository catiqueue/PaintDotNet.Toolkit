using catiqueue.PaintDotNet.Toolkit.Math;

namespace catiqueue.PaintDotNet.Toolkit.Plugins.Rendering;

/// <summary>A read-only indexed view over a region using absolute coordinates.</summary>
public interface IReadonlyCanvas<out T> {
  /// <summary>Reads the pixel at the supplied absolute coordinate.</summary>
  T this[Vector2<int> pos] => Read(pos);

  /// <summary>The absolute-coordinate bounds covered by this canvas.</summary>
  Bounds<int> Bounds { get; }

  /// <summary>Reads the pixel at the supplied absolute coordinate.</summary>
  T Read(Vector2<int> pos);
}
