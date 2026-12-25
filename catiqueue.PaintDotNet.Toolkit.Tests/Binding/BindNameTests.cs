using System;
using System.Collections.Generic;
using catiqueue.PaintDotNet.Toolkit.Binding;
using Xunit;

namespace catiqueue.PaintDotNet.Toolkit.Tests.Binding;

/// <summary>Tests the public validated BindName type and its ordinal identity semantics.</summary>
public sealed class BindNameTests {
  /// <summary>BindName requires non-whitespace text and compares ordinally by value.</summary>
  [Fact]
  public void BindNameValidatesAndComparesOrdinally() {
    var name = new BindName("Root.Number");
    Assert.Equal("Root.Number", name.Value);
    Assert.Equal("Root.Number", name.ToString());
    Assert.Equal(name, new BindName("Root.Number"));
    Assert.True(name == new BindName("Root.Number"));
    Assert.False(name != new BindName("Root.Number"));
    Assert.Equal(name.GetHashCode(), new BindName("Root.Number").GetHashCode());
    Assert.NotEqual(name, new BindName("root.number"));
    Assert.Single(new HashSet<BindName> { name, new BindName("Root.Number") });

    // Dots and punctuation are allowed: bind names are diagnostics, not UI node keys.
    Assert.Equal("A, B -> Int32", new BindName("A, B -> Int32").Value);

    Assert.Throws<ArgumentException>(() => new BindName(null!));
    Assert.Throws<ArgumentException>(() => new BindName(""));
    Assert.Throws<ArgumentException>(() => new BindName("   "));
  }

  /// <summary>Getter sources default to the stable "value" diagnostic name.</summary>
  [Fact]
  public void GetterSourceUsesDefaultName() {
    var source = BindSource.From(() => 42);
    Assert.Equal("value", source.BindSource.Name.Value);
    Assert.Equal(new BindName("value"), source.BindSource.Name);
  }
}
