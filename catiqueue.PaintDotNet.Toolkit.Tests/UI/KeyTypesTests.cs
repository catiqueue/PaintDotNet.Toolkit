using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using catiqueue.PaintDotNet.Toolkit.Binding;
using catiqueue.PaintDotNet.Toolkit.Math;
using catiqueue.PaintDotNet.Toolkit.Plugins;
using catiqueue.PaintDotNet.Toolkit.UI;
using catiqueue.PaintDotNet.Toolkit.UI.Builders;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Tabs;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values.Sliders;
using PaintDotNet.Imaging;
using PaintDotNet.IndirectUI;
using PaintDotNet.PropertySystem;
using Xunit;

namespace catiqueue.PaintDotNet.Toolkit.Tests.UI;

/// <summary>Tests the public validated UI key types and builder key allocation boundaries.</summary>
public sealed class KeyTypesTests {
  private enum TestTabs {
    First,
    Second
  }

  private sealed class StringKeyedContainerBuilder(UiKey key) : UiContainerBuilder(key.Value) {
    protected override IUiNode CreateNode() => new StringKeyedMarkerNode(Key);
  }

  private sealed class StringKeyedMarkerNode(UiKey key) : UiNodeBase(key.Value) {
    public override IEnumerable<Property> Properties => [];
    public override ControlInfo BuildControl(PropertyCollection props) => throw new InvalidOperationException("not used");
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
    Assert.Throws<ArgumentNullException>(() => new UiBuilder().Panel((UiLocalKey) null!));
    Assert.Throws<ArgumentNullException>(() => new UiBuilder().Tabset<TestTabs>((UiLocalKey) null!));
    Assert.Throws<ArgumentNullException>(() => new UiBuilder().ToolSelect<int>((UiLocalKey) null!));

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

  /// <summary>String overloads on builders and binding APIs create validated typed keys and names.</summary>
  [Fact]
  public void StringOverloadsCreateValidatedKeys() {
    var ui = new UiBuilder();
    var root = ui.Panel("CustomRoot");
    root.Int("Int", 1, 0, 5);
    root.Int("IntRange", 1, new InclusiveRange<int>(0, 5));
    root.Int("IntDefaultRange", new InclusiveRange<int>(0, 5));
    root.Double("Double", 1d, 0d, 2d);
    root.Double("DoubleRange", 1d, new InclusiveRange<double>(0, 2));
    root.Double("DoubleDefaultRange", new InclusiveRange<double>(0, 2));
    root.Checkbox("Check", true);
    root.Colorwheel("Color", ManagedColor.Create(SrgbColors.Black));
    root.Seed("Seed");
    root.ChoiceList("Choice", new UiChoiceListNodeChoice<int>(1, "One"));
    root.ChoiceListFromEnum<TestTabs>("Enum", value => value.ToString());
    root.ChoiceListFromValues("Values", 1, 2);
    root.ChoiceListFromValues(new UiLocalKey("StringValues"), "A", "B");
    root.AddNode<UiIntNode, int>("CustomValue", (key, display) => new UiIntNode(key, 0, new InclusiveRange<int>(0, 1), display));
    root.AddNode<StringKeyedMarkerNode>("CustomNode", key => new StringKeyedMarkerNode(key));
    root.AddBuilder<StringKeyedContainerBuilder>("CustomBuilder", key => new StringKeyedContainerBuilder(key));

    var tabs = root.Tabset<TestTabs>("Tabs");
    tabs.Page("First");
    tabs.Page("Second");
    var tools = root.ToolSelect<int>("Tools");
    tools.ConstantTool("Const", 1);
    var tool = tools.Tool("Tool");
    var toolValue = tool.Int("Value", 0, 0, 1);
    tool.Value(toolValue, value => value);

    var compiled = new CompiledUi(ui.Build());
    Assert.Contains("CustomRoot.Int", compiled.PropertyNames);
    Assert.Contains("CustomRoot.Enum", compiled.PropertyNames);
    Assert.Contains("CustomRoot.Values", compiled.PropertyNames);
    Assert.Contains("CustomRoot.StringValues", compiled.PropertyNames);
    Assert.Contains("CustomRoot.Tabs", compiled.PropertyNames);
    Assert.Contains("CustomRoot.Tools", compiled.PropertyNames);
    Assert.Contains("CustomRoot.Tools.Tool.Value", compiled.PropertyNames);

    var tabRoot = new UiBuilder();
    Assert.Equal("Tabs", tabRoot.Tabset<TestTabs>("Tabs").Key.Value);
    var toolRoot = new UiBuilder();
    Assert.Equal("Tools", toolRoot.ToolSelect<int>("Tools").Key.Value);
  }

