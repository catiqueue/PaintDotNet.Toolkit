using System.Numerics;

namespace catiqueue.PaintDotNet.Toolkit.Math;

public readonly record struct Size<T>(T Width, T Height) where T : INumber<T> {
  public InclusiveRange<T> WidthRange => new(T.Zero, Width);
  public InclusiveRange<T> HeightRange => new(T.Zero, Height);
  // this can and will overflow (: (sorry)
  public T Area => Width * Height;
  
  public Size<U> ToType<U>() where U : INumber<U> =>
    new(U.CreateChecked(Width), U.CreateChecked(Height));

  public Vector2<T> ToVector2() => new(Width, Height);
  
  public static Size<T> operator +(Size<T> that, T scalar) => new(that.Width + scalar, that.Height + scalar);
  public static Size<T> operator -(Size<T> that, T scalar) => new(that.Width - scalar, that.Height - scalar);
  public static Size<T> operator *(Size<T> that, T scalar) => new(that.Width * scalar, that.Height * scalar);
  public static Size<T> operator /(Size<T> that, T scalar) => new(that.Width / scalar, that.Height / scalar);
};