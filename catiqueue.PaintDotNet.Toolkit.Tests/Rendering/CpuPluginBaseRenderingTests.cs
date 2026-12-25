using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using catiqueue.PaintDotNet.Toolkit.Math;
using catiqueue.PaintDotNet.Toolkit.Plugins;
using catiqueue.PaintDotNet.Toolkit.Plugins.Rendering;
using catiqueue.PaintDotNet.Toolkit.UI.Builders;
using PaintDotNet;
using PaintDotNet.Effects;
using PaintDotNet.Imaging;
using Xunit;

namespace catiqueue.PaintDotNet.Toolkit.Tests.Rendering;

/// <summary>
/// Verifies the CPU plugin render pipeline: row/pixel hook ordering, 1024-pixel chunking,
/// tile-safe camera output, cancellation, alpha preservation, and output pixel format selection.
/// </summary>
public sealed class CpuPluginBaseRenderingTests {
  /// <summary>OnRender fetches destination spans and calls OnRowRender with absolute start X.</summary>
  [Fact]
  public unsafe void DefaultOnRenderCallsOnRowRenderAndWritesSpans() {
    const int width = 5;
    const int height = 3;
    const int offsetX = 2;
    const int offsetY = 1;
    var source = new ColorBgra32[8 * 6];
    var destination = new ColorBgra32[width * height];
    var sentinel = new ColorBgra32(1, 2, 3, 255);
    Array.Fill(destination, sentinel);

    fixed (ColorBgra32* srcPtr = source)
    fixed (ColorBgra32* dstPtr = destination) {
      var context = new CpuRenderingContext<ColorBgra32>(
        new RegionPtr<ColorBgra32>(srcPtr, 8, 6, 8 * sizeof(ColorBgra32)),
        new RegionPtr<ColorBgra32>(dstPtr, width, height, width * sizeof(ColorBgra32)),
        new Vector2<int>(offsetX, offsetY));
      var plugin = new RowPlugin();
      plugin.RenderWith(context, new TestOptions());

      Assert.Equal(height, plugin.RowCalls);
      Assert.Equal(Enumerable.Repeat(offsetX, height), plugin.Starts);
      Assert.Equal(Enumerable.Repeat(width, height), plugin.Lengths);
      for (var y = 0; y < height; y++)
        for (var x = 0; x < width; x++) {
          var expected = new ColorBgra32(r: (byte)(x + offsetX), g: (byte)(y + offsetY), b: 7, a: 255);
          Assert.Equal(expected, destination[y * width + x]);
        }
    }
  }

  /// <summary>The default OnRowRender implementation invokes OnPixelRender for every pixel.</summary>
  [Fact]
  public unsafe void DefaultOnRowRenderCallsOnPixelRenderPerPixel() {
    const int width = 4;
    const int height = 2;
    const int offsetX = 3;
    const int offsetY = 2;
    var source = new ColorBgra32[8 * 6];
    var destination = new ColorBgra32[width * height];

    fixed (ColorBgra32* srcPtr = source)
    fixed (ColorBgra32* dstPtr = destination) {
      var context = new CpuRenderingContext<ColorBgra32>(
        new RegionPtr<ColorBgra32>(srcPtr, 8, 6, 8 * sizeof(ColorBgra32)),
        new RegionPtr<ColorBgra32>(dstPtr, width, height, width * sizeof(ColorBgra32)),
        new Vector2<int>(offsetX, offsetY));
      var plugin = new PixelPlugin();
      plugin.RenderWith(context, new TestOptions());

      Assert.Equal(width * height, plugin.PixelCalls);
      for (var y = 0; y < height; y++)
        for (var x = 0; x < width; x++) {
          var pixel = destination[y * width + x];
          Assert.Equal(new ColorBgra32(r: (byte)(x + offsetX), g: (byte)(y + offsetY), b: 9, a: 128), pixel);
          Assert.Equal((byte)128, pixel.A);
        }
    }
  }

