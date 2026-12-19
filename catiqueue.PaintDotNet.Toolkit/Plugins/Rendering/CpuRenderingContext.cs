using catiqueue.PaintDotNet.Toolkit.Math;
using PaintDotNet;
using PaintDotNet.Imaging;

namespace catiqueue.PaintDotNet.Toolkit.Plugins.Rendering;

// TODO :)
public sealed class CpuRenderingContext<TPixel>(
  RegionPtr<TPixel> sourceRegion, RegionPtr<TPixel> destinationRegion, Vector2<int> outputBlockOffset) : IRenderingContext<TPixel> 
  where TPixel : unmanaged, INaturalPixelInfo 
{
  public IReadonlyCanvas<TPixel> Source { get; } = new RegionPtrWrapper<TPixel>(sourceRegion, Vector2<int>.Zero);
  public ICanvas<TPixel> Destination { get; } = new RegionPtrWrapper<TPixel>(destinationRegion, outputBlockOffset);
  
  public void DrawFromSource(Vector2<int> pos) => Destination[pos] = Source[pos];
  public void Draw(Vector2<int> pos, TPixel value) => Destination[pos] = value;
  public TPixel Read(Vector2<int> pos) => Source[pos];
}

public interface IRenderingContext<TPixel> where TPixel : unmanaged, INaturalPixelInfo {
  Bounds<int> DrawingArea => Destination.Bounds;
  Bounds<int> RealArea => Source.Bounds; 

  IReadonlyCanvas<TPixel> Source { get; }
  ICanvas<TPixel> Destination { get; }
  
  // absolute coordinate access
  void DrawFromSource(Vector2<int> pos);
  void Draw(Vector2<int> pos, TPixel value);
  TPixel Read(Vector2<int> pos);
}

public interface IReadonlyCanvas<out T> {
  T this[Vector2<int> pos] => Read(pos);
  Bounds<int> Bounds { get; }
  T Read(Vector2<int> pos);
}

public interface ICanvas<T> : IReadonlyCanvas<T> {
  new T this[Vector2<int> pos] {
    get => Read(pos);
    set => Draw(pos, value);
  }
  
  void Draw(Vector2<int> pos, T value);
}

public class RegionPtrWrapper<T>(RegionPtr<T> region, Vector2<int> regionOffset) : ICanvas<T> where T : unmanaged {
  public Bounds<int> Bounds { get; } = new(regionOffset, new Size<int>(region.Width, region.Height));
  
  public T Read(Vector2<int> pos) {
    if(!Bounds.Contains(pos)) throw new System.ArgumentOutOfRangeException(nameof(pos));
    pos -= regionOffset;
    return region[pos.X, pos.Y];
  }

  public void Draw(Vector2<int> pos, T value) {
    if(!Bounds.Contains(pos)) throw new System.ArgumentOutOfRangeException(nameof(pos));
    pos -= regionOffset;
    region[pos.X, pos.Y] = value;
  }
}