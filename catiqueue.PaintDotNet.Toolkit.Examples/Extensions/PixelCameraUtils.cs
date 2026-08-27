using System;
using System.Linq.Expressions;
using catiqueue.PaintDotNet.Toolkit.Binding;
using catiqueue.PaintDotNet.Toolkit.Math;
using catiqueue.PaintDotNet.Toolkit.Plugins;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values.Sliders;

namespace catiqueue.PaintDotNet.Toolkit.Examples.Extensions;

public static class PixelCameraUtils {
  public sealed record PixelCameraNodes(UiIntNode X, UiIntNode Y, UiIntNode Zoom);
  public static PixelCameraNodes ConstructNodes(Range<int> xRange, Range<int> yRange, Range<int> zRange) => new(
      new UiIntNode("Root.Camera.X", xRange) { Display = "Camera X" },
      new UiIntNode("Root.Camera.Y", yRange) { Display = "Camera Y" },
      new UiIntNode("Root.Camera.Zoom", zRange) { Display = "Camera zoom" }
    );
  extension<TOptions>(StateManager<TOptions> stateManager) where TOptions : class, IPluginOptions<TOptions>, ICloneable, /* IEquatable<TParams>, */ new() {
    public Binder<TOptions, ICamera> BindPixelCamera(PixelCameraNodes nodes, Expression<Func<TOptions, ICamera>> selector) {
      var camera = (nodes.X.BindSource, nodes.Y.BindSource, nodes.Zoom.BindSource).Map((x, y, z) => new PixelCamera(x, y, z) as ICamera);
      return stateManager.BindParam(camera, selector);
    }
  }
}