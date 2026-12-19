namespace catiqueue.PaintDotNet.Toolkit.Examples.PaintDotGenPlugin;

/// <summary>
/// Four normalized channel values in the unit interval [0, 1]. The HSV colorizer reads R as
/// hue, G as saturation, and B as value; the grayscale colorizer reads A.
/// </summary>
internal readonly record struct ExpressionChannels(float R, float G, float B, float A);
