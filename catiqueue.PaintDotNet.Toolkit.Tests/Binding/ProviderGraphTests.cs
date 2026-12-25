using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using catiqueue.PaintDotNet.Toolkit.Binding;
using catiqueue.PaintDotNet.Toolkit.Examples.Extensions;
using catiqueue.PaintDotNet.Toolkit.Math;
using catiqueue.PaintDotNet.Toolkit.UI;
using catiqueue.PaintDotNet.Toolkit.Plugins;
using catiqueue.PaintDotNet.Toolkit.UI.Builders;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Tabs;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values;
using PaintDotNet;
using PaintDotNet.IndirectUI;
using PaintDotNet.Imaging;
using PaintDotNet.PropertySystem;
using Xunit;

namespace catiqueue.PaintDotNet.Toolkit.Tests.Binding;

/// <summary>Tests provider graph memoization, render refresh, reactions, and value-type snapshots.</summary>
public sealed class ProviderGraphTests {
  private sealed record Box(int Value);

  private enum TestTabs {
    First,
    Second
  }

  private sealed class TestOptions : IPluginOptions<TestOptions>, ICloneable {
    public int Value { get; set; }
    public Box? Box { get; set; }
    public int A { get; set; }
    public int B { get; set; }
    public Box? RefreshBox { get; set; }
    public ICamera? Camera { get; set; }
    public ManagedColor Color { get; set; } = ManagedColor.Create(SrgbColors.Black);
    public object Clone() => new TestOptions {
      Value = Value,
      Box = Box,
      A = A,
      B = B,
      RefreshBox = RefreshBox,
      Camera = Camera,
      Color = Color
    };
  }

  private static TestOptions RenderOptions(PluginModel<TestOptions> model, TestOptions options) {
    var method = typeof(PluginModel<TestOptions>).GetMethod(
      "CreateRenderOptions", BindingFlags.Instance | BindingFlags.NonPublic)
      ?? throw new InvalidOperationException("CreateRenderOptions not found.");
    return (TestOptions) method.Invoke(model, [options])!;
  }

  /// <summary>Map and UI property leaves memoize outputs until an input changes.</summary>
  [Fact]
  public void MapMemoizesGetterAndUiPropertyInputs() {
    var a = 1;
    var b = 2;
    var mapCalls = 0;
    var sourceA = BindSource.From(new BindName("A"), () => a);
    var sourceB = BindSource.From(new BindName("B"), () => b);
    var sumSource = BindSourceGroup.FromProviders(sourceA, sourceB)
      .Map((x, y) => {
        mapCalls++;
        return new Box(x + y);
      });
    var model = new PluginModelBuilder<TestOptions>(new UiPanelNode(new UiKey("Root")))
      .Bind(sumSource, o => o.Box)
      .Build();
    var options = new TestOptions();
    var empty = new PropertyCollection();
    model.Apply(empty, options);
    Assert.Equal(1, mapCalls);
    Assert.Equal(3, options.Box?.Value);
    var first = options.Box;
    model.Apply(empty, options);
    Assert.Equal(1, mapCalls);
    Assert.Same(first, options.Box);
    a = 10;
    model.Apply(empty, options);
    Assert.Equal(2, mapCalls);
    Assert.Equal(12, options.Box?.Value);
    var second = options.Box;
    model.Apply(empty, options);
    Assert.Equal(2, mapCalls);
    Assert.Same(second, options.Box);
    b = 20;
    model.Apply(empty, options);
    Assert.Equal(3, mapCalls);
    Assert.Equal(30, options.Box?.Value);
    Assert.Equal(10, sourceA.BindSource.Get(empty));

    var ui = new UiBuilder();
    var root = ui.Panel();
    var controlA = root.Int(new UiLocalKey("A"), 1, 0, 100);
    var controlB = root.Int(new UiLocalKey("B"), 2, 0, 100);
    var propertyMapCalls = 0;
    var propertySum = BindSourceGroup.FromProviders(controlA, controlB)
      .Map((x, y) => {
        propertyMapCalls++;
        return new Box(x + y);
      });
    var propertyModel = new PluginModelBuilder<TestOptions>(ui)
      .Bind(propertySum, o => o.Box)
      .Build();
    var propertyOptions = new TestOptions();
    var props = propertyModel.Ui.CreatePropertyCollection();
    propertyModel.Apply(props, propertyOptions);
    Assert.Equal(1, propertyMapCalls);
    Assert.Equal(3, propertyOptions.Box?.Value);
    ((Int32Property) props["Root.A"]!).Value = 5;
    propertyModel.Apply(props, propertyOptions);
    Assert.Equal(2, propertyMapCalls);
    Assert.Equal(7, propertyOptions.Box?.Value);
    propertyModel.Apply(props, propertyOptions);
    Assert.Equal(2, propertyMapCalls);
  }

