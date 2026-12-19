using System;

namespace catiqueue.PaintDotNet.Toolkit.Examples.PaintDotGenPlugin;

/// <summary>
/// Random expression-tree builder. Each channel uses its own seeded <see cref="Random"/>
/// stream, and sibling subtrees draw from that shared stream sequentially, so left and right
/// operands are distinct instead of producing mirrored expressions. Depth decreases on every
/// recursive call and bounds termination, avoiding unbounded recursion. Which leaves and
/// operations appear is controlled by <see cref="ExpressionWeights"/>.
/// </summary>
internal static class ExpressionFactory {
  /// <summary>Creates the four channel expressions with independent derived seeds.</summary>
  public static ExpressionSet CreateSet(int seed, int complexity, int constantRange, ExpressionWeights weights) {
    var r = CreateChannel(unchecked(seed ^ 0x55555555), complexity, constantRange, weights);
    var g = CreateChannel(unchecked(seed ^ 0x33333333), complexity, constantRange, weights);
    var b = CreateChannel(unchecked(seed ^ 0x0F0F0F0F), complexity, constantRange, weights);
    var a = CreateChannel(unchecked(seed ^ 0x00FF00FF), complexity, constantRange, weights);
    return new ExpressionSet(r, g, b, a);
  }

  /// <summary>Builds one channel expression from a deterministic random stream.</summary>
  private static IGeneratorExpression CreateChannel(
      int seed, int complexity, int constantRange, ExpressionWeights weights) {
    var random = new Random(seed);
    return CreateExpression(random, complexity, complexity, constantRange, weights);
  }

  /// <summary>
  /// Builds a leaf or an operation node. The chance of terminating rises as depth approaches
  /// zero, and the root is always an operation when complexity is at least two.
  /// </summary>
  private static IGeneratorExpression CreateExpression(
      Random random, int remainingDepth, int complexity, int constantRange, ExpressionWeights weights) {
    if (remainingDepth <= 1)
      return CreateLeaf(random, constantRange, weights);

    var endChance = complexity <= 1
      ? 1f
      : (complexity - remainingDepth) / (float) (complexity - 1);
    if (random.NextSingle() < endChance)
      return CreateLeaf(random, constantRange, weights);

    var isBinary = ChooseWeighted(random, ExpressionWeightCategory.OperationKind, [
      (false, weights.Unary),
      (true, weights.Binary)
    ]);
    if (isBinary) {
      var operation = ChooseBinaryOperation(random, weights);
      var left = CreateExpression(random, remainingDepth - 1, complexity, constantRange, weights);
      var right = CreateExpression(random, remainingDepth - 1, complexity, constantRange, weights);
      return new BinaryGeneratorExpression(operation, left, right);
    }

    var unaryOperation = ChooseUnaryOperation(random, weights);
    var argument = CreateExpression(random, remainingDepth - 1, complexity, constantRange, weights);
    return new UnaryGeneratorExpression(unaryOperation, argument);
  }

  /// <summary>Creates a constant, coordinate, or named mathematical constant leaf.</summary>
  private static IGeneratorExpression CreateLeaf(Random random, int constantRange, ExpressionWeights weights) {
    var kind = ChooseWeighted(random, ExpressionWeightCategory.Leaf, [
      (LeafKind.Constant, weights.Constant),
      (LeafKind.X, weights.X),
      (LeafKind.Y, weights.Y),
      (LeafKind.Pi, weights.Pi),
      (LeafKind.E, weights.E),
      (LeafKind.Tau, weights.Tau)
    ]);
    return kind switch {
      LeafKind.Constant => new ConstantGeneratorExpression(random.Next(-constantRange, constantRange + 1)),
      LeafKind.X => new ParameterGeneratorExpression(ParameterAxis.X),
      LeafKind.Y => new ParameterGeneratorExpression(ParameterAxis.Y),
      LeafKind.Pi => new ConstantGeneratorExpression(MathF.PI),
      LeafKind.E => new ConstantGeneratorExpression(MathF.E),
      LeafKind.Tau => new ConstantGeneratorExpression(MathF.Tau),
      _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown leaf kind.")
    };
  }

  /// <summary>Selects one unary operation using the channel random stream and unary weights.</summary>
  private static UnaryOperation ChooseUnaryOperation(Random random, ExpressionWeights weights)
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
  private static BinaryOperation ChooseBinaryOperation(Random random, ExpressionWeights weights)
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
      Random random, ExpressionWeightCategory category, ReadOnlySpan<(T Value, float Weight)> options) where T : struct {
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
