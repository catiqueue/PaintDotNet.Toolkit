using System;
using PaintDotNet.Imaging;

namespace catiqueue.PaintDotNet.Toolkit.Plugins;

/// <summary>
/// Convenience specialization for effects that render standard 32-bit BGRA colors
/// (<see cref="ColorBgra32"/>). Most plugins can derive from this and override
/// <see cref="CpuPluginBase{TOptions, TPixel}.OnPixelRender"/> or <c>OnRender</c>.
/// </summary>
public abstract class CpuPluginBase<TOptions> : CpuPluginBase<TOptions, ColorBgra32>
  where TOptions : class, IPluginOptions<TOptions>, ICloneable, new()
{
  /// <summary>Creates the BGRA32 plugin base with the supplied plugin metadata.</summary>
  protected CpuPluginBase(PluginInfoBase info) : base(info) { }
}
