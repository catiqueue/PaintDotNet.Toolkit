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

  /// <summary>The full document size in pixels; never the size of an individual output tile.</summary>
  public Size<int> DocumentSize => Source.Bounds.Size;

  /// <summary>The writable destination canvas, anchored at the output block's document offset.</summary>
  public ICanvas<TPixel> Destination { get; } = new RegionPtrWrapper<TPixel>(destinationRegion, outputBlockOffset);

  /// <summary>Copies the source pixel at the same absolute position into the destination.</summary>
  public void DrawFromSource(Vector2<int> pos) => Destination[pos] = Source[pos];

  /// <summary>Writes a pixel value at an absolute document position.</summary>
  public void Draw(Vector2<int> pos, TPixel value) => Destination[pos] = value;

  /// <summary>Reads a source pixel at an absolute document position.</summary>
  public TPixel Read(Vector2<int> pos) => Source[pos];
}
