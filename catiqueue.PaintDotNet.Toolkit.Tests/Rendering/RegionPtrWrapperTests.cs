using System;
using catiqueue.PaintDotNet.Toolkit.Math;
using catiqueue.PaintDotNet.Toolkit.Plugins.Rendering;
using PaintDotNet;
using PaintDotNet.Imaging;
using Xunit;

namespace catiqueue.PaintDotNet.Toolkit.Tests.Rendering;

/// <summary>
/// Verifies that <see cref="RegionPtrWrapper{T}"/> translates absolute coordinates/rows into
/// region-local storage, preserves row stride, and reports descriptive bounds errors.
/// </summary>
public sealed class RegionPtrWrapperTests {
  /// <summary>Draw/Read and row spans use the wrapper offset and preserve stride margins.</summary>
  [Fact]
  public unsafe void ReadsWritesAndRowSpansRespectOffsetAndStride() {
    const int width = 3;
    const int height = 2;
    const int stridePixels = width + 2;
    var strideBytes = stridePixels * sizeof(ColorBgra32);
    var buffer = new ColorBgra32[stridePixels * height];
    var sentinel = new ColorBgra32(9, 8, 7, 255);
    Array.Fill(buffer, sentinel);

    fixed (ColorBgra32* ptr = buffer) {
      var region = new RegionPtr<ColorBgra32>(ptr, width, height, strideBytes);
      var wrapper = new RegionPtrWrapper<ColorBgra32>(region, new Vector2<int>(10, 20));

      Assert.Equal(new Bounds<int>(new Vector2<int>(10, 20), new Size<int>(width, height)), wrapper.Bounds);

      var first = new ColorBgra32(1, 2, 3, 255);
      wrapper.Draw(new Vector2<int>(10, 20), first);
      Assert.Equal(first, wrapper.Read(new Vector2<int>(10, 20)));
      Assert.Equal(first, buffer[0]);
      Assert.Equal(sentinel, buffer[3]);
      Assert.Equal(sentinel, buffer[4]);

      var row0 = wrapper.GetRowSpan(20);
      Assert.Equal(width, row0.Length);
      Assert.Equal(first, row0[0]);
      var third = new ColorBgra32(4, 5, 6, 255);
      row0[2] = third;
      Assert.Equal(third, wrapper.Read(new Vector2<int>(12, 20)));
      Assert.Equal(third, buffer[2]);
      Assert.Equal(sentinel, buffer[3]);
      Assert.Equal(sentinel, buffer[4]);

      var row1 = wrapper.GetRowSpan(21);
      Assert.Equal(width, row1.Length);
      var secondRowPixel = new ColorBgra32(7, 8, 9, 255);
      row1[1] = secondRowPixel;
      Assert.Equal(secondRowPixel, wrapper.Read(new Vector2<int>(11, 21)));
      Assert.Equal(secondRowPixel, buffer[stridePixels + 1]);
      Assert.Equal(sentinel, buffer[stridePixels + 3]);
      Assert.Equal(sentinel, buffer[stridePixels + 4]);

      var readOnly = wrapper.GetReadOnlyRowSpan(20);
      Assert.Equal(width, readOnly.Length);
      Assert.Equal(first, readOnly[0]);
      Assert.Equal(third, readOnly[2]);
    }
  }

  /// <summary>Out-of-range pixels and rows report the invalid value and canvas bounds.</summary>
  [Fact]
  public unsafe void OutOfRangeCoordinatesAndRowsIncludeCoordinateAndBounds() {
    const int width = 3;
    const int height = 2;
    var buffer = new ColorBgra32[width * height];
    fixed (ColorBgra32* ptr = buffer) {
      var region = new RegionPtr<ColorBgra32>(ptr, width, height, width * sizeof(ColorBgra32));
      var wrapper = new RegionPtrWrapper<ColorBgra32>(region, new Vector2<int>(10, 20));

      var readError = Assert.Throws<ArgumentOutOfRangeException>(() => wrapper.Read(new Vector2<int>(9, 20)));
      Assert.Contains("(9, 20)", readError.Message, StringComparison.Ordinal);
      Assert.Contains("x=[10, 13)", readError.Message, StringComparison.Ordinal);
      Assert.Contains("y=[20, 22)", readError.Message, StringComparison.Ordinal);

      var drawError = Assert.Throws<ArgumentOutOfRangeException>(
        () => wrapper.Draw(new Vector2<int>(10, 22), new ColorBgra32(1, 1, 1, 255)));
      Assert.Contains("(10, 22)", drawError.Message, StringComparison.Ordinal);

      var rowError = Assert.Throws<ArgumentOutOfRangeException>(() => wrapper.GetRowSpan(19));
      Assert.Contains("y=19", rowError.Message, StringComparison.Ordinal);
      Assert.Contains("y=[20, 22)", rowError.Message, StringComparison.Ordinal);
    }
  }
}