  /// <summary>Raw node string constructors and factories create validated full keys.</summary>
  [Fact]
  public void RawNodeStringConstructorsCreateValidatedKeys() {
    var intNode = new UiIntNode("Root.Int", 1, new InclusiveRange<int>(0, 5));
    var checkboxNode = new UiCheckboxNode("Root.Check", true);
    var doubleNode = new UiDoubleNode("Root.Double", 1d, new InclusiveRange<double>(0, 2));
    var colorNode = new UiColorwheelNode("Root.Color", ManagedColor.Create(SrgbColors.Black));
    var seedNode = new UiSeedNode("Root.Seed");
    var choiceNode = new UiChoiceListNode<int>("Root.Choice", [new UiChoiceListNodeChoice<int>(1, "One")]);
    var enumChoiceNode = UiChoiceListNode.FromEnum<TestTabs>("Root.EnumChoice");
    var valuesChoiceNode = UiChoiceListNode.FromValues("Root.ValuesChoice", new[] { 1, 2 });
    var labeledPage = new UiTabPageNode("Root.LabeledPage", "Label");
    var pageNode = new UiPageNode<TestTabs>(
      "Root.Tabs",
      new UiTabPageNode("Root.Tabs.First", new UiIntNode("Root.Tabs.First.Value", 0, new InclusiveRange<int>(0, 1))),
      new UiTabPageNode("Root.Tabs.Second"));
    var constantTool = new UiConstantTabToolNode<int>("Root.Tools.Const", "Const", 3);
    var mappedTool = UiTabToolNode.From(
      "Root.Tools.From",
      new UiIntNode("Root.Tools.From.Value", 0, new InclusiveRange<int>(0, 1)),
      value => value);
    var toolNode = new UiToolSelectNode<int>("Root.Tools", constantTool, mappedTool);
    var panel = new UiPanelNode(
      "Root",
      intNode,
      checkboxNode,
      doubleNode,
      colorNode,
      seedNode,
      choiceNode,
      enumChoiceNode,
      valuesChoiceNode,
      pageNode,
      toolNode);

    Assert.Equal("Root.Int", intNode.Key.Value);
    Assert.Equal("Label", labeledPage.DisplayName);
    Assert.Equal("Root.Tools.From", mappedTool.Key.Value);
    Assert.Equal("Root.Tools.From.Value", mappedTool.Properties.OfType<Int32Property>().Single().Name);
    var compiled = new CompiledUi(panel);
    Assert.Contains("Root.Int", compiled.PropertyNames);
    Assert.Contains("Root.Tabs.First.Value", compiled.PropertyNames);
    Assert.Contains("Root.Tools.From.Value", compiled.PropertyNames);
  }

  /// <summary>String overloads report the calling parameter name for null and invalid input.</summary>
  [Fact]
  public void StringOverloadsValidateWithCallerParameterNames() {
    Assert.Equal("rootKey", Assert.Throws<ArgumentNullException>(
      () => new UiBuilder().Panel((string) null!)).ParamName);
    Assert.Equal("rootKey", Assert.Throws<ArgumentException>(
      () => new UiBuilder().Panel("Bad.Root")).ParamName);

    var root = new UiBuilder().Panel();
    Assert.Equal("localKey", Assert.Throws<ArgumentNullException>(
      () => root.Int((string) null!, 0, 0, 1)).ParamName);
    Assert.Equal("localKey", Assert.Throws<ArgumentException>(
      () => root.Int("Bad.Key", 0, 0, 1)).ParamName);
    Assert.Equal("key", Assert.Throws<ArgumentNullException>(
      () => new UiIntNode((string) null!, 0, new InclusiveRange<int>(0, 1))).ParamName);
    Assert.Equal("key", Assert.Throws<ArgumentException>(
      () => new UiIntNode("Bad..Key", 0, new InclusiveRange<int>(0, 1))).ParamName);
    Assert.Equal("name", Assert.Throws<ArgumentNullException>(
      () => BindSource.From((string) null!, () => 1)).ParamName);
    Assert.Equal("name", Assert.Throws<ArgumentException>(
      () => BindSource.From("   ", () => 1)).ParamName);
  }
}
