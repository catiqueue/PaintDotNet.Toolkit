using System;
using System.Numerics;

namespace catiqueue.PaintDotNet.Toolkit.Math;

public record Range<T> where T: INumber<T>
{
  public T First { get; private init; }
  public T Second { get; private init; }

  public bool Growing => First < Second;

  public T Midpoint => (First + Second) / (T.One + T.One);
  public T Max => Growing ? Second : First;
  public T Min => Growing ? First : Second;

  public Range(T start, T end)
  {
    if (start == end) throw new ArgumentException($"Range's starting and ending points cannot be equal to each other. [{start}, {end}]");
    if (start > end) { Second = start; First = end; return; }
    First = start; Second = end;
  }
}