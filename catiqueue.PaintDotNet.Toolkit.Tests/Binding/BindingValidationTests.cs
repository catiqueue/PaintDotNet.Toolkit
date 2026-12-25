using System;
using System.Collections.Generic;
using catiqueue.PaintDotNet.Toolkit.Binding;
using catiqueue.PaintDotNet.Toolkit.Math;
using catiqueue.PaintDotNet.Toolkit.UI;
using catiqueue.PaintDotNet.Toolkit.Plugins;
using catiqueue.PaintDotNet.Toolkit.UI.Builders;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values.Sliders;
using PaintDotNet.PropertySystem;
using Xunit;

namespace catiqueue.PaintDotNet.Toolkit.Tests.Binding;

/// <summary>Tests binding source/target diagnostics, equality, duplicate targets, and build-once behavior.</summary>
public sealed class BindingValidationTests {
  private sealed class TestOptions : IPluginOptions<TestOptions>, ICloneable {
    public int A { get; set; }
    public int B { get; set; }
    public object Clone() => new TestOptions { A = A, B = B };
  }

  /// <summary>Named source/target equality is name-only and Binder/Map/group names stay readable.</summary>
  [Fact]
  public void NamedIdentityAndDiagnosticNames() {
    var sourceA = new NamedBindSource<int>(new BindName("same"), new BindSource<int>(_ => 1));
    var sourceB = new NamedBindSource<int>(new BindName("same"), new BindSource<int>(_ => 2));
    var sourceC = new NamedBindSource<int>(new BindName("other"), new BindSource<int>(_ => 1));
    Assert.True(sourceA.Equals(sourceB));
    Assert.True(sourceA.Equals((object) sourceB));
    Assert.True(sourceA == sourceB);
    Assert.False(sourceA.Equals(sourceC));
    Assert.True(sourceA != sourceC);
    Assert.Equal(sourceA.GetHashCode(), sourceB.GetHashCode());
    Assert.Single(new HashSet<NamedBindSource<int>> { sourceA, sourceB });

    Action<TestOptions, int> setterA = (_, _) => { };
    Action<TestOptions, int> setterB = (_, _) => { };
    var targetA = new NamedBindTarget<TestOptions, int>(new BindName("same"), setterA);
    var targetB = new NamedBindTarget<TestOptions, int>(new BindName("same"), setterB);
    var targetC = new NamedBindTarget<TestOptions, int>(new BindName("other"), setterA);
    Assert.True(targetA.Equals(targetB));
    Assert.True(targetA == targetB);
    Assert.False(targetA.Equals(targetC));
    Assert.True(targetA != targetC);
    Assert.Equal(targetA.GetHashCode(), targetB.GetHashCode());
    Assert.Single(new HashSet<NamedBindTarget<TestOptions, int>> { targetA, targetB });

    var namedTarget = new NamedBindTarget<TestOptions, int>(new BindName("targetName"), new BindTarget<TestOptions, int>((o, v) => o.A = v));
    Assert.Equal("same -> targetName", sourceA.BindTo(namedTarget).ToString());

    var root = BindSource.From(new BindName("Root"), () => 1);
    Assert.Equal("Root", root.BindSource.Name.Value);
    var mapped = root.Map(x => x * 2);
    Assert.Equal("Root -> Int32", mapped.BindSource.Name.Value);
    Assert.Equal("Root -> Int32 -> String", mapped.Map(x => x.ToString()).BindSource.Name.Value);

    var a = BindSource.From(new BindName("A"), () => 1);
    var b = BindSource.From(new BindName("B"), () => 2);
    var c = BindSource.From(new BindName("C"), () => 3);
    var group = BindSourceGroup.FromProviders(a, b);
    Assert.Equal("A, B", group.BindSource.Name.Value);
    Assert.Equal("A, B -> Int32", group.Map((x, y) => x + y).BindSource.Name.Value);
    Assert.Equal("A, B, C", BindSourceGroup.FromProviders(group, c).BindSource.Name.Value);
    Assert.Equal("A, B, C, A, B", BindSourceGroup.FromProviders(a, b, c, a, b).BindSource.Name.Value);
  }

