using System;
using System.Collections.Generic;
using catiqueue.PaintDotNet.Toolkit.Math;

namespace catiqueue.PaintDotNet.Toolkit.Examples.PaintDotGenPlugin;

/// <summary>
/// Flattened postfix representation of one expression tree. Evaluation is iterative over a
/// reusable caller-provided stack, avoiding recursive virtual calls per pixel and avoiding
/// per-pixel heap allocations.
/// </summary>
internal sealed class CompiledExpression {
  private readonly ExpressionInstruction[] _instructions;

  /// <summary>The maximum evaluation stack depth required by this expression.</summary>
  public int MaxStack { get; }

  /// <summary>The number of postfix instructions; equal to the source tree's node count.</summary>
  internal int InstructionCount => _instructions.Length;

  private CompiledExpression(ExpressionInstruction[] instructions, int maxStack) {
    _instructions = instructions;
    MaxStack = maxStack;
  }

  /// <summary>Compiles an expression tree into a flat postfix instruction stream.</summary>
  public static CompiledExpression Compile(IGeneratorExpression expression) {
    ArgumentNullException.ThrowIfNull(expression);
    var instructions = new List<ExpressionInstruction>();
    var stackDepth = 0;
    var maxStack = 0;

    void Emit(IGeneratorExpression node) {
      switch (node) {
        case ConstantGeneratorExpression constant:
          instructions.Add(ExpressionInstruction.PushConstant(constant.Value));
          stackDepth++;
          break;
        case ParameterGeneratorExpression parameter:
          instructions.Add(parameter.Axis == ParameterAxis.X
            ? ExpressionInstruction.PushX()
            : ExpressionInstruction.PushY());
          stackDepth++;
          break;
        case UnaryGeneratorExpression unary:
          Emit(unary.Argument);
          instructions.Add(ExpressionInstruction.Unary(unary.Operation));
          break;
        case BinaryGeneratorExpression binary:
          Emit(binary.Left);
          Emit(binary.Right);
          instructions.Add(ExpressionInstruction.Binary(binary.Operation));
          stackDepth--;
          break;
        default:
          throw new InvalidOperationException($"Unsupported expression node '{node.GetType().Name}'.");
      }

      if (stackDepth > maxStack)
        maxStack = stackDepth;
    }

    Emit(expression);
    return new CompiledExpression([.. instructions], maxStack);
  }

  /// <summary>Evaluates the compiled expression at a scaled coordinate using the supplied stack buffer.</summary>
  public float Evaluate(Vector2<float> coordinates, Span<float> stack) {
    if (stack.Length < MaxStack)
      throw new ArgumentException("The supplied evaluation stack is too small.", nameof(stack));

    var stackPointer = 0;
    var instructions = _instructions;
    for (var index = 0; index < instructions.Length; index++) {
      ref readonly var instruction = ref instructions[index];
      switch (instruction.OpCode) {
        case ExpressionOpCode.PushConstant:
          stack[stackPointer++] = instruction.Constant;
          break;
        case ExpressionOpCode.PushX:
          stack[stackPointer++] = coordinates.X;
          break;
        case ExpressionOpCode.PushY:
          stack[stackPointer++] = coordinates.Y;
          break;
        case ExpressionOpCode.Unary:
          stack[stackPointer - 1] = UnaryGeneratorExpression.Apply(instruction.UnaryOperation, stack[stackPointer - 1]);
          break;
        case ExpressionOpCode.Binary: {
          var right = stack[--stackPointer];
          var left = stack[stackPointer - 1];
          stack[stackPointer - 1] = BinaryGeneratorExpression.Apply(instruction.BinaryOperation, left, right);
          break;
        }
        default:
          throw new InvalidOperationException($"Unsupported expression opcode '{instruction.OpCode}'.");
      }
    }

    return stack[0];
  }
}
