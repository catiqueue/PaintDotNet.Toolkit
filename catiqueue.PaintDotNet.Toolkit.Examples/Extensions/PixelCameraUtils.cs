using System;
using System.Linq.Expressions;
using catiqueue.PaintDotNet.Toolkit.Math;
using catiqueue.PaintDotNet.Toolkit.Plugins;
using catiqueue.PaintDotNet.Toolkit.UI.Builders;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values.Sliders;

namespace catiqueue.PaintDotNet.Toolkit.Examples.Extensions;

/// <summary>
/// Example extension helpers that add a reusable "pixel camera" group of UI controls and
/// bind those controls to an <see cref="ICamera"/> property on a plugin's options object.
/// This shows how toolkit users can package their own composite UI/binding patterns.
/// </summary>
public static class PixelCameraUtils {
  /// <summary>The four value builders that make up a camera control group.</summary>
  public sealed record PixelCameraNodes(
      UiValueBuilder<UiIntNode, int> X,
      UiValueBuilder<UiIntNode, int> Y,
      UiValueBuilder<UiDoubleNode, double> Zoom,
      UiValueBuilder<UiIntNode, int> Rotation);

  /// <summary>
  /// Adds X, Y, zoom, and rotation controls to a container and returns their builders so
  /// they can be bound later. Rotation is fixed to [0, 360] degrees.
  /// </summary>
  public static PixelCameraNodes AddPixelCamera(this UiContainerBuilder parent,
      InclusiveRange<int> xRange, InclusiveRange<int> yRange, InclusiveRange<double> zRange) {
    var x = parent.Int("CameraX", xRange).Display("Camera X");
    var y = parent.Int("CameraY", yRange).Display("Camera Y");
    var zoom = parent.Double("CameraZoom", zRange).Display("Camera zoom");
    var rotation = parent.Int("CameraRotation", new InclusiveRange<int>(0, 360)).Display("Camera rotation");
    return new(x, y, zoom, rotation);
  }

  /// <summary>
  /// Binds all camera controls to a single options property. The generated
  /// <c>BindDerived</c> overload combines the four sources into one value each time
  /// the model applies properties, recreating the camera and reading the current viewport.
  /// </summary>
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

  /// <summary>Convenience wrapper returning integer world coordinates for example pixel loops.</summary>
  public static Vector2<int> ScreenToWorldInt(this ICamera camera, Vector2<int> screenVec)
    => MathHelpers.Round(camera.ScreenToWorld(screenVec));
}
