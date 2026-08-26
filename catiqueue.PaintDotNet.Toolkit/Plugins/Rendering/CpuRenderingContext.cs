using catiqueue.PaintDotNet.Toolkit.Math;
using PaintDotNet;
using PaintDotNet.Imaging;

namespace catiqueue.PaintDotNet.Toolkit.Plugins.Rendering;

// TODO :)
public sealed class CpuRenderingContext<TPixel>(
  RegionPtr<TPixel> sourceRegion, RegionPtr<TPixel> destinationRegion, Vector<int> outputBlockOffset) : IRenderingContext<TPixel> 
  where TPixel : unmanaged, INaturalPixelInfo 
{
  public IReadonlyCanvas<TPixel> Source { get; } = new RegionPtrWrapper<TPixel>(sourceRegion, Vector<int>.Zero);
  public ICanvas<TPixel> Destination { get; } = new RegionPtrWrapper<TPixel>(destinationRegion, outputBlockOffset);
  
  public void DrawFromSource(Vector<int> pos) => Destination[pos] = Source[pos];
  public void Draw(Vector<int> pos, TPixel value) => Destination[pos] = value;
  public TPixel Read(Vector<int> pos) => Source[pos];
}

public interface IRenderingContext<TPixel> where TPixel : struct {
  Bounds<int> DrawingArea => Destination.Bounds;
  Bounds<int> RealArea => Source.Bounds; 

  IReadonlyCanvas<TPixel> Source { get; }
  ICanvas<TPixel> Destination { get; }
  
  // absolute coordinate access
  void DrawFromSource(Vector<int> pos);
  void Draw(Vector<int> pos, TPixel value);
  TPixel Read(Vector<int> pos);
}

public interface IReadonlyCanvas<out T> {
  T this[Vector<int> pos] => Read(pos);
  Bounds<int> Bounds { get; }
  T Read(Vector<int> pos);
}

public interface ICanvas<T> : IReadonlyCanvas<T> {
  new T this[Vector<int> pos] {
    get => Read(pos);
    set => Draw(pos, value);
  }
  
  void Draw(Vector<int> pos, T value);
}

public class RegionPtrWrapper<T>(RegionPtr<T> region, Vector<int> regionOffset) : ICanvas<T> where T : unmanaged {
  public Bounds<int> Bounds { get; } = new(regionOffset, new Size<int>(region.Width, region.Height));
  
  public T Read(Vector<int> pos) {
    if(!Bounds.Contains(pos)) throw new System.ArgumentOutOfRangeException(nameof(pos));
    pos -= regionOffset;
    return region[pos.X, pos.Y];
  }

  public void Draw(Vector<int> pos, T value) {
    if(!Bounds.Contains(pos)) throw new System.ArgumentOutOfRangeException(nameof(pos));
    pos -= regionOffset;
    region[pos.X, pos.Y] = value;
  }
}