using System;
using System.Collections.Generic;
using System.Linq;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values;

public record UiChoiceListNodeChoice<T>(T Value, string Display) where T : notnull;

public sealed record UiChoiceListNode<T> : UiValueNodeBase<T> where T : notnull {
  protected override Property Property { get; }
  private readonly IEnumerable<UiChoiceListNodeChoice<T>> Choices;
  public UiChoiceListNode(string name, params IEnumerable<UiChoiceListNodeChoice<T>> choices) : base(name, default!) {
    Choices = choices;
    Property = new StaticListChoiceProperty(name, [.. choices.Select(c => c.Value).Cast<object>()], 0);
    controlCustomizer.AddConfig("ValueDisplays", (control) => {
      foreach(var choice in Choices)
        control.SetValueDisplayName(choice.Value, choice.Display);
    });
  }
}

public static class UiChoiceListNode {
  public static UiChoiceListNode<TEnum> FromEnum<TEnum>(string name, Func<TEnum, string>? nameMapper = null) where TEnum : struct, Enum {
    var values = Enum.GetValues<TEnum>();
    if(values.Length == 0) throw new IndexOutOfRangeException($"The enum type for choice list {name} is empty");
    var validMapper = nameMapper ?? (x => x.ToString());
    var mappedChoices = values.Select(val => new UiChoiceListNodeChoice<TEnum>(val, validMapper(val)));
    return new(name, mappedChoices) { Display = name };
  }

  public static UiChoiceListNode<TValue> FromValues<TValue>(string name, params IEnumerable<TValue> values) where TValue : notnull {
    var enumeratedValues = values.ToArray();
    if(enumeratedValues.Length == 0) throw new IndexOutOfRangeException($"The values for choice list {name} are empty");
    var choices = enumeratedValues.Select((val, idx) => new UiChoiceListNodeChoice<TValue>(val, val.ToString() ?? idx.ToString()));
    return new(name, choices) { Display = name };
  }
}