  /// <summary>Wide destination rows are chunked into segments of at most 1024 pixels.</summary>
  [Fact]
  public unsafe void WideRowsAreChunkedAt1024Pixels() {
    const int width = 2500;
    var source = new ColorBgra32[1];
    var destination = new ColorBgra32[width];

    fixed (ColorBgra32* srcPtr = source)
    fixed (ColorBgra32* dstPtr = destination) {
      var context = new CpuRenderingContext<ColorBgra32>(
        new RegionPtr<ColorBgra32>(srcPtr, 1, 1, sizeof(ColorBgra32)),
        new RegionPtr<ColorBgra32>(dstPtr, width, 1, width * sizeof(ColorBgra32)),
        Vector2<int>.Zero);
      var plugin = new ChunkRecordingPlugin();
      plugin.RenderWith(context, new TestOptions());

      Assert.Equal([(0, 1024), (1024, 1024), (2048, 452)], plugin.Segments);
    }
  }

  /// <summary>Tiles rendered in different orders match a full-frame render with no seams.</summary>
  [Fact]
  public unsafe void TiledOutputMatchesFullFrameInAnyOrder() {
    var size = new Size<int>(37, 29);
    var source = new ColorBgra32[size.Width * size.Height];
    for (var y = 0; y < size.Height; y++)
      for (var x = 0; x < size.Width; x++)
        source[y * size.Width + x] = new ColorBgra32((byte)x, (byte)y, (byte)(x + y), 255);

    var options = new TestOptions {
      Camera = new PixelCamera(new Vector2<float>(3, -2), size) {
        Zoom = 1.25f,
        Rotation = (Radian) new DegreeAngle(17)
      }
    };
    var plugin = new CameraPlugin();
    var fullBounds = new Bounds<int>(new Vector2<int>(0, 0), size);
    var full = RenderRegion(plugin, options, source, size.Width, size.Height, fullBounds);

    var tiles = new List<Bounds<int>>();
    const int tileWidth = 13;
    const int tileHeight = 11;
    for (var y = 0; y < size.Height; y += tileHeight)
      for (var x = 0; x < size.Width; x += tileWidth)
        tiles.Add(new Bounds<int>(
          new Vector2<int>(x, y),
          new Size<int>(System.Math.Min(tileWidth, size.Width - x), System.Math.Min(tileHeight, size.Height - y))));

    var orders = new[] {
      tiles,
      Enumerable.Reverse(tiles).ToList(),
      tiles.OrderBy(tile => (tile.Left * 7 + tile.Top * 13) % 11).ToList()
    };
    foreach (var order in orders) {
      var combined = new ColorBgra32[size.Width * size.Height];
      foreach (var tile in order) {
        var pixels = RenderRegion(plugin, options, source, size.Width, size.Height, tile);
        for (var y = 0; y < tile.Size.Height; y++)
          for (var x = 0; x < tile.Size.Width; x++)
            combined[(tile.Top + y) * size.Width + tile.Left + x] = pixels[y * tile.Size.Width + x];
      }
      Assert.Equal(full, combined);
    }
  }

  /// <summary>Cancellation requested from OnRowRender stops before the next row segment.</summary>
  [Fact]
  public unsafe void CancellationDuringRowRenderStopsBeforeNextSegment() {
    const int width = 2500;
    var source = new ColorBgra32[1];
    var destination = new ColorBgra32[width];
    var sentinel = new ColorBgra32(1, 2, 3, 255);
    Array.Fill(destination, sentinel);

    fixed (ColorBgra32* srcPtr = source)
    fixed (ColorBgra32* dstPtr = destination) {
      var context = new CpuRenderingContext<ColorBgra32>(
        new RegionPtr<ColorBgra32>(srcPtr, 1, 1, sizeof(ColorBgra32)),
        new RegionPtr<ColorBgra32>(dstPtr, width, 1, width * sizeof(ColorBgra32)),
        Vector2<int>.Zero);
      var plugin = new CancelRowPlugin();
      plugin.RenderWith(context, new TestOptions());

      Assert.Equal(1, plugin.RowCalls);
      Assert.NotEqual(sentinel, destination[0]);
      Assert.NotEqual(sentinel, destination[1023]);
      Assert.Equal(sentinel, destination[1024]);
      Assert.Equal(sentinel, destination[width - 1]);
    }
  }

