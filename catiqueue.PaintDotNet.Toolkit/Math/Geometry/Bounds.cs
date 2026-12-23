using System.Numerics;

namespace catiqueue.PaintDotNet.Toolkit.Math;

/// <summary>
/// An axis-aligned rectangle described by its top-left position and its size.
/// The origin is assumed to be at the top-left corner of the coordinate space.
/// This is a readonly value type, matching <see cref="Vector2{T}"/> and <see cref="Size{T}"/>,
/// so it does not allocate on the heap; hot paths can capture it in a readonly field or
/// pass it by <c>in</c>/<c>ref</c> where copying the struct matters.
/// </summary>
public readonly record struct Bounds<T>(Vector2<T> Position, Size<T> Size) where T : INumber<T> {
  /// <summary>The Y coordinate of the top edge.</summary>
  public T Top => Position.Y;

  /// <summary>The X coordinate just past the right edge.</summary>
  public T Right => Position.X + Size.Width;

  /// <summary>The Y coordinate just past the bottom edge.</summary>
  public T Bottom => Position.Y + Size.Height;

  /// <summary>The X coordinate of the left edge.</summary>
  public T Left => Position.X;

  /// <summary>
  /// Tests whether a point lies inside this rectangle. The left and top edges are included,
  /// while the right and bottom edges are excluded, which avoids adjacent rectangles
  /// double-claiming shared border pixels.
  /// </summary>
  public bool Contains(Vector2<T> pos)
    => pos.X >= Left && pos.X < Right && pos.Y >= Top && pos.Y < Bottom;
};
