using PaintDotNet.Imaging;

namespace catiqueue.PaintDotNet.Toolkit.Examples.XorPlugin;

/// <summary>
/// Paints a single solid color. The input <see cref="ManagedColor"/> pairs a color with its
/// color context and is converted once to a concrete sRGB pixel when the painter is created.
/// </summary>
public sealed class SolidPainter(ManagedColor color) : IPainter {
  private ColorBgra32 Color { get; } = color.GetSrgb();

  /// <summary>Returns the configured solid color regardless of <paramref name="patternValue"/>.</summary>
  public ColorBgra32 Paint(int patternValue) => Color;
}
