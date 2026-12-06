using System.Numerics;

namespace catiqueue.PaintDotNet.Toolkit.Math;

public readonly record struct Vector2<T>(T X, T Y) where T: INumber<T> {
  public static Vector2<T> Zero { get; } = new(T.Zero, T.Zero);
  public static Vector2<T> One { get; } = new(T.One, T.One);
  
  public Vector2<U> ToType<U>() where U : INumber<U> =>
    new(U.CreateChecked(X), U.CreateChecked(Y));
  
  public static Vector2<T> operator +(Vector2<T> a, Vector2<T> b) => new(a.X + b.X, a.Y + b.Y);
  public static Vector2<T> operator +(Vector2<T> vec, T scalar) => new(vec.X + scalar, vec.Y + scalar);
  
  public static Vector2<T> operator -(Vector2<T> a, Vector2<T> b) => new(a.X - b.X, a.Y - b.Y);
  public static Vector2<T> operator -(Vector2<T> vec, T scalar) => new(vec.X - scalar, vec.Y - scalar);
  
  public static Vector2<T> operator *(Vector2<T> a, Vector2<T> b) => new(a.X * b.X, a.Y * b.Y);
  public static Vector2<T> operator *(Vector2<T> vec, T scalar) => new(vec.X * scalar, vec.Y * scalar);
  
  public static Vector2<T> operator /(Vector2<T> a, Vector2<T> b) => new(a.X / b.X, a.Y / b.Y);
  public static Vector2<T> operator /(Vector2<T> vec, T scalar) => new(vec.X / scalar, vec.Y / scalar);
  
  public static Vector2<T> operator %(Vector2<T> a, Vector2<T> b) => new(a.X % b.X, a.Y % b.Y);
};