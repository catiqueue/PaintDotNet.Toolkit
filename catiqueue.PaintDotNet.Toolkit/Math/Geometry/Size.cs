using System.Numerics;

namespace catiqueue.PaintDotNet.Toolkit.Math;

/// <summary>
/// A generic width/height pair. The numeric type is supplied by the caller, so the
/// same type can represent integer pixel dimensions as well as floating-point sizes.
/// </summary>
public readonly record struct Size<T>(T Width, T Height) where T : INumber<T> {
  /// <summary>The valid width interval [0, Width].</summary>
  public InclusiveRange<T> WidthRange => new(T.Zero, Width);

  /// <summary>The valid height interval [0, Height].</summary>
  public InclusiveRange<T> HeightRange => new(T.Zero, Height);

  /// <summary>The width multiplied by the height. Can overflow for very large dimensions.</summary>
  // This can and will overflow for extreme sizes; that is accepted for now.
  public T Area => Width * Height;

  /// <summary>Converts both dimensions to another numeric type, checking for overflow.</summary>
  public Size<U> ToType<U>() where U : INumber<U> =>
    new(U.CreateChecked(Width), U.CreateChecked(Height));

  /// <summary>Interprets the size as a vector whose components are width and height.</summary>
  public Vector2<T> ToVector2() => new(Width, Height);

  /// <summary>Adds a scalar to both dimensions.</summary>
  public static Size<T> operator +(Size<T> that, T scalar) => new(that.Width + scalar, that.Height + scalar);

  /// <summary>Subtracts a scalar from both dimensions.</summary>
  public static Size<T> operator -(Size<T> that, T scalar) => new(that.Width - scalar, that.Height - scalar);

  /// <summary>Multiplies both dimensions by a scalar.</summary>
  public static Size<T> operator *(Size<T> that, T scalar) => new(that.Width * scalar, that.Height * scalar);

  /// <summary>Divides both dimensions by a scalar.</summary>
  public static Size<T> operator /(Size<T> that, T scalar) => new(that.Width / scalar, that.Height / scalar);
};
