using System;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Tabs;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values;
using Xunit;

namespace catiqueue.PaintDotNet.Toolkit.Tests.UI;

/// <summary>Tests for choice-list validation and enum contiguity requirements.</summary>
public sealed class ChoiceListAndEnumTests {
  private enum EmptyEnum { }

  private enum OffsetEnum {
    First = 10,
    Second = 11
  }

  private enum GapEnum {
    First = 0,
    Second = 2
  }

  private enum AliasEnum {
    First = 0,
    Alias = 0,
    Second = 1
  }

  private enum GoodEnum {
    First,
    Second
  }

  private sealed record TestValue(int Id);

  private sealed class NullToString {
    public override string? ToString() => null;
  }

  private sealed class EmptyToString {
    public override string ToString() => "";
  }

  private sealed class WhitespaceToString {
    public override string ToString() => "  ";
  }

  private sealed record SameLabel(int Id) {
    public override string ToString() => "Same";
  }

  private static UiChoiceListNode<T> Make<T>(string key, params UiChoiceListNodeChoice<T>[] choices) where T : notnull
    => new(key, choices);

  /// <summary>Explicit choice lists preserve order and reject invalid elements, labels, and duplicates.</summary>
  [Fact]
  public void ExplicitChoicesValidateContents() {
    var valid = Make<string>("Root.Valid",
      new UiChoiceListNodeChoice<string>("a", "Alpha"),
      new UiChoiceListNodeChoice<string>("b", "Beta"));
    Assert.Equal(2, valid.Choices.Count);
    Assert.Equal("a", valid.Choices[0].Value);
    Assert.Equal("Alpha", valid.Choices[0].Display);
    Assert.Equal("a", valid.Default);

    var cased = Make<string>("Root.Cased",
      new UiChoiceListNodeChoice<string>("a", "alpha"),
      new UiChoiceListNodeChoice<string>("b", "Alpha"));
    Assert.Equal(2, cased.Choices.Count);

    Assert.ThrowsAny<ArgumentException>(() => Make<string>("Root.NullSeq", null!));
    Assert.ThrowsAny<ArgumentException>(() => Make<string>("Root.NullElement",
      new UiChoiceListNodeChoice<string>("a", "Alpha"), null!));
    Assert.ThrowsAny<ArgumentException>(() => Make<string>("Root.NullValue",
      new UiChoiceListNodeChoice<string>(null!, "Alpha")));
    Assert.ThrowsAny<ArgumentException>(() => Make<string>("Root.NullDisplay",
      new UiChoiceListNodeChoice<string>("a", null!)));
    Assert.ThrowsAny<ArgumentException>(() => Make<string>("Root.EmptyDisplay",
      new UiChoiceListNodeChoice<string>("a", "")));
    Assert.ThrowsAny<ArgumentException>(() => Make<string>("Root.WhitespaceDisplay",
      new UiChoiceListNodeChoice<string>("a", "   ")));
    Assert.ThrowsAny<ArgumentException>(() => Make<string>("Root.DupValue",
      new UiChoiceListNodeChoice<string>("a", "Alpha"),
      new UiChoiceListNodeChoice<string>("a", "Beta")));
    Assert.ThrowsAny<ArgumentException>(() => Make<int>("Root.DupInt",
      new UiChoiceListNodeChoice<int>(5, "Five"),
      new UiChoiceListNodeChoice<int>(5, "Also five")));
    Assert.ThrowsAny<ArgumentException>(() => Make<TestValue>("Root.DupObject",
      new UiChoiceListNodeChoice<TestValue>(new TestValue(1), "One"),
      new UiChoiceListNodeChoice<TestValue>(new TestValue(1), "Two")));
    Assert.ThrowsAny<ArgumentException>(() => Make<string>("Root.DupDisplay",
      new UiChoiceListNodeChoice<string>("a", "Same"),
      new UiChoiceListNodeChoice<string>("b", "Same")));

    var caseValues = Make<string>("Root.CaseValue",
      new UiChoiceListNodeChoice<string>("a", "Alpha"),
      new UiChoiceListNodeChoice<string>("A", "Beta"));
    Assert.Equal(2, caseValues.Choices.Count);
  }

