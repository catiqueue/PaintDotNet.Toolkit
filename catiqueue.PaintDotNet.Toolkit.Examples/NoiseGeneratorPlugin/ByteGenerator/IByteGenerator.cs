namespace catiqueue.PaintDotNet.Toolkit.Examples.NoiseGeneratorPlugin;

/// <summary>Produces the next byte in a deterministic pseudo-random sequence.</summary>
public interface IByteGenerator {
  /// <summary>Returns the next byte in the sequence.</summary>
  public byte Next();
}