  /// <summary>Cancellation requested from OnPixelRender stops at the next segment boundary.</summary>
  [Fact]
  public unsafe void CancellationDuringPixelRenderStopsAtChunkBoundary() {
    const int width = 2500;
    var source = new ColorBgra32[1];
    var destination = new ColorBgra32[width];
    var sentinel = new ColorBgra32(1, 2, 3, 255);
    Array.Fill(destination, sentinel);

    fixed (ColorBgra32* srcPtr = source)
    fixed (ColorBgra32* dstPtr = destination) {
      var context = new CpuRenderingContext<ColorBgra32>(
        new RegionPtr<ColorBgra32>(srcPtr, 1, 1, sizeof(ColorBgra32)),
        new RegionPtr<ColorBgra32>(dstPtr, width, 1, width * sizeof(ColorBgra32)),
        Vector2<int>.Zero);
      var plugin = new CancelPixelPlugin();
      plugin.RenderWith(context, new TestOptions());

      Assert.Equal(1024, plugin.PixelCalls);
      Assert.NotEqual(sentinel, destination[0]);
      Assert.NotEqual(sentinel, destination[1023]);
      Assert.Equal(sentinel, destination[1024]);
    }
  }

  /// <summary>The output pixel format is derived from the generic pixel type.</summary>
  [Fact]
  public void PixelFormatMatchesGenericPixelType() {
    var field = typeof(CpuPluginBase<TestOptions, ColorBgra32>).GetField(
      "OutputPixelFormat", BindingFlags.Static | BindingFlags.NonPublic)
      ?? throw new InvalidOperationException("OutputPixelFormat field not found.");
    var format = (PixelFormat) field.GetValue(null)!;
    Assert.Equal(PixelFormats.Bgra32, format);
  }

  /// <summary>An empty drawing area returns before invoking row or pixel hooks.</summary>
  [Fact]
  public unsafe void EmptyDrawingAreaDoesNotInvokeRenderHooks() {
    var source = new ColorBgra32[1];
    var destination = new ColorBgra32[1];
    fixed (ColorBgra32* srcPtr = source)
    fixed (ColorBgra32* dstPtr = destination) {
      var context = new CpuRenderingContext<ColorBgra32>(
        new RegionPtr<ColorBgra32>(srcPtr, 1, 1, sizeof(ColorBgra32)),
        new RegionPtr<ColorBgra32>(dstPtr, 0, 0, 0),
        Vector2<int>.Zero);
      var plugin = new RowPlugin();
      plugin.RenderWith(context, new TestOptions());
      Assert.Equal(0, plugin.RowCalls);
    }
  }

  private static unsafe ColorBgra32[] RenderRegion(
      TestPluginBase plugin,
      TestOptions options,
      ColorBgra32[] sourcePixels,
      int sourceWidth,
      int sourceHeight,
      Bounds<int> region) {
    fixed (ColorBgra32* srcPtr = sourcePixels) {
      var sourceRegion = new RegionPtr<ColorBgra32>(srcPtr, sourceWidth, sourceHeight, sourceWidth * sizeof(ColorBgra32));
      var destination = new ColorBgra32[region.Size.Width * region.Size.Height];
      fixed (ColorBgra32* dstPtr = destination) {
        var destinationRegion = new RegionPtr<ColorBgra32>(
          dstPtr, region.Size.Width, region.Size.Height, region.Size.Width * sizeof(ColorBgra32));
        var context = new CpuRenderingContext<ColorBgra32>(sourceRegion, destinationRegion, region.Position);
        plugin.RenderWith(context, options);
      }
      return destination;
    }
  }

  private sealed class TestInfo : PluginInfoBase {
    public override string DisplayName => "Rendering Test";
    public override string Author => "Test";
    public override string VersionString => "1.0.0";
    public override string? Base64Image => "iVBORw0KGgoAAAANSUhEUgAAABAAAAAQCAIAAACQkWg2AAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsEAAA7BAbiRa+0AAABVSURBVDhPfYpBDsAwCMP4/6fZJtSGhs4+RAQnXjJzZ0Efcgv/9N53hVvvJ2Snmyl4Vyl65/V3e+e1X7e1W++87vytewreVQpy03o/udu5pg+5hT4RD2PJHvDN2VqUAAAAAElFTkSuQmCC";
  }

