using System;
using System.Collections.Generic;
using System.Linq;
using catiqueue.PaintDotNet.Toolkit.Binding;
using catiqueue.PaintDotNet.Toolkit.Math;
using catiqueue.PaintDotNet.Toolkit.Plugins;
using catiqueue.PaintDotNet.Toolkit.UI.Builders;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Tabs;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values.Sliders;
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

  private sealed class SampleOptions : IPluginOptions<SampleOptions>, ICloneable {
    public bool Flag { get; set; }
    public int Count { get; set; }
    public object Clone() => new SampleOptions { Flag = Flag, Count = Count };
  }

  private sealed class MismatchedValueNode(string key) : UiValueNodeBase<int>(key, 0) {
    public override Property Property { get; } = new Int32Property("Wrong.Property", 0);
  }

  private sealed class FakeNode(string key) : IUiNode {
    public string Key { get; } = key;
    public IEnumerable<Property> Properties => [];
    public ControlInfo BuildControl(PropertyCollection props) => throw new InvalidOperationException("not used");
  }

  private sealed class CustomMarkerNode(string key) : UiNodeBase(key) {
    public override IEnumerable<Property> Properties => [];
    public override ControlInfo BuildControl(PropertyCollection props) => throw new InvalidOperationException("not used");
  }

  private sealed class CustomValueNode(string key, int defaultValue) : UiValueNodeBase<int>(key, defaultValue) {
    public override Property Property { get; } = new Int32Property(key, defaultValue);
  }

  /// <summary>Explicit-key siblings still consume implicit child positions; duplicates and invalid keys fail.</summary>
  [Fact]
  public void KeyAllocationAndDuplicateDetection() {
    var ui = new UiBuilder();
    var root = ui.Panel();
    var first = root.Int("Seed", 0, 0, 10);
    var second = root.Int(0, 0, 10);
    var third = root.Checkbox("Flag", false);
    var fourth = root.Checkbox(false);
    var fifth = root.Double(0, 0, 1);
    Assert.Equal("Root.Seed", first.Key);
    Assert.Equal("Root.1", second.Key);
    Assert.Equal("Root.Flag", third.Key);
    Assert.Equal("Root.3", fourth.Key);
    Assert.Equal("Root.4", fifth.Key);

    var nestedUi = new UiBuilder();
    var nestedRoot = nestedUi.Panel();
    var outer = nestedRoot.Checkbox("Outer", false);
    var selector = nestedRoot.ToolSelect<string>("Tool");
    var tab = selector.Tool("Custom");
    var innerFirst = tab.Int("Inner", 0, 0, 1);
    var innerSecond = tab.Int(0, 0, 1);
    Assert.Equal("Root.Outer", outer.Key);
    Assert.Equal("Root.Tool", selector.Key);
    Assert.Equal("Root.Tool.Custom", tab.Key);
    Assert.Equal("Root.Tool.Custom.Inner", innerFirst.Key);
    Assert.Equal("Root.Tool.Custom.1", innerSecond.Key);

    var duplicateUi = new UiBuilder();
    var duplicateRoot = duplicateUi.Panel();
    duplicateRoot.Int("1", 0, 0, 1);
    var duplicate = Assert.Throws<InvalidOperationException>(() => duplicateRoot.Int(0, 0, 1));
    Assert.Contains("Duplicate UI node key", duplicate.Message, StringComparison.Ordinal);

    Assert.Throws<ArgumentException>(() => new UiBuilder().Panel("Root.Sub"));
    Assert.Throws<ArgumentException>(() => new UiBuilder().Tabset<TestTabs>("Root.Sub"));
    Assert.Throws<ArgumentException>(() => new UiBuilder().ToolSelect<string>("Root.Sub"));
    Assert.Throws<ArgumentException>(() => new UiBuilder().Panel(" "));
    Assert.Equal("CustomRoot", new UiBuilder().Panel("CustomRoot").Key);
    Assert.Throws<ArgumentException>(() => new UiBuilder().Panel().Int("Bad.Key", 0, 0, 1));
    Assert.Throws<ArgumentException>(() => new UiBuilder().Panel().Int(" ", 0, 0, 1));

    var range = new InclusiveRange<int>(0, 1);
    Assert.Throws<ArgumentException>(() => new UiIntNode("", 0, range));
    Assert.Throws<ArgumentException>(() => new UiIntNode("   ", 0, range));
    Assert.Throws<ArgumentException>(() => new UiIntNode(".Root", 0, range));
    Assert.Throws<ArgumentException>(() => new UiIntNode("Root.", 0, range));
    Assert.Throws<ArgumentException>(() => new UiIntNode("Root..Child", 0, range));
    Assert.Throws<ArgumentException>(() => new UiIntNode("Root. .Child", 0, range));
    Assert.Equal("Root.Group.Child", new UiIntNode("Root.Group.Child", 0, range).Key);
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
    var mutation = Assert.Throws<InvalidOperationException>(() => panel.Checkbox("Late", true));
    Assert.Contains("already been materialized", mutation.Message, StringComparison.OrdinalIgnoreCase);

    var valueFactoryCalls = 0;
    string? observedDisplay = null;
    var customUi = new UiBuilder();
    var customRoot = customUi.Panel();
    var customBuilder = customRoot.AddNode<CustomValueNode, int>("CustomValue", (key, display) => {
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
    markerUi.Panel().AddNode<CustomMarkerNode>("Marker", key => {
      markerCalls++;
      return new CustomMarkerNode(key);
    });
    var markerCompiled = new CompiledUi(markerUi.Build());
    Assert.Empty(markerCompiled.PropertyNames);
    _ = markerUi.Build();
    Assert.Equal(1, markerCalls);

    var duplicateRoot = new UiBuilder().Panel();
    duplicateRoot.Checkbox("Same", true);
    Assert.Throws<InvalidOperationException>(
      () => duplicateRoot.AddNode<CustomValueNode, int>("Same", (key, display) => new CustomValueNode(key, 1)));

    var validationUi = new UiBuilder();
    var validationRoot = validationUi.Panel();
    validationRoot.AddBuilder("CustomPanel", key => new SampleContainerBuilder(key));
    Assert.Throws<InvalidOperationException>(
      () => validationRoot.AddBuilder("CustomPanel", key => new SampleContainerBuilder(key)));
    Assert.Throws<InvalidOperationException>(
      () => validationRoot.AddBuilder("Mismatch", _ => new SampleContainerBuilder("Root.Other")));
    Assert.Throws<InvalidOperationException>(
      () => validationRoot.AddBuilder<SampleContainerBuilder>("NullBuilder", _ => null!));
    Assert.Throws<ArgumentNullException>(
      () => validationRoot.AddBuilder<SampleContainerBuilder>("NullFactory", null!));
    Assert.Throws<ArgumentNullException>(
      () => validationRoot.AddNode<CustomMarkerNode>("NullNodeFactory", null!));
  }

  private sealed class SampleContainerNode(string key, params IUiNode[] nodes) : UiContainerNodeBase(key, nodes) {
    public override ControlInfo BuildControl(PropertyCollection props) => throw new InvalidOperationException("not used");
  }

  private sealed class SampleContainerBuilder(string key) : UiContainerBuilder(key) {
    protected override IUiNode CreateNode() => new SampleContainerNode(Key, BuildChildren());
  }

  /// <summary>Raw node trees validate hierarchy, uniqueness, value property ownership, and control types.</summary>
  [Fact]
  public void RawNodeTreeValidation() {
    var precision = new UiIntNode("Root.Precision", new InclusiveRange<int>(2, 255), "Color depth");
    var seed = new UiSeedNode("Root.NoiseGen.Default.Seed", "Reseed");
    var colored = new UiCheckboxNode("Root.NoiseGen.Default.Colored", false, "Color?");
    var defaultTab = new UiTabPageNode("Root.NoiseGen.Default", "Default", seed, colored);
    var page = new UiPageNode<NoiseTabs>("Root.NoiseGen", defaultTab);
    var rawRoot = new UiPanelNode("Root", precision, page);
    var rawCompiled = new CompiledUi(rawRoot);
    Assert.Equal(4, rawCompiled.PropertyNames.Count);
    Assert.NotNull(rawCompiled.BuildControl(rawCompiled.CreatePropertyCollection()));

    var ui = new UiBuilder();
    var panel = ui.Panel();
    panel.Checkbox("Flag", true);
    panel.Int("Count", 1, 0, 10);
    var model = new PluginModelBuilder<SampleOptions>(ui).Build();
    Assert.Equal(["Root.Flag", "Root.Count"], model.Ui.PropertyNames);
    Assert.NotNull(model.Ui.BuildControl(model.Ui.CreatePropertyCollection()));

    Assert.Throws<InvalidOperationException>(() => new CompiledUi(new UiPanelNode("Root",
      new FakeNode("Root.Same"), new FakeNode("Root.Same"))));
    Assert.Throws<InvalidOperationException>(() => new CompiledUi(new UiPanelNode("Root",
      new UiPageNode<TestTabs>("Root.Pages",
        new UiTabPageNode("Root.Pages.Same"), new UiTabPageNode("Root.Pages.Same")))));
    Assert.Throws<InvalidOperationException>(() => new CompiledUi(new UiPanelNode("Root",
      new UiToolSelectNode<int>("Root.Tools",
        new UiConstantTabToolNode<int>("Root.Tools.Same", "A", 1),
        new UiConstantTabToolNode<int>("Root.Tools.Same", "B", 2)))));
    Assert.Throws<InvalidOperationException>(() => new CompiledUi(new UiPanelNode("Root",
      new UiIntNode("Other.Value", new InclusiveRange<int>(0, 1)))));
    Assert.Throws<InvalidOperationException>(() => new CompiledUi(new UiPanelNode("Root",
      new UiIntNode("Root.Extra.Value", new InclusiveRange<int>(0, 1)))));
    Assert.Throws<InvalidOperationException>(() => new CompiledUi(new UiPanelNode("Root",
      new FakeNode("Other.Child"))));
    Assert.Throws<ArgumentException>(() => new CompiledUi(new FakeNode("Root.Bad")));
    Assert.Throws<ArgumentException>(() => new CompiledUi(new UiPanelNode("Root", new FakeNode("Root..Bad"))));
    Assert.Throws<InvalidOperationException>(() => new CompiledUi(new UiPanelNode("Root",
      new MismatchedValueNode("Root.BadValue"))));
    Assert.Throws<InvalidOperationException>(() => new CompiledUi(new UiPanelNode("Root",
      new UiTabPageNode("Root.Page"))));
    Assert.Throws<InvalidOperationException>(() => new CompiledUi(new UiTabPageNode("Root",
      new UiTabPageNode("Root.Nested"))));
    var toolSource = NamedBindSource<int>.ForPropertyName("Root.Tool.Value");
    Assert.Throws<InvalidOperationException>(() => new CompiledUi(new UiTabToolNode<int>("Root", null, toolSource,
      new UiTabPageNode("Root.Nested"))));
    Assert.Throws<ArgumentException>(() => new CompiledUi(new UiPageNode<TestTabs>("Root.Sub",
      new UiTabPageNode("Root.Sub.0"), new UiTabPageNode("Root.Sub.1"))));
  }

  /// <summary>BuildControl validates required property names, types, and tab state instances.</summary>
  [Fact]
  public void ControlBuildingValidatesProperties() {
    var checkbox = new UiCheckboxNode("Root.Flag", true);
    var compiledCheckbox = new CompiledUi(new UiPanelNode("Root", checkbox));
    Assert.Throws<InvalidOperationException>(() => compiledCheckbox.BuildControl(new PropertyCollection()));
    Assert.Throws<InvalidOperationException>(
      () => compiledCheckbox.BuildControl(new PropertyCollection([new Int32Property("Root.Flag", 1)])));
    Assert.Throws<ArgumentNullException>(() => compiledCheckbox.BuildControl(null!));

    var valueNode = new UiIntNode("Root.Int", 3, new InclusiveRange<int>(0, 10));
    var valueCollection = new PropertyCollection(valueNode.Properties);
    Assert.NotNull(valueNode.BuildControl(valueCollection));
    Assert.Equal(3, valueNode.BindSource.Get(valueCollection));
    Assert.Throws<InvalidOperationException>(() => valueNode.BuildControl(new PropertyCollection()));
    Assert.Throws<InvalidOperationException>(
      () => valueNode.BuildControl(new PropertyCollection([new StringProperty("Root.Int", "x")])));

    var pageNode = new UiPageNode<TestTabs>("Root.Pages",
      new UiTabPageNode("Root.Pages.First", new UiCheckboxNode("Root.Pages.First.Flag", true)),
      new UiTabPageNode("Root.Pages.Second"));
    var compiledPage = new CompiledUi(new UiPanelNode("Root", pageNode));
    var pageCollection = compiledPage.CreatePropertyCollection();
    var withoutState = new PropertyCollection([pageCollection["Root.Pages.First.Flag"]!]);
    Assert.Throws<InvalidOperationException>(() => compiledPage.BuildControl(withoutState));
    var wrongState = new PropertyCollection([
      pageCollection["Root.Pages.First.Flag"]!,
      new Int32Property("Root.Pages", 0)
    ]);
    Assert.Throws<InvalidOperationException>(() => compiledPage.BuildControl(wrongState));
  }
}
