using System;
using System.Collections.Generic;
using System.Linq;
using catiqueue.PaintDotNet.Toolkit.Binding;
using catiqueue.PaintDotNet.Toolkit.Math;
using catiqueue.PaintDotNet.Toolkit.UI;
using catiqueue.PaintDotNet.Toolkit.Plugins;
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

/// <summary>Tests builder key allocation, materialization-once, raw-node validation, and control building.</summary>
public sealed class UiBuilderAndValidationTests {
  private enum TestTabs {
    First,
    Second
  }

  private enum NoiseTabs {
    Default
  }

  private sealed class SampleOptions : PluginOptions<SampleOptions> {
    public bool Flag { get; set; }
    public int Count { get; set; }
  }

  private sealed class MismatchedValueNode(UiKey key) : UiValueNodeBase<int>(key, 0) {
    public override Property Property { get; } = new Int32Property("Wrong.Property", 0);
  }

  private sealed class FakeNode(UiKey key) : IUiNode {
    public UiKey Key { get; } = key;
    public IEnumerable<Property> Properties => [];
    public ControlInfo BuildControl(PropertyCollection props) => throw new InvalidOperationException("not used");
  }

  private sealed class CustomMarkerNode(UiKey key) : UiNodeBase(key) {
    public override IEnumerable<Property> Properties => [];
    public override ControlInfo BuildControl(PropertyCollection props) => throw new InvalidOperationException("not used");
  }

  private sealed class CustomValueNode(UiKey key, int defaultValue) : UiValueNodeBase<int>(key, defaultValue) {
    public override Property Property { get; } = new Int32Property(key.Value, defaultValue);
  }

  /// <summary>Explicit-key siblings still consume implicit child positions; duplicates and invalid keys fail.</summary>
  [Fact]
  public void KeyAllocationAndDuplicateDetection() {
    var ui = new UiBuilder();
    var root = ui.Panel();
    var first = root.Int(new UiLocalKey("Seed"), 0, 0, 10);
    var second = root.Int(0, 0, 10);
    var third = root.Checkbox(new UiLocalKey("Flag"), false);
    var fourth = root.Checkbox(false);
    var fifth = root.Double(0, 0, 1);
    Assert.Equal("Root.Seed", first.Key.Value);
    Assert.Equal("Root.1", second.Key.Value);
    Assert.Equal("Root.Flag", third.Key.Value);
    Assert.Equal("Root.3", fourth.Key.Value);
    Assert.Equal("Root.4", fifth.Key.Value);

    var nestedUi = new UiBuilder();
    var nestedRoot = nestedUi.Panel();
    var outer = nestedRoot.Checkbox(new UiLocalKey("Outer"), false);
    var selector = nestedRoot.ToolSelect<string>(new UiLocalKey("Tool"));
    var tab = selector.Tool(new UiLocalKey("Custom"));
    var innerFirst = tab.Int(new UiLocalKey("Inner"), 0, 0, 1);
    var innerSecond = tab.Int(0, 0, 1);
    Assert.Equal("Root.Outer", outer.Key.Value);
    Assert.Equal("Root.Tool", selector.Key.Value);
    Assert.Equal("Root.Tool.Custom", tab.Key.Value);
    Assert.Equal("Root.Tool.Custom.Inner", innerFirst.Key.Value);
    Assert.Equal("Root.Tool.Custom.1", innerSecond.Key.Value);

    var duplicateUi = new UiBuilder();
    var duplicateRoot = duplicateUi.Panel();
    duplicateRoot.Int(new UiLocalKey("1"), 0, 0, 1);
    var duplicate = Assert.Throws<InvalidOperationException>(() => duplicateRoot.Int(0, 0, 1));
    Assert.Contains("Duplicate UI node key", duplicate.Message, StringComparison.Ordinal);

    Assert.Throws<ArgumentException>(() => new UiBuilder().Panel(new UiLocalKey("Root.Sub")));
    Assert.Throws<ArgumentException>(() => new UiBuilder().Tabset<TestTabs>(new UiLocalKey("Root.Sub")));
    Assert.Throws<ArgumentException>(() => new UiBuilder().ToolSelect<string>(new UiLocalKey("Root.Sub")));
    Assert.Throws<ArgumentException>(() => new UiBuilder().Panel(new UiLocalKey(" ")));
    Assert.Equal("CustomRoot", new UiBuilder().Panel(new UiLocalKey("CustomRoot")).Key.Value);
    Assert.Throws<ArgumentException>(() => new UiBuilder().Panel().Int(new UiLocalKey("Bad.Key"), 0, 0, 1));
    Assert.Throws<ArgumentException>(() => new UiBuilder().Panel().Int(new UiLocalKey(" "), 0, 0, 1));

    var range = new InclusiveRange<int>(0, 1);
    Assert.Throws<ArgumentException>(() => new UiIntNode(new UiKey(""), 0, range));
    Assert.Throws<ArgumentException>(() => new UiIntNode(new UiKey("   "), 0, range));
    Assert.Throws<ArgumentException>(() => new UiIntNode(new UiKey(".Root"), 0, range));
    Assert.Throws<ArgumentException>(() => new UiIntNode(new UiKey("Root."), 0, range));
    Assert.Throws<ArgumentException>(() => new UiIntNode(new UiKey("Root..Child"), 0, range));
    Assert.Throws<ArgumentException>(() => new UiIntNode(new UiKey("Root. .Child"), 0, range));
    Assert.Equal("Root.Group.Child", new UiIntNode(new UiKey("Root.Group.Child"), 0, range).Key.Value);
  }

