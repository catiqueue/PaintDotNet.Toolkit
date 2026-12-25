using System;

namespace catiqueue.PaintDotNet.Toolkit.Examples.PaintDotGenPlugin;

/// <summary>
/// A finite closed interval used while estimating an expression's output range. Unlike
/// <see cref="catiqueue.PaintDotNet.Toolkit.Math.InclusiveRange{T}"/>, a single-value
/// interval is valid because constant expressions need to describe a range of one value.
/// All arithmetic is sanitized and clamped to a bounded magnitude so evaluation can never
/// propagate NaN or infinity into pixel normalization.
/// </summary>
internal readonly record struct ExpressionRange {
  /// <summary>The maximum absolute endpoint allowed for any intermediate expression value.</summary>
  private const float MaxMagnitude = 1_000_000_000f;

  /// <summary>Creates an ordered range and sanitizes both endpoints.</summary>
  public ExpressionRange(float min, float max) {
    var safeMin = Sanitize(min);
    var safeMax = Sanitize(max);
    Min = MathF.Min(safeMin, safeMax);
    Max = MathF.Max(safeMin, safeMax);
  }

  /// <summary>The lower endpoint.</summary>
  public float Min { get; }

  /// <summary>The upper endpoint.</summary>
  public float Max { get; }

  /// <summary>The non-negative span between the endpoints.</summary>
  public float Length => Max - Min;

  /// <summary>True when the range contains only a single value and cannot be projected.</summary>
  public bool IsDegenerate => Length <= 0f;

  /// <summary>Creates a range containing exactly one value.</summary>
  public static ExpressionRange Single(float value) => new(value, value);

  /// <summary>Replaces NaN with zero and clamps infinities and extreme values to the safe limit.</summary>
  public static float Sanitize(float value) {
    if (float.IsNaN(value))
      return 0f;
    if (value > MaxMagnitude)
      return MaxMagnitude;
    if (value < -MaxMagnitude)
      return -MaxMagnitude;
    return value;
  }

  /// <summary>
  /// Maps a value from this range into the unit interval [0, 1], clamping outliers. A
  /// degenerate range maps to 0.5 so constant channels become mid-level rather than black.
  /// </summary>
  public float Normalize(float value) {
    if (!float.IsFinite(value) || IsDegenerate)
      return 0.5f;
    // Equivalent to MathHelpers.ScaleClamped into the unit interval, but avoids constructing
    // generic InclusiveRange values on every pixel and channel.
    var clamped = value < Min ? Min : value > Max ? Max : value;
    var unit = 1f * (clamped - Min) / (Max - Min) + 0f;
    return float.IsFinite(unit) ? System.Math.Clamp(unit, 0f, 1f) : 0.5f;
  }

  /// <summary>Computes the range of adding two independent expression ranges.</summary>
  public ExpressionRange Add(ExpressionRange other)
    => new(Min + other.Min, Max + other.Max);

  /// <summary>Computes the range of subtracting one expression range from another.</summary>
  public ExpressionRange Subtract(ExpressionRange other)
    => new(Min - other.Max, Max - other.Min);

  /// <summary>Computes the range after negating every value.</summary>
  public ExpressionRange Negate()
    => new(-Max, -Min);

  /// <summary>Computes the range of absolute values, including the zero crossing case.</summary>
  public ExpressionRange Abs() {
    var absMin = MathF.Abs(Min);
    var absMax = MathF.Abs(Max);
    return Min <= 0f && Max >= 0f
      ? new ExpressionRange(0f, MathF.Max(absMin, absMax))
      : new ExpressionRange(MathF.Min(absMin, absMax), MathF.Max(absMin, absMax));
  }

  /// <summary>Computes the range of multiplying two expression ranges from their corner products.</summary>
  public ExpressionRange Multiply(ExpressionRange other) {
    var p1 = (double) Min * other.Min;
    var p2 = (double) Min * other.Max;
    var p3 = (double) Max * other.Min;
    var p4 = (double) Max * other.Max;
    var min = System.Math.Min(System.Math.Min(p1, p2), System.Math.Min(p3, p4));
    var max = System.Math.Max(System.Math.Max(p1, p2), System.Math.Max(p3, p4));
    return new((float) min, (float) max);
  }

  /// <summary>Computes the range of a binary minimum operation over two expression ranges.</summary>
  public ExpressionRange MinWith(ExpressionRange other)
    => new(MathF.Min(Min, other.Min), MathF.Min(Max, other.Max));

  /// <summary>Computes the range of a binary maximum operation over two expression ranges.</summary>
  public ExpressionRange MaxWith(ExpressionRange other)
    => new(MathF.Max(Min, other.Min), MathF.Max(Max, other.Max));

  /// <summary>
  /// Computes a safe quotient range. <paramref name="divisor"/> must describe the output of
  /// the magnitude-clamped divisor transform, whose non-zero magnitudes are at least one.
  /// When the divisor range crosses zero, candidates at -1 and 1 cover the discontinuities.
  /// </summary>
  public static ExpressionRange Quotient(ExpressionRange numerator, ExpressionRange divisor) {
    var min = float.PositiveInfinity;
    var max = float.NegativeInfinity;

    // Track all endpoint/cusp quotients without allocating during frame preparation.
    void Include(float denominator) {
      if (MathF.Abs(denominator) < 1f)
        return;
      IncludeValue(numerator.Min / denominator);
      IncludeValue(numerator.Max / denominator);
    }

    void IncludeValue(float value) {
      var safe = Sanitize(value);
      if (safe < min)
        min = safe;
      if (safe > max)
        max = safe;
    }

    Include(divisor.Min);
    Include(divisor.Max);
    if (divisor.Min < 0f && divisor.Max > 0f) {
      Include(-1f);
      Include(1f);
    }

    return float.IsFinite(min) && float.IsFinite(max)
      ? new ExpressionRange(min, max)
      : ExpressionRange.Single(0f);
  }
}
