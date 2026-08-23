namespace catiqueue.PaintDotNet.Toolkit.Math;

public static class Calculators
{
  public static bool IsPrime(int number)
  {
    switch (number)
    {
      case < 2:
        return false;
      case 2:
        return true;
      case var x when x % 2 == 0:
        return false;
    }

    int max = (int) System.Math.Sqrt(number);
    for (int i = 3; i <= max; i += 2) {
      if (number % i == 0) return false;
    }

    return true;
  }
}