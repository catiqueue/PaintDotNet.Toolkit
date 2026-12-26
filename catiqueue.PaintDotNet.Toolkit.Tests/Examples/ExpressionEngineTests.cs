using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using catiqueue.PaintDotNet.Toolkit.Examples.MathGenPlugin;
using catiqueue.PaintDotNet.Toolkit.Math;
using PaintDotNet.Imaging;
using Xunit;

namespace catiqueue.PaintDotNet.Toolkit.Tests.Examples;

/// <summary>Tests MathGen expression generation, ranges, colorization, PRNG sequences, and filters.</summary>
public sealed class ExpressionEngineTests {
  private static readonly BindingFlags Flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

  private static ExpressionWeights IsolatedWeights(bool unary, string operationName) {
    var weights = new ExpressionWeights();
    foreach (var property in typeof(ExpressionWeights).GetProperties(Flags)) {
      if (property.PropertyType == typeof(float) && property.CanWrite)
        property.SetValue(weights, 0f);
    }
    void Set(string name, float value)
      => typeof(ExpressionWeights).GetProperty(name, Flags)!.SetValue(weights, value);
    Set("X", 1f);
    Set(unary ? "Unary" : "Binary", 1f);
    Set(operationName, 1f);
    // Every category must keep a positive total for validation even when not selected.
    Set(unary ? "Add" : "Sin", 1f);
    return weights;
  }

  private static ExpressionWeights ConstantOnlyWeights() {
    var weights = new ExpressionWeights();
    foreach (var property in typeof(ExpressionWeights).GetProperties(Flags)) {
      if (property.PropertyType == typeof(float) && property.CanWrite)
        property.SetValue(weights, 0f);
    }
    void Set(string name, float value)
      => typeof(ExpressionWeights).GetProperty(name, Flags)!.SetValue(weights, value);
    Set("Constant", 1f);
    Set("Unary", 1f);
    Set("Negate", 1f);
    // The binary category must keep a positive total for validation even when unused.
    Set("Add", 1f);
    return weights;
  }

  /// <summary>Generation is deterministic, bounded by the node budget, and validates constructor inputs.</summary>
  [Fact]
  public void DeterministicGenerationAndValidation() {
    var size = new Size<int>(24, 24);
    var camera = new PixelCamera(new Vector2<float>(0, 0), size);
    foreach (var complexity in new[] { 2, 4, 8, 16 }) {
      var first = new ExpressionGenerator(7, 0, complexity, 1024, 1f, CoordinateMapping.ViewportBounds);
      var second = new ExpressionGenerator(7, 0, complexity, 1024, 1f, CoordinateMapping.ViewportBounds);
      Assert.InRange(first.MaxChannelInstructionCount, 1, ExpressionGenerator.MaxNodesPerChannel);
      var samplerA = first.CreateSampler(size, camera);
      var samplerB = second.CreateSampler(size, camera);
      for (var i = 0; i < 25; i++) {
        var pos = new Vector2<float>(i * 1.25f, i * -0.75f);
        Assert.Equal(samplerA.Evaluate(pos), samplerB.Evaluate(pos));
      }
    }

    foreach (var invalidComplexity in new[] { int.MinValue, 0, 1, 17, int.MaxValue })
      Assert.Throws<ArgumentOutOfRangeException>(
        () => new ExpressionGenerator(0, 0, invalidComplexity, 1024, 1f, CoordinateMapping.ViewportBounds));
    foreach (var invalidRange in new[] { int.MinValue, 0, 1_000_001, int.MaxValue })
      Assert.Throws<ArgumentOutOfRangeException>(
        () => new ExpressionGenerator(0, 0, 4, invalidRange, 1f, CoordinateMapping.ViewportBounds));
    foreach (var invalidRescale in new[] { 0f, -1f, float.NaN, float.PositiveInfinity })
      Assert.Throws<ArgumentOutOfRangeException>(
        () => new ExpressionGenerator(0, 0, 4, 1024, invalidRescale, CoordinateMapping.ViewportBounds));
    Assert.Throws<ArgumentOutOfRangeException>(
      () => new ExpressionGenerator(0, 0, 4, 1024, 1f, (CoordinateMapping) 999));
    Assert.Throws<ArgumentException>(
      () => new ExpressionGenerator(0, 0, 4, 1024, 1f, CoordinateMapping.ViewportBounds, new ExpressionWeights { Sin = float.NaN }));
  }

