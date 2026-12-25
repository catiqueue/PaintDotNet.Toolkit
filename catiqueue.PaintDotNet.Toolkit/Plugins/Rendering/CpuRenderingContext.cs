using System;
using catiqueue.PaintDotNet.Toolkit.Math;
using PaintDotNet;
using PaintDotNet.Imaging;

namespace catiqueue.PaintDotNet.Toolkit.Plugins.Rendering;

/// <summary>
/// Concrete rendering context for CPU effects. It wraps the locked source and destination
/// regions and exposes both absolute-coordinate draw/read helpers and contiguous row spans.
/// </summary>
/// <remarks>
/// <para>
/// Coordinate contract: <see cref="Source"/> is anchored at the document origin
/// <c>(0, 0)</c> and its bounds are the full source bitmap
/// (<see cref="IRenderingContext{TPixel}.RealArea"/>).
/// <see cref="Destination"/> is anchored at the output block's document offset
/// (<c>outputBlockOffset</c>), so its bounds are the tile/block being rendered
/// (<see cref="IRenderingContext{TPixel}.DrawingArea"/>). <see cref="Draw"/>,
/// <see cref="DrawFromSource"/>, and <see cref="Read"/> always take absolute document
/// coordinates; the wrappers translate them into region-local buffer coordinates internally.
/// </para>
/// <para>
/// Row spans are zero-copy views over the locked rows: source row spans start at
/// <see cref="IRenderingContext{TPixel}.RealArea"/>.Left, destination row spans start at
/// <see cref="IRenderingContext{TPixel}.DrawingArea"/>.Left, and both preserve the underlying
/// region stride. Spans are valid only for the duration of the render locks and must not be
/// retained after <c>OnRender</c> returns.
/// </para>
/// </remarks>
public sealed class CpuRenderingContext<TPixel> : IRenderingContext<TPixel>
  where TPixel : unmanaged, INaturalPixelInfo
{
  private readonly RegionPtrWrapper<TPixel> _source;
  private readonly RegionPtrWrapper<TPixel> _destination;

  /// <summary>Creates a context around the locked source and destination regions.</summary>
  public CpuRenderingContext(
      RegionPtr<TPixel> sourceRegion,
      RegionPtr<TPixel> destinationRegion,
      Vector2<int> outputBlockOffset) {
    _source = new RegionPtrWrapper<TPixel>(sourceRegion, Vector2<int>.Zero);
    _destination = new RegionPtrWrapper<TPixel>(destinationRegion, outputBlockOffset);
    Source = _source;
    Destination = _destination;
  }

  /// <summary>The read-only source canvas, anchored at the document origin.</summary>
  public IReadonlyCanvas<TPixel> Source { get; }

  /// <summary>The full document size in pixels; never the size of an individual output tile.</summary>
  public Size<int> DocumentSize => Source.Bounds.Size;

  /// <summary>The writable destination canvas, anchored at the output block's document offset.</summary>
  public ICanvas<TPixel> Destination { get; }

  /// <summary>Returns the full source row at absolute Y, preserving the source region stride.</summary>
  public ReadOnlySpan<TPixel> GetSourceRowSpan(int y) => _source.GetReadOnlyRowSpan(y);

  /// <summary>Returns the full destination row at absolute Y, preserving the destination region stride.</summary>
  public Span<TPixel> GetDestinationRowSpan(int y) => _destination.GetRowSpan(y);

  /// <summary>Copies the source pixel at the same absolute position into the destination.</summary>
  public void DrawFromSource(Vector2<int> pos) => Destination[pos] = Source[pos];

  /// <summary>Writes a pixel value at an absolute document position.</summary>
  public void Draw(Vector2<int> pos, TPixel value) => Destination[pos] = value;

  /// <summary>Reads a source pixel at an absolute document position.</summary>
  public TPixel Read(Vector2<int> pos) => Source[pos];
}
