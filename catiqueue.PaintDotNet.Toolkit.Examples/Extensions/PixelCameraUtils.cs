using System;
using System.Linq.Expressions;
using catiqueue.PaintDotNet.Toolkit.Binding;
using catiqueue.PaintDotNet.Toolkit.Math;
using catiqueue.PaintDotNet.Toolkit.Plugins;
using catiqueue.PaintDotNet.Toolkit.UI.Builders;

namespace catiqueue.PaintDotNet.Toolkit.Examples.Extensions;

/// <summary>
/// Example extension helpers that add a reusable "pixel camera" group of UI controls and
/// bind those controls to an <see cref="ICamera"/> property on a plugin's options object.
/// This shows how toolkit users can package their own composite UI/binding patterns.
/// </summary>
public static class PixelCameraUtils {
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
  /// Creates a bind source that rebuilds a <see cref="PixelCamera"/> from the four camera
  /// controls and reads the current viewport size when evaluated. Returning the source lets
  /// callers bind it directly or feed the same camera into another derived binding.
  /// </summary>
  public static IBindSourceProvider<ICamera> ToPixelCameraSource(
      this PixelCameraNodes nodes, Func<Size<int>> viewportReader) {
    ArgumentNullException.ThrowIfNull(nodes);
    ArgumentNullException.ThrowIfNull(viewportReader);
    return BindSourceGroup.FromProviders(nodes.X, nodes.Y, nodes.Zoom, nodes.Rotation)
      .Map((x, y, zoom, rotation) => new PixelCamera(new Vector2<float>(x, y), viewportReader()) {
        Zoom = (float) zoom,
        Rotation = (Radian) new DegreeAngle(rotation)
      });
  }

  /// <summary>
  /// Binds all camera controls to a single options property. The derived binding recreates
  /// the camera and reads the current viewport whenever the model applies properties.
  /// </summary>
  public static PluginModelBuilder<TOptions> BindPixelCamera<TOptions>(
      this PluginModelBuilder<TOptions> model,
      PixelCameraNodes nodes,
      Func<Size<int>> viewportReader,
      Expression<Func<TOptions, ICamera>> selector)
      where TOptions : class, IPluginOptions<TOptions>, ICloneable, new()
    => model.Bind(nodes.ToPixelCameraSource(viewportReader), selector);

  /// <summary>Convenience wrapper returning integer world coordinates for example pixel loops.</summary>
  public static Vector2<int> ScreenToWorldInt(this ICamera camera, Vector2<int> screenVec)
    => MathHelpers.Round(camera.ScreenToWorld(screenVec));
}