  private sealed class TestOptions : IPluginOptions<TestOptions>, ICloneable {
    public ICamera Camera { get; set; } = PixelCamera.Default;
    public object Clone() => new TestOptions { Camera = Camera };
  }

  private abstract class TestPluginBase : CpuPluginBase<TestOptions> {
    protected TestPluginBase() : base(new TestInfo()) { }

    protected override PluginModel<TestOptions> OnModelCreating() {
      var ui = new UiBuilder();
      ui.Panel();
      return new PluginModelBuilder<TestOptions>(ui).Build();
    }

    public void RenderWith(IRenderingContext<ColorBgra32> ctx, TestOptions options) => OnRender(ctx, options);

    public void CancelNow() {
      var cancel = typeof(EffectBase).GetMethod("CancelRendering", BindingFlags.Instance | BindingFlags.NonPublic)
        ?? throw new InvalidOperationException("CancelRendering method not found.");
      cancel.Invoke(this, null);
    }
  }

  private sealed class RowPlugin : TestPluginBase {
    public int RowCalls { get; private set; }
    public List<int> Starts { get; } = new();
    public List<int> Lengths { get; } = new();

    protected override void OnRowRender(
        IRenderingContext<ColorBgra32> ctx,
        TestOptions opts,
        int y,
        int startX,
        Span<ColorBgra32> destinationRow) {
      RowCalls++;
      Starts.Add(startX);
      Lengths.Add(destinationRow.Length);
      for (var offset = 0; offset < destinationRow.Length; offset++)
        destinationRow[offset] = new ColorBgra32(r: (byte)(startX + offset), g: (byte)y, b: 7, a: 255);
    }
  }

  private sealed class PixelPlugin : TestPluginBase {
    public int PixelCalls { get; private set; }

    protected override void OnPixelRender(IRenderingContext<ColorBgra32> ctx, TestOptions opts, Vector2<int> pos) {
      PixelCalls++;
      ctx.Draw(pos, new ColorBgra32(r: (byte)pos.X, g: (byte)pos.Y, b: 9, a: 128));
    }
  }

  private sealed class ChunkRecordingPlugin : TestPluginBase {
    public List<(int StartX, int Length)> Segments { get; } = new();

    protected override void OnRowRender(
        IRenderingContext<ColorBgra32> ctx,
        TestOptions opts,
        int y,
        int startX,
        Span<ColorBgra32> destinationRow) {
      Segments.Add((startX, destinationRow.Length));
      destinationRow[0] = new ColorBgra32(r: (byte)(startX / 8), g: 0, b: 0, a: 255);
    }
  }

  private sealed class CancelRowPlugin : TestPluginBase {
    public int RowCalls { get; private set; }

    protected override void OnRowRender(
        IRenderingContext<ColorBgra32> ctx,
        TestOptions opts,
        int y,
        int startX,
        Span<ColorBgra32> destinationRow) {
      RowCalls++;
      destinationRow.Fill(new ColorBgra32(5, 6, 7, 255));
      CancelNow();
    }
  }

  private sealed class CancelPixelPlugin : TestPluginBase {
    public int PixelCalls { get; private set; }

    protected override void OnPixelRender(IRenderingContext<ColorBgra32> ctx, TestOptions opts, Vector2<int> pos) {
      PixelCalls++;
      ctx.Draw(pos, new ColorBgra32(8, 9, 10, 255));
      if (PixelCalls == 100)
        CancelNow();
    }
  }

  private sealed class CameraPlugin : TestPluginBase {
    protected override void OnPixelRender(IRenderingContext<ColorBgra32> ctx, TestOptions opts, Vector2<int> pos) {
      var world = opts.Camera.ScreenToWorld(pos);
      var r = (byte)(int)(MathF.Abs(world.X) * 13f % 256f);
      var g = (byte)(int)(MathF.Abs(world.Y) * 17f % 256f);
      var b = (byte)(int)(MathF.Abs(world.X + world.Y) * 7f % 256f);
      ctx.Draw(pos, new ColorBgra32(r: r, g: g, b: b, a: 255));
    }
  }
}
