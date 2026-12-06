using System;
using System.Linq.Expressions;
using catiqueue.PaintDotNet.Toolkit.Binding;
using catiqueue.PaintDotNet.Toolkit.Math;
using catiqueue.PaintDotNet.Toolkit.Plugins;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values.Sliders;

namespace catiqueue.PaintDotNet.Toolkit.Examples.Extensions;

public static class PixelCameraUtils {
  public sealed record PixelCameraNodes(UiIntNode X, UiIntNode Y, UiDoubleNode Zoom, UiIntNode Rotation);
  public static PixelCameraNodes ConstructNodes(InclusiveRange<int> xRange, InclusiveRange<int> yRange, InclusiveRange<double> zRange) => new(
      new UiIntNode("Root.Camera.X", xRange) { Display = "Camera X" },
      new UiIntNode("Root.Camera.Y", yRange) { Display = "Camera Y" },
      new UiDoubleNode("Root.Camera.Zoom", zRange) { Display = "Camera zoom" },
      new UiIntNode("Root.Camera.Rotation", new(0, 360)) { Display = "Camera rotation" }
    );
    
  extension<TOptions>(StateManager<TOptions> stateManager) where TOptions : class, IPluginOptions<TOptions>, ICloneable, /* IEquatable<TParams>, */ new() {
    public IBindSourceProvider<ICamera> BindPixelCamera(PixelCameraNodes nodes, Func<Size<int>> viewportReader, Expression<Func<TOptions, ICamera>> selector) {
      var camera = BindSourceGroup.FromProviders(nodes.X, nodes.Y, nodes.Zoom, nodes.Rotation)
        .Map((x, y, z, r) => new PixelCamera(new(x, y), viewportReader()) { Zoom = (float) z, Rotation = (Radian) new DegreeAngle(r) });
      return stateManager.BindParam(camera, selector);
    }
  }
}