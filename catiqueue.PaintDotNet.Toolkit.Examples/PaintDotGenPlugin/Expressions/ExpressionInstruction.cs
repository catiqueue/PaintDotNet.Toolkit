namespace catiqueue.PaintDotNet.Toolkit.Examples.PaintDotGenPlugin;

/// <summary>
/// One instruction in a compiled postfix expression stream. The compact 8-byte layout packs
/// the opcode and unary/binary operand into bytes beside the float constant, keeping generated
/// streams cache-friendly during per-pixel evaluation. Only the operand matching the opcode is
/// meaningful.
/// </summary>
internal readonly struct ExpressionInstruction {
  private readonly ExpressionOpCode _opCode;
  private readonly byte _operation;
  private readonly float _constant;

  private ExpressionInstruction(ExpressionOpCode opCode, byte operation, float constant) {
    _opCode = opCode;
    _operation = operation;
    _constant = constant;
  }

  /// <summary>The opcode selecting how this instruction is evaluated.</summary>
  public ExpressionOpCode OpCode => _opCode;

  /// <summary>The constant pushed by a <see cref="ExpressionOpCode.PushConstant"/> instruction.</summary>
  public float Constant => _constant;

  /// <summary>The unary operation applied by an <see cref="ExpressionOpCode.Unary"/> instruction.</summary>
  public UnaryOperation UnaryOperation => (UnaryOperation) _operation;

  /// <summary>The binary operation applied by an <see cref="ExpressionOpCode.Binary"/> instruction.</summary>
  public BinaryOperation BinaryOperation => (BinaryOperation) _operation;

  /// <summary>Creates a constant push instruction.</summary>
  public static ExpressionInstruction PushConstant(float value)
    => new(ExpressionOpCode.PushConstant, 0, value);

  /// <summary>Creates a horizontal-coordinate push instruction.</summary>
  public static ExpressionInstruction PushX()
    => new(ExpressionOpCode.PushX, 0, 0f);

  /// <summary>Creates a vertical-coordinate push instruction.</summary>
  public static ExpressionInstruction PushY()
    => new(ExpressionOpCode.PushY, 0, 0f);

  /// <summary>Creates a unary operation instruction.</summary>
  public static ExpressionInstruction Unary(UnaryOperation operation)
    => new(ExpressionOpCode.Unary, (byte) operation, 0f);

  /// <summary>Creates a binary operation instruction.</summary>
  public static ExpressionInstruction Binary(BinaryOperation operation)
    => new(ExpressionOpCode.Binary, (byte) operation, 0f);
}