  /// <summary>Random constants use their own seed stream and scale down from the maximum range.</summary>
  [Fact]
  public void ConstantsUseSeparateRngAndScaleFromMaximumRange() {
    var weights = ConstantOnlyWeights();
    var context = new ExpressionContext(
      new Vector2<float>(0, 0), new ExpressionRange(0f, 1f), new ExpressionRange(0f, 1f));
    float Evaluate(int seed, int constantSeed, int constantRange)
      => ExpressionFactory.CreateSet(seed, constantSeed, 4, constantRange, weights).R.Evaluate(context);

    var smallRange = Evaluate(7, 11, 100);
    var largeRange = Evaluate(7, 11, 1000);
    Assert.InRange(MathF.Abs(smallRange), 0f, 100f);
    Assert.InRange(MathF.Abs(largeRange), 0f, 1000f);
    Assert.Equal(smallRange * 10f, largeRange, 4);
    Assert.NotEqual(smallRange, Evaluate(7, 12, 100));
  }

  /// <summary>Every unary and binary operation produces finite normalized channels for all sample pixels.</summary>
  [Fact]
  public void AllOperationsProduceFiniteNormalizedChannels() {
    var size = new Size<int>(12, 10);
    var camera = new PixelCamera(new Vector2<float>(0, 0), size);
    var operations = new List<(bool Unary, string Name)>();
    operations.AddRange(Enum.GetNames<UnaryOperation>().Select(name => (true, name)));
    operations.AddRange(Enum.GetNames<BinaryOperation>().Select(name => (false, name)));
    foreach (var (unary, name) in operations) {
      var generator = new ExpressionGenerator(0, 0, 6, 1024, 1f, CoordinateMapping.ViewportBounds, IsolatedWeights(unary, name));
      Assert.InRange(generator.MaxChannelInstructionCount, 1, ExpressionGenerator.MaxNodesPerChannel);
      var sampler = generator.CreateSampler(size, camera);
      for (var y = 0; y < size.Height; y++) {
        for (var x = 0; x < size.Width; x++) {
          var channels = sampler.Evaluate(camera.ScreenToWorld(new Vector2<int>(x, y)));
          AssertFiniteUnit(channels.R);
          AssertFiniteUnit(channels.G);
          AssertFiniteUnit(channels.B);
          AssertFiniteUnit(channels.A);
        }
      }
    }
  }

  private static void AssertFiniteUnit(float value) {
    Assert.True(float.IsFinite(value), $"Channel value {value} is not finite.");
    Assert.InRange(value, 0f, 1f);
  }

