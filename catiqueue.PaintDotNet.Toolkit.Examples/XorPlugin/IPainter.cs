using System;
using PaintDotNet.Imaging;

namespace catiqueue.PaintDotNet.Toolkit.Examples.XorPlugin;

/// <summary>
/// Produces the output pixel color for a magic value. Painters return concrete
/// <see cref="ColorBgra32"/> pixels because they are consumed by the CPU render loop.
/// </summary>
public interface IPainter {
  /// <summary>Returns the color to draw for the supplied magic value.</summary>
  ColorBgra32 Paint(int magic);
}

/// <summary>
/// Stateless painter whose hue slowly cycles with the magic value. Converts HSV to
/// floating-point sRGB first, then casts through <see cref="SrgbColorA"/> to BGRA.
/// </summary>
public sealed class HsvPainter : IPainter {
  public ColorBgra32 Paint(int magic) {
    var rgbFloat = new ColorHsv96Float(
      hue: MathF.Sin(magic) * 180f + 180f,
      saturation: 100f,
      value: MathF.Cos(magic) * 50f + 50f).ToRgb();
    return (ColorBgra32)(SrgbColorA)rgbFloat;
  }
  private HsvPainter() { }
  public static HsvPainter Instance { get; } = new();
}

/// <summary>
/// Paints a single solid color. The input is a <see cref="ManagedColor"/> (value plus color
/// context); it is converted once to a concrete sRGB pixel via <c>GetSrgb()</c> when created.
/// </summary>
public sealed class SolidPainter(ManagedColor color) : IPainter {
  private ColorBgra32 Color { get; } = color.GetSrgb();
  public ColorBgra32 Paint(int magic) => Color;
}
