using System;
using System.Linq.Expressions;
using catiqueue.PaintDotNet.Toolkit.Binding;
using catiqueue.PaintDotNet.Toolkit.Math;
using catiqueue.PaintDotNet.Toolkit.Plugins;
using catiqueue.PaintDotNet.Toolkit.UI;
using catiqueue.PaintDotNet.Toolkit.UI.Builders;

namespace catiqueue.PaintDotNet.Toolkit.Examples.Extensions;

/// <summary>
/// Example extension helpers that add a reusable "pixel camera" group of UI controls and
/// bind those controls to an <see cref="ICamera"/> property on a plugin's options object.
/// This shows how toolkit users can package their own composite UI/binding patterns.
/// </summary>
public static class PixelCameraUtils {
  /// <summary>
  /// Adds zero-based X/Y controls, zoom, and rotation controls to a container and returns
  /// their builders so they can be bound later. Position ranges become [0, xMax] and
  /// [0, yMax]; position defaults to 0, rotation defaults to 0 degrees, and zoom defaults
  /// to 1 over the positive range [1, maxZoom].
  /// </summary>
  public static PixelCameraNodes AddZeroBasedPixelCamera(this UiContainerBuilder parent,
      int xMax, int yMax, double maxZoom) {
    ValidatePositiveExtent(xMax, nameof(xMax));
    ValidatePositiveExtent(yMax, nameof(yMax));
    return AddPixelCameraControls(
      parent,
      new InclusiveRange<int>(0, xMax),
      new InclusiveRange<int>(0, yMax),
      CreateZoomRange(maxZoom));
  }

  /// <summary>
  /// Adds symmetric X/Y controls, zoom, and rotation controls to a container and returns
  /// their builders so they can be bound later. Position ranges become [-xMax, xMax] and
  /// [-yMax, yMax]; position defaults to 0, rotation defaults to 0 degrees, and zoom
  /// defaults to 1 over the positive range [1, maxZoom].
  /// </summary>
  public static PixelCameraNodes AddSymmetricPixelCamera(this UiContainerBuilder parent,
      int xMax, int yMax, double maxZoom) {
    ValidatePositiveExtent(xMax, nameof(xMax));
    ValidatePositiveExtent(yMax, nameof(yMax));
    return AddPixelCameraControls(
      parent,
      new InclusiveRange<int>(-xMax, xMax),
      new InclusiveRange<int>(-yMax, yMax),
      CreateZoomRange(maxZoom));
  }

  /// <summary>
  /// Adds the shared camera controls with zero position defaults, identity zoom, and zero
  /// rotation. The caller supplies ranges that already contain those defaults.
  /// </summary>
  private static PixelCameraNodes AddPixelCameraControls(UiContainerBuilder parent,
      InclusiveRange<int> xRange, InclusiveRange<int> yRange, InclusiveRange<double> zRange) {
    ArgumentNullException.ThrowIfNull(parent);
    var x = parent.Int(new UiLocalKey("CameraX"), 0, xRange).Display("Camera X");
    var y = parent.Int(new UiLocalKey("CameraY"), 0, yRange).Display("Camera Y");
    var zoom = parent.Double(new UiLocalKey("CameraZoom"), 1d, zRange).Display("Camera zoom");
    var rotation = parent.Int(new UiLocalKey("CameraRotation"), new InclusiveRange<int>(0, 360)).Display("Camera rotation");
    return new(x, y, zoom, rotation);
  }

  /// <summary>Rejects non-positive position extents so both range variants stay ordered.</summary>
  private static void ValidatePositiveExtent(int extent, string parameterName) {
    if (extent <= 0)
      throw new ArgumentOutOfRangeException(parameterName, extent, "Camera position extent must be positive.");
  }

  /// <summary>Creates the positive zoom range [1, maxZoom] used by the camera helpers.</summary>
  private static InclusiveRange<double> CreateZoomRange(double maxZoom) {
    if (!double.IsFinite(maxZoom) || maxZoom <= 1d)
      throw new ArgumentOutOfRangeException(nameof(maxZoom), maxZoom, "Maximum camera zoom must be finite and greater than 1.");
    return new InclusiveRange<double>(1d, maxZoom);
  }

  /// <summary>
  /// Creates a bind source that rebuilds a <see cref="PixelCamera"/> from the four camera
  /// controls and a document-size getter provider. The source is memoized: the camera rebuilds
  /// only when a camera control or the document size changes.
  /// </summary>
  public static IBindSourceProvider<ICamera> ToPixelCameraSource(
      this PixelCameraNodes nodes, Func<Size<int>> viewportReader) {
    ArgumentNullException.ThrowIfNull(viewportReader);
    return nodes.ToPixelCameraSource(BindSource.From(new BindName("DocumentSize"), viewportReader));
  }

  /// <summary>
  /// Creates a bind source that rebuilds a <see cref="PixelCamera"/> from the four camera
  /// controls and the supplied document-size provider.
  /// </summary>
  public static IBindSourceProvider<ICamera> ToPixelCameraSource(
      this PixelCameraNodes nodes, IBindSourceProvider<Size<int>> viewport) {
    ArgumentNullException.ThrowIfNull(nodes);
    ArgumentNullException.ThrowIfNull(viewport);
    return BindSourceGroup.FromProviders(nodes.X, nodes.Y, nodes.Zoom, nodes.Rotation, viewport)
      .Map((x, y, zoom, rotation, size) => new PixelCamera(new Vector2<float>(x, y), size) {
        Zoom = (float) zoom,
        Rotation = (Radian) new DegreeAngle(rotation)
      });
  }

  /// <summary>
  /// Binds all camera controls to a single options property using a document-size getter. The
  /// getter is evaluated on token apply and render refresh rather than captured once.
  /// </summary>
  public static PluginModelBuilder<TOptions> BindPixelCamera<TOptions>(
      this PluginModelBuilder<TOptions> model,
      PixelCameraNodes nodes,
      Func<Size<int>> viewportReader,
      Expression<Func<TOptions, ICamera>> selector)
      where TOptions : class, IPluginOptions<TOptions>, ICloneable, new()
    => model.Bind(nodes.ToPixelCameraSource(viewportReader), selector);

  /// <summary>
  /// Binds all camera controls to a single options property using a document-size provider.
  /// </summary>
  public static PluginModelBuilder<TOptions> BindPixelCamera<TOptions>(
      this PluginModelBuilder<TOptions> model,
      PixelCameraNodes nodes,
      IBindSourceProvider<Size<int>> viewport,
      Expression<Func<TOptions, ICamera>> selector)
      where TOptions : class, IPluginOptions<TOptions>, ICloneable, new()
    => model.Bind(nodes.ToPixelCameraSource(viewport), selector);

  /// <summary>Convenience wrapper returning integer world coordinates for example pixel loops.</summary>
  public static Vector2<int> ScreenToWorldInt(this ICamera camera, Vector2<int> screenVec)
    => MathHelpers.Round(camera.ScreenToWorld(screenVec));
}
