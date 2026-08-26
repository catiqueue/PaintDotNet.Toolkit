using System;

namespace catiqueue.PaintDotNet.Toolkit.Math;

public sealed record PixelCamera(int X, int Y) : ICamera {
  public int Zoom { 
    get; 
    set => field = (value != 0) ? value : throw new DivideByZeroException($"{nameof(Zoom)} cannot be zero."); 
  }
  public static PixelCamera Default { get; } = new(0, 0, 1);

  public PixelCamera(int x, int y, int zoom) : this(x, y) => Zoom = zoom;

  public Vector<int> Transform(Vector<int> screenVec) => screenVec / Zoom + new Vector<int>(X, Y);
}