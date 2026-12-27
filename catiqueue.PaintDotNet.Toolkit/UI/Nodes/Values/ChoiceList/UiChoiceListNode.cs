using System;
using System.Collections.Generic;
using System.Linq;
using catiqueue.PaintDotNet.Toolkit.UI;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values;

/// <summary>
/// A dropdown node backed by a Paint.NET <see cref="StaticListChoiceProperty"/>.
/// Choices are materialized at construction time and must contain at least one item,
/// because the first choice provides the default property value.
/// </summary>
public sealed class UiChoiceListNode<TValue> : UiValueNodeBase<TValue> where TValue : notnull {
  /// <summary>The ordered choices available in the dropdown.</summary>
  public IReadOnlyList<UiChoiceListNodeChoice<TValue>> Choices { get; }

  /// <summary>Creates a choice list node with its key, ordered choices, and optional display name.</summary>
  public UiChoiceListNode(UiKey key, IEnumerable<UiChoiceListNodeChoice<TValue>> choices, string? displayName = null)
    : this(key, MaterializeChoices(key, choices), displayName, null) { }

  internal UiChoiceListNode(
      UiKey key, IEnumerable<UiChoiceListNodeChoice<TValue>> choices, string? displayName,
      UiControlConfiguration? controlConfiguration)
    : this(key, MaterializeChoices(key, choices), displayName, controlConfiguration) { }

  private UiChoiceListNode(
      UiKey key, UiChoiceListNodeChoice<TValue>[] choices, string? displayName,
      UiControlConfiguration? controlConfiguration)
    : base(key, choices[0].Value, displayName, controlConfiguration) {
    Choices = choices;
    // Paint.NET stores choices as objects; the first item is selected by default.
    Property = new StaticListChoiceProperty(key.Value, [.. choices.Select(c => (object)c.Value)], 0);
    // Map each underlying value to the display text supplied by the choice record.
    controlCustomizer.AddConfig("ValueDisplays", control => {
      foreach (var choice in choices)
        control.SetValueDisplayName(choice.Value, choice.Display);
    });
  }

  /// <summary>Creates a choice list node with a full key string, ordered choices, and optional display name.</summary>
  public UiChoiceListNode(string key, IEnumerable<UiChoiceListNodeChoice<TValue>> choices, string? displayName = null)
    : this(UiKey.Create(key, nameof(key)), choices, displayName) { }

  /// <summary>
  /// Copies the choice sequence to an array, ensures it is non-empty, and validates that
  /// every choice has a non-null value, a non-null/whitespace display label, and distinct
  /// values and labels (using <see cref="EqualityComparer{T}.Default"/> for values and
  /// ordinal comparison for labels).
  /// </summary>
  private static UiChoiceListNodeChoice<TValue>[] MaterializeChoices(UiKey key, IEnumerable<UiChoiceListNodeChoice<TValue>> choices) {
    ArgumentNullException.ThrowIfNull(choices);
    var materialized = choices.ToArray();
    Guard.Argument(materialized.Length > 0, $"Choice list '{key}' must contain at least one choice.", nameof(choices));
    // Paint.NET keys choices by underlying value and display names by value, so duplicates
    // or invalid labels would select ambiguous items or overwrite display text.
    var seenValues = new HashSet<TValue>(EqualityComparer<TValue>.Default);
    var seenDisplays = new HashSet<string>(StringComparer.Ordinal);
    for (var index = 0; index < materialized.Length; index++) {
      var choice = materialized[index];
      Guard.Argument(choice is not null, $"Choice list '{key}' contains a null choice at index {index}.", nameof(choices));
      Guard.Argument(choice!.Value is not null, $"Choice list '{key}' choice at index {index} has a null value.", nameof(choices));
      Guard.Argument(!string.IsNullOrWhiteSpace(choice.Display), $"Choice list '{key}' choice at index {index} has a null or whitespace display label.", nameof(choices));
      Guard.Argument(seenValues.Add(choice.Value!), $"Choice list '{key}' contains duplicate value '{choice.Value}' at index {index}.", nameof(choices));
      Guard.Argument(seenDisplays.Add(choice.Display), $"Choice list '{key}' contains duplicate display label '{choice.Display}' at index {index}.", nameof(choices));
    }
    return materialized;
  }

  /// <inheritdoc />
  public override Property Property { get; }
}