  /// <summary>Enum choice lists require non-empty contiguous zero-based values and valid labels.</summary>
  [Fact]
  public void EnumChoiceListsRequireContiguousEnumsAndValidLabels() {
    var exEmpty = Assert.Throws<InvalidOperationException>(() => UiChoiceListNode.FromEnum<EmptyEnum>("Root.Empty"));
    Assert.Contains("empty", exEmpty.Message, StringComparison.OrdinalIgnoreCase);

    var exOffset = Assert.Throws<InvalidOperationException>(() => UiChoiceListNode.FromEnum<OffsetEnum>("Root.Offset"));
    Assert.Contains("contiguous", exOffset.Message, StringComparison.OrdinalIgnoreCase);
    Assert.Contains("10", exOffset.Message, StringComparison.Ordinal);

    var exGap = Assert.Throws<InvalidOperationException>(() => UiChoiceListNode.FromEnum<GapEnum>("Root.Gap"));
    Assert.Contains("outside the range", exGap.Message, StringComparison.OrdinalIgnoreCase);

    var exAlias = Assert.Throws<InvalidOperationException>(() => UiChoiceListNode.FromEnum<AliasEnum>("Root.Alias"));
    Assert.Contains("declared more than once", exAlias.Message, StringComparison.OrdinalIgnoreCase);

    var valid = UiChoiceListNode.FromEnum<GoodEnum>("Root.Valid");
    Assert.Equal(2, valid.Choices.Count);
    Assert.Equal(GoodEnum.First, valid.Choices[0].Value);
    Assert.Equal("First", valid.Choices[0].Display);
    var mapped = UiChoiceListNode.FromEnum<GoodEnum>("Root.Mapped", value => value == GoodEnum.First ? "One" : "Two");
    Assert.Equal("Two", mapped.Choices[1].Display);

    Assert.ThrowsAny<ArgumentException>(() => UiChoiceListNode.FromEnum<GoodEnum>("Root.NullMap", _ => null!));
    Assert.ThrowsAny<ArgumentException>(() => UiChoiceListNode.FromEnum<GoodEnum>("Root.EmptyMap", _ => ""));
    Assert.ThrowsAny<ArgumentException>(() => UiChoiceListNode.FromEnum<GoodEnum>("Root.WhitespaceMap", _ => "  "));
    Assert.ThrowsAny<ArgumentException>(() => UiChoiceListNode.FromEnum<GoodEnum>("Root.DupMap", _ => "Same"));

    Assert.Throws<InvalidOperationException>(() => new UiPageNode<EmptyEnum>("Root.Pages",
      new UiTabPageNode("Root.Pages.0")));
    Assert.Throws<InvalidOperationException>(() => new UiPageNode<OffsetEnum>("Root.Pages",
      new UiTabPageNode("Root.Pages.0"), new UiTabPageNode("Root.Pages.1")));
    var mismatch = Assert.Throws<InvalidOperationException>(() => new UiPageNode<GoodEnum>("Root.Pages",
      new UiTabPageNode("Root.Pages.0")));
    Assert.Contains("Each enum value must have exactly one tab", mismatch.Message, StringComparison.Ordinal);
  }

  /// <summary>Value-based choice lists reject null/empty sequences and invalid labels.</summary>
  [Fact]
  public void ValueChoiceListsValidateContents() {
    var fromInts = UiChoiceListNode.FromValues("Root.Ints", new[] { 10, 20 });
    Assert.Equal(2, fromInts.Choices.Count);
    Assert.Equal("10", fromInts.Choices[0].Display);

    Assert.ThrowsAny<ArgumentException>(() => UiChoiceListNode.FromValues<string>("Root.NullSeq", null!));
    Assert.ThrowsAny<ArgumentException>(() => UiChoiceListNode.FromValues<string>("Root.Empty", Array.Empty<string>()));
    Assert.ThrowsAny<ArgumentException>(() => UiChoiceListNode.FromValues<string>("Root.NullItem", new string[] { "ok", null! }));
    Assert.ThrowsAny<ArgumentException>(() => UiChoiceListNode.FromValues<object>("Root.NullObject", new object[] { new(), null! }));
    Assert.ThrowsAny<ArgumentException>(() => UiChoiceListNode.FromValues("Root.Dup", new[] { "a", "a" }));
    Assert.ThrowsAny<ArgumentException>(() => UiChoiceListNode.FromValues("Root.DupLabel", new[] { new SameLabel(1), new SameLabel(2) }));

    var nullToString = UiChoiceListNode.FromValues("Root.NullToString", new[] { new NullToString(), new NullToString() });
    Assert.Equal("0", nullToString.Choices[0].Display);
    Assert.Equal("1", nullToString.Choices[1].Display);
    Assert.ThrowsAny<ArgumentException>(() => UiChoiceListNode.FromValues("Root.EmptyToString", new[] { new EmptyToString() }));
    Assert.ThrowsAny<ArgumentException>(() => UiChoiceListNode.FromValues("Root.WhitespaceToString", new[] { new WhitespaceToString() }));
  }
}