  /// <summary>All weight presets validate, are distinct, and evaluate deterministically with finite channels.</summary>
  [Fact]
  public void AllWeightPresetsValidateAndEvaluate() {
    var presets = Enum.GetValues<ExpressionWeightPreset>();
    Assert.True(presets.Length >= 20);
    var distinct = new HashSet<ExpressionWeights>();
    var size = new Size<int>(12, 10);
    var camera = new PixelCamera(new Vector2<float>(0, 0), size);
    foreach (var preset in presets) {
      var weights = ExpressionWeightPresets.Get(preset);
      Assert.True(distinct.Add(weights), $"Preset {preset} is not distinct.");
      var generator = new ExpressionGenerator(0, 0, 8, 1024, 1f, CoordinateMapping.ViewportBounds, weights);
      var sampler = generator.CreateSampler(size, camera);
      var repeat = new ExpressionGenerator(0, 0, 8, 1024, 1f, CoordinateMapping.ViewportBounds, ExpressionWeightPresets.Get(preset));
      var repeatSampler = repeat.CreateSampler(size, camera);
      for (var y = 0; y < size.Height; y += 2) {
        for (var x = 0; x < size.Width; x += 2) {
          var pos = camera.ScreenToWorld(new Vector2<int>(x, y));
          var channels = sampler.Evaluate(pos);
          AssertFiniteUnit(channels.R);
          AssertFiniteUnit(channels.G);
          AssertFiniteUnit(channels.B);
          AssertFiniteUnit(channels.A);
          Assert.Equal(channels, repeatSampler.Evaluate(pos));
        }
      }
    }
    Assert.Throws<ArgumentOutOfRangeException>(() => ExpressionWeightPresets.Get((ExpressionWeightPreset) 999));
  }

  /// <summary>ExpressionRange sanitizes non-finite values and Normalize always returns [0,1].</summary>
  [Fact]
  public void ExpressionRangeNormalizationInvariants() {
    Assert.Equal(0f, ExpressionRange.Sanitize(float.NaN));
    Assert.Equal(1_000_000_000f, ExpressionRange.Sanitize(float.PositiveInfinity));
    Assert.Equal(-1_000_000_000f, ExpressionRange.Sanitize(float.NegativeInfinity));
    Assert.Equal(-1_000_000_000f, ExpressionRange.Sanitize(float.MinValue));

    var range = new ExpressionRange(-10f, 10f);
    Assert.Equal(0f, range.Normalize(-100f));
    Assert.Equal(1f, range.Normalize(100f));
    Assert.InRange(range.Normalize(0f), 0.499f, 0.501f);
    Assert.Equal(0.5f, range.Normalize(float.NaN));
    Assert.Equal(0.5f, range.Normalize(float.PositiveInfinity));
    Assert.Equal(0.5f, range.Normalize(float.NegativeInfinity));

    var degenerate = ExpressionRange.Single(5f);
    Assert.True(degenerate.IsDegenerate);
    Assert.Equal(0.5f, degenerate.Normalize(5f));
    Assert.Equal(0.5f, degenerate.Normalize(0f));

    var reversed = new ExpressionRange(10f, -10f);
    Assert.Equal(-10f, reversed.Min);
    Assert.Equal(10f, reversed.Max);
    foreach (var value in new[] { -1e20f, -10f, -0.1f, 0f, 0.1f, 10f, 1e20f, float.NaN, float.PositiveInfinity }) {
      var normalized = reversed.Normalize(value);
      Assert.True(float.IsFinite(normalized));
      Assert.InRange(normalized, 0f, 1f);
    }

    Assert.Equal(0.5f, new ExpressionRange(0f, 0f).Normalize(1f));
    var quotient = ExpressionRange.Quotient(new ExpressionRange(-5f, 5f), new ExpressionRange(-1f, 1f));
    Assert.True(float.IsFinite(quotient.Min) && float.IsFinite(quotient.Max));
    Assert.Equal(-5f, quotient.Min);
    Assert.Equal(5f, quotient.Max);
  }

