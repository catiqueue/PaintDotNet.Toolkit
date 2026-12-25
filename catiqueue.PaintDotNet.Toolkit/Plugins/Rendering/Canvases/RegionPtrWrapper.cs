using System;
using catiqueue.PaintDotNet.Toolkit.Math;
using PaintDotNet;

namespace catiqueue.PaintDotNet.Toolkit.Plugins.Rendering;

/// <summary>
/// Adapts a Paint.NET <see cref="RegionPtr{T}"/> into an <see cref="ICanvas{T}"/> whose
/// public coordinates start at <c>regionOffset</c>. Reads, writes, and row spans validate
/// against the canvas bounds and then translate to region-local indices/rows, preserving the
/// region's stride when rows are not contiguous.
/// </summary>
public sealed class RegionPtrWrapper<T> : ICanvas<T> where T : unmanaged {
  private readonly RegionPtr<T> _region;
  private readonly Vector2<int> _regionOffset;
  // Capture the bounds once so the per-pixel checks below do not copy the value-type property.
  private readonly Bounds<int> _bounds;

  /// <summary>Creates a wrapper whose absolute coordinates start at <paramref name="regionOffset"/>.</summary>
  public RegionPtrWrapper(RegionPtr<T> region, Vector2<int> regionOffset) {
    _region = region;
    _regionOffset = regionOffset;
    _bounds = new Bounds<int>(regionOffset, new Size<int>(region.Width, region.Height));
  }

  /// <summary>The absolute-coordinate bounds of this wrapper.</summary>
  public Bounds<int> Bounds => _bounds;

  /// <summary>Reads a pixel, rejecting absolute coordinates outside this region.</summary>
  /// <exception cref="ArgumentOutOfRangeException">The coordinate is outside <see cref="Bounds"/>.</exception>
  public T Read(Vector2<int> pos) {
    if (!_bounds.Contains(pos))
      throw CreateCoordinateOutOfRange(pos);
    // Convert from absolute document coordinates to region-local buffer coordinates.
    pos -= _regionOffset;
    return _region[pos.X, pos.Y];
  }

  /// <summary>Writes a pixel, rejecting absolute coordinates outside this region.</summary>
  /// <exception cref="ArgumentOutOfRangeException">The coordinate is outside <see cref="Bounds"/>.</exception>
  public void Draw(Vector2<int> pos, T value) {
    if (!_bounds.Contains(pos))
      throw CreateCoordinateOutOfRange(pos);
    pos -= _regionOffset;
    _region[pos.X, pos.Y] = value;
  }

  /// <summary>
  /// Returns a read-only span over the contiguous row at absolute Y, respecting the region's
  /// stride. Index 0 maps to <see cref="Bounds"/>.Left.
  /// </summary>
  /// <exception cref="ArgumentOutOfRangeException">The row is outside <see cref="Bounds"/>.</exception>
  public ReadOnlySpan<T> GetReadOnlyRowSpan(int y)
    => _region.Rows[ToRegionRow(y)].Span;

  /// <summary>
  /// Returns a writable span over the contiguous row at absolute Y, respecting the region's
  /// stride. Index 0 maps to <see cref="Bounds"/>.Left.
  /// </summary>
  /// <exception cref="ArgumentOutOfRangeException">The row is outside <see cref="Bounds"/>.</exception>
  public Span<T> GetRowSpan(int y)
    => _region.Rows[ToRegionRow(y)].Span;

  /// <summary>Validates an absolute row coordinate and converts it to a region-local row index.</summary>
  private int ToRegionRow(int y) {
    if (y < _bounds.Top || y >= _bounds.Bottom)
      throw new ArgumentOutOfRangeException(
        nameof(y),
        y,
        $"Row y={y} is outside canvas bounds y=[{_bounds.Top}, {_bounds.Bottom}).");
    return y - _regionOffset.Y;
  }

  /// <summary>Builds a descriptive out-of-range exception naming the coordinate and bounds.</summary>
  private ArgumentOutOfRangeException CreateCoordinateOutOfRange(Vector2<int> pos)
    => new(
      nameof(pos),
      pos,
      $"Pixel coordinate ({pos.X}, {pos.Y}) is outside canvas bounds x=[{_bounds.Left}, {_bounds.Right}), " +
      $"y=[{_bounds.Top}, {_bounds.Bottom}).");
}
