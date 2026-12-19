using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values;

/// <summary>Factory helpers for building choice lists from enums or raw values.</summary>
public static class UiChoiceListNode {
  /// <summary>
  /// Creates a choice list from all values of an enum. The optional mapper supplies
  /// display text; by default the enum member name is used.
  /// </summary>
  public static UiChoiceListNode<TEnum> FromEnum<TEnum>(
      string key,
      Func<TEnum, string>? nameMapper = null,
      string? displayName = null)
    where TEnum : struct, Enum {
    var values = Enum.GetValues<TEnum>();
    if (values.Length == 0)
      throw new InvalidOperationException($"The enum type {typeof(TEnum).Name} for choice list '{key}' is empty.");
    var map = nameMapper ?? (value => value.ToString());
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
    return new(key, materialized.Select((value, index) =>
      new UiChoiceListNodeChoice<TValue>(value, value.ToString() ?? index.ToString(CultureInfo.InvariantCulture))), displayName);
  }
}
