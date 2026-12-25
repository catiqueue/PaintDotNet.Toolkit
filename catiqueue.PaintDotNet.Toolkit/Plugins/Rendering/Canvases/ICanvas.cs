using System;
using catiqueue.PaintDotNet.Toolkit.Math;

namespace catiqueue.PaintDotNet.Toolkit.Plugins.Rendering;

/// <summary>
/// A writable indexed view over a region using absolute coordinates. A future GPU-backed canvas
/// can implement this over a texture/staging view while keeping the same absolute-coordinate
/// indexing, bounds validation, and row-span semantics as <see cref="RegionPtrWrapper{T}"/>.
/// </summary>
public interface ICanvas<T> : IReadonlyCanvas<T> {
  /// <summary>Reads or writes the pixel at the supplied absolute coordinate.</summary>
  new T this[Vector2<int> pos] {
    get => Read(pos);
    set => Draw(pos, value);
  }

  /// <summary>Writes a pixel value at the supplied absolute coordinate.</summary>
  void Draw(Vector2<int> pos, T value);

  /// <summary>
  /// Returns a writable span over the contiguous row at the supplied absolute Y coordinate.
  /// The span covers the full width of <see cref="IReadonlyCanvas{T}.Bounds"/> and is indexed
  /// from its left edge.
  /// </summary>
  /// <exception cref="ArgumentOutOfRangeException">The row is outside the canvas bounds.</exception>
  Span<T> GetRowSpan(int y);
}
