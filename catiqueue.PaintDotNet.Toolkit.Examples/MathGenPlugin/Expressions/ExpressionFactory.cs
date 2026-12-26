using System;
using catiqueue.PaintDotNet.Toolkit.Examples.Randomness;

namespace catiqueue.PaintDotNet.Toolkit.Examples.MathGenPlugin;

/// <summary>
/// Deterministic expression-tree builder. Each channel uses its own seeded
/// <see cref="DeterministicRandom"/> stream for tree structure and a separate stream seeded from
/// the constant seed for random constants, so generation is reproducible across .NET versions and
/// sibling subtrees draw sequentially, making left and right operands distinct instead of
/// mirrored expressions. Constants are generated in the maximum
/// <see cref="ExpressionGenerator.ConstantRange"/> and scaled to the selected range so changing
/// the range scales values rather than re-rolling them. Depth decreases on every recursive call,
/// and each channel also has a hard node budget
/// (<see cref="ExpressionGenerator.MaxNodesPerChannel"/>) so generation and compiled evaluation
/// cost stay bounded even at maximum complexity. Which leaves and operations appear is controlled
/// by <see cref="ExpressionWeights"/>.
/// </summary>
internal static class ExpressionFactory {
  /// <summary>Creates the four channel expressions with independent derived seeds.</summary>
  public static ExpressionSet CreateSet(
      int seed, int constantSeed, int complexity, int constantRange, ExpressionWeights weights) {
    var r = CreateChannel(unchecked(seed ^ 0x55555555), unchecked(constantSeed ^ (int) 0xA5A5A5A5), complexity, constantRange, weights);
    var g = CreateChannel(unchecked(seed ^ 0x33333333), unchecked(constantSeed ^ 0x5A5A5A5A), complexity, constantRange, weights);
    var b = CreateChannel(unchecked(seed ^ 0x0F0F0F0F), unchecked(constantSeed ^ 0x3C3C3C3C), complexity, constantRange, weights);
    var a = CreateChannel(unchecked(seed ^ 0x00FF00FF), unchecked(constantSeed ^ (int) 0xC3C3C3C3), complexity, constantRange, weights);
    return new ExpressionSet(r, g, b, a);
  }

  /// <summary>Builds one channel expression from deterministic random streams and node budget.</summary>
  private static IGeneratorExpression CreateChannel(
      int seed, int constantSeed, int complexity, int constantRange, ExpressionWeights weights) {
    var random = new DeterministicRandom(seed);
    var constantRandom = new DeterministicRandom(constantSeed);
    var nodeCount = 0;
    return CreateExpression(
      random,
      constantRandom,
      complexity,
      complexity,
      constantRange,
      weights,
      ExpressionGenerator.MaxNodesPerChannel,
      ref nodeCount);
  }

  /// <summary>
  /// Builds a leaf or an operation node. The chance of terminating rises as depth approaches
  /// zero, the root is always an operation when complexity is at least two, and the node limit
  /// reserves at least one node for each binary operand before selecting a binary operation.
  /// </summary>
  private static IGeneratorExpression CreateExpression(
      DeterministicRandom random,
      DeterministicRandom constantRandom,
      int remainingDepth,
      int complexity,
      int constantRange,
      ExpressionWeights weights,
      int nodeLimit,
      ref int nodeCount) {
    var remainingNodes = nodeLimit - nodeCount;
    if (remainingDepth <= 1 || remainingNodes <= 1)
      return CreateLeaf(random, constantRandom, constantRange, weights, ref nodeCount);

    var endChance = complexity <= 1
      ? 1f
      : (complexity - remainingDepth) / (float) (complexity - 1);
    if (random.NextSingle() < endChance)
      return CreateLeaf(random, constantRandom, constantRange, weights, ref nodeCount);

    bool isBinary;
    if (remainingNodes < 3) {
      // A binary node plus two leaves needs three nodes; keep the budget honest by either
      // emitting a unary node when enabled or terminating the branch.
      if (weights.Unary <= 0f)
        return CreateLeaf(random, constantRandom, constantRange, weights, ref nodeCount);
      isBinary = false;
    } else {
      isBinary = ChooseWeighted(random, ExpressionWeightCategory.OperationKind, [
        (false, weights.Unary),
        (true, weights.Binary)
      ]);
    }

    if (isBinary) {
      var operation = ChooseBinaryOperation(random, weights);
      nodeCount++; // Reserve the operation node before building its operands.
      // Reserve one node for the right operand so the left subtree cannot consume the budget.
      var left = CreateExpression(
        random, constantRandom, remainingDepth - 1, complexity, constantRange, weights, nodeLimit - 1, ref nodeCount);
      var right = CreateExpression(
        random, constantRandom, remainingDepth - 1, complexity, constantRange, weights, nodeLimit, ref nodeCount);
      return new BinaryGeneratorExpression(operation, left, right);
    }

    var unaryOperation = ChooseUnaryOperation(random, weights);
    nodeCount++; // Reserve the operation node before building its argument.
    var argument = CreateExpression(
      random, constantRandom, remainingDepth - 1, complexity, constantRange, weights, nodeLimit, ref nodeCount);
    return new UnaryGeneratorExpression(unaryOperation, argument);
  }

