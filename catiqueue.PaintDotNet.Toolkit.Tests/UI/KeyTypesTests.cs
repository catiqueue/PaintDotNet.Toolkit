using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using catiqueue.PaintDotNet.Toolkit.Binding;
using catiqueue.PaintDotNet.Toolkit.Math;
using catiqueue.PaintDotNet.Toolkit.Plugins;
using catiqueue.PaintDotNet.Toolkit.UI;
using catiqueue.PaintDotNet.Toolkit.UI.Builders;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values;
using PaintDotNet.PropertySystem;
using Xunit;

namespace catiqueue.PaintDotNet.Toolkit.Tests.UI;

/// <summary>Tests the public validated UI key types, builder key boundaries, and compatibility.</summary>
public sealed class KeyTypesTests {
  private enum TestTabs {
    First,
    Second
  }

  /// <summary>UiKey validates full dot-separated keys and compares ordinally by value.</summary>
  [Fact]
  public void UiKeyValidatesAndComparesOrdinally() {
    Assert.Equal("Root", UiKey.Root.Value);
    Assert.Equal("Root", UiKey.Root.ToString());
    var key = new UiKey("Root.Group.Child");
    Assert.Equal("Root.Group.Child", key.Value);
    Assert.Equal("Root.Group.Child", key.ToString());
    Assert.Equal(key, new UiKey("Root.Group.Child"));
    Assert.True(key == new UiKey("Root.Group.Child"));
    Assert.False(key != new UiKey("Root.Group.Child"));
    Assert.Equal(key.GetHashCode(), new UiKey("Root.Group.Child").GetHashCode());
    Assert.NotEqual(key, new UiKey("root.group.child"));
    Assert.Single(new HashSet<UiKey> { key, new UiKey("Root.Group.Child") });

    Assert.Throws<ArgumentException>(() => new UiKey(null!));
    Assert.Throws<ArgumentException>(() => new UiKey(""));
    Assert.Throws<ArgumentException>(() => new UiKey("   "));
    Assert.Throws<ArgumentException>(() => new UiKey(".Root"));
    Assert.Throws<ArgumentException>(() => new UiKey("Root."));
    Assert.Throws<ArgumentException>(() => new UiKey("Root..Child"));
    Assert.Throws<ArgumentException>(() => new UiKey("Root. .Child"));
  }

  /// <summary>UiLocalKey rejects dots and whitespace and compares ordinally by value.</summary>
  [Fact]
  public void UiLocalKeyValidatesAndComparesOrdinally() {
    Assert.Equal("Root", UiLocalKey.Root.Value);
    Assert.Equal("Root", UiLocalKey.Root.ToString());
    var key = new UiLocalKey("Seed");
    Assert.Equal("Seed", key.Value);
    Assert.Equal("Seed", key.ToString());
    Assert.Equal(key, new UiLocalKey("Seed"));
    Assert.True(key == new UiLocalKey("Seed"));
    Assert.False(key != new UiLocalKey("Seed"));
    Assert.Equal(key.GetHashCode(), new UiLocalKey("Seed").GetHashCode());
    Assert.NotEqual(key, new UiLocalKey("seed"));
    Assert.Single(new HashSet<UiLocalKey> { key, new UiLocalKey("Seed") });

    Assert.Throws<ArgumentException>(() => new UiLocalKey(null!));
    Assert.Throws<ArgumentException>(() => new UiLocalKey(""));
    Assert.Throws<ArgumentException>(() => new UiLocalKey("   "));
    Assert.Throws<ArgumentException>(() => new UiLocalKey("Bad.Key"));
    Assert.Throws<ArgumentException>(() => new UiLocalKey(".Root"));
    Assert.Throws<ArgumentException>(() => new UiLocalKey("Root."));
  }

  /// <summary>Key and bind-name types are distinct and expose no implicit string conversions.</summary>
  [Fact]
  public void PublicKeyAndNameTypesHaveNoImplicitConversions() {
    var types = new[] { typeof(UiKey), typeof(UiLocalKey), typeof(BindName) };
    foreach (var type in types) {
      Assert.True(type.IsSealed);
      Assert.Null(type.GetMethod("op_Implicit", BindingFlags.Public | BindingFlags.Static));
      Assert.NotNull(type.GetMethod("op_Equality", BindingFlags.Public | BindingFlags.Static));
      Assert.NotNull(type.GetMethod("op_Inequality", BindingFlags.Public | BindingFlags.Static));
      Assert.Equal(typeof(string), type.GetProperty("Value")?.PropertyType);
    }
    Assert.False(typeof(UiKey).IsAssignableFrom(typeof(UiLocalKey)));
    Assert.False(typeof(UiLocalKey).IsAssignableFrom(typeof(UiKey)));
    Assert.False(typeof(UiKey).IsAssignableFrom(typeof(BindName)));
    Assert.False(typeof(UiLocalKey).IsAssignableFrom(typeof(BindName)));
  }

  /// <summary>Parameterless roots keep the default Root key and explicit local keys become property names.</summary>
  [Fact]
  public void DefaultRootsAndPropertyNamesUseValidatedKeys() {
    Assert.Equal("Root", new UiBuilder().Panel().Key.Value);
    Assert.Equal("Root", new UiBuilder().Tabset<TestTabs>().Key.Value);
    Assert.Equal("Root", new UiBuilder().ToolSelect<int>().Key.Value);

    var ui = new UiBuilder();
    var root = ui.Panel(new UiLocalKey("CustomRoot"));
    var value = root.Int(new UiLocalKey("Value"), 3, new InclusiveRange<int>(0, 10));
    var compiled = new CompiledUi(ui.Build());
    Assert.Equal(["CustomRoot.Value"], compiled.PropertyNames);
    Assert.Equal("CustomRoot.Value", value.Key.Value);
    var props = compiled.CreatePropertyCollection();
    Assert.IsType<Int32Property>(props["CustomRoot.Value"]);
    Assert.Equal(3, value.BindSource.Get(props));
  }

  /// <summary>Explicit local-key overloads reject null instead of falling back to implicit keys.</summary>
  [Fact]
  public void ExplicitLocalKeyOverloadsRejectNull() {
    Assert.Throws<ArgumentNullException>(() => new UiBuilder().Panel(null!));
    Assert.Throws<ArgumentNullException>(() => new UiBuilder().Tabset<TestTabs>(null!));
    Assert.Throws<ArgumentNullException>(() => new UiBuilder().ToolSelect<int>(null!));

    var root = new UiBuilder().Panel();
    Assert.Throws<ArgumentNullException>(() => root.Int((UiLocalKey) null!, 0, 0, 1));
    Assert.Throws<ArgumentNullException>(() => root.Checkbox((UiLocalKey) null!, true));
    Assert.Throws<ArgumentNullException>(() => root.Tabset<TestTabs>((UiLocalKey) null!));
    Assert.Throws<ArgumentNullException>(() => root.ToolSelect<int>((UiLocalKey) null!));

    var tabs = new UiBuilder().Tabset<TestTabs>();
    Assert.Throws<ArgumentNullException>(() => tabs.Page((UiLocalKey) null!));

    var tools = new UiBuilder().ToolSelect<int>();
    Assert.Throws<ArgumentNullException>(() => tools.Tool((UiLocalKey) null!));
    Assert.Throws<ArgumentNullException>(() => tools.ConstantTool((UiLocalKey) null!, 1));
  }
}
