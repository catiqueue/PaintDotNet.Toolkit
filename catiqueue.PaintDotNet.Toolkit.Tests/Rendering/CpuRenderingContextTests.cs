using System;
using catiqueue.PaintDotNet.Toolkit.Math;
using catiqueue.PaintDotNet.Toolkit.Plugins.Rendering;
using PaintDotNet;
using PaintDotNet.Imaging;
using Xunit;

namespace catiqueue.PaintDotNet.Toolkit.Tests.Rendering;

/// <summary>
/// Verifies the coordinate contract and bounds enforcement of <see cref="CpuRenderingContext{TPixel}"/>
/// for clipped, non-contiguous destination blocks.
/// </summary>
public sealed class CpuRenderingContextTests {
  /// <summary>Source is anchored at the origin and destination at the output block offset.</summary>
  [Fact]
  public unsafe void ExposesDocumentAndClippedDestinationBounds() {
    const int srcWidth = 8;
    const int srcHeight = 6;
    const int srcStridePixels = srcWidth + 2;
    const int dstWidth = 3;
    const int dstHeight = 2;
    const int dstStridePixels = dstWidth + 1;
    var srcStride = srcStridePixels * sizeof(ColorBgra32);
    var dstStride = dstStridePixels * sizeof(ColorBgra32);
    var srcBuffer = new ColorBgra32[srcStridePixels * srcHeight];
    var dstBuffer = new ColorBgra32[dstStridePixels * dstHeight];
    var dstSentinel = new ColorBgra32(11, 22, 33, 255);
    Array.Fill(dstBuffer, dstSentinel);

    fixed (ColorBgra32* srcPtr = srcBuffer)
    fixed (ColorBgra32* dstPtr = dstBuffer) {
      var srcRegion = new RegionPtr<ColorBgra32>(srcPtr, srcWidth, srcHeight, srcStride);
      var dstRegion = new RegionPtr<ColorBgra32>(dstPtr, dstWidth, dstHeight, dstStride);
      var context = new CpuRenderingContext<ColorBgra32>(srcRegion, dstRegion, new Vector2<int>(4, 3));

      IRenderingContext<ColorBgra32> contextInterface = context;
      Assert.Equal(new Size<int>(srcWidth, srcHeight), context.DocumentSize);
      Assert.Equal(new Bounds<int>(new Vector2<int>(0, 0), new Size<int>(srcWidth, srcHeight)), context.Source.Bounds);
      Assert.Equal(new Bounds<int>(new Vector2<int>(4, 3), new Size<int>(dstWidth, dstHeight)), context.Destination.Bounds);
      Assert.Equal(context.Destination.Bounds, contextInterface.DrawingArea);
      Assert.Equal(context.Source.Bounds, contextInterface.RealArea);

      var srcColor = new ColorBgra32(10, 20, 30, 255);
      srcBuffer[4 * srcStridePixels + 5] = srcColor;
      Assert.Equal(srcColor, context.Read(new Vector2<int>(5, 4)));
      Assert.Equal(srcColor, context.GetSourceRowSpan(4)[5]);

      var dstColor = new ColorBgra32(40, 50, 60, 255);
      context.GetDestinationRowSpan(4)[1] = dstColor;
      Assert.Equal(dstColor, context.Destination.Read(new Vector2<int>(5, 4)));
      Assert.Equal(dstColor, dstBuffer[dstStridePixels + 1]);
      Assert.Equal(dstSentinel, dstBuffer[dstStridePixels + 2]);

      srcBuffer[3 * srcStridePixels + 4] = new ColorBgra32(70, 80, 90, 255);
      context.DrawFromSource(new Vector2<int>(4, 3));
      Assert.Equal(new ColorBgra32(70, 80, 90, 255), dstBuffer[0]);
    }
  }

  /// <summary>Bounds violations through the context use descriptive coordinate/row messages.</summary>
  [Fact]
  public unsafe void OutOfRangeDrawReadAndRowThrowDescriptiveErrors() {
    const int width = 3;
    const int height = 2;
    var buffer = new ColorBgra32[width * height];
    fixed (ColorBgra32* ptr = buffer) {
      var region = new RegionPtr<ColorBgra32>(ptr, width, height, width * sizeof(ColorBgra32));
      var context = new CpuRenderingContext<ColorBgra32>(region, region, new Vector2<int>(4, 3));

      var drawError = Assert.Throws<ArgumentOutOfRangeException>(
        () => context.Draw(new Vector2<int>(3, 3), new ColorBgra32(1, 2, 3, 255)));
      Assert.Contains("(3, 3)", drawError.Message, StringComparison.Ordinal);
      Assert.Contains("x=[4, 7)", drawError.Message, StringComparison.Ordinal);
      Assert.Contains("y=[3, 5)", drawError.Message, StringComparison.Ordinal);

      var readError = Assert.Throws<ArgumentOutOfRangeException>(() => context.Read(new Vector2<int>(3, 2)));
      Assert.Contains("(3, 2)", readError.Message, StringComparison.Ordinal);

      var rowError = Assert.Throws<ArgumentOutOfRangeException>(() => context.GetDestinationRowSpan(2));
      Assert.Contains("y=2", rowError.Message, StringComparison.Ordinal);
      Assert.Contains("y=[3, 5)", rowError.Message, StringComparison.Ordinal);
    }
  }
}
