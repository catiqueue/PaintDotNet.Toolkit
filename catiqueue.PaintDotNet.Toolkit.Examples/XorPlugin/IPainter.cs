using System;
using PaintDotNet.Imaging;

namespace catiqueue.PaintDotNet.Toolkit.Examples.XorPlugin;

public interface IPainter { ColorBgra32 Execute(int magic); }

public sealed class HsvPainter : IPainter {
  public ColorBgra32 Execute(int magic) {
    var rgbFloat = new ColorHsv96Float(
      hue: MathF.Sin(magic) * 180f + 180f,
      saturation: 100f,
      value: MathF.Cos(magic) * 50f + 50f).ToRgb();
    return (ColorBgra32) (SrgbColorA) rgbFloat;
  }
  private HsvPainter() { }
  public static HsvPainter Instance { get; } = new();
}

public sealed class SolidPainter(ManagedColor color) : IPainter {
  private ColorBgra32 Color { get; } = color.GetSrgb();
  public ColorBgra32 Execute(int magic) => Color;
}
