using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using catiqueue.PaintDotNet.Toolkit.Examples.MathGenPlugin;
using catiqueue.PaintDotNet.Toolkit.Math;
using Xunit;

namespace catiqueue.PaintDotNet.Toolkit.Tests.Examples;

/// <summary>Fuzz and invariant tests for MathGen sampling, ranges, and compiled evaluation.</summary>
public sealed class MathGenExpressionInvariantTests {
  private static readonly BindingFlags Flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

  private static T GetField<T>(object target, string name)
    => (T) (target.GetType().GetField(name, Flags)?.GetValue(target)
      ?? throw new InvalidOperationException($"Field '{name}' not found."));

  private static void AssertFiniteUnit(float value) {
    Assert.True(float.IsFinite(value), $"Value {value} is not finite.");
    Assert.InRange(value, 0f, 1f);
  }

  private static void AssertFiniteRange(ExpressionRange range) {
    Assert.True(float.IsFinite(range.Min) && float.IsFinite(range.Max), $"Range [{range.Min}, {range.Max}] is not finite.");
    Assert.InRange(range.Min, -1_000_000_000f, 1_000_000_000f);
    Assert.InRange(range.Max, -1_000_000_000f, 1_000_000_000f);
    Assert.True(range.Min <= range.Max, $"Range [{range.Min}, {range.Max}] is inverted.");
  }

  /// <summary>Normalized sampling divides by document extent and applies the rescale factor.</summary>
  [Fact]
  public void NormalizedSamplingAppliesRescaleFactor() {
    var size = new Size<int>(5, 3);
    var camera = new PixelCamera(new Vector2<float>(2, -3), size) {
      Zoom = 2f,
      Rotation = (Radian) new DegreeAngle(30)
    };

    var normalized = new ExpressionGenerator(0, 4, 1024, 2.5f, normalized: true)
      .CreateSampler(size, camera);
    Assert.Equal(2.5f / 4f, GetField<float>(normalized, "_scaleX"), 5);
    Assert.Equal(2.5f / 2f, GetField<float>(normalized, "_scaleY"), 5);

    var unnormalized = new ExpressionGenerator(0, 4, 1024, 2.5f, normalized: false)
      .CreateSampler(size, camera);
    Assert.Equal(2.5f, GetField<float>(unnormalized, "_scaleX"), 5);
    Assert.Equal(2.5f, GetField<float>(unnormalized, "_scaleY"), 5);

    foreach (var (width, height) in new[] { (1, 1), (1, 5), (5, 1) }) {
      var degenerateSize = new Size<int>(width, height);
      var degenerateCamera = new PixelCamera(Vector2<float>.Zero, degenerateSize);
      var sampler = new ExpressionGenerator(0, 4, 1024, 2.5f, normalized: true)
        .CreateSampler(degenerateSize, degenerateCamera);
      var expectedX = 2.5f / (width > 1 ? width - 1 : 1);
      var expectedY = 2.5f / (height > 1 ? height - 1 : 1);
      Assert.Equal(expectedX, GetField<float>(sampler, "_scaleX"), 5);
      Assert.Equal(expectedY, GetField<float>(sampler, "_scaleY"), 5);
      for (var y = 0; y < height; y++)
        for (var x = 0; x < width; x++) {
          var channels = sampler.Evaluate(degenerateCamera.ScreenToWorld(new Vector2<int>(x, y)));
          AssertFiniteUnit(channels.R);
          AssertFiniteUnit(channels.G);
          AssertFiniteUnit(channels.B);
          AssertFiniteUnit(channels.A);
        }
    }
  }

