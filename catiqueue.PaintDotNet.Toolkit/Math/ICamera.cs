namespace catiqueue.PaintDotNet.Toolkit.Math;

public interface ICamera {
  Vector<int> Transform(Vector<int> screenVec);
}