namespace catiqueue.PaintDotNet.Toolkit.Math;

public interface ICamera
{
  /// <summary>
  /// Transforms screen space coordinates into generator space coordinates.
  /// </summary>
  /// <param name="screenVec"></param>
  /// <returns>The vector that you have to sample the generator with</returns>
  Vector<int> Transform(Vector<int> screenVec);
}