  /// <summary>Precomputed world bounds match rotated/zoomed camera corners for degenerate documents.</summary>
  [Fact]
  public void SamplerWorldBoundsCoverCameraCorners() {
    var rescale = 1.5f;
    var cases = new[] {
      (Width: 1, Height: 1),
      (Width: 1, Height: 7),
      (Width: 9, Height: 1),
      (Width: 13, Height: 5)
    };
    foreach (var (width, height) in cases) {
      var size = new Size<int>(width, height);
      var camera = new PixelCamera(new Vector2<float>(3.5f, -2.25f), size) {
        Zoom = 2.75f,
        Rotation = (Radian) new DegreeAngle(37)
      };
      var generator = new ExpressionGenerator(5, 6, 1024, rescale, normalized: false);
      var sampler = generator.CreateSampler(size, camera);

      var corners = new[] {
        new Vector2<int>(0, 0),
        new Vector2<int>(width > 1 ? width - 1 : 0, 0),
        new Vector2<int>(0, height > 1 ? height - 1 : 0),
        new Vector2<int>(width > 1 ? width - 1 : 0, height > 1 ? height - 1 : 0)
      };
      var worlds = corners.Select(camera.ScreenToWorld).ToArray();
      var expectedMinX = worlds.Min(point => point.X) * rescale;
      var expectedMaxX = worlds.Max(point => point.X) * rescale;
      var expectedMinY = worlds.Min(point => point.Y) * rescale;
      var expectedMaxY = worlds.Max(point => point.Y) * rescale;

      var xRange = GetField<ExpressionRange>(sampler, "_xRange");
      var yRange = GetField<ExpressionRange>(sampler, "_yRange");
      Assert.Equal(expectedMinX, xRange.Min, 4);
      Assert.Equal(expectedMaxX, xRange.Max, 4);
      Assert.Equal(expectedMinY, yRange.Min, 4);
      Assert.Equal(expectedMaxY, yRange.Max, 4);

      for (var y = 0; y < height; y++)
        for (var x = 0; x < width; x++) {
          var channels = sampler.Evaluate(camera.ScreenToWorld(new Vector2<int>(x, y)));
          AssertFiniteUnit(channels.R);
          AssertFiniteUnit(channels.G);
          AssertFiniteUnit(channels.B);
          AssertFiniteUnit(channels.A);
        }
    }
  }

  /// <summary>All unary/binary operators avoid NaN and match the direct evaluator after compilation.</summary>
  [Fact]
  public void OperatorsAvoidNaNAndMatchCompiledEvaluation() {
    var edgeValues = new[] {
      float.NaN, float.PositiveInfinity, float.NegativeInfinity,
      float.MaxValue, float.MinValue, 0f, -0f, 1f, -1f, 0.5f, -0.5f,
      20f, -20f, 1e20f, -1e20f, float.Epsilon, -float.Epsilon
    };
    foreach (var operation in Enum.GetValues<UnaryOperation>()) {
      foreach (var value in edgeValues) {
        var result = UnaryGeneratorExpression.Apply(operation, value);
        Assert.True(float.IsFinite(result), $"Unary {operation}({value}) produced {result}.");
        Assert.InRange(result, -1_000_000_000f, 1_000_000_000f);
      }
    }
    foreach (var operation in Enum.GetValues<BinaryOperation>()) {
      foreach (var left in edgeValues)
        foreach (var right in edgeValues) {
          var result = BinaryGeneratorExpression.Apply(operation, left, right);
          Assert.True(float.IsFinite(result), $"Binary {operation}({left}, {right}) produced {result}.");
          Assert.InRange(result, -1_000_000_000f, 1_000_000_000f);
        }
    }

    Assert.Equal(MathF.Cosh(20f), UnaryGeneratorExpression.Apply(UnaryOperation.Cosh, 100f));
    Assert.Equal(MathF.Cosh(20f), UnaryGeneratorExpression.Apply(UnaryOperation.Cosh, -100f));
    Assert.Equal(1_000_000_000f, UnaryGeneratorExpression.Apply(UnaryOperation.Cube, 1e20f));
    Assert.Equal(0f, UnaryGeneratorExpression.Apply(UnaryOperation.Cube, float.NaN));
    Assert.Equal(5f, BinaryGeneratorExpression.Apply(BinaryOperation.Divide, 5f, 0f));
    Assert.Equal(5f, BinaryGeneratorExpression.Apply(BinaryOperation.Divide, 5f, -0f));
    Assert.Equal(-5f, BinaryGeneratorExpression.Apply(BinaryOperation.Divide, 5f, -0.5f));
    Assert.Equal(0f, BinaryGeneratorExpression.Apply(BinaryOperation.Modulo, 5f, 0f));
    Assert.Equal(1f, BinaryGeneratorExpression.Apply(BinaryOperation.Modulo, -5f, 2f));
    Assert.Equal(-1f, BinaryGeneratorExpression.Apply(BinaryOperation.Modulo, 5f, -2f));

    var contextRange = new ExpressionRange(-10f, 10f);
    var coordinates = new Vector2<float>(1.25f, -0.75f);
    var context = new ExpressionContext(coordinates, contextRange, contextRange);
    foreach (var preset in new[] {
      ExpressionWeightPreset.Default, ExpressionWeightPreset.UnaryOnly,
      ExpressionWeightPreset.BinaryOnly, ExpressionWeightPreset.Chaos
    }) {
      foreach (var complexity in new[] { 2, 8, 16 }) {
        foreach (var constantRange in new[] { 1, 1_000_000 }) {
          var set = ExpressionFactory.CreateSet(0, complexity, constantRange, ExpressionWeightPresets.Get(preset));
          var stack = new float[ExpressionGenerator.MaxStackDepth];
          foreach (var (tree, compiled) in new[] {
            (set.R, set.CompiledR), (set.G, set.CompiledG), (set.B, set.CompiledB), (set.A, set.CompiledA)
          }) {
            var recursive = tree.Evaluate(context);
            var compiledValue = compiled.Evaluate(coordinates, stack);
            Assert.Equal(recursive, compiledValue);
            AssertFiniteUnit(tree.GetValueRange(context).Normalize(recursive));
          }
        }
      }
    }
  }

