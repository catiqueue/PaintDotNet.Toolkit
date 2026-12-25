namespace catiqueue.PaintDotNet.Toolkit.Examples.PaintDotGenPlugin;

/// <summary>Opcode for one instruction in a compiled expression bytecode stream.</summary>
internal enum ExpressionOpCode : byte {
  /// <summary>Pushes the instruction's constant operand.</summary>
  PushConstant,

  /// <summary>Pushes the current horizontal coordinate.</summary>
  PushX,

  /// <summary>Pushes the current vertical coordinate.</summary>
  PushY,

  /// <summary>Applies a unary operation to the top stack value.</summary>
  Unary,

  /// <summary>Pops two stack values, applies a binary operation, and pushes the result.</summary>
  Binary
}
