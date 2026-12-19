using PaintDotNet.Imaging;

namespace catiqueue.PaintDotNet.Toolkit.Examples.XorPlugin;

/// <summary>
/// Paints a single solid color. The input is a <see cref="ManagedColor"/> (value plus color
/// context); it is converted once to a concrete sRGB pixel via <c>GetSrgb()</c> when created.
/// </summary>
public sealed class SolidPainter(ManagedColor color) : IPainter {
  private ColorBgra32 Color { get; } = color.GetSrgb();
  public ColorBgra32 Paint(int magic) => Color;
}
