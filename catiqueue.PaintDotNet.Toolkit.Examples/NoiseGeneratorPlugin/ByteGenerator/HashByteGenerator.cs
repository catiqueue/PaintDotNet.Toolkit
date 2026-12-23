namespace catiqueue.PaintDotNet.Toolkit.Examples.NoiseGeneratorPlugin;

/// <summary>
/// Small deterministic byte stream based on an integer hash. Each call advances the stored
/// state by a golden-ratio constant and finalizes the hash, using its top byte as output.
/// The first call matches the original seed-plus-constant value, and each later call uses
/// the post-advance state.
/// </summary>
public struct HashByteGenerator(uint state) : IByteGenerator {
    private uint _state = state;

    /// <summary>Advances the state and returns the next byte derived from the post-advance state.</summary>
    public byte Next() {
        _state += 0x9E3779B9u;
        uint x = _state;
        x ^= x >> 16;
        x *= 0x7FEB352Du;
        x ^= x >> 15;
        x *= 0x846CA68Bu;
        x ^= x >> 16;
        return (byte)(x >> 24);
    }
}
