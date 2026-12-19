using static System.Math;

namespace catiqueue.PaintDotNet.Toolkit.Math;

/// <summary>
/// Small numeric helpers shared by examples and plugins. They are intentionally
/// stateless, so they can be called from per-pixel rendering code without allocation.
/// </summary>
public static class MathHelpers {
  /// <summary>
  /// Scales a value from one inclusive range into another inclusive range.
  /// Kept as a convenience wrapper around <see cref="InclusiveRange{T}.Project"/>.
  /// </summary>
  public static float Scale(float value, InclusiveRange<float> valueRange, InclusiveRange<float> transformRange)
    => valueRange.Project(value, transformRange);

  /// <summary>
  /// Scales a value after clamping it to the source range. Useful for render math where
  /// floating-point drift may place a value just outside its calculated bounds.
  /// </summary>
  public static float ScaleClamped(float value, InclusiveRange<float> valueRange, InclusiveRange<float> transformRange)
    => valueRange.ProjectClamped(value, transformRange);

  /// <summary>
  /// Divides while returning <paramref name="fallback"/> for a zero denominator or a
  /// non-finite result, preventing division-by-zero exceptions and invalid pixel values.
  /// </summary>
  public static float SafeDivide(float numerator, float denominator, float fallback = 0f) {
    if (Abs(denominator) <= float.Epsilon)
      return fallback;
    var result = numerator / denominator;
    return float.IsFinite(result) ? result : fallback;
  }

  /// <summary>
  /// Rounds a float to the nearest integer, with halves rounded away from zero.
  /// Using CopySign preserves the sign even for negative values (unlike simple truncation).
  /// </summary>
  public static int Round(float value)
    => (int)CopySign(Abs(value) + .5f, value);

  /// <summary>Rounds both components of a floating-point vector to integers.</summary>
  // Can later be turned into an extension method if that reads better at call sites.
  public static Vector2<int> Round(Vector2<float> vec)
    => new(Round(vec.X), Round(vec.Y));

  /// <summary>
  /// Quantizes a value to a fixed number of evenly spaced steps across [0, maxValue].
  /// For example, precision 2 yields either 0 or maxValue; precision 255 yields 255 levels.
  /// </summary>
  public static int Precision(int value, int maxValue, int precision) {
    float step = maxValue / (precision - 1f);
    return (int)(Round(value / step) * step);
  }

  /// <summary>Converts a 2D coordinate into a row-major 1D array index.</summary>
  // This could eventually live behind a small array wrapper, but the formula is useful on its own.
  public static int Array2DAccessTo1D(Vector2<int> pos, int width)
    => pos.Y * width + pos.X;

  /// <summary>
  /// Simple deterministic primality test used by the XOR example's filter selection.
  /// Handles 0 and 1 as non-prime, 2 as prime, and tests odd divisors only.
  /// </summary>
  public static bool IsPrime(int number) {
    switch (number) {
      case < 2:
        return false;
      case 2:
        return true;
      case var x when x % 2 == 0:
        return false;
    }

    int max = (int)Sqrt(number);
    for (int i = 3; i <= max; i += 2)
      if (number % i == 0)
        return false;

    return true;
  }
}
