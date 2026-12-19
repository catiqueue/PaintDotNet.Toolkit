using System;
using catiqueue.PaintDotNet.Toolkit.Math;
using PaintDotNet.Imaging;

namespace catiqueue.PaintDotNet.Toolkit.Examples.PaintDotGenPlugin;

/// <summary>
/// Converts normalized channel values into concrete <see cref="ColorBgra32"/> output pixels.
/// Every path writes an opaque alpha byte, so RGB and HSV modes cannot accidentally produce
/// transparent or black output from an unused alpha expression.
/// </summary>
internal static class ExpressionColorizer {
  /// <summary>Interprets the normalized channels according to the selected output mode.</summary>
  public static ColorBgra32 ToColor(ExpressionChannels channels, InterpreterKind kind) => kind switch {
    InterpreterKind.Hsv => ToHsv(channels),
    InterpreterKind.Rgb => ToRgb(channels),
    InterpreterKind.Grayscale => ToGrayscale(channels.A),
    _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown interpreter kind.")
  };

  /// <summary>Interprets the first three channels as full-range HSV values and converts to BGRA.</summary>
  private static ColorBgra32 ToHsv(ExpressionChannels channels) {
    var rgb = new ColorHsv96Float(
      hue: channels.R * ColorHsv96Float.HueMaxValue,
      saturation: channels.G * ColorHsv96Float.SaturationMaxValue,
      value: channels.B * ColorHsv96Float.ValueMaxValue).ToRgb();
    return (ColorBgra32) (SrgbColorA) rgb;
  }

  /// <summary>Interprets the first three channels as red, green, and blue bytes.</summary>
  private static ColorBgra32 ToRgb(ExpressionChannels channels)
    => new(
      b: ToByte(channels.B),
      g: ToByte(channels.G),
      r: ToByte(channels.R),
      a: byte.MaxValue);

  /// <summary>Replicates one grayscale channel into all three color bytes.</summary>
  private static ColorBgra32 ToGrayscale(float intensity) {
    var gray = ToByte(intensity);
    return new(b: gray, g: gray, r: gray, a: byte.MaxValue);
  }

  /// <summary>Maps a clamped unit-interval value to a rounded byte.</summary>
  private static byte ToByte(float unit) {
    var rounded = MathHelpers.Round(System.Math.Clamp(unit, 0f, 1f) * byte.MaxValue);
    return (byte) System.Math.Clamp(rounded, 0, byte.MaxValue);
  }
}