  /// <summary>Range heuristics remain finite and Normalize stays in [0,1] under fuzz inputs.</summary>
  [Fact]
  public void RangeHeuristicsAndNormalizationFuzz() {
    var random = new System.Random(12345);
    var edgeValues = new[] {
      float.NaN, float.PositiveInfinity, float.NegativeInfinity,
      float.MaxValue, float.MinValue, 0f, -0f, 1f, -1f, 1e20f, -1e20f
    };
    float NextValue() => random.Next(4) == 0
      ? edgeValues[random.Next(edgeValues.Length)]
      : random.NextSingle() * 2_000f - 1_000f;

    for (var iteration = 0; iteration < 250; iteration++) {
      var first = new ExpressionRange(NextValue(), NextValue());
      var second = new ExpressionRange(NextValue(), NextValue());
      var candidates = new[] {
        first, second, first.Add(second), first.Subtract(second), first.Negate(),
        first.Abs(), first.Multiply(second), first.MinWith(second), first.MaxWith(second),
        ExpressionRange.Quotient(first, second)
      };
      foreach (var range in candidates) {
        AssertFiniteRange(range);
        for (var sample = 0; sample < 4; sample++) {
          AssertFiniteUnit(range.Normalize(NextValue()));
          AssertFiniteUnit(range.Normalize(float.NaN));
        }
      }
    }

    var reversed = new ExpressionRange(10f, -10f);
    Assert.True(reversed.Min <= reversed.Max);
    AssertFiniteRange(reversed);
  }

  /// <summary>Extreme complexity and constant ranges still produce finite normalized channels.</summary>
  [Fact]
  public void ExtremeSettingsProduceFiniteNormalizedChannels() {
    var size = new Size<int>(7, 5);
    var camera = new PixelCamera(new Vector2<float>(1, -2), size) {
      Zoom = 1.75f,
      Rotation = (Radian) new DegreeAngle(23)
    };
    foreach (var preset in new[] {
      ExpressionWeightPreset.Default, ExpressionWeightPreset.Constants,
      ExpressionWeightPreset.BinaryOnly, ExpressionWeightPreset.Chaos
    }) {
      foreach (var complexity in new[] { 2, 16 }) {
        foreach (var constantRange in new[] { 1, 1_000_000 }) {
          var generator = new ExpressionGenerator(
            42, complexity, constantRange, 3f, normalized: true, ExpressionWeightPresets.Get(preset));
          var sampler = generator.CreateSampler(size, camera);
          for (var y = 0; y < size.Height; y++)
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
  }
}