  /// <summary>Builder materializes once, returns the same root, and rejects mutation after build.</summary>
  [Fact]
  public void MaterializationOnceAndMutationAfterBuild() {
    Assert.Throws<InvalidOperationException>(() => new UiBuilder().Build());
    Assert.Throws<InvalidOperationException>(() => _ = new UiBuilder().RootNode);

    var ui = new UiBuilder();
    var panel = ui.Panel();
    var built = ui.Build();
    Assert.Same(built, ui.RootNode);
    Assert.Same(built, ui.Build());
    var mutation = Assert.Throws<InvalidOperationException>(() => panel.Checkbox(new UiLocalKey("Late"), true));
    Assert.Contains("already been materialized", mutation.Message, StringComparison.OrdinalIgnoreCase);

    var valueFactoryCalls = 0;
    string? observedDisplay = null;
    var customUi = new UiBuilder();
    var customRoot = customUi.Panel();
    var customBuilder = customRoot.AddNode<CustomValueNode, int>(new UiLocalKey("CustomValue"), (key, display) => {
      valueFactoryCalls++;
      observedDisplay = display;
      return new CustomValueNode(key, 7);
    });
    customBuilder.Display("Custom Label");
    var customCompiled = new CompiledUi(customUi.Build());
    Assert.Equal(1, valueFactoryCalls);
    Assert.Equal("Custom Label", observedDisplay);
    Assert.Equal(["Root.CustomValue"], customCompiled.PropertyNames);
    Assert.Equal(7, customBuilder.BindSource.Get(customCompiled.CreatePropertyCollection()));
    _ = customUi.Build();
    Assert.Equal(1, valueFactoryCalls);

    var markerCalls = 0;
    var markerUi = new UiBuilder();
    markerUi.Panel().AddNode<CustomMarkerNode>(new UiLocalKey("Marker"), key => {
      markerCalls++;
      return new CustomMarkerNode(key);
    });
    var markerCompiled = new CompiledUi(markerUi.Build());
    Assert.Empty(markerCompiled.PropertyNames);
    _ = markerUi.Build();
    Assert.Equal(1, markerCalls);

    var duplicateRoot = new UiBuilder().Panel();
    duplicateRoot.Checkbox(new UiLocalKey("Same"), true);
    Assert.Throws<InvalidOperationException>(
      () => duplicateRoot.AddNode<CustomValueNode, int>(new UiLocalKey("Same"), (key, display) => new CustomValueNode(key, 1)));

    var validationUi = new UiBuilder();
    var validationRoot = validationUi.Panel();
    validationRoot.AddBuilder(new UiLocalKey("CustomPanel"), key => new SampleContainerBuilder(key));
    Assert.Throws<InvalidOperationException>(
      () => validationRoot.AddBuilder(new UiLocalKey("CustomPanel"), key => new SampleContainerBuilder(key)));
    Assert.Throws<InvalidOperationException>(
      () => validationRoot.AddBuilder(new UiLocalKey("Mismatch"), _ => new SampleContainerBuilder(new UiKey("Root.Other"))));
    Assert.Throws<InvalidOperationException>(
      () => validationRoot.AddBuilder<SampleContainerBuilder>(new UiLocalKey("NullBuilder"), _ => null!));
    Assert.Throws<ArgumentNullException>(
      () => validationRoot.AddBuilder<SampleContainerBuilder>(new UiLocalKey("NullFactory"), null!));
    Assert.Throws<ArgumentNullException>(
      () => validationRoot.AddNode<CustomMarkerNode>(new UiLocalKey("NullNodeFactory"), null!));
  }

