using System;
using PaintDotNet.Imaging;

namespace catiqueue.PaintDotNet.Toolkit.Examples.XorPlugin;

/// <summary>
/// Stateless painter that maps a pattern value to an HSV-derived color. Hue is
/// <c>sin(patternValue) * 180 + 180</c> degrees and value is <c>cos(patternValue) * 50 + 50</c>
/// percent, with full saturation; the resulting floating-point sRGB color is then cast through
/// <see cref="SrgbColorA"/> to BGRA.
/// </summary>
/// <remarks>
/// The pattern value is converted to single-precision <see cref="float"/> and passed directly
/// to <see cref="MathF.Sin(float)"/> and <see cref="MathF.Cos(float)"/>. It is an integer
/// pattern value, not an angle, so consecutive values advance the trigonometric argument by one
/// radian and the resulting colors jump rather than forming a smooth hue cycle. Values above
/// 2^24 lose low integer bits during the float conversion, so nearby large values can produce
/// the same color; output remains deterministic and opaque.
/// </remarks>
public sealed class HsvPainter : IPainter {
  /// <summary>Paints the HSV color derived from <paramref name="patternValue"/>.</summary>
  public ColorBgra32 Paint(int patternValue) {
    var trigInput = (float)patternValue;
    var rgbFloat = new ColorHsv96Float(
      hue: MathF.Sin(trigInput) * 180f + 180f,
      saturation: 100f,
      value: MathF.Cos(trigInput) * 50f + 50f).ToRgb();
    return (ColorBgra32)(SrgbColorA)rgbFloat;
  }
  private HsvPainter() { }

  /// <summary>The shared stateless HSV painter instance.</summary>
  public static HsvPainter Instance { get; } = new();
}
