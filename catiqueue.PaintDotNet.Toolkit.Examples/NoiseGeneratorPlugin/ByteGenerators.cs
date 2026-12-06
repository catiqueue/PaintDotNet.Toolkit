using System;
using System.Runtime.CompilerServices;
using catiqueue.PaintDotNet.Toolkit.Math;
using PaintDotNet.Imaging;

namespace catiqueue.PaintDotNet.Toolkit.Examples.NoiseGeneratorPlugin;

public interface IByteGenerator {
  public byte Next();
}

public readonly struct HashByteGenerator(uint state) : IByteGenerator {
    private readonly uint _state = state;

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