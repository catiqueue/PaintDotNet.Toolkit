using System;
using System.Linq;
using catiqueue.PaintDotNet.Toolkit.Math;
using catiqueue.PaintDotNet.Toolkit.UI;
using catiqueue.PaintDotNet.Toolkit.Plugins;
using catiqueue.PaintDotNet.Toolkit.UI.Builders;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Tabs;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values.Sliders;
using PaintDotNet.IndirectUI;
using PaintDotNet.PropertySystem;
using Xunit;

namespace catiqueue.PaintDotNet.Toolkit.Tests.UI;

/// <summary>Tests tab containers, tool selectors, cached state properties, and index validation.</summary>
public sealed class TabContainerTests {
  private enum TestTabs {
    First,
    Second
  }

  /// <summary>Tab containers cache one state property and validate selection indexes and property shape.</summary>
  [Fact]
  public void PageNodeStateAndIndexValidation() {
    var page = new UiPageNode<TestTabs>(new UiKey("Root.Pages"),
      new UiTabPageNode(new UiKey("Root.Pages.0"), "First"),
      new UiTabPageNode(new UiKey("Root.Pages.1"), "Second"));
    var properties1 = page.Properties.ToArray();
    var properties2 = page.Properties.ToArray();
    var state1 = properties1.OfType<TabContainerStateProperty>().Single();
    var state2 = properties2.OfType<TabContainerStateProperty>().Single();
    Assert.Same(state1, state2);
    Assert.Equal("Root.Pages", state1.Name);

    var compiledPage = new CompiledUi(new UiPanelNode(new UiKey("Root"), page));
    var compiledState = compiledPage.Properties.OfType<TabContainerStateProperty>().Single();
    Assert.Same(state1, compiledState);

    var collection = new PropertyCollection(page.Properties);
    var clonedState = (TabContainerStateProperty) collection["Root.Pages"]!;
    Assert.NotSame(state1, clonedState);
    Assert.Equal(TestTabs.First, page.BindSource.Get(collection));
    clonedState.Value = new TabContainerState(1);
    Assert.Equal(TestTabs.Second, page.BindSource.Get(collection));

    var control = (TabContainerControlInfo) page.BuildControl(collection);
    Assert.Same(clonedState, control.StateProperty);
    Assert.Equal(2, control.TabPages.Count);

    clonedState.Value = new TabContainerState(-1);
    var low = Assert.Throws<InvalidOperationException>(() => page.BindSource.Get(collection));
    Assert.Contains("selected tab index -1", low.Message, StringComparison.Ordinal);
    clonedState.Value = new TabContainerState(2);
    var high = Assert.Throws<InvalidOperationException>(() => page.BindSource.Get(collection));
    Assert.Contains("selected tab index 2", high.Message, StringComparison.Ordinal);

    clonedState.Value = new TabContainerState(0);
    var empty = new PropertyCollection();
    Assert.Throws<InvalidOperationException>(() => page.BindSource.Get(empty));
    Assert.Throws<InvalidOperationException>(() => page.BuildControl(empty));

    var wrongNode = new UiIntNode(new UiKey("Root.Pages"), new InclusiveRange<int>(0, 10));
    var wrongCollection = new PropertyCollection(wrongNode.Properties);
    Assert.Throws<InvalidOperationException>(() => page.BindSource.Get(wrongCollection));
    Assert.Throws<InvalidOperationException>(() => page.BuildControl(wrongCollection));
  }

  /// <summary>Tool selectors resolve source-backed and constant tools and validate their state property.</summary>
  [Fact]
  public void ToolSelectStateAndValueResolution() {
    var toolValue = new UiIntNode(new UiKey("Root.Tools.0.Value"), 7, new InclusiveRange<int>(0, 100));
    var toolSelect = new UiToolSelectNode<int>(new UiKey("Root.Tools"),
      new UiTabToolNode<int>(new UiKey("Root.Tools.0"), "Number", toolValue, toolValue),
      new UiConstantTabToolNode<int>(new UiKey("Root.Tools.1"), "Forty", 40),
      new UiConstantTabToolNode<int>(new UiKey("Root.Tools.2"), "Fifty", 50));
    var state1 = toolSelect.Properties.OfType<TabContainerStateProperty>().Single();
    var state2 = toolSelect.Properties.OfType<TabContainerStateProperty>().Single();
    Assert.Same(state1, state2);
    Assert.Equal("Root.Tools", state1.Name);

    var collection = new PropertyCollection(toolSelect.Properties);
    var state = (TabContainerStateProperty) collection["Root.Tools"]!;
    Assert.NotSame(state1, state);
    Assert.Equal(7, toolSelect.BindSource.Get(collection));
    collection["Root.Tools.0.Value"]!.Value = 9;
    Assert.Equal(9, toolSelect.BindSource.Get(collection));

    state.Value = new TabContainerState(1);
    Assert.Equal(40, toolSelect.BindSource.Get(collection));
    state.Value = new TabContainerState(2);
    Assert.Equal(50, toolSelect.BindSource.Get(collection));

    var control = (TabContainerControlInfo) toolSelect.BuildControl(collection);
    Assert.Same(state, control.StateProperty);
    Assert.Equal(3, control.TabPages.Count);

    state.Value = new TabContainerState(-1);
    Assert.Contains("selected tab index -1",
      Assert.Throws<InvalidOperationException>(() => toolSelect.BindSource.Get(collection)).Message,
      StringComparison.Ordinal);
    state.Value = new TabContainerState(3);
    Assert.Contains("selected tab index 3",
      Assert.Throws<InvalidOperationException>(() => toolSelect.BindSource.Get(collection)).Message,
      StringComparison.Ordinal);

    state.Value = new TabContainerState(0);
    var empty = new PropertyCollection();
    Assert.Throws<InvalidOperationException>(() => toolSelect.BindSource.Get(empty));
    Assert.Throws<InvalidOperationException>(() => toolSelect.BuildControl(empty));

    var wrongNode = new UiIntNode(new UiKey("Root.Tools"), new InclusiveRange<int>(0, 10));
    var wrongCollection = new PropertyCollection(wrongNode.Properties);
    Assert.Throws<InvalidOperationException>(() => toolSelect.BindSource.Get(wrongCollection));
    Assert.Throws<InvalidOperationException>(() => toolSelect.BuildControl(wrongCollection));

    var builderUi = new UiBuilder();
    var builderRoot = builderUi.Panel();
    var selector = builderRoot.ToolSelect<int>(new UiLocalKey("Tools"));
    selector.ConstantTool(new UiLocalKey("A"), 10);
    selector.ConstantTool(new UiLocalKey("B"), 20);
    var compiled = new CompiledUi(builderUi.Build());
    Assert.Equal(["Root.Tools"], compiled.PropertyNames);
  }
}