  private sealed class SampleContainerNode(UiKey key, params IUiNode[] nodes) : UiContainerNodeBase(key, nodes) {
    public override ControlInfo BuildControl(PropertyCollection props) => throw new InvalidOperationException("not used");
  }

  private sealed class SampleContainerBuilder(UiKey key) : UiContainerBuilder(key) {
    protected override IUiNode CreateNode() => new SampleContainerNode(Key, BuildChildren());
  }

  /// <summary>Raw node trees validate hierarchy, uniqueness, value property ownership, and control types.</summary>
  [Fact]
  public void RawNodeTreeValidation() {
    var precision = new UiIntNode(new UiKey("Root.Precision"), new InclusiveRange<int>(2, 255), "Color depth");
    var seed = new UiSeedNode(new UiKey("Root.NoiseGen.Default.Seed"), "Reseed");
    var colored = new UiCheckboxNode(new UiKey("Root.NoiseGen.Default.Colored"), false, "Color?");
    var defaultTab = new UiTabPageNode(new UiKey("Root.NoiseGen.Default"), "Default", seed, colored);
    var page = new UiPageNode<NoiseTabs>(new UiKey("Root.NoiseGen"), defaultTab);
    var rawRoot = new UiPanelNode(new UiKey("Root"), precision, page);
    var rawCompiled = new CompiledUi(rawRoot);
    Assert.Equal(4, rawCompiled.PropertyNames.Count);
    Assert.NotNull(rawCompiled.BuildControl(rawCompiled.CreatePropertyCollection()));

    var ui = new UiBuilder();
    var panel = ui.Panel();
    panel.Checkbox(new UiLocalKey("Flag"), true);
    panel.Int(new UiLocalKey("Count"), 1, 0, 10);
    var model = new PluginModelBuilder<SampleOptions>(ui).Build();
    Assert.Equal(["Root.Flag", "Root.Count"], model.Ui.PropertyNames);
    Assert.NotNull(model.Ui.BuildControl(model.Ui.CreatePropertyCollection()));

    Assert.Throws<InvalidOperationException>(() => new CompiledUi(new UiPanelNode(new UiKey("Root"),
      new FakeNode(new UiKey("Root.Same")), new FakeNode(new UiKey("Root.Same")))));
    Assert.Throws<InvalidOperationException>(() => new CompiledUi(new UiPanelNode(new UiKey("Root"),
      new UiPageNode<TestTabs>(new UiKey("Root.Pages"),
        new UiTabPageNode(new UiKey("Root.Pages.Same")), new UiTabPageNode(new UiKey("Root.Pages.Same"))))));
    Assert.Throws<InvalidOperationException>(() => new CompiledUi(new UiPanelNode(new UiKey("Root"),
      new UiToolSelectNode<int>(new UiKey("Root.Tools"),
        new UiConstantTabToolNode<int>(new UiKey("Root.Tools.Same"), "A", 1),
        new UiConstantTabToolNode<int>(new UiKey("Root.Tools.Same"), "B", 2)))));
    Assert.Throws<InvalidOperationException>(() => new CompiledUi(new UiPanelNode(new UiKey("Root"),
      new UiIntNode(new UiKey("Other.Value"), new InclusiveRange<int>(0, 1)))));
    Assert.Throws<InvalidOperationException>(() => new CompiledUi(new UiPanelNode(new UiKey("Root"),
      new UiIntNode(new UiKey("Root.Extra.Value"), new InclusiveRange<int>(0, 1)))));
    Assert.Throws<InvalidOperationException>(() => new CompiledUi(new UiPanelNode(new UiKey("Root"),
      new FakeNode(new UiKey("Other.Child")))));
    Assert.Throws<ArgumentException>(() => new CompiledUi(new FakeNode(new UiKey("Root.Bad"))));
    Assert.Throws<ArgumentException>(() => new CompiledUi(new UiPanelNode(new UiKey("Root"), new FakeNode(new UiKey("Root..Bad")))));
    Assert.Throws<InvalidOperationException>(() => new CompiledUi(new UiPanelNode(new UiKey("Root"),
      new MismatchedValueNode(new UiKey("Root.BadValue")))));
    Assert.Throws<InvalidOperationException>(() => new CompiledUi(new UiPanelNode(new UiKey("Root"),
      new UiTabPageNode(new UiKey("Root.Page")))));
    Assert.Throws<InvalidOperationException>(() => new CompiledUi(new UiTabPageNode(new UiKey("Root"),
      new UiTabPageNode(new UiKey("Root.Nested")))));
    var toolSource = NamedBindSource<int>.ForPropertyName(new BindName("Root.Tool.Value"));
    Assert.Throws<InvalidOperationException>(() => new CompiledUi(new UiTabToolNode<int>(new UiKey("Root"), null, toolSource,
      new UiTabPageNode(new UiKey("Root.Nested")))));
    Assert.Throws<ArgumentException>(() => new CompiledUi(new UiPageNode<TestTabs>(new UiKey("Root.Sub"),
      new UiTabPageNode(new UiKey("Root.Sub.0")), new UiTabPageNode(new UiKey("Root.Sub.1")))));
  }

