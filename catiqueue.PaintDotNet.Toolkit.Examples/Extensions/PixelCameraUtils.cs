using System;
using System.Linq.Expressions;
using catiqueue.PaintDotNet.Toolkit.Math;
using catiqueue.PaintDotNet.Toolkit.Plugins;
using catiqueue.PaintDotNet.Toolkit.UI.Builders;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values.Sliders;

namespace catiqueue.PaintDotNet.Toolkit.Examples.Extensions;

public static class PixelCameraUtils {
  public sealed record PixelCameraNodes(
      UiValueBuilder<UiIntNode, int> X,
      UiValueBuilder<UiIntNode, int> Y,
      UiValueBuilder<UiDoubleNode, double> Zoom,
      UiValueBuilder<UiIntNode, int> Rotation);

  public static PixelCameraNodes AddPixelCamera(this UiContainerBuilder parent,
      InclusiveRange<int> xRange, InclusiveRange<int> yRange, InclusiveRange<double> zRange) {
    var x = parent.Int("CameraX", xRange).Display("Camera X");
    var y = parent.Int("CameraY", yRange).Display("Camera Y");
    var zoom = parent.Double("CameraZoom", zRange).Display("Camera zoom");
    var rotation = parent.Int("CameraRotation", new InclusiveRange<int>(0, 360)).Display("Camera rotation");
    return new(x, y, zoom, rotation);
  }

  public static PluginModelBuilder<TOptions> BindPixelCamera<TOptions>(
      this PluginModelBuilder<TOptions> model,
      PixelCameraNodes nodes,
      Func<Size<int>> viewportReader,
      Expression<Func<TOptions, ICamera>> selector)
      where TOptions : class, IPluginOptions<TOptions>, ICloneable, new()
    => model.BindDerived(
      nodes.X,
      nodes.Y,
      nodes.Zoom,
      nodes.Rotation,
      (x, y, zoom, rotation) => new PixelCamera(new Vector2<float>(x, y), viewportReader()) {
        Zoom = (float)zoom,
        Rotation = (Radian)new DegreeAngle(rotation)
      },
      selector);

  public static Vector2<int> ScreenToWorldInt(this ICamera camera, Vector2<int> screenVec)
    => MathHelpers.Round(camera.ScreenToWorld(screenVec));
}
