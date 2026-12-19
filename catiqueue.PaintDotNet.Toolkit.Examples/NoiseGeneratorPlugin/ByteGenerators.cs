using System;
using System.Runtime.CompilerServices;
using catiqueue.PaintDotNet.Toolkit.Math;
using PaintDotNet.Imaging;

namespace catiqueue.PaintDotNet.Toolkit.Examples.NoiseGeneratorPlugin;

/// <summary>Produces the next byte in a deterministic pseudo-random sequence.</summary>
public interface IByteGenerator {
  /// <summary>Returns the next byte in the sequence.</summary>
  public byte Next();
}

/// <summary>
/// Small deterministic byte stream based on an integer hash. Each call mixes the stored
/// state with a golden-ratio constant and finalizes the hash, using its top byte as output.
/// </summary>
public readonly struct HashByteGenerator(uint state) : IByteGenerator {
    private readonly uint _state = state;

    /// <summary>Returns the next pseudo-random byte derived from the captured seed/state.</summary>
    public byte Next() {
        uint x = _state + 0x9E3779B9u;
        x ^= x >> 16;
        x *= 0x7FEB352Du;
        x ^= x >> 15;
        x *= 0x846CA68Bu;
        x ^= x >> 16;
        return (byte)(x >> 24);
    }
}