  /// <summary>BuildControl validates required property names, types, and tab state instances.</summary>
  [Fact]
  public void ControlBuildingValidatesProperties() {
    var checkbox = new UiCheckboxNode(new UiKey("Root.Flag"), true);
    var compiledCheckbox = new CompiledUi(new UiPanelNode(new UiKey("Root"), checkbox));
    Assert.Throws<InvalidOperationException>(() => compiledCheckbox.BuildControl(new PropertyCollection()));
    Assert.Throws<InvalidOperationException>(
      () => compiledCheckbox.BuildControl(new PropertyCollection([new Int32Property("Root.Flag", 1)])));
    Assert.Throws<ArgumentNullException>(() => compiledCheckbox.BuildControl(null!));

    var valueNode = new UiIntNode(new UiKey("Root.Int"), 3, new InclusiveRange<int>(0, 10));
    var valueCollection = new PropertyCollection(valueNode.Properties);
    Assert.NotNull(valueNode.BuildControl(valueCollection));
    Assert.Equal(3, valueNode.BindSource.Get(valueCollection));
    Assert.Throws<InvalidOperationException>(() => valueNode.BuildControl(new PropertyCollection()));
    Assert.Throws<InvalidOperationException>(
      () => valueNode.BuildControl(new PropertyCollection([new StringProperty("Root.Int", "x")])));

    var pageNode = new UiPageNode<TestTabs>(new UiKey("Root.Pages"),
      new UiTabPageNode(new UiKey("Root.Pages.First"), new UiCheckboxNode(new UiKey("Root.Pages.First.Flag"), true)),
      new UiTabPageNode(new UiKey("Root.Pages.Second")));
    var compiledPage = new CompiledUi(new UiPanelNode(new UiKey("Root"), pageNode));
    var pageCollection = compiledPage.CreatePropertyCollection();
    var withoutState = new PropertyCollection([pageCollection["Root.Pages.First.Flag"]!]);
    Assert.Throws<InvalidOperationException>(() => compiledPage.BuildControl(withoutState));
    var wrongState = new PropertyCollection([
      pageCollection["Root.Pages.First.Flag"]!,
      new Int32Property("Root.Pages", 0)
    ]);
    Assert.Throws<InvalidOperationException>(() => compiledPage.BuildControl(wrongState));
  }

