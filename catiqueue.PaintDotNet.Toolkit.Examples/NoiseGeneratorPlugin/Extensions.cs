using catiqueue.PaintDotNet.Toolkit.Math;
using PaintDotNet.Imaging;

namespace catiqueue.PaintDotNet.Toolkit.Examples.NoiseGeneratorPlugin;

/// <summary>
/// Extension helpers for the noise example. This class is internal rather than file-local
/// so <see cref="Plugin"/> can still call the extension after the types were split across files.
/// </summary>
internal static class Extensions {
  extension(ColorBgra32 color) {
    /// <summary>
    /// Quantizes each color channel to the given number of levels. Precision values are
    /// clamped through <c>MathHelpers.Precision</c>'s rounding formula.
    /// </summary>
    public ColorBgra32 WithPrecision(byte maxColors) => new
      ((byte)MathHelpers.Precision(color.R, byte.MaxValue, maxColors),
       (byte)MathHelpers.Precision(color.G, byte.MaxValue, maxColors),
       (byte)MathHelpers.Precision(color.B, byte.MaxValue, maxColors), 255);
  }
}
