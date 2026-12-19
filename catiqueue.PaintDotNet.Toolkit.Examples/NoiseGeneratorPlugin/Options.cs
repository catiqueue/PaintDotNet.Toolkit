using System;
using catiqueue.PaintDotNet.Toolkit.Plugins;

namespace catiqueue.PaintDotNet.Toolkit.Examples.NoiseGeneratorPlugin;

/// <summary>
/// Runtime options for the noise example, populated by the model's bindings:
/// color quantization precision and the selected generator instance.
/// </summary>
public sealed class Options : IPluginOptions<Options>, ICloneable {
  /// <summary>The maximum color level passed to <c>WithPrecision</c> (default 255 = full 8-bit).</summary>
  public int Precision { get; internal set; } = 255;

  /// <summary>The generator selected by the seed/colored controls (default grayscale seed 0).</summary>
  public IGenerator Generator { get; internal set; } = NoiseGenerator.Default;

  /// <summary>Creates an independent copy so render/regeneration callbacks cannot mutate live state.</summary>
  public object Clone() => new Options {
    Precision = Precision,
    Generator = Generator
  };
}
