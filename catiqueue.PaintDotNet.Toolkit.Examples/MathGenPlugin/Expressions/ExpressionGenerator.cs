using System;
using catiqueue.PaintDotNet.Toolkit.Math;

namespace catiqueue.PaintDotNet.Toolkit.Examples.MathGenPlugin;

/// <summary>
/// Immutable compiled expression generator built from the plugin's UI settings. Construction
/// is deterministic for a given seed, settings, and weight table. The generator is combined
/// with the current document size and camera in the plugin's binding, mirroring how the pixel
/// camera reads the document-size getter provider.
/// </summary>
/// <remarks>
/// <para>
/// Complexity is the maximum tree depth and is validated to <see cref="ComplexityRange"/>
/// (matching the UI slider). Each channel is also capped at <see cref="MaxNodesPerChannel"/> nodes,
/// so a depth-16 tree cannot explode to 65,535 nodes and total evaluation work stays at or below
/// 1,024 compiled instructions per pixel across all four channels.
/// </para>
/// <para>
/// Trees are compiled once to flat postfix instructions and evaluated iteratively with a small
/// stack buffer, avoiding recursive virtual calls per pixel. On the development machine in a
/// Release build (512x512, default weights, seed 0), expected cost is roughly:
/// low depth 2 (~10 instructions total) ~50 ns/pixel (~14 ms);
/// medium depth 8 (~46 instructions) ~180 ns/pixel (~48 ms);
/// high depth 16 (~136 instructions) ~610 ns/pixel (~160 ms).
/// Adversarial binary-only weights can reach the 1,024-instruction ceiling (~5-8 microseconds per
/// pixel, around 1.5-2 seconds for 512x512), which is the documented worst-case bound.
/// </para>
/// <para>
/// The scale factor multiplies coordinates in all modes: <see cref="CoordinateMapping.ViewportBounds"/>
/// uses world coordinates directly, while <see cref="CoordinateMapping.UnitInterval"/> and
/// <see cref="CoordinateMapping.RadianRange"/> map the viewport world bounds to [0, 1] or [0, 2pi]
/// before applying the same scale factor.
/// </para>
/// </remarks>
public sealed class ExpressionGenerator {
  /// <summary>
  /// The supported complexity range (tree depth, inclusive), shared by constructor validation
  /// and the UI slider.
  /// </summary>
  public static InclusiveRange<int> ComplexityRange { get; } = new(2, MaxStackDepth);

  /// <summary>
  /// Compile-time capacity for the per-pixel evaluation stack. Equal to
  /// <see cref="ComplexityRange"/>'s upper bound because stack depth cannot exceed tree depth.
  /// </summary>
  internal const int MaxStackDepth = 16;

  /// <summary>
  /// The allowed range (inclusive) for the <c>constantRange</c> magnitude parameter. Random
  /// constants are generated in this maximum range and scaled down to the selected range.
  /// </summary>
  public static InclusiveRange<int> ConstantRange { get; } = new(1, 1_000_000);

  /// <summary>
  /// Hard cap on nodes generated per channel. The depth limit alone allows a full binary tree
  /// of 2^16 - 1 nodes, so generation stops splitting once this budget is exhausted and emits
  /// leaves instead. Compiled evaluation cost is bounded by this node count (at most
  /// <see cref="MaxNodesPerChannel"/> instructions per channel, 1,024 total across four
  /// channels).
  /// </summary>
  public const int MaxNodesPerChannel = 256;

  /// <summary>The default generator matching the example's initial UI settings.</summary>
  public static ExpressionGenerator Default { get; } =
    new(0, 0, 4, 1024, 1f, CoordinateMapping.ViewportBounds);

  /// <summary>The generated channel expressions.</summary>
  private readonly ExpressionSet _expressions;

  /// <summary>Multiplier applied to document coordinates during sampling.</summary>
  private readonly float _rescaleFactor;

  /// <summary>How world coordinates are mapped into expression coordinates before scaling.</summary>
  private readonly CoordinateMapping _coordinateMapping;

  /// <summary>
  /// Creates a validated expression generator from UI settings and an optional weight table.
  /// When <paramref name="weights"/> is omitted, <see cref="ExpressionWeights.Default"/> is used.
  /// </summary>
  public ExpressionGenerator(
      int seed,
      int constantSeed,
      int complexity,
      int constantRange,
      float rescaleFactor,
      CoordinateMapping coordinateMapping,
      ExpressionWeights? weights = null) {
    if (!ComplexityRange.Contains(complexity))
      throw new ArgumentOutOfRangeException(
        nameof(complexity),
        complexity,
        $"Complexity must be between {ComplexityRange.Min} and {ComplexityRange.Max}.");
    if (!ConstantRange.Contains(constantRange))
      throw new ArgumentOutOfRangeException(
        nameof(constantRange),
        constantRange,
        $"Constant range must be between {ConstantRange.Min} and {ConstantRange.Max}.");
    if (!float.IsFinite(rescaleFactor) || rescaleFactor <= 0f)
      throw new ArgumentOutOfRangeException(nameof(rescaleFactor), rescaleFactor, "Rescale factor must be positive and finite.");
    if (!Enum.IsDefined(typeof(CoordinateMapping), coordinateMapping))
      throw new ArgumentOutOfRangeException(nameof(coordinateMapping), coordinateMapping, "Unknown coordinate mapping.");

    weights ??= ExpressionWeights.Default;
    weights.Validate();
    _expressions = ExpressionFactory.CreateSet(seed, constantSeed, complexity, constantRange, weights);
    _rescaleFactor = rescaleFactor;
    _coordinateMapping = coordinateMapping;
  }

  /// <summary>Creates a sampler whose channel ranges match the supplied document size and camera.</summary>
  internal ExpressionSampler CreateSampler(Size<int> documentSize, ICamera camera)
    => new(_expressions, documentSize, camera, _rescaleFactor, _coordinateMapping);

  /// <summary>The largest compiled instruction count across the four channels (diagnostics/benchmarks).</summary>
  internal int MaxChannelInstructionCount => System.Math.Max(
    System.Math.Max(_expressions.CompiledR.InstructionCount, _expressions.CompiledG.InstructionCount),
    System.Math.Max(_expressions.CompiledB.InstructionCount, _expressions.CompiledA.InstructionCount));
}