  /// <summary>Render refresh updates token-untracked getters without firing reactions or mutating live options.</summary>
  [Fact]
  public void RenderRefreshAndReactionLifecycle() {
    var empty = new PropertyCollection();
    var external = 5;
    var documentSize = new Size<int>(100, 50);
    var refreshCalls = 0;
    var externalSource = BindSource.From(new BindName("External"), () => external);
    var documentSource = BindSource.From(new BindName("DocumentSize"), () => documentSize);
    var refreshSource = BindSourceGroup.FromProviders(externalSource, documentSource)
      .Map((value, size) => {
        refreshCalls++;
        return new Box(value + size.Width);
      });
    var reactionValues = new List<int>();
    var reactionSnapshots = new List<TestOptions>();
    var model = new PluginModelBuilder<TestOptions>(new UiPanelNode(new UiKey("Root")))
      .Bind(refreshSource, o => o.RefreshBox)
      .BindReaction<Box>(refreshSource, (value, opts) => {
        reactionValues.Add(value.Value);
        reactionSnapshots.Add(opts);
      })
      .Build();
    var options = new TestOptions();
    model.Apply(empty, options);
    Assert.Equal(1, refreshCalls);
    Assert.Equal(105, options.RefreshBox?.Value);
    Assert.Equal([105], reactionValues);
    var initialSnapshot = reactionSnapshots[0];
    Assert.NotSame(options, initialSnapshot);
    initialSnapshot.RefreshBox = new Box(-1);
    Assert.Equal(105, options.RefreshBox?.Value);

    external = 7;
    var renderOptions = RenderOptions(model, options);
    Assert.Equal(2, refreshCalls);
    Assert.Equal(107, renderOptions.RefreshBox?.Value);
    Assert.Equal(105, options.RefreshBox?.Value);
    Assert.Single(reactionValues);
    var secondRenderOptions = RenderOptions(model, options);
    Assert.Equal(2, refreshCalls);
    Assert.Equal(107, secondRenderOptions.RefreshBox?.Value);

    documentSize = new Size<int>(200, 50);
    var resizedOptions = RenderOptions(model, options);
    Assert.Equal(3, refreshCalls);
    Assert.Equal(207, resizedOptions.RefreshBox?.Value);
    Assert.Single(reactionValues);
    model.Apply(empty, options);
    Assert.Equal([105, 207], reactionValues);
    Assert.Equal(2, reactionSnapshots.Count);
    Assert.NotSame(reactionSnapshots[0], reactionSnapshots[1]);

    var reactionInput = 1;
    var reactionFired = new List<int>();
    var reactionModel = new PluginModelBuilder<TestOptions>(new UiPanelNode(new UiKey("Root")))
      .BindReaction(BindSource.From(new BindName("ReactionInput"), () => reactionInput), (int value, TestOptions _) => reactionFired.Add(value))
      .Build();
    var reactionOptions = new TestOptions();
    reactionModel.Apply(empty, reactionOptions);
    reactionModel.Apply(empty, reactionOptions);
    reactionInput = 2;
    reactionModel.Apply(empty, reactionOptions);
    Assert.Equal([1, 2], reactionFired);

    var viewportWidth = 100;
    var viewportSource = BindSource.From(new BindName("DocumentSize"), () => new Size<int>(viewportWidth, 50));
    var cameraUi = new UiBuilder();
    var cameraNodes = cameraUi.Panel().AddZeroBasedPixelCamera(100, 100, 10);
    var cameraModel = new PluginModelBuilder<TestOptions>(cameraUi)
      .Bind(cameraNodes.ToPixelCameraSource(viewportSource), o => o.Camera)
      .Build();
    var cameraOptions = new TestOptions();
    var cameraProps = cameraModel.Ui.CreatePropertyCollection();
    cameraModel.Apply(cameraProps, cameraOptions);
    var initialCamera = Assert.IsType<PixelCamera>(cameraOptions.Camera);
    Assert.Equal(new Size<int>(100, 50), initialCamera.Viewport);
    viewportWidth = 200;
    var refreshedCameraOptions = RenderOptions(cameraModel, cameraOptions);
    var resizedCamera = Assert.IsType<PixelCamera>(refreshedCameraOptions.Camera);
    Assert.Equal(new Size<int>(200, 50), resizedCamera.Viewport);
    var liveCamera = Assert.IsType<PixelCamera>(cameraOptions.Camera);
    Assert.Equal(new Size<int>(100, 50), liveCamera.Viewport);
  }

