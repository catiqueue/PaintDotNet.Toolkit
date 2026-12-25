using catiqueue.PaintDotNet.Toolkit.Examples.Randomness;

namespace catiqueue.PaintDotNet.Toolkit.Examples.NoiseGeneratorPlugin;

/// <summary>
/// Stateful byte source backed by the shared <see cref="DeterministicRandom"/> SplitMix64
/// generator, provided alongside the existing <see cref="HashByteGenerator"/>. Use this source
/// when a byte sequence must be reproducible across .NET versions; each call consumes one
/// 64-bit PRNG step and returns its top byte.
/// </summary>
public sealed class DeterministicRandomByteGenerator : IByteGenerator {
  private readonly DeterministicRandom _random;

  /// <summary>Creates a byte source with the supplied deterministic seed.</summary>
  public DeterministicRandomByteGenerator(int seed) {
    _random = new DeterministicRandom(seed);
  }

  /// <summary>Returns the next byte (the top byte of the next SplitMix64 output).</summary>
  public byte Next() => (byte)(_random.NextUInt32() >> 24);
}
