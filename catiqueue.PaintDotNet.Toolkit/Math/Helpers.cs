using static System.Math;

namespace catiqueue.PaintDotNet.Toolkit.Math;

public static class MathHelpers {
  // no need for that anymore; will stay for now
  public static float Scale(float value, InclusiveRange<float> valueRange, InclusiveRange<float> transformRange)    
    => valueRange.Project(value, transformRange);


  public static int Round(float value) 
    => (int) CopySign(Abs(value) + .5f, value);

  // can be refactored into an extension method
  public static Vector2<int> Round(Vector2<float> vec)
    => new(Round(vec.X), Round(vec.Y));

  public static int Precision(int value, int maxValue, int precision) {
    float step = maxValue / (precision - 1f);
    return (int)(Round(value / step) * step);
  }

  // can be refactored into a wrapper class (<T> union with an array / ilist as a backend)
  public static int Array2DAccessTo1D(Vector2<int> pos, int width) 
    => pos.Y * width + pos.X;

  public static bool IsPrime(int number) {
    switch (number) {
      case < 2:
        return false;
      case 2:
        return true;
      case var x when x % 2 == 0:
        return false;
    }

    int max = (int) Sqrt(number);
    for (int i = 3; i <= max; i += 2) 
      if (number % i == 0) 
        return false;

    return true;
  }
}