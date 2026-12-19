using catiqueue.PaintDotNet.Toolkit.Math;
using PaintDotNet.Imaging;

namespace catiqueue.PaintDotNet.Toolkit.Examples.NoiseGeneratorPlugin;

/// <summary>Generates a concrete BGRA pixel for a document coordinate.</summary>
public interface IGenerator {
  /// <summary>Returns the pixel color at the supplied document position.</summary>
  public ColorBgra32 Execute(Vector2<int> pos);
}
