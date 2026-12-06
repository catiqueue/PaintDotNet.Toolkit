using System;
using catiqueue.PaintDotNet.Toolkit.Plugins;

namespace catiqueue.PaintDotNet.Toolkit.Examples.NoiseGeneratorPlugin;

public sealed class Options : IPluginOptions<Options>, ICloneable {
  public int Precision { get; internal set; } = 255;
  public IGenerator Generator { get; internal set; } = NoiseGenerator.Default;
  
  public object Clone() => new Options { 
    Precision = Precision,
    Generator = Generator 
  };
}