namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values;

/// <summary>
/// One selectable option in a choice list: the underlying typed value plus the text
/// shown to the user in the dropdown.
/// </summary>
public sealed record UiChoiceListNodeChoice<TValue>(TValue Value, string Display) where TValue : notnull;
