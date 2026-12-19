using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values;

public sealed record UiChoiceListNodeChoice<T>(T Value, string Display) where T : notnull;

public sealed class UiChoiceListNode<T> : UiValueNodeBase<T> where T : notnull {
  public IReadOnlyList<UiChoiceListNodeChoice<T>> Choices { get; }

  public UiChoiceListNode(string key, IEnumerable<UiChoiceListNodeChoice<T>> choices, string? displayName = null)
    : this(key, MaterializeChoices(key, choices), displayName) { }

  private UiChoiceListNode(string key, UiChoiceListNodeChoice<T>[] choices, string? displayName)
    : base(key, choices[0].Value, displayName) {
    Choices = choices;
    Property = new StaticListChoiceProperty(key, [.. choices.Select(c => (object)c.Value)], 0);
    controlCustomizer.AddConfig("ValueDisplays", control => {
      foreach (var choice in choices)
        control.SetValueDisplayName(choice.Value, choice.Display);
    });
  }

  private static UiChoiceListNodeChoice<T>[] MaterializeChoices(string key, IEnumerable<UiChoiceListNodeChoice<T>> choices) {
    ArgumentNullException.ThrowIfNull(choices);
    var materialized = choices.ToArray();
    if (materialized.Length == 0)
      throw new ArgumentException($"Choice list '{key}' must contain at least one choice.", nameof(choices));
    return materialized;
  }

  protected override Property Property { get; }
}

public static class UiChoiceListNode {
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
