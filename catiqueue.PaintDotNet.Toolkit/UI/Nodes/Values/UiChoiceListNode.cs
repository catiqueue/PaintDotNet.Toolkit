using System;
using System.Collections.Generic;
using System.Linq;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;
using PaintDotNet.IndirectUI;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values;

public record UiChoiceListNodeChoice<T>(T Value, string Display) where T : notnull;
public record UiChoiceListNode<T>(string Name, params IEnumerable<UiChoiceListNodeChoice<T>> Choices) : UiValueNodeBase<T>(Name, default!) where T : notnull {
  public override Func<PropertyCollection, T> PropertyGetter => (props) => (T) (props[Name] as Property<object>)!.Value;
  public override IEnumerable<Property> GetProperties() => [new StaticListChoiceProperty(Name, [.. Choices.Select(c => c.Value).Cast<object>()], 0)];
  public override ControlInfo CreateControl(PropertyCollection props) {
    var control = PropertyControlInfo.CreateFor(props[Name]!);
    foreach(var choice in Choices)
      control.SetValueDisplayName(choice.Value, choice.Display);
    return control;
  }
  internal override ControlInfo OnCustomizeControl(ControlInfo control) {
    control.ControlProperties[ControlInfoPropertyNames.DisplayName]!.Value = Display;
    return base.OnCustomizeControl(control);
  }
}

public static class UiChoiceListNode {
  public static UiChoiceListNode<TEnum> FromEnum<TEnum>(string name, Func<TEnum, string>? nameMapper = null) where TEnum : struct, Enum {
    var values = Enum.GetValues<TEnum>();
    if(values.Length == 0) throw new IndexOutOfRangeException($"The enum type for choice list {name} is empty");
    var validMapper = nameMapper ?? (x => x.ToString());
    var mappedChoices = values.Select(val => new UiChoiceListNodeChoice<TEnum>(val, validMapper(val)));
    return new(name, mappedChoices);
  }

  public static UiChoiceListNode<TValue> FromValues<TValue>(string name, params IEnumerable<TValue> values) where TValue : notnull {
    var enumeratedValues = values.ToArray();
    if(enumeratedValues.Length == 0) throw new IndexOutOfRangeException($"The values for choice list {name} are empty");
    var choices = enumeratedValues.Select((val, idx) => new UiChoiceListNodeChoice<TValue>(val, val.ToString() ?? idx.ToString()));
    return new(name, choices);
  }
}