using catiqueue.PaintDotNet.Toolkit.Math;
using PaintDotNet;

namespace catiqueue.PaintDotNet.Toolkit.Plugins.Rendering;

/// <summary>
/// Adapts a Paint.NET <see cref="RegionPtr{T}"/> into an <see cref="ICanvas{T}"/> whose
/// public coordinates start at <c>regionOffset</c>. Reads and writes validate against the
/// canvas bounds and then translate to region-local indices.
/// </summary>
public class RegionPtrWrapper<T>(RegionPtr<T> region, Vector2<int> regionOffset) : ICanvas<T> where T : unmanaged {
  /// <summary>The absolute-coordinate bounds of this wrapper.</summary>
  public Bounds<int> Bounds { get; } = new(regionOffset, new Size<int>(region.Width, region.Height));

  /// <summary>Reads a pixel, rejecting absolute coordinates outside this region.</summary>
  public T Read(Vector2<int> pos) {
    if (!Bounds.Contains(pos)) throw new System.ArgumentOutOfRangeException(nameof(pos));
    // Convert from absolute document coordinates to region-local buffer coordinates.
    pos -= regionOffset;
    return region[pos.X, pos.Y];
  }

  /// <summary>Writes a pixel, rejecting absolute coordinates outside this region.</summary>
  public void Draw(Vector2<int> pos, T value) {
    if (!Bounds.Contains(pos)) throw new System.ArgumentOutOfRangeException(nameof(pos));
    pos -= regionOffset;
    region[pos.X, pos.Y] = value;
  }
}