  /// <summary>Tool selection, direct node gets, and ManagedColor/value-type equality snapshots work through the graph.</summary>
  [Fact]
  public void ToolSelectionAndValueTypeSnapshots() {
    var toolUi = new UiBuilder();
    var toolRoot = toolUi.Panel();
    var selector = toolRoot.ToolSelect<int>(new UiLocalKey("Tools"));
    selector.ConstantTool(new UiLocalKey("A"), 10);
    selector.ConstantTool(new UiLocalKey("B"), 20);
    var toolModel = new PluginModelBuilder<TestOptions>(toolUi)
      .Bind(selector, o => o.Value)
      .Build();
    var toolOptions = new TestOptions();
    var toolProps = toolModel.Ui.CreatePropertyCollection();
    toolModel.Apply(toolProps, toolOptions);
    Assert.Equal(10, toolOptions.Value);
    var state = (TabContainerStateProperty) toolProps["Root.Tools"]!;
    state.Value = new TabContainerState(1);
    toolModel.Apply(toolProps, toolOptions);
    Assert.Equal(20, toolOptions.Value);

    var checkbox = new UiCheckboxNode(new UiKey("Root.Flag"), true);
    var checkboxProps = new PropertyCollection([checkbox.Property]);
    Assert.True(checkbox.BindSource.Get(checkboxProps));
    var page = new UiPageNode<TestTabs>(new UiKey("Root.Page"),
      new UiTabPageNode(new UiKey("Root.Page.First")),
      new UiTabPageNode(new UiKey("Root.Page.Second")));
    var pageProps = new PropertyCollection(page.Properties);
    Assert.Equal(TestTabs.First, page.BindSource.Get(pageProps));

    var color = ManagedColor.Create(SrgbColors.Black);
    var colorSource = BindSource.From(new BindName("Color"), () => color);
    var colorMapCalls = 0;
    var colorMap = colorSource.Map(value => {
      colorMapCalls++;
      return value;
    });
    var colorModel = new PluginModelBuilder<TestOptions>(new UiPanelNode(new UiKey("Root")))
      .Bind(colorMap, o => o.Color)
      .Build();
    var colorOptions = new TestOptions();
    var empty = new PropertyCollection();
    colorModel.Apply(empty, colorOptions);
    Assert.Equal(1, colorMapCalls);
    Assert.Equal(color, colorOptions.Color);
    color = ManagedColor.Create(SrgbColors.Black);
    colorModel.Apply(empty, colorOptions);
    Assert.Equal(1, colorMapCalls);
    color = ManagedColor.Create(SrgbColors.White);
    colorModel.Apply(empty, colorOptions);
    Assert.Equal(2, colorMapCalls);
    Assert.Equal(color, colorOptions.Color);

    var clone = (TestOptions) colorOptions.Clone();
    Assert.Equal(colorOptions.Color, clone.Color);
    Assert.NotSame(colorOptions, clone);
  }

  /// <summary>Generated provider-group and BindDerived arities compose up to five sources.</summary>
  [Fact]
  public void DerivedMapAritiesComposeSources() {
    var a = BindSource.From(new BindName("A"), () => 1);
    var b = BindSource.From(new BindName("B"), () => 2);
    var c = BindSource.From(new BindName("C"), () => 3);
    var d = BindSource.From(new BindName("D"), () => 4);
    var e = BindSource.From(new BindName("E"), () => 5);
    var sum5 = BindSourceGroup.FromProviders(a, b, c, d, e)
      .Map((v1, v2, v3, v4, v5) => v1 + v2 + v3 + v4 + v5);
    var sum3 = BindSourceGroup.FromProviders(a, b, c)
      .Map((v1, v2, v3) => v1 + v2 + v3);
    var options = new TestOptions();
    var model = new PluginModelBuilder<TestOptions>(new UiPanelNode(new UiKey("Root")))
      .Bind(sum5, o => o.Value)
      .Bind(sum3, o => o.A)
      .Build();
    model.Apply(new PropertyCollection(), options);
    Assert.Equal(15, options.Value);
    Assert.Equal(6, options.A);

    var ui = new UiBuilder();
    var root = ui.Panel();
    var controls = Enumerable.Range(0, 5).Select(i => root.Int(new UiLocalKey(i.ToString()), i + 1, 0, 10)).ToArray();
    var derivedModel = new PluginModelBuilder<TestOptions>(ui)
      .BindDerived(controls[0], controls[1], controls[2], controls[3], controls[4],
        (v1, v2, v3, v4, v5) => v1 + v2 + v3 + v4 + v5, o => o.B)
      .Build();
    var derivedOptions = new TestOptions();
    derivedModel.Apply(derivedModel.Ui.CreatePropertyCollection(), derivedOptions);
    Assert.Equal(15, derivedOptions.B);
  }
}
