namespace catiqueue.PaintDotNet.Toolkit.Math;

public interface ICamera {
  Vector2<float> ScreenToWorld(Vector2<int> screenVec);
}