  /// <summary>Colorizer produces opaque pixels for every interpreter kind and expected RGB/grayscale bytes.</summary>
  [Fact]
  public void ColorizerProducesOpaquePixelsForAllKinds() {
    var channels = new ExpressionChannels(0.25f, 0.5f, 0.75f, 0.5f);
    foreach (var kind in Enum.GetValues<InterpreterKind>()) {
      var color = ExpressionColorizer.ToColor(channels, kind);
      Assert.Equal((byte) 255, color.A);
    }

    var rgb = ExpressionColorizer.ToColor(channels, InterpreterKind.Rgb);
    Assert.Equal((byte) 64, rgb.R);
    Assert.Equal((byte) 128, rgb.G);
    Assert.Equal((byte) 191, rgb.B);
    Assert.Equal((byte) 255, rgb.A);

    var grayscale = ExpressionColorizer.ToColor(channels, InterpreterKind.Grayscale);
    Assert.Equal((byte) 128, grayscale.R);
    Assert.Equal((byte) 128, grayscale.G);
    Assert.Equal((byte) 128, grayscale.B);
    Assert.Equal((byte) 255, grayscale.A);

    var hsv = ExpressionColorizer.ToColor(channels, InterpreterKind.Hsv);
    Assert.Equal((byte) 255, hsv.A);
    Assert.Throws<ArgumentOutOfRangeException>(
      () => ExpressionColorizer.ToColor(channels, (InterpreterKind) 99));
  }

  /// <summary>HashByteGenerator and DeterministicRandom produce documented fixed sequences and advance state.</summary>
  [Fact]
  public void DeterministicPrngSequencesAreFixed() {
    var byteGen = new catiqueue.PaintDotNet.Toolkit.Examples.NoiseGeneratorPlugin.HashByteGenerator(123u);
    Assert.Equal(new byte[] { 99, 185, 99, 213 }, new[] { byteGen.Next(), byteGen.Next(), byteGen.Next(), byteGen.Next() });
    catiqueue.PaintDotNet.Toolkit.Examples.NoiseGeneratorPlugin.IByteGenerator boxed =
      new catiqueue.PaintDotNet.Toolkit.Examples.NoiseGeneratorPlugin.HashByteGenerator(123u);
    Assert.Equal(new byte[] { 99, 185, 99, 213 }, new[] { boxed.Next(), boxed.Next(), boxed.Next(), boxed.Next() });

    var random = new catiqueue.PaintDotNet.Toolkit.Examples.Randomness.DeterministicRandom(0);
    Assert.Equal(
      new ulong[] {
        0xE220A8397B1DCDAFUL,
        0x6E789E6AA1B965F4UL,
        0x06C45D188009454FUL,
        0xF88BB8A8724C81ECUL
      },
      new[] { random.NextUInt64(), random.NextUInt64(), random.NextUInt64(), random.NextUInt64() });

    var randomBytes = new catiqueue.PaintDotNet.Toolkit.Examples.NoiseGeneratorPlugin.DeterministicRandomByteGenerator(0);
    Assert.Equal(
      new byte[] {
        (byte) (0xE220A8397B1DCDAFUL >> 56),
        (byte) (0x6E789E6AA1B965F4UL >> 56),
        (byte) (0x06C45D188009454FUL >> 56),
        (byte) (0xF88BB8A8724C81ECUL >> 56)
      },
      new[] { randomBytes.Next(), randomBytes.Next(), randomBytes.Next(), randomBytes.Next() });
  }

  /// <summary>DivisibleFilter validates divisors and evaluates boundaries without overflow.</summary>
  [Fact]
  public void DivisibleFilterValidationAndBoundaries() {
    foreach (var divisor in new[] { 0, -1, -2, int.MinValue }) {
      var ex = Assert.Throws<ArgumentOutOfRangeException>(
        () => new catiqueue.PaintDotNet.Toolkit.Examples.XorPlugin.DivisibleFilter(divisor));
      Assert.Equal("divisor", ex.ParamName);
      Assert.Contains("at least 1", ex.Message, StringComparison.Ordinal);
    }

    foreach (var divisor in new[] { 1, 2, 7, 512, int.MaxValue }) {
      var filter = new catiqueue.PaintDotNet.Toolkit.Examples.XorPlugin.DivisibleFilter(divisor);
      foreach (var patternValue in new[] { int.MinValue, -513, -512, -1, 0, 1, 511, 512, 513, int.MaxValue })
        Assert.Equal(patternValue % divisor == 0, filter.Filter(patternValue));
    }
  }
}
