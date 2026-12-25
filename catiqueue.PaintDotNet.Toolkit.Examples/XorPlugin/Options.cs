using System;
using catiqueue.PaintDotNet.Toolkit.Math;
using catiqueue.PaintDotNet.Toolkit.Plugins;

namespace catiqueue.PaintDotNet.Toolkit.Examples.XorPlugin;

/// <summary>
/// Runtime options for the XOR example. Bindings populate each property from the UI tree;
/// <see cref="Clone"/> creates a new snapshot sharing the immutable camera, filter, and
/// painter references.
/// </summary>
public sealed class Options : IPluginOptions<Options>, ICloneable {
  /// <summary>Camera mapping output pixels to world-space pattern coordinates.</summary>
  public ICamera Camera { get; internal set; }

  /// <summary>Filter deciding whether a pattern value is painted or the source pixel is kept.</summary>
  public IFilter Filter { get; internal set; }

  /// <summary>Bitwise operation combining world-space X and Y coordinates into a pattern value.</summary>
  public Operation Operation { get; internal set; }

  /// <summary>Painter producing the replacement color for a pattern value.</summary>
  public IPainter Painter { get; internal set; }

  /// <summary>Creates options with the example's default selections.</summary>
  public Options() {
    Camera = PixelCamera.Default;
    Filter = PrimeFilter.Instance;
    Operation = Operation.XOR;
    Painter = HsvPainter.Instance;
  }

  /// <summary>Creates options with explicit values (useful for cloning and tests).</summary>
  public Options(ICamera camera, IFilter filter, Operation operation, IPainter painter)
    => (Camera, Filter, Operation, Painter) = (camera, filter, operation, painter);

  /// <summary>
  /// Returns a shallow copy sharing the camera, filter, and painter references. Those
  /// implementations are expected to be immutable and stateless; equality/diagnostics
  /// support is intentionally not part of this options type.
  /// </summary>
  public object Clone() => new Options(Camera, Filter, Operation, Painter);
}
