using System.Numerics;

namespace catiqueue.PaintDotNet.Toolkit.Math;

/// <summary>
/// A generic two-component vector with component-wise arithmetic operators.
/// Used for pixel coordinates, world-space positions, and camera transforms.
/// </summary>
public readonly record struct Vector2<T>(T X, T Y) where T : INumber<T> {
  /// <summary>The zero vector (0, 0).</summary>
  public static Vector2<T> Zero { get; } = new(T.Zero, T.Zero);

  /// <summary>The all-ones vector (1, 1).</summary>
  public static Vector2<T> One { get; } = new(T.One, T.One);

  /// <summary>Converts both components to another numeric type, checking for overflow.</summary>
  public Vector2<U> ToType<U>() where U : INumber<U> =>
    new(U.CreateChecked(X), U.CreateChecked(Y));

  /// <summary>Component-wise vector addition.</summary>
  public static Vector2<T> operator +(Vector2<T> a, Vector2<T> b) => new(a.X + b.X, a.Y + b.Y);

  /// <summary>Adds a scalar to both components.</summary>
  public static Vector2<T> operator +(Vector2<T> vec, T scalar) => new(vec.X + scalar, vec.Y + scalar);

  /// <summary>Component-wise vector subtraction.</summary>
  public static Vector2<T> operator -(Vector2<T> a, Vector2<T> b) => new(a.X - b.X, a.Y - b.Y);

  /// <summary>Subtracts a scalar from both components.</summary>
  public static Vector2<T> operator -(Vector2<T> vec, T scalar) => new(vec.X - scalar, vec.Y - scalar);

  /// <summary>Component-wise vector multiplication.</summary>
  public static Vector2<T> operator *(Vector2<T> a, Vector2<T> b) => new(a.X * b.X, a.Y * b.Y);

  /// <summary>Multiplies both components by a scalar.</summary>
  public static Vector2<T> operator *(Vector2<T> vec, T scalar) => new(vec.X * scalar, vec.Y * scalar);

  /// <summary>Component-wise vector division.</summary>
  public static Vector2<T> operator /(Vector2<T> a, Vector2<T> b) => new(a.X / b.X, a.Y / b.Y);

  /// <summary>Divides both components by a scalar.</summary>
  public static Vector2<T> operator /(Vector2<T> vec, T scalar) => new(vec.X / scalar, vec.Y / scalar);

  /// <summary>Component-wise vector remainder.</summary>
  public static Vector2<T> operator %(Vector2<T> a, Vector2<T> b) => new(a.X % b.X, a.Y % b.Y);
};