  /// <summary>Creates a constant, coordinate, or named mathematical constant leaf.</summary>
  private static IGeneratorExpression CreateLeaf(
      DeterministicRandom random,
      DeterministicRandom constantRandom,
      int constantRange,
      ExpressionWeights weights,
      ref int nodeCount) {
    nodeCount++;
    var kind = ChooseWeighted(random, ExpressionWeightCategory.Leaf, [
      (LeafKind.Constant, weights.Constant),
      (LeafKind.X, weights.X),
      (LeafKind.Y, weights.Y),
      (LeafKind.Pi, weights.Pi),
      (LeafKind.E, weights.E),
      (LeafKind.Tau, weights.Tau)
    ]);
    return kind switch {
      LeafKind.Constant => new ConstantGeneratorExpression(CreateConstant(constantRandom, constantRange)),
      LeafKind.X => new ParameterGeneratorExpression(ParameterAxis.X),
      LeafKind.Y => new ParameterGeneratorExpression(ParameterAxis.Y),
      LeafKind.Pi => new ConstantGeneratorExpression(MathF.PI),
      LeafKind.E => new ConstantGeneratorExpression(MathF.E),
      LeafKind.Tau => new ConstantGeneratorExpression(MathF.Tau),
      _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown leaf kind.")
    };
  }

  /// <summary>
  /// Draws a random constant in the maximum constant range and scales it down to the selected
  /// range, so changing the range scales the constant instead of re-rolling it.
  /// </summary>
  private static float CreateConstant(DeterministicRandom constantRandom, int constantRange) {
    var maxRange = ExpressionGenerator.ConstantRange.Max;
    var sample = constantRandom.Next(-maxRange, maxRange + 1);
    return sample * ((float) constantRange / maxRange);
  }

  /// <summary>Selects one unary operation using the channel random stream and unary weights.</summary>
  private static UnaryOperation ChooseUnaryOperation(DeterministicRandom random, ExpressionWeights weights)
    => ChooseWeighted(random, ExpressionWeightCategory.Unary, [
      (UnaryOperation.Negate, weights.Negate),
      (UnaryOperation.Abs, weights.Abs),
      (UnaryOperation.Sqrt, weights.Sqrt),
      (UnaryOperation.Exp, weights.Exp),
      (UnaryOperation.Log, weights.Log),
      (UnaryOperation.Sin, weights.Sin),
      (UnaryOperation.Cos, weights.Cos),
      (UnaryOperation.Tan, weights.Tan),
      (UnaryOperation.Sinh, weights.Sinh),
      (UnaryOperation.Cosh, weights.Cosh),
      (UnaryOperation.Tanh, weights.Tanh),
      (UnaryOperation.Asin, weights.Asin),
      (UnaryOperation.Acos, weights.Acos),
      (UnaryOperation.Atan, weights.Atan),
      (UnaryOperation.Fract, weights.Fract),
      (UnaryOperation.Floor, weights.Floor),
      (UnaryOperation.Ceiling, weights.Ceiling),
      (UnaryOperation.Sign, weights.Sign),
      (UnaryOperation.Square, weights.Square),
      (UnaryOperation.Cube, weights.Cube)
    ]);

  /// <summary>Selects one binary operation using the channel random stream and binary weights.</summary>
  private static BinaryOperation ChooseBinaryOperation(DeterministicRandom random, ExpressionWeights weights)
    => ChooseWeighted(random, ExpressionWeightCategory.Binary, [
      (BinaryOperation.Add, weights.Add),
      (BinaryOperation.Subtract, weights.Subtract),
      (BinaryOperation.Multiply, weights.Multiply),
      (BinaryOperation.Divide, weights.Divide),
      (BinaryOperation.Min, weights.Min),
      (BinaryOperation.Max, weights.Max),
      (BinaryOperation.Atan2, weights.Atan2),
      (BinaryOperation.Hypot, weights.Hypot),
      (BinaryOperation.Average, weights.Average),
      (BinaryOperation.Modulo, weights.Modulo)
    ]);

  /// <summary>
  /// Picks one option in proportion to its weight using a single random draw. Weights are
  /// validated when the generator is constructed; the total check here is a defensive guard.
  /// </summary>
  private static T ChooseWeighted<T>(
      DeterministicRandom random, ExpressionWeightCategory category, ReadOnlySpan<(T Value, float Weight)> options) where T : struct {
    var total = 0f;
    foreach (var option in options)
      total += option.Weight;
    if (!(total > 0f) || !float.IsFinite(total))
      throw new InvalidOperationException(
        $"Expression weights for '{category}' must have a positive finite total.");

    var pick = random.NextSingle() * total;
    var fallback = options[0].Value;
    foreach (var option in options) {
      if (option.Weight <= 0f)
        continue;
      fallback = option.Value;
      if (pick < option.Weight)
        return option.Value;
      pick -= option.Weight;
    }
    return fallback;
  }
}
