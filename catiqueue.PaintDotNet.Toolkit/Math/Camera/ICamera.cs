namespace catiqueue.PaintDotNet.Toolkit.Math;

/// <summary>
/// Maps a screen-space pixel coordinate into world-space floating-point coordinates.
/// Implementations encapsulate pan, zoom, rotation, and viewport translation.
/// </summary>
public interface ICamera {
  /// <summary>Converts a screen-space pixel coordinate into world space.</summary>
  Vector2<float> ScreenToWorld(Vector2<int> screenVec);
}
