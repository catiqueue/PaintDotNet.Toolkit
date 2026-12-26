using System;
using System.Runtime.CompilerServices;
using catiqueue.PaintDotNet.Toolkit.Math;

namespace catiqueue.PaintDotNet.Toolkit.Examples.MathGenPlugin;

/// <summary>
/// Prepared sampling state for a generated expression set. It evaluates camera-mapped world
/// coordinates, computes channel ranges once for the document size and camera transform, and
/// normalizes each evaluated channel safely to [0, 1]. <see cref="CoordinateMapping.UnitInterval"/>
/// maps the viewport world bounds to [0, 1] and <see cref="CoordinateMapping.RadianRange"/> maps
/// them to [0, 2pi]; both then apply the scale factor. The sampler is built in the plugin binding
/// from the same document-size getter provider used by the pixel camera, so every pixel and output
/// tile shares identical coordinates and normalization.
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
  private readonly float _offsetX;
  private readonly float _offsetY;

  /// <summary>Builds coordinate mapping and channel ranges for the document size and camera.</summary>
  public ExpressionSampler(
      ExpressionSet expressions,
      Size<int> documentSize,
      ICamera camera,
      float rescaleFactor,
      CoordinateMapping coordinateMapping) {
    ArgumentNullException.ThrowIfNull(expressions);
    ArgumentNullException.ThrowIfNull(camera);

    _expressions = expressions;
    var maxStack = System.Math.Max(
      System.Math.Max(expressions.CompiledR.MaxStack, expressions.CompiledG.MaxStack),
      System.Math.Max(expressions.CompiledB.MaxStack, expressions.CompiledA.MaxStack));
    if (maxStack > ExpressionGenerator.ComplexityRange.Max)
      throw new InvalidOperationException(
        $"Compiled expression stack depth {maxStack} exceeds the supported maximum of {ExpressionGenerator.ComplexityRange.Max}.");

    // The camera is affine, so its world-space extrema over the document occur at pixel corners.
    var (minX, maxX, minY, maxY) = ComputeWorldBounds(camera, documentSize);
    (_scaleX, _offsetX) = GetAxisMapping(minX, maxX, rescaleFactor, coordinateMapping);
    (_scaleY, _offsetY) = GetAxisMapping(minY, maxY, rescaleFactor, coordinateMapping);
    _xRange = new ExpressionRange(minX * _scaleX + _offsetX, maxX * _scaleX + _offsetX);
    _yRange = new ExpressionRange(minY * _scaleY + _offsetY, maxY * _scaleY + _offsetY);

    var rangeContext = new ExpressionContext(default, _xRange, _yRange);
    _rRange = expressions.R.GetValueRange(rangeContext);
    _gRange = expressions.G.GetValueRange(rangeContext);
    _bRange = expressions.B.GetValueRange(rangeContext);
    _aRange = expressions.A.GetValueRange(rangeContext);
  }

  /// <summary>Evaluates all four channels at a camera-mapped world coordinate.</summary>
  [SkipLocalsInit]
  public ExpressionChannels Evaluate(Vector2<float> position) {
    var coordinates = new Vector2<float>(
      position.X * _scaleX + _offsetX,
      position.Y * _scaleY + _offsetY);
    // The stack depth is bounded by the expression depth (at most ComplexityRange.Max), not node count,
    // so this is a tiny fixed stack allocation and never touches the heap per pixel.
    Span<float> stack = stackalloc float[ExpressionGenerator.MaxStackDepth];

    return new ExpressionChannels(
      _rRange.Normalize(_expressions.CompiledR.Evaluate(coordinates, stack)),
      _gRange.Normalize(_expressions.CompiledG.Evaluate(coordinates, stack)),
      _bRange.Normalize(_expressions.CompiledB.Evaluate(coordinates, stack)),
      _aRange.Normalize(_expressions.CompiledA.Evaluate(coordinates, stack)));
  }

  /// <summary>Maps one world axis to expression coordinates and applies the scale factor.</summary>
  private static (float Scale, float Offset) GetAxisMapping(
      float min, float max, float rescaleFactor, CoordinateMapping coordinateMapping) {
    if (coordinateMapping == CoordinateMapping.ViewportBounds)
      return (rescaleFactor, 0f);

    var targetSpan = coordinateMapping switch {
      CoordinateMapping.UnitInterval => rescaleFactor,
      CoordinateMapping.RadianRange => rescaleFactor * MathF.Tau,
      _ => throw new ArgumentOutOfRangeException(
        nameof(coordinateMapping), coordinateMapping, "Unknown coordinate mapping.")
    };
    var span = max - min;
    if (!(span > 0f) || !float.IsFinite(span))
      span = 1f;
    var scale = targetSpan / span;
    return (scale, -min * scale);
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
