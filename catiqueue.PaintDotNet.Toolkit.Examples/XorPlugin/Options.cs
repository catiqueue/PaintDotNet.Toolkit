using catiqueue.PaintDotNet.Toolkit.Math;
using catiqueue.PaintDotNet.Toolkit.Plugins;

namespace catiqueue.PaintDotNet.Toolkit.Examples.XorPlugin;

/// <summary>
/// Runtime options for the XOR example. Bindings populate each property from the UI tree;
/// <see cref="Clone"/> creates a shallow snapshot sharing the immutable
/// camera, filter, and painter references.
/// </summary>
public sealed class Options : PluginOptions<Options> {
  /// <summary>Camera mapping output pixels to world-space pattern coordinates.</summary>
  public ICamera Camera { get; internal set; } = PixelCamera.Default;

  /// <summary>Filter deciding whether a pattern value is painted or the source pixel is kept.</summary>
  public IFilter Filter { get; internal set; } = PrimeFilter.Instance;

  /// <summary>Bitwise operation combining world-space X and Y coordinates into a pattern value.</summary>
  public Operation Operation { get; internal set; } = Operation.XOR;

  /// <summary>Painter producing the replacement color for a pattern value.</summary>
  public IPainter Painter { get; internal set; } = HsvPainter.Instance;
}
