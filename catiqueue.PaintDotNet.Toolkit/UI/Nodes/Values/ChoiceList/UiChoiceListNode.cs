using System;
using System.Collections.Generic;
using System.Linq;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values;

/// <summary>
/// A dropdown node backed by a Paint.NET <see cref="StaticListChoiceProperty"/>.
/// Choices are materialized at construction time and must contain at least one item,
/// because the first choice provides the default property value.
/// </summary>
public sealed class UiChoiceListNode<T> : UiValueNodeBase<T> where T : notnull {
  /// <summary>The ordered choices available in the dropdown.</summary>
  public IReadOnlyList<UiChoiceListNodeChoice<T>> Choices { get; }

  public UiChoiceListNode(string key, IEnumerable<UiChoiceListNodeChoice<T>> choices, string? displayName = null)
    : this(key, MaterializeChoices(key, choices), displayName) { }

  private UiChoiceListNode(string key, UiChoiceListNodeChoice<T>[] choices, string? displayName)
    : base(key, choices[0].Value, displayName) {
    Choices = choices;
    // Paint.NET stores choices as objects; the first item is selected by default.
    Property = new StaticListChoiceProperty(key, [.. choices.Select(c => (object)c.Value)], 0);
    // Map each underlying value to the display text supplied by the choice record.
    controlCustomizer.AddConfig("ValueDisplays", control => {
      foreach (var choice in choices)
        control.SetValueDisplayName(choice.Value, choice.Display);
    });
  }

  /// <summary>Copies the choice sequence to an array and ensures it is non-empty.</summary>
  private static UiChoiceListNodeChoice<T>[] MaterializeChoices(string key, IEnumerable<UiChoiceListNodeChoice<T>> choices) {
    ArgumentNullException.ThrowIfNull(choices);
    var materialized = choices.ToArray();
    if (materialized.Length == 0)
      throw new ArgumentException($"Choice list '{key}' must contain at least one choice.", nameof(choices));
    return materialized;
  }

  protected override Property Property { get; }
}
