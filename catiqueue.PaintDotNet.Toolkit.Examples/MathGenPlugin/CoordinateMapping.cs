namespace catiqueue.PaintDotNet.Toolkit.Examples.MathGenPlugin;

/// <summary>
/// Selects how MathGen maps camera-transformed world coordinates into expression coordinates.
/// </summary>
public enum CoordinateMapping {
  /// <summary>
  /// Use world coordinates directly within the viewport bounds, multiplied by the scale factor.
  /// </summary>
  ViewportBounds,

  /// <summary>
  /// Map the viewport world bounds to [0, 1] and multiply by the scale factor.
  /// </summary>
  UnitInterval,

  /// <summary>
  /// Map the viewport world bounds to the radian range [0, 2pi] and multiply by the scale factor.
  /// </summary>
  RadianRange
}
