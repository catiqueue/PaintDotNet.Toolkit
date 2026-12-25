using System;
using catiqueue.PaintDotNet.Toolkit.Math;
using PaintDotNet.Imaging;

namespace catiqueue.PaintDotNet.Toolkit.Plugins.Rendering;

/// <summary>
/// Pixel-level rendering surface exposed to CPU plugins. Canvas bounds and indices are
/// expressed in absolute document coordinates; implementations translate into underlying
/// buffer storage internally. The safe absolute-coordinate API and contiguous row spans are
/// both part of the rendering contract.
/// </summary>
/// <remarks>
/// A future GPU-backed context can map onto this same contract without adding GPU classes to
/// the toolkit: <see cref="Source"/> and <see cref="Destination"/> would become texture or
/// backing-buffer views, <see cref="Draw"/>/<see cref="Read"/>/<see cref="DrawFromSource"/>
/// would map to shader or staging-buffer operations, and <see cref="GetSourceRowSpan"/>/
/// <see cref="GetDestinationRowSpan"/> would expose mapped staging rows (or a CPU readback
/// buffer) using the same absolute-coordinate and output-block-offset rules.
/// </remarks>
public interface IRenderingContext<TPixel> where TPixel : unmanaged, INaturalPixelInfo {
  /// <summary>The region that must be rendered (the effect output/drawing area).</summary>
  Bounds<int> DrawingArea => Destination.Bounds;

  /// <summary>The full source bitmap bounds available for reading.</summary>
  Bounds<int> RealArea => Source.Bounds;

  /// <summary>The full document size in pixels; never the size of an individual output tile.</summary>
  Size<int> DocumentSize => RealArea.Size;

  /// <summary>The full source bitmap canvas available for reading.</summary>
  IReadonlyCanvas<TPixel> Source { get; }

  /// <summary>The output canvas to write rendered pixels into.</summary>
  ICanvas<TPixel> Destination { get; }

  /// <summary>
  /// Returns a read-only span over the full source row at absolute document Y. Index 0 maps to
  /// <see cref="RealArea"/>.Left and the span length equals <see cref="RealArea"/>.Width.
  /// </summary>
  /// <exception cref="ArgumentOutOfRangeException">The row is outside the source bounds.</exception>
  ReadOnlySpan<TPixel> GetSourceRowSpan(int y);

  /// <summary>
  /// Returns a writable span over the full destination row at absolute document Y. Index 0
  /// maps to <see cref="Destination"/>.Bounds.Left and the span length equals the destination
  /// width. Spans are valid only while the render locks are held.
  /// </summary>
  /// <exception cref="ArgumentOutOfRangeException">The row is outside the destination bounds.</exception>
  Span<TPixel> GetDestinationRowSpan(int y);

  /// <summary>Copies the source pixel at this absolute coordinate into the destination.</summary>
  void DrawFromSource(Vector2<int> pos);

  /// <summary>Writes a pixel value at this absolute coordinate.</summary>
  void Draw(Vector2<int> pos, TPixel value);

  /// <summary>Reads the source pixel at this absolute coordinate.</summary>
  TPixel Read(Vector2<int> pos);
}
