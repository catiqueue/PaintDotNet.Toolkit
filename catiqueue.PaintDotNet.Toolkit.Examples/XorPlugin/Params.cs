using System;
using catiqueue.PaintDotNet.Toolkit.Math;
using catiqueue.PaintDotNet.Toolkit.Plugins;

namespace catiqueue.PaintDotNet.Toolkit.Examples.XorPlugin;

public sealed class Options : IPluginOptions<Options>, /* IEquatable<ExampleParams>, */ ICloneable
{
  public ICamera Camera { get; internal set; }
  public IFilter Filter { get; internal set; }
  public Operation Operation { get; internal set; }
  public IPainter Painter { get; internal set; }

  public Options()
  {
    Camera = PixelCamera.Default;
    Filter = PrimeFilter.Instance;
    Operation = Operation.XOR;
    Painter = HsvPainter.Instance;
  }

  public Options(ICamera camera, IFilter filter, Operation operation, IPainter painter) 
    => (Camera, Filter, Operation, Painter) = (camera, filter, operation, painter);

  public object Clone() => new Options(Camera, Filter, Operation, Painter);
}
