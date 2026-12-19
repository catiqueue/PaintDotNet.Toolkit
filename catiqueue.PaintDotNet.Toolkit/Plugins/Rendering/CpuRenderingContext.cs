using catiqueue.PaintDotNet.Toolkit.Math;
using PaintDotNet;
using PaintDotNet.Imaging;

namespace catiqueue.PaintDotNet.Toolkit.Plugins.Rendering;

/// <summary>
/// Concrete rendering context for CPU effects. It wraps the locked source and destination
/// regions and exposes absolute-coordinate draw/read helpers. The destination region starts
/// at <c>outputBlockOffset</c> in document space, so drawing at absolute pixel positions
/// maps correctly into the output buffer.
/// </summary>
// TODO :)
public sealed class CpuRenderingContext<TPixel>(
  RegionPtr<TPixel> sourceRegion, RegionPtr<TPixel> destinationRegion, Vector2<int> outputBlockOffset) : IRenderingContext<TPixel>
  where TPixel : unmanaged, INaturalPixelInfo
{
  /// <summary>The read-only source canvas, anchored at the origin.</summary>
  public IReadonlyCanvas<TPixel> Source { get; } = new RegionPtrWrapper<TPixel>(sourceRegion, Vector2<int>.Zero);

  /// <summary>The writable destination canvas, anchored at the output block's document offset.</summary>
  public ICanvas<TPixel> Destination { get; } = new RegionPtrWrapper<TPixel>(destinationRegion, outputBlockOffset);

  /// <summary>Copies the source pixel at the same absolute position into the destination.</summary>
  public void DrawFromSource(Vector2<int> pos) => Destination[pos] = Source[pos];

  /// <summary>Writes a pixel value at an absolute document position.</summary>
  public void Draw(Vector2<int> pos, TPixel value) => Destination[pos] = value;

  /// <summary>Reads a source pixel at an absolute document position.</summary>
  public TPixel Read(Vector2<int> pos) => Source[pos];
}

/// <summary>
/// Pixel-level rendering surface exposed to CPU plugins. Canvas bounds and indices are
/// expressed in absolute document coordinates; implementations translate into underlying
/// buffer storage internally.
/// </summary>
public interface IRenderingContext<TPixel> where TPixel : unmanaged, INaturalPixelInfo {
  /// <summary>The region that must be rendered (the effect output/drawing area).</summary>
  Bounds<int> DrawingArea => Destination.Bounds;

  /// <summary>The full source bitmap bounds available for reading.</summary>
  Bounds<int> RealArea => Source.Bounds;

  IReadonlyCanvas<TPixel> Source { get; }
  ICanvas<TPixel> Destination { get; }

  /// <summary>Copies the source pixel at this absolute coordinate into the destination.</summary>
  void DrawFromSource(Vector2<int> pos);

  /// <summary>Writes a pixel value at this absolute coordinate.</summary>
  void Draw(Vector2<int> pos, TPixel value);

  /// <summary>Reads the source pixel at this absolute coordinate.</summary>
  TPixel Read(Vector2<int> pos);
}

/// <summary>A read-only indexed view over a region using absolute coordinates.</summary>
public interface IReadonlyCanvas<out T> {
  /// <summary>Reads the pixel at the supplied absolute coordinate.</summary>
  T this[Vector2<int> pos] => Read(pos);

  /// <summary>The absolute-coordinate bounds covered by this canvas.</summary>
  Bounds<int> Bounds { get; }

  /// <summary>Reads the pixel at the supplied absolute coordinate.</summary>
  T Read(Vector2<int> pos);
}

/// <summary>A writable indexed view over a region using absolute coordinates.</summary>
public interface ICanvas<T> : IReadonlyCanvas<T> {
  /// <summary>Reads or writes the pixel at the supplied absolute coordinate.</summary>
  new T this[Vector2<int> pos] {
    get => Read(pos);
    set => Draw(pos, value);
  }

  /// <summary>Writes a pixel value at the supplied absolute coordinate.</summary>
  void Draw(Vector2<int> pos, T value);
}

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
