using System;
using System.Globalization;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;

/// <summary>
/// Validates enum types used by index-based UI controls. Tabs and enum choice lists derive
/// their values from a zero-based index, so the enum must declare exactly the numeric values
/// <c>0</c> through <c>Count - 1</c> with no manual offsets, gaps, or duplicate aliases.
/// </summary>
internal static class EnumValidation {
  /// <summary>
  /// Returns the enum values ordered by their numeric value (index N holds the value with
  /// numeric value N) after verifying that the enum is non-empty, zero-based, and contiguous.
  /// </summary>
  public static TEnum[] GetContiguousValues<TEnum>(string usage) where TEnum : struct, Enum {
    var declaredValues = Enum.GetValues<TEnum>();
    if (declaredValues.Length == 0)
      throw new InvalidOperationException($"The enum type {typeof(TEnum).Name} used by {usage} is empty.");

    var orderedValues = new TEnum[declaredValues.Length];
    var assignedIndexes = new bool[declaredValues.Length];
    foreach (var value in declaredValues) {
      // Convert through decimal so every integral underlying type (including ulong) is safe
      // to range-check before it is cast to an array index.
      var numericValue = Convert.ToDecimal(value, CultureInfo.InvariantCulture);
      if (numericValue < 0 || numericValue >= declaredValues.Length) {
        throw new InvalidOperationException(
          $"The enum type {typeof(TEnum).Name} used by {usage} must declare contiguous values starting at 0; " +
          $"numeric value {numericValue} is outside the range 0..{declaredValues.Length - 1}. " +
          "Remove manual numeric offsets such as 'a = 10'.");
      }

      var index = (int)numericValue;
      if (assignedIndexes[index]) {
        throw new InvalidOperationException(
          $"The enum type {typeof(TEnum).Name} used by {usage} must declare one distinct value per index; " +
          $"numeric value {index} is declared more than once. Remove duplicate numeric aliases.");
      }

      assignedIndexes[index] = true;
      orderedValues[index] = value;
    }

    return orderedValues;
  }
}
