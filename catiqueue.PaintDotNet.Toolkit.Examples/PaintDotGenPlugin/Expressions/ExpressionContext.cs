using catiqueue.PaintDotNet.Toolkit.Math;

namespace catiqueue.PaintDotNet.Toolkit.Examples.PaintDotGenPlugin;

/// <summary>
/// Evaluation context passed to expression nodes. Coordinates are absolute document
/// coordinates scaled into expression space, while the axis ranges describe the full
/// coordinate span so parameter nodes can report an exact range independent of the output tile.
/// </summary>
internal readonly record struct ExpressionContext(
  Vector2<float> Coordinates,
  ExpressionRange XRange,
  ExpressionRange YRange);
