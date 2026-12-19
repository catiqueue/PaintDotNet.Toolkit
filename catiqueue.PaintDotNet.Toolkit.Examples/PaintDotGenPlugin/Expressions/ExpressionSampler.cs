using System;
using catiqueue.PaintDotNet.Toolkit.Math;

namespace catiqueue.PaintDotNet.Toolkit.Examples.PaintDotGenPlugin;

/// <summary>
/// Prepared sampling state for a generated expression set. It evaluates camera-mapped world
/// coordinates, computes channel ranges once for the document size and camera transform, and
/// normalizes each evaluated channel safely to [0, 1]. The sampler is built in the plugin
/// binding from the same <c>DynamicDocumentSize</c> source used by the pixel camera, so every
/// pixel and output tile shares identical coordinates and normalization.
/// </summary>
internal sealed class ExpressionSampler {
  private readonly ExpressionSet _expressions;
  private readonly ExpressionRange _xRange;
  private readonly ExpressionRange _yRange;
  private readonly ExpressionRange _rRange;
  private readonly ExpressionRange _gRange;
  private readonly ExpressionRange _bRange;
  private readonly ExpressionRange _aRange;
  private readonly float _scaleX;
  private readonly float _scaleY;

  /// <summary>Builds coordinate scaling and channel ranges for the document size and camera.</summary>
  public ExpressionSampler(
      ExpressionSet expressions,
      Size<int> documentSize,
      ICamera camera,
      float rescaleFactor,
      bool normalized) {
    ArgumentNullException.ThrowIfNull(expressions);
    ArgumentNullException.ThrowIfNull(camera);

    _expressions = expressions;

    // Normalized mode collapses document extents to one unit, keeping patterns smooth on large
    // documents; non-normalized mode keeps the user-visible rescale factor.
    var extentX = documentSize.Width > 1 ? documentSize.Width - 1 : 1;
    var extentY = documentSize.Height > 1 ? documentSize.Height - 1 : 1;
    _scaleX = normalized ? 1f / extentX : rescaleFactor;
    _scaleY = normalized ? 1f / extentY : rescaleFactor;

    // The camera is affine, so its world-space extrema over the document occur at pixel corners.
    var (minX, maxX, minY, maxY) = ComputeWorldBounds(camera, documentSize);
    _xRange = new ExpressionRange(minX * _scaleX, maxX * _scaleX);
    _yRange = new ExpressionRange(minY * _scaleY, maxY * _scaleY);

    var rangeContext = new ExpressionContext(default, _xRange, _yRange);
    _rRange = expressions.R.GetValueRange(rangeContext);
    _gRange = expressions.G.GetValueRange(rangeContext);
    _bRange = expressions.B.GetValueRange(rangeContext);
    _aRange = expressions.A.GetValueRange(rangeContext);
  }

  /// <summary>Evaluates all four channels at a camera-mapped world coordinate.</summary>
  public ExpressionChannels Evaluate(Vector2<float> position) {
    var coordinates = new Vector2<float>(position.X * _scaleX, position.Y * _scaleY);
    var context = new ExpressionContext(coordinates, _xRange, _yRange);

    return new ExpressionChannels(
      _rRange.Normalize(_expressions.R.Evaluate(context)),
      _gRange.Normalize(_expressions.G.Evaluate(context)),
      _bRange.Normalize(_expressions.B.Evaluate(context)),
      _aRange.Normalize(_expressions.A.Evaluate(context)));
  }

  /// <summary>Finds the axis-aligned world bounds of the document's four pixel corners.</summary>
  private static (float MinX, float MaxX, float MinY, float MaxY) ComputeWorldBounds(
      ICamera camera, Size<int> documentSize) {
    var right = documentSize.Width > 1 ? documentSize.Width - 1 : 0;
    var bottom = documentSize.Height > 1 ? documentSize.Height - 1 : 0;

    var topLeft = camera.ScreenToWorld(new Vector2<int>(0, 0));
    var topRight = camera.ScreenToWorld(new Vector2<int>(right, 0));
    var bottomLeft = camera.ScreenToWorld(new Vector2<int>(0, bottom));
    var bottomRight = camera.ScreenToWorld(new Vector2<int>(right, bottom));

    var minX = MathF.Min(MathF.Min(topLeft.X, topRight.X), MathF.Min(bottomLeft.X, bottomRight.X));
    var maxX = MathF.Max(MathF.Max(topLeft.X, topRight.X), MathF.Max(bottomLeft.X, bottomRight.X));
    var minY = MathF.Min(MathF.Min(topLeft.Y, topRight.Y), MathF.Min(bottomLeft.Y, bottomRight.Y));
    var maxY = MathF.Max(MathF.Max(topLeft.Y, topRight.Y), MathF.Max(bottomLeft.Y, bottomRight.Y));
    return (minX, maxX, minY, maxY);
  }
}
