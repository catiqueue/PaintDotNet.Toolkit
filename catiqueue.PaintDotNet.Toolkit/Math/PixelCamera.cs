using System;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values.Sliders;

namespace catiqueue.PaintDotNet.Toolkit.Math;

public record PixelCamera(int X, int Y) : ICamera {
  private int _zoom;
  public int Zoom {
    get => _zoom; 
    set => _zoom = (value != 0) ? value : throw new DivideByZeroException($"{nameof(Zoom)} cannot be zero.");
  }
  // public int Zoom {
  //   get;
  //   set => field = (value != 0) ? value : throw new DivideByZeroException($"{nameof(Zoom)} cannot be zero.");
  // }
  public PixelCamera(int x, int y, int zoom) : this(x, y) => Zoom = zoom;

  public static PixelCamera Default { get; } = new(0, 0, 1);

  public Vector<int> Transform(Vector<int> screenVec) => screenVec / Zoom + new Vector<int>(X, Y);
}

public static class PixelCameraUtils {
  public static (UiIntNode x, UiIntNode y, UiIntNode zoom) 
    ConstructNodes(string xName, Range<int> xRange,
                   string yName, Range<int> yRange,
                   string zName, Range<int> zRange)
  {
    return (
      new UiIntNode(xName, xRange) with { Display = "X" },
      new UiIntNode(yName, yRange) with { Display = "Y" },
      new UiIntNode(zName, zRange) with { Display = "Zoom" }
    );
  }
}