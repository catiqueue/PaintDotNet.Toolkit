namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values;

/// <summary>Factory helpers for choice-list entries with inferred value types.</summary>
public static class UiChoiceListNodeChoice {
  /// <summary>Creates a choice with an inferred value type and explicit display text.</summary>
  public static UiChoiceListNodeChoice<TValue> Create<TValue>(TValue value, string display)
    where TValue : notnull
    => new(value, display);
}
