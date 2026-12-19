namespace catiqueue.PaintDotNet.Toolkit.Examples.PaintDotGenPlugin;

/// <summary>Selects how the generated channel values are converted into an output pixel.</summary>
public enum InterpreterKind {
  /// <summary>Treat the first three channels as hue, saturation, and value.</summary>
  Hsv,

  /// <summary>Treat the first three channels as red, green, and blue.</summary>
  Rgb,

  /// <summary>Treat the alpha expression as a grayscale intensity.</summary>
  Grayscale
}
