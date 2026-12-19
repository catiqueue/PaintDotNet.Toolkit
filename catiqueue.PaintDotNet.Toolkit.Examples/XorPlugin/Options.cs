using System;
using catiqueue.PaintDotNet.Toolkit.Math;
using catiqueue.PaintDotNet.Toolkit.Plugins;

namespace catiqueue.PaintDotNet.Toolkit.Examples.XorPlugin;

/// <summary>
/// Runtime options for the XOR example. Each property is populated by a binding from
/// the UI tree; clone creates an independent snapshot for render/regeneration callbacks.
/// </summary>
public sealed class Options : IPluginOptions<Options>, /* IEquatable<ExampleParams>, */ ICloneable {
  /// <summary>Camera used to map output pixels to pattern coordinates.</summary>
  public ICamera Camera { get; internal set; }

  /// <summary>Filter deciding whether the computed color replaces the source pixel.</summary>
  public IFilter Filter { get; internal set; }

  /// <summary>Bitwise operation combining X and Y coordinates to produce the magic value.</summary>
  public Operation Operation { get; internal set; }

  /// <summary>Painter producing the replacement color from the magic value.</summary>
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

  /// <summary>Returns a shallow copy; the referenced filter/painter/camera objects are shared.</summary>
  public object Clone() => new Options(Camera, Filter, Operation, Painter);
}