  /// <summary>Property lookups validate existence, value type, nullability, and constructor arguments.</summary>
  [Fact]
  public void PropertySourceLookupDiagnostics() {
    var numbers = new PropertyCollection([new Int32Property("Root.Number", 42)]);
    var direct = BindSource<int>.ForPropertyName(new BindName("Root.Number"));
    var named = NamedBindSource<int>.ForPropertyName(new BindName("Root.Number"));
    Assert.Equal("Root.Number", named.Name.Value);
    Assert.Equal(42, direct.Get(numbers));
    Assert.Equal(42, named.Get(numbers));
    ((Int32Property) numbers["Root.Number"]!).Value = 7;
    Assert.Equal(7, direct.Get(numbers));
    Assert.Equal(7, named.Get(numbers));

    var empty = new PropertyCollection();
    var directMissing = Assert.Throws<InvalidOperationException>(
      () => BindSource<int>.ForPropertyName(new BindName("Root.Missing")).Get(empty));
    Assert.Contains("Bind source 'Root.Missing'", directMissing.Message, StringComparison.Ordinal);
    Assert.Contains("does not contain", directMissing.Message, StringComparison.Ordinal);
    Assert.Contains(typeof(int).ToString(), directMissing.Message, StringComparison.Ordinal);

    var strings = new PropertyCollection([new StringProperty("Root.Number", "not a number")]);
    var wrong = Assert.Throws<InvalidOperationException>(() => direct.Get(strings));
    Assert.Contains("StringProperty", wrong.Message, StringComparison.Ordinal);
    Assert.Contains(typeof(string).ToString(), wrong.Message, StringComparison.Ordinal);

    var nullValues = new PropertyCollection([new ImageProperty("Root.Image")]);
    Assert.Null(BindSource<string>.ForPropertyName(new BindName("Root.Image")).Get(nullValues));
    Assert.Null(BindSource<string?>.ForPropertyName(new BindName("Root.Image")).Get(nullValues));
    Assert.Null(BindSource<int?>.ForPropertyName(new BindName("Root.Image")).Get(nullValues));
    Assert.Null(BindSource<object?>.ForPropertyName(new BindName("Root.Image")).Get(nullValues));
    var nullNonnullable = Assert.Throws<InvalidOperationException>(
      () => BindSource<int>.ForPropertyName(new BindName("Root.Image")).Get(nullValues));
    Assert.Contains("value of type 'null'", nullNonnullable.Message, StringComparison.Ordinal);

    Assert.Equal(7, BindSource<int?>.ForPropertyName(new BindName("Root.Number")).Get(numbers));
    Assert.ThrowsAny<ArgumentException>(() => BindSource<int>.ForPropertyName(null!));
    Assert.ThrowsAny<ArgumentException>(() => BindSource<int>.ForPropertyName(new BindName("   ")));
    Assert.ThrowsAny<ArgumentException>(() => NamedBindSource<int>.ForPropertyName(new BindName("")));
    Assert.Throws<ArgumentNullException>(() => direct.Get(null!));

    var flagNode = new UiCheckboxNode(new UiKey("Root.Flag"), true, "Flag");
    Assert.Equal("Root.Flag", flagNode.BindSource.Name.Value);
    var flagProps = new PropertyCollection(flagNode.Properties);
    Assert.True(flagNode.BindSource.Get(flagProps));
    ((BooleanProperty) flagProps["Root.Flag"]!).Value = false;
    Assert.False(flagNode.BindSource.Get(flagProps));
    Assert.Throws<InvalidOperationException>(() => flagNode.BindSource.Get(empty));
    Assert.Throws<InvalidOperationException>(
      () => flagNode.BindSource.Get(new PropertyCollection([new Int32Property("Root.Flag", 1)])));
    Assert.NotNull(flagNode.BuildControl(flagProps));
    Assert.Throws<InvalidOperationException>(() => flagNode.BuildControl(empty));
    Assert.Throws<ArgumentNullException>(() => flagNode.BuildControl(null!));

    var intNode = new UiIntNode(new UiKey("Root.Int"), 3, new InclusiveRange<int>(0, 10));
    var intProps = new PropertyCollection(intNode.Properties);
    Assert.NotNull(intNode.BuildControl(intProps));
    Assert.Equal(3, intNode.BindSource.Get(intProps));
  }

  /// <summary>Duplicate targets fail at registration, failed attempts leave the builder unchanged, and build is once.</summary>
  [Fact]
  public void DuplicateTargetsAndBuildOnce() {
    var ui = new UiBuilder();
    var panel = ui.Panel();
    var a = panel.Int(new UiLocalKey("A"), 4, 0, 10);
    var b = panel.Int(new UiLocalKey("B"), 6, 0, 10);
    var builder = new PluginModelBuilder<TestOptions>(ui);
    builder.Bind(a, options => options.A);
    var duplicate = Assert.Throws<InvalidOperationException>(() => builder.Bind(b, x => x.A));
    Assert.Contains("TestOptions.A", duplicate.Message, StringComparison.Ordinal);
    builder.Bind(b, x => x.B);
    var model = builder.Build();
    Assert.Equal(2, model.Bindings.Count);
    var options = new TestOptions();
    var props = model.Ui.CreatePropertyCollection();
    model.Apply(props, options);
    Assert.Equal(4, options.A);
    Assert.Equal(6, options.B);

    var derivedUi = new UiBuilder();
    var derivedPanel = derivedUi.Panel();
    var derivedA = derivedPanel.Int(new UiLocalKey("A"), 1, 0, 10);
    var derivedB = derivedPanel.Int(new UiLocalKey("B"), 2, 0, 10);
    var derivedBuilder = new PluginModelBuilder<TestOptions>(derivedUi);
    derivedBuilder.BindDerived(derivedA, derivedB, (x, y) => x + y, x => x.A);
    Assert.Throws<InvalidOperationException>(
      () => derivedBuilder.BindDerived(derivedA, derivedB, (x, y) => x * y, x => x.A));
    derivedBuilder.BindDerived(derivedA, derivedB, (x, y) => x * y, x => x.B);

    var built = derivedBuilder.Build();
    Assert.Throws<InvalidOperationException>(() => derivedBuilder.Build());
    Assert.Throws<InvalidOperationException>(() => derivedBuilder.Bind(derivedA, x => x.A));
    Assert.Throws<InvalidOperationException>(() => derivedBuilder.BindReaction(derivedA, (_, _) => { }));
    Assert.Throws<InvalidOperationException>(
      () => derivedBuilder.BindDerived(derivedA, derivedB, (x, y) => x + y, x => x.A));
    Assert.Equal(2, built.Bindings.Count);
  }
}
