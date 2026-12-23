using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values;

/// <summary>Factory helpers for building choice lists from enums or raw values.</summary>
public static class UiChoiceListNode {
  /// <summary>
  /// Creates a choice list from all values of an enum. The enum must be non-empty and use
  /// contiguous numeric values starting at 0 so choice indexes match enum values. The
  /// optional mapper supplies display text; by default the enum member name is used.
  /// </summary>
  public static UiChoiceListNode<TEnum> FromEnum<TEnum>(
      string key,
      Func<TEnum, string>? nameMapper = null,
      string? displayName = null)
    where TEnum : struct, Enum {
    var values = EnumValidation.GetContiguousValues<TEnum>($"choice list '{key}'");
    var map = nameMapper ?? (value => value.ToString());
    // The node constructor validates mapped labels (non-null/whitespace and distinct) and
    // rejects duplicate enum values through the generated choices.
    return new(key, values.Select(value => new UiChoiceListNodeChoice<TEnum>(value, map(value))), displayName);
  }

  /// <summary>
  /// Creates a choice list from arbitrary values. Display text comes from ToString(),
  /// falling back to the item index if ToString returns null.
  /// </summary>
  public static UiChoiceListNode<TValue> FromValues<TValue>(
      string key,
      IEnumerable<TValue> values,
      string? displayName = null)
    where TValue : notnull {
    ArgumentNullException.ThrowIfNull(values);
    var materialized = values.ToArray();
    if (materialized.Length == 0)
      throw new ArgumentException($"The values for choice list '{key}' are empty.", nameof(values));
    // Reject null items before ToString() so malformed input fails with a descriptive error
    // instead of a NullReferenceException; the node constructor validates the resulting
    // display labels and duplicate values.
    for (var index = 0; index < materialized.Length; index++) {
      if (materialized[index] is null)
        throw new ArgumentException($"Choice list '{key}' contains a null value at index {index}.", nameof(values));
    }
    return new(key, materialized.Select((value, index) =>
      new UiChoiceListNodeChoice<TValue>(value, value.ToString() ?? index.ToString(CultureInfo.InvariantCulture))), displayName);
  }
}