  /// <summary>Value builders apply deferred default and range configuration before materialization.</summary>
  [Fact]
  public void BuilderConfigurationDefersDefaultAndRange() {
    var ui = new UiBuilder();
    var root = ui.Panel();
    root.Int("Int").Range(0, 10).Default(4);
    root.Int("IntRangeFirst").Default(7).Range(new InclusiveRange<int>(-2, 8));
    root.Double("Double").Range(0d, 1d).Default(0.25);
    root.Checkbox("Check").Default(true);
    root.Colorwheel("Color").Default(ManagedColor.Create(SrgbColors.White));
    root.Seed("Seed").Default(42);

    var compiled = new CompiledUi(ui.Build());
    var props = compiled.CreatePropertyCollection();
    Assert.Equal(4, ((Int32Property) props["Root.Int"]!).Value);
    Assert.Equal(7, ((Int32Property) props["Root.IntRangeFirst"]!).Value);
    Assert.Equal(0.25, ((DoubleProperty) props["Root.Double"]!).Value);
    Assert.True((bool) ((BooleanProperty) props["Root.Check"]!).Value!);
    Assert.Equal(
      ManagedColor.Create(SrgbColors.White).GetSrgb(),
      ((ManagedColor) props["Root.Color"]!.Value!).GetSrgb());
    Assert.Equal(42, ((Int32Property) props["Root.Seed"]!).Value);
  }

  /// <summary>Empty value builders use natural defaults and the range minimum when default is omitted.</summary>
  [Fact]
  public void EmptyValueBuildersUseNaturalDefaultsAndRangeMinimum() {
    var ui = new UiBuilder();
    var root = ui.Panel();
    root.Int().Range(3, 9);
    root.Int("Key").Range(new InclusiveRange<int>(-5, 5));
    root.Double().Range(1d, 2d);
    root.Checkbox();
    root.Colorwheel();
    root.Seed();

    var compiled = new CompiledUi(ui.Build());
    var props = compiled.CreatePropertyCollection();
    Assert.Equal(3, ((Int32Property) props["Root.0"]!).Value);
    Assert.Equal(-5, ((Int32Property) props["Root.Key"]!).Value);
    Assert.Equal(1d, ((DoubleProperty) props["Root.2"]!).Value);
    Assert.False((bool) ((BooleanProperty) props["Root.3"]!).Value!);
    Assert.Equal(
      ManagedColor.Create(SrgbColors.Black).GetSrgb(),
      ((ManagedColor) props["Root.4"]!.Value!).GetSrgb());
    Assert.Equal(0, ((Int32Property) props["Root.5"]!).Value);
  }

  /// <summary>Ranged builders fail at materialization when no range was configured.</summary>
  [Fact]
  public void RangedBuilderRequiresRangeAtBuild() {
    var intUi = new UiBuilder();
    intUi.Panel().Int();
    var intError = Assert.Throws<InvalidOperationException>(() => intUi.Build());
    Assert.Contains("requires a range", intError.Message, StringComparison.Ordinal);

    var doubleUi = new UiBuilder();
    doubleUi.Panel().Double();
    var doubleError = Assert.Throws<InvalidOperationException>(() => doubleUi.Build());
    Assert.Contains("requires a range", doubleError.Message, StringComparison.Ordinal);

    var invalidUi = new UiBuilder();
    invalidUi.Panel().Int("Value").Range(0, 10).Default(11);
    Assert.Throws<ArgumentOutOfRangeException>(() => invalidUi.Build());
  }

  /// <summary>Deferred builder configuration rejects mutation after materialization.</summary>
  [Fact]
  public void BuilderConfigurationRejectsMutationAfterBuild() {
    var ui = new UiBuilder();
    var builder = ui.Panel().Int().Range(0, 10);
    _ = ui.Build();
    Assert.Throws<InvalidOperationException>(() => builder.Default(5));
    Assert.Throws<InvalidOperationException>(() => builder.Range(0, 20));
  }

  /// <summary>Empty choice-list builders accept deferred choices/values and fail when still empty.</summary>
  [Fact]
  public void ChoiceListBuildersAcceptDeferredChoicesAndValues() {
    var ui = new UiBuilder();
    var root = ui.Panel();
    root.ChoiceList<int>("Choices").Choices(
      new UiChoiceListNodeChoice<int>(1, "One"),
      new UiChoiceListNodeChoice<int>(2, "Two"));
    root.ChoiceListFromValues<int>("Values").Values(10, 20);
    root.ChoiceListFromEnum<TestTabs>("Enum");
    var compiled = new CompiledUi(ui.Build());
    Assert.Equal(["Root.Choices", "Root.Values", "Root.Enum"], compiled.PropertyNames);
    var props = compiled.CreatePropertyCollection();
    Assert.Equal(1, ((StaticListChoiceProperty) props["Root.Choices"]!).Value);
    Assert.Equal(10, ((StaticListChoiceProperty) props["Root.Values"]!).Value);

    var missingChoicesUi = new UiBuilder();
    missingChoicesUi.Panel().ChoiceList<int>("Missing");
    var choicesError = Assert.Throws<InvalidOperationException>(() => missingChoicesUi.Build());
    Assert.Contains("requires at least one choice", choicesError.Message, StringComparison.Ordinal);

    var missingValuesUi = new UiBuilder();
    missingValuesUi.Panel().ChoiceListFromValues<int>("Missing");
    var valuesError = Assert.Throws<InvalidOperationException>(() => missingValuesUi.Build());
    Assert.Contains("requires at least one value", valuesError.Message, StringComparison.Ordinal);
  }

  /// <summary>Concrete builders expose their concrete fluent types and share the choice-list base.</summary>
  [Fact]
  public void ConcreteBuildersExposeTypedFluentConfiguration() {
    var ui = new UiBuilder();
    var root = ui.Panel();
    UiIntSliderValueBuilder intBuilder = root.Int("Int")
      .Display("Int")
      .Range(0, 10)
      .Default(4);
    UiDoubleSliderValueBuilder doubleBuilder = root.Double("Double")
      .Display("Double")
      .Range(0d, 1d)
      .Default(0.25);
    UiCheckboxValueBuilder checkboxBuilder = root.Checkbox("Check")
      .Display("Check")
      .Default(true);
    UiColorwheelValueBuilder colorwheelBuilder = root.Colorwheel("Color")
      .Display("Color")
      .Default(ManagedColor.Create(SrgbColors.White));
    UiSeedValueBuilder seedBuilder = root.Seed("Seed")
      .Display("Seed")
      .Default(42);
    UiChoiceListValueBuilder<int> choicesBuilder = root.ChoiceList<int>("Choices")
      .Display("Choices")
      .Choices(new UiChoiceListNodeChoice<int>(1, "One"));
    UiEnumChoiceListValueBuilder<TestTabs> enumBuilder = root.ChoiceListFromEnum<TestTabs>("Enum");
    UiChoiceListBuilder<TestTabs> commonEnumBuilder = enumBuilder;
    commonEnumBuilder.Display("Enum");

    Assert.Equal("Root.Int", intBuilder.Key.Value);
    Assert.Equal("Root.Double", doubleBuilder.Key.Value);
    Assert.Equal("Root.Check", checkboxBuilder.Key.Value);
    Assert.Equal("Root.Color", colorwheelBuilder.Key.Value);
    Assert.Equal("Root.Seed", seedBuilder.Key.Value);
    Assert.Equal("Root.Choices", choicesBuilder.Key.Value);
    Assert.Same(enumBuilder, commonEnumBuilder);

    var compiled = new CompiledUi(ui.Build());
    var props = compiled.CreatePropertyCollection();
    Assert.Equal(4, ((Int32Property) props["Root.Int"]!).Value);
    Assert.Equal(0.25, ((DoubleProperty) props["Root.Double"]!).Value);
    Assert.True((bool) ((BooleanProperty) props["Root.Check"]!).Value!);
    Assert.Equal(
      ManagedColor.Create(SrgbColors.White).GetSrgb(),
      ((ManagedColor) props["Root.Color"]!.Value!).GetSrgb());
    Assert.Equal(42, ((Int32Property) props["Root.Seed"]!).Value);
    Assert.Equal(1, ((StaticListChoiceProperty) props["Root.Choices"]!).Value);
  }

