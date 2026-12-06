using System;
using System.Runtime.CompilerServices;

using catiqueue.PaintDotNet.Toolkit.Math;

using PaintDotNet.Imaging;

namespace catiqueue.PaintDotNet.Toolkit.Examples.NoiseGeneratorPlugin;

public interface IGenerator {
  public ColorBgra32 Execute(Vector2<int> pos);
}

// AI BULLSHIT
public sealed class NoiseGenerator(int seed, bool colored) : IGenerator {
    private static IByteGenerator CreateByteGenerator(uint seed)
      => new HashByteGenerator(seed);

    public static NoiseGenerator Default { get; } = new(0, false);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ColorBgra32 Execute(Vector2<int> pos) {
        uint h = Mix(
            (uint)pos.X * 0x9E3779B1u
          ^ Mix((uint)pos.Y * 0x85EBCA77u)
          ^ Mix((uint)seed  * 0xC2B2AE3Du));

        var gen = CreateByteGenerator(h);
        byte first = gen.Next();

        if (!colored) {
            return new ColorBgra32(first, first, first, 255);
        }

      
        var genG = CreateByteGenerator(Mix(h ^ 0x68E31DA4u));
        var genB = CreateByteGenerator(Mix(h ^ 0xB5297A4Du));

        return new ColorBgra32(first, genG.Next(), genB.Next(), 255);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static uint Mix(uint x) {
        x ^= x >> 16;
        x *= 0x7FEB352Du;
        x ^= x >> 15;
        x *= 0x846CA68Bu;
        x ^= x >> 16;
        return x;
    }
}