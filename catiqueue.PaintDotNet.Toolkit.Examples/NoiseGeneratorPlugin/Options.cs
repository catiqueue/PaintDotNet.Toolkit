using System;
using catiqueue.PaintDotNet.Toolkit.Plugins;

namespace catiqueue.PaintDotNet.Toolkit.Examples.NoiseGeneratorPlugin;

/// <summary>
/// Runtime options for the noise example, populated by the model's bindings:
/// color quantization precision and the selected generator instance.
/// </summary>
public sealed class Options : IPluginOptions<Options>, ICloneable {
  private int precision = 255;

  /// <summary>
  /// The maximum color level passed to <c>WithPrecision</c> (default 255 = full 8-bit).
  /// Valid values are 2..255 inclusive.
  /// </summary>
  /// <exception cref="ArgumentOutOfRangeException">
  /// The assigned value is less than 2 or greater than 255.
  /// </exception>
  public int Precision {
    get => precision;
    internal set {
      if (value is < 2 or > 255)
        throw new ArgumentOutOfRangeException(nameof(value), value, "Precision must be between 2 and 255 inclusive.");
      precision = value;
    }
  }

  /// <summary>The generator selected by the seed/colored controls (default grayscale seed 0).</summary>
  public IGenerator Generator { get; internal set; } = NoiseGenerator.Default;

  /// <summary>
  /// Creates a new snapshot with the same precision and shared immutable generator reference
  /// so render/regeneration callbacks cannot mutate live options state.
  /// </summary>
  public object Clone() => new Options {
    Precision = Precision,
    Generator = Generator
  };
}
