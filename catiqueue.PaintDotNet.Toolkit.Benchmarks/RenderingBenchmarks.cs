using System.Runtime.InteropServices;
using BenchmarkDotNet.Attributes;
using catiqueue.PaintDotNet.Toolkit.Math;
using catiqueue.PaintDotNet.Toolkit.Plugins;
using catiqueue.PaintDotNet.Toolkit.Plugins.Rendering;
using catiqueue.PaintDotNet.Toolkit.UI.Builders;
using PaintDotNet;
using PaintDotNet.Imaging;

namespace catiqueue.PaintDotNet.Toolkit.Benchmarks;

/// <summary>
/// Rendering microbenchmarks comparing the safe absolute-coordinate API, direct row spans,
/// and the two <see cref="CpuPluginBase{TOptions}"/> render hooks on a 512x512 surface.
/// </summary>
[MemoryDiagnoser]
[InProcess]
public class RenderingBenchmarks {
  private const int Width = 512;
  private const int Height = 512;

  private ColorBgra32[] _source = null!;
  private ColorBgra32[] _destination = null!;
  private GCHandle _sourceHandle;
  private GCHandle _destinationHandle;
  private IRenderingContext<ColorBgra32> _context = null!;
  private TestOptions _options = null!;
  private PixelPlugin _pixelPlugin = null!;
  private RowPlugin _rowPlugin = null!;
  private readonly ColorBgra32 _pixel = new(r: 30, g: 20, b: 10, a: 255);

  /// <summary>Allocates pinned buffers and constructs the rendering context and plugins.</summary>
  [GlobalSetup]
  public unsafe void Setup() {
    _source = new ColorBgra32[Width * Height];
    _destination = new ColorBgra32[Width * Height];
    _sourceHandle = GCHandle.Alloc(_source, GCHandleType.Pinned);
    _destinationHandle = GCHandle.Alloc(_destination, GCHandleType.Pinned);
    var sourceRegion = new RegionPtr<ColorBgra32>(
      (ColorBgra32*) _sourceHandle.AddrOfPinnedObject(), Width, Height, Width * sizeof(ColorBgra32));
    var destinationRegion = new RegionPtr<ColorBgra32>(
      (ColorBgra32*) _destinationHandle.AddrOfPinnedObject(), Width, Height, Width * sizeof(ColorBgra32));
    _context = new CpuRenderingContext<ColorBgra32>(sourceRegion, destinationRegion, Vector2<int>.Zero);
    _options = new TestOptions();
    _pixelPlugin = new PixelPlugin();
    _rowPlugin = new RowPlugin();
  }

  /// <summary>Releases pinned buffers and plugin instances.</summary>
  [GlobalCleanup]
  public void Cleanup() {
    _pixelPlugin?.Dispose();
    _rowPlugin?.Dispose();
    if (_sourceHandle.IsAllocated)
      _sourceHandle.Free();
    if (_destinationHandle.IsAllocated)
      _destinationHandle.Free();
  }

  /// <summary>Writes every pixel through the safe absolute-coordinate Draw API.</summary>
  [Benchmark(Baseline = true)]
  public void AbsoluteDraw() {
    var area = _context.DrawingArea;
    for (var y = area.Top; y < area.Bottom; y++)
      for (var x = area.Left; x < area.Right; x++)
        _context.Draw(new Vector2<int>(x, y), _pixel);
  }

  /// <summary>Writes every row through a destination row span.</summary>
  [Benchmark]
  public void RowSpanFill() {
    var area = _context.DrawingArea;
    for (var y = area.Top; y < area.Bottom; y++)
      _context.GetDestinationRowSpan(y).Fill(_pixel);
  }

  /// <summary>Runs the default plugin pipeline through OnPixelRender.</summary>
  [Benchmark]
  public void PluginPixelRender() => _pixelPlugin.RenderWith(_context, _options);

  /// <summary>Runs the plugin pipeline with a row-span OnRowRender override.</summary>
  [Benchmark]
  public void PluginRowRender() => _rowPlugin.RenderWith(_context, _options);

  private sealed class TestInfo : PluginInfoBase {
    public override string DisplayName => "Rendering Benchmark";
    public override string Author => "Benchmarks";
    public override string VersionString => "1.0.0";
    public override string? Base64Image => "iVBORw0KGgoAAAANSUhEUgAAABAAAAAQCAIAAACQkWg2AAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsEAAA7BAbiRa+0AAABVSURBVDhPfYpBDsAwCMP4/6fZJtSGhs4+RAQnXjJzZ0Efcgv/9N53hVvvJ2Snmyl4Vyl65/V3e+e1X7e1W++87vytewreVQpy03o/udu5pg+5hT4RD2PJHvDN2VqUAAAAAElFTkSuQmCC";
  }

  private sealed class TestOptions : IPluginOptions<TestOptions>, ICloneable {
    public object Clone() => new TestOptions();
  }

  private abstract class TestPluginBase : CpuPluginBase<TestOptions> {
    protected TestPluginBase() : base(new TestInfo()) { }

    protected override PluginModel<TestOptions> OnModelCreating() {
      var ui = new UiBuilder();
      ui.Panel();
      return new PluginModelBuilder<TestOptions>(ui).Build();
    }

    public void RenderWith(IRenderingContext<ColorBgra32> ctx, TestOptions options) => OnRender(ctx, options);
  }

  private sealed class PixelPlugin : TestPluginBase {
    private readonly ColorBgra32 _color = new(r: 30, g: 20, b: 10, a: 255);

    protected override void OnPixelRender(IRenderingContext<ColorBgra32> ctx, TestOptions opts, Vector2<int> pos)
      => ctx.Draw(pos, _color);
  }

  private sealed class RowPlugin : TestPluginBase {
    private readonly ColorBgra32 _color = new(r: 30, g: 20, b: 10, a: 255);

    protected override void OnRowRender(
        IRenderingContext<ColorBgra32> ctx,
        TestOptions opts,
        int y,
        int startX,
        Span<ColorBgra32> destinationRow)
      => destinationRow.Fill(_color);
  }
}
