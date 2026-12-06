using System;
using System.Numerics;

namespace catiqueue.PaintDotNet.Toolkit.Math;

// i wonder if i made a mistake in here somewhere
public readonly record struct InclusiveRange<T> where T: INumber<T> {
  public static InclusiveRange<T> UnitInterval { get; } = new(T.Zero, T.One);
  public static InclusiveRange<T> SymmetricUnitInterval { get; } = new(-T.One, T.One);
  public static InclusiveRange<T> SymmetricInterval(T value) => new(-value, value);

  public bool Contains(T value) => (value >= Min) && (value <= Max);


  // it's from the start, so if this is a reversed range, the offset would be opposite to the sign of the start
  public T ValueOffset(T value)
    => Contains(value) ? value - Start 
                       : throw new ArgumentException($"The value {value} is not in range {this}", nameof(value));
  public T Project(T value, InclusiveRange<T> to)
    => Contains(value) 
      ? to.LengthSigned * ValueOffset(value) / LengthSigned + to.Start
      : throw new ArgumentException($"The value {value} is not in range {this}", nameof(value));

  public T Start { get; private init; }
  public T End { get; private init; }

  public bool Growing => Start < End;

  public T Midpoint => (Start + End) / (T.One + T.One);
  public T Max => Growing ? End : Start;
  public T Min => Growing ? Start : End;

  public T LengthAbs => Max - Min;
  public T LengthSigned => End - Start;

  public InclusiveRange(T start, T end) {
    if (start == end) throw new ArgumentException($"Range's starting and ending points cannot be equal to each other. [{start}, {end}]");
    Start = start; End = end;
  }

  // not sure what these should do
  // these can make the ranges grow/shrink from their center
  // or i can just add/subtract the value from the start/end
  // public static InclusiveRange<T> operator + (InclusiveRange<T> left, T right) {}
  // public static InclusiveRange<T> operator - (InclusiveRange<T> left, T right) {}

  public static InclusiveRange<T> operator * (InclusiveRange<T> left, T right)
    => new(left.Start * right, left.End * right);
  public static InclusiveRange<T> operator / (InclusiveRange<T> left, T right)
    => new(left.Start / right, left.End / right);
}