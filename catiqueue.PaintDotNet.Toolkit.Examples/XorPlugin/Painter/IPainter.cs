using PaintDotNet.Imaging;

namespace catiqueue.PaintDotNet.Toolkit.Examples.XorPlugin;

/// <summary>
/// Produces the output pixel color for a pattern value. Painters return concrete
/// <see cref="ColorBgra32"/> pixels because they are consumed by the CPU render loop.
/// </summary>
public interface IPainter {
  /// <summary>Returns the color to draw for <paramref name="patternValue"/>.</summary>
  ColorBgra32 Paint(int patternValue);
}
