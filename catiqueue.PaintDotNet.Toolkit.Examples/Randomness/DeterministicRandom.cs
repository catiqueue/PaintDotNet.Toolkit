using System;

namespace catiqueue.PaintDotNet.Toolkit.Examples.Randomness;

/// <summary>
/// Explicit SplitMix64 pseudo-random generator with a fixed, documented sequence across
/// .NET versions. Used where generated images must be reproducible for a given seed.
/// </summary>
/// <remarks>
/// The algorithm advances a 64-bit state by <c>0x9E3779B97F4A7C15</c> and applies the standard
/// SplitMix64 finalizer. For seed <c>0</c>, the first four <see cref="NextUInt64"/> values are
/// <c>0xE220A8397B1DCDAF</c>, <c>0x6E789E6AA1B965F4</c>, <c>0x06C45D188009454F</c>, and
/// <c>0xF88BB8A8724C81EC</c>; these values are fixed by the algorithm and are checked by the
/// validation harness. <see cref="NextUInt32"/> returns the upper half of a 64-bit output and
/// <see cref="NextSingle"/> uses its upper 24 bits, so both consume one 64-bit step per call.
/// </remarks>
public sealed class DeterministicRandom {
  private const ulong Increment = 0x9E3779B97F4A7C15UL;
  private const ulong Mix1 = 0xBF58476D1CE4E5B9UL;
  private const ulong Mix2 = 0x94D049BB133111EBUL;

  private ulong _state;

  /// <summary>Creates a deterministic generator from a 32-bit seed.</summary>
  public DeterministicRandom(int seed) {
    _state = unchecked((ulong)(uint)seed);
  }

  /// <summary>Returns the next 64-bit unsigned value from the SplitMix64 sequence.</summary>
  public ulong NextUInt64() {
    _state = unchecked(_state + Increment);
    var z = _state;
    z = unchecked((z ^ (z >> 30)) * Mix1);
    z = unchecked((z ^ (z >> 27)) * Mix2);
    return z ^ (z >> 31);
  }

  /// <summary>Returns the next 32-bit unsigned value (the upper half of a 64-bit output).</summary>
  public uint NextUInt32() => (uint)(NextUInt64() >> 32);

  /// <summary>Returns a uniformly distributed float in [0, 1) using 24 bits of precision.</summary>
  public float NextSingle() => (NextUInt32() >> 8) * (1f / 16777216f);

  /// <summary>Returns a deterministic integer in the inclusive-exclusive range [minValue, maxValue).</summary>
  public int Next(int minValue, int maxValue) {
    if (minValue >= maxValue)
      throw new ArgumentOutOfRangeException(nameof(maxValue), maxValue, "maxValue must be greater than minValue.");
    var range = (ulong)((long)maxValue - minValue);
    return (int)(minValue + (long)(NextUInt32() % range));
  }
}