  /// <summary>Builder configuration rejects duplicate calls and preconfigured settings.</summary>
  [Fact]
  public void BuilderConfigurationRejectsDuplicateConfiguration() {
    var ui = new UiBuilder();
    var root = ui.Panel();

    var intBuilder = root.Int("Int").Range(0, 10).Display("Int").Default(4);
    Assert.Throws<InvalidOperationException>(() => intBuilder.Display("Other"));
    Assert.Throws<InvalidOperationException>(() => intBuilder.Range(0, 20));
    Assert.Throws<InvalidOperationException>(() => intBuilder.Range(new InclusiveRange<int>(0, 20)));
    Assert.Throws<InvalidOperationException>(() => intBuilder.Default(5));

    var checkboxBuilder = root.Checkbox("Check").Display("Check").Default(true);
    Assert.Throws<InvalidOperationException>(() => checkboxBuilder.Default(false));
    Assert.Throws<InvalidOperationException>(() => checkboxBuilder.Display("Other"));

    var preconfiguredInt = root.Int("PreInt", 4, 0, 10);
    Assert.Throws<InvalidOperationException>(() => preconfiguredInt.Range(0, 20));
    Assert.Throws<InvalidOperationException>(() => preconfiguredInt.Default(5));

    var choiceBuilder = root.ChoiceList<int>("Choices")
      .Choices(UiChoiceListNodeChoice.Create(1, "One"));
    Assert.Throws<InvalidOperationException>(
      () => choiceBuilder.Choices(UiChoiceListNodeChoice.Create(2, "Two")));
    Assert.Throws<InvalidOperationException>(() => choiceBuilder.Values(2, 3));

    var valuesBuilder = root.ChoiceListFromValues<int>("Values").Values(10, 20);
    Assert.Throws<InvalidOperationException>(() => valuesBuilder.Values(30, 40));
    Assert.Throws<InvalidOperationException>(
      () => valuesBuilder.Choices(UiChoiceListNodeChoice.Create(1, "One")));

    var preconfiguredChoices = root.ChoiceList(
      "PreChoices", UiChoiceListNodeChoice.Create(1, "One"));
    Assert.Throws<InvalidOperationException>(
      () => preconfiguredChoices.Choices(UiChoiceListNodeChoice.Create(2, "Two")));
    Assert.Throws<InvalidOperationException>(() => preconfiguredChoices.Values(2, 3));

    var preconfiguredValues = root.ChoiceListFromValues("PreValues", 10, 20);
    Assert.Throws<InvalidOperationException>(() => preconfiguredValues.Values(30, 40));
    Assert.Throws<InvalidOperationException>(
      () => preconfiguredValues.Choices(UiChoiceListNodeChoice.Create(1, "One")));

    var enumBuilder = root.ChoiceListFromEnum<TestTabs>("Enum").Display("Enum");
    Assert.Throws<InvalidOperationException>(() => enumBuilder.Display("Other"));

    var compiled = new CompiledUi(ui.Build());
    var props = compiled.CreatePropertyCollection();
    Assert.Equal(4, ((Int32Property) props["Root.Int"]!).Value);
    Assert.True((bool) ((BooleanProperty) props["Root.Check"]!).Value!);
    Assert.Equal(4, ((Int32Property) props["Root.PreInt"]!).Value);
    Assert.Equal(1, ((StaticListChoiceProperty) props["Root.Choices"]!).Value);
    Assert.Equal(10, ((StaticListChoiceProperty) props["Root.Values"]!).Value);
    Assert.Equal(1, ((StaticListChoiceProperty) props["Root.PreChoices"]!).Value);
    Assert.Equal(10, ((StaticListChoiceProperty) props["Root.PreValues"]!).Value);
  }

  /// <summary>Non-value builders also reject a second display-name configuration.</summary>
  [Fact]
  public void TabBuildersRejectDuplicateDisplay() {
    var ui = new UiBuilder();
    var root = ui.Panel();

    var constantTool = root.ToolSelect<string>("ConstantTools")
      .ConstantTool("Constant", "A")
      .Display("Constant");
    Assert.Throws<InvalidOperationException>(() => constantTool.Display("Other"));

    var toolTab = root.ToolSelect<string>("ToolTabs").Tool("Tool").Display("Tool");
    Assert.Throws<InvalidOperationException>(() => toolTab.Display("Other"));

    var tabPage = root.Tabset<TestTabs>("Tabs").Page("First").Display("First");
    Assert.Throws<InvalidOperationException>(() => tabPage.Display("Other"));
  }
}
