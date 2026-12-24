using System;
using PaintDotNet.Imaging;

namespace catiqueue.PaintDotNet.Toolkit.Examples.XorPlugin;

/// <summary>
/// Stateless painter whose hue slowly cycles with the magic value. Converts HSV to
/// floating-point sRGB first, then casts through <see cref="SrgbColorA"/> to BGRA.
/// </summary>
public sealed class HsvPainter : IPainter {
  /// <summary>Paints the color derived from the magic value's hue cycle.</summary>
  public ColorBgra32 Paint(int magic) {
    var rgbFloat = new ColorHsv96Float(
      hue: MathF.Sin(magic) * 180f + 180f,
      saturation: 100f,
      value: MathF.Cos(magic) * 50f + 50f).ToRgb();
    return (ColorBgra32)(SrgbColorA)rgbFloat;
  }
  private HsvPainter() { }

  /// <summary>The shared stateless HSV painter instance.</summary>
  public static HsvPainter Instance { get; } = new();
}
