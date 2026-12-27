using System;
using catiqueue.PaintDotNet.Toolkit.Plugins;
using catiqueue.PaintDotNet.Toolkit.UI;
using catiqueue.PaintDotNet.Toolkit.UI.Builders;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values;
using PaintDotNet.IndirectUI;
using PaintDotNet.PropertySystem;
using Xunit;

namespace catiqueue.PaintDotNet.Toolkit.Tests.UI;

/// <summary>Tests safe control-property configuration on builders.</summary>
public sealed class ControlConfigurationTests {
  private enum TestTabs {
    First,
    Second
  }

  private static ControlInfo BuildControl(UiBuilder ui) {
    var compiled = new CompiledUi(ui.Build());
    return compiled.BuildControl(compiled.CreatePropertyCollection());
  }

  private static PropertyControlInfo GetPropertyControl(ControlInfo control, string name) {
    var found = FindPropertyControl(control, name);
    if (found is not null)
      return found;
    throw new InvalidOperationException($"Property control '{name}' was not found.");
  }

  private static PropertyControlInfo? FindPropertyControl(ControlInfo control, string name) {
    if (control is PropertyControlInfo propertyControl && propertyControl.Property.Name == name)
      return propertyControl;
    foreach (var child in control.ChildControls) {
      var found = FindPropertyControl(child, name);
      if (found is not null)
        return found;
    }
    return null;
  }

  private static T GetControlProperty<T>(PropertyControlInfo control, ControlInfoPropertyNames name)
    where T : Property {
    Assert.True(
      control.ControlProperties.TryGetProperty(name, out var property),
      $"Control '{control.Property.Name}' does not contain property '{name}'.");
    return Assert.IsType<T>(property);
  }

  /// <summary>Slider builders expose only slider control settings.</summary>
  [Fact]
  public void SliderBuildersApplyControlSettings() {
    var ui = new UiBuilder();
    var root = ui.Panel();
    root.Int("Int")
      .Range(0, 100)
      .Description("Int description")
      .ShowHeaderLine(false)
      .ShowResetButton(false)
      .SliderSmallChange(2)
      .SliderLargeChange(10)
      .UpDownIncrement(3)
      .SliderShowTickMarks(true)
      .RangeWraps(true)
      .SliderStyle(UiSliderStyle.Hue);
    root.Double("Double")
      .Range(0d, 1d)
      .Description("Double description")
      .ShowHeaderLine(false)
      .ShowResetButton(false)
      .SliderSmallChange(0.1)
      .SliderLargeChange(0.5)
      .UpDownIncrement(0.25)
      .SliderShowTickMarks(true)
      .RangeWraps(true)
      .DecimalPlaces(3)
      .UseExponentialScale(true)
      .ExponentialScale(4d);

    var control = BuildControl(ui);

    var intControl = GetPropertyControl(control, "Root.Int");
    Assert.Equal(PropertyControlType.Slider, intControl.ControlType.Value);
    Assert.Equal("Int description", GetControlProperty<StringProperty>(intControl, ControlInfoPropertyNames.Description).Value);
    Assert.False(GetControlProperty<BooleanProperty>(intControl, ControlInfoPropertyNames.ShowHeaderLine).Value);
    Assert.False(GetControlProperty<BooleanProperty>(intControl, ControlInfoPropertyNames.ShowResetButton).Value);
    Assert.Equal(2, GetControlProperty<Int32Property>(intControl, ControlInfoPropertyNames.SliderSmallChange).Value);
    Assert.Equal(10, GetControlProperty<Int32Property>(intControl, ControlInfoPropertyNames.SliderLargeChange).Value);
    Assert.Equal(3, GetControlProperty<Int32Property>(intControl, ControlInfoPropertyNames.UpDownIncrement).Value);
    Assert.True(GetControlProperty<BooleanProperty>(intControl, ControlInfoPropertyNames.SliderShowTickMarks).Value);
    Assert.True(GetControlProperty<BooleanProperty>(intControl, ControlInfoPropertyNames.RangeWraps).Value);
    Assert.Equal((int) SliderControlStyle.Hue, GetControlProperty<Int32Property>(intControl, ControlInfoPropertyNames.ControlStyle).Value);

    var doubleControl = GetPropertyControl(control, "Root.Double");
    Assert.Equal(PropertyControlType.Slider, doubleControl.ControlType.Value);
    Assert.Equal("Double description", GetControlProperty<StringProperty>(doubleControl, ControlInfoPropertyNames.Description).Value);
    Assert.False(GetControlProperty<BooleanProperty>(doubleControl, ControlInfoPropertyNames.ShowHeaderLine).Value);
    Assert.False(GetControlProperty<BooleanProperty>(doubleControl, ControlInfoPropertyNames.ShowResetButton).Value);
    Assert.Equal(0.1, GetControlProperty<DoubleProperty>(doubleControl, ControlInfoPropertyNames.SliderSmallChange).Value);
    Assert.Equal(0.5, GetControlProperty<DoubleProperty>(doubleControl, ControlInfoPropertyNames.SliderLargeChange).Value);
    Assert.Equal(0.25, GetControlProperty<DoubleProperty>(doubleControl, ControlInfoPropertyNames.UpDownIncrement).Value);
    Assert.True(GetControlProperty<BooleanProperty>(doubleControl, ControlInfoPropertyNames.SliderShowTickMarks).Value);
    Assert.True(GetControlProperty<BooleanProperty>(doubleControl, ControlInfoPropertyNames.RangeWraps).Value);
    Assert.Equal(3, GetControlProperty<Int32Property>(doubleControl, ControlInfoPropertyNames.DecimalPlaces).Value);
    Assert.True(GetControlProperty<BooleanProperty>(doubleControl, ControlInfoPropertyNames.UseExponentialScale).Value);
    Assert.Equal(4d, GetControlProperty<DoubleProperty>(doubleControl, ControlInfoPropertyNames.ExponentialScale).Value);
  }

  /// <summary>Checkbox, color-wheel, and seed builders apply their concept-specific settings.</summary>
  [Fact]
  public void DefaultBuildersApplyControlSettings() {
    var ui = new UiBuilder();
    var root = ui.Panel();
    root.Checkbox("Check")
      .Description("Check description")
      .ShowHeaderLine(false)
      .Footnote("Check footnote");
    root.Colorwheel("Color")
      .Description("Color description")
      .ShowHeaderLine(false)
      .ShowResetButton(false);
    root.Seed("Seed").ButtonText("Reseed").Description("Seed description").ShowHeaderLine(false);

    var control = BuildControl(ui);

    var checkControl = GetPropertyControl(control, "Root.Check");
    Assert.Equal(PropertyControlType.CheckBox, checkControl.ControlType.Value);
    Assert.Equal("Check description", GetControlProperty<StringProperty>(checkControl, ControlInfoPropertyNames.Description).Value);
    Assert.False(GetControlProperty<BooleanProperty>(checkControl, ControlInfoPropertyNames.ShowHeaderLine).Value);
    Assert.Equal("Check footnote", GetControlProperty<StringProperty>(checkControl, ControlInfoPropertyNames.Footnote).Value);

    var colorControl = GetPropertyControl(control, "Root.Color");
    Assert.Equal(PropertyControlType.ColorWheel, colorControl.ControlType.Value);
    Assert.Equal("Color description", GetControlProperty<StringProperty>(colorControl, ControlInfoPropertyNames.Description).Value);
    Assert.False(GetControlProperty<BooleanProperty>(colorControl, ControlInfoPropertyNames.ShowHeaderLine).Value);
    Assert.False(GetControlProperty<BooleanProperty>(colorControl, ControlInfoPropertyNames.ShowResetButton).Value);

    var seedControl = GetPropertyControl(control, "Root.Seed");
    Assert.Equal(PropertyControlType.IncrementButton, seedControl.ControlType.Value);
    Assert.Equal("Reseed", GetControlProperty<StringProperty>(seedControl, ControlInfoPropertyNames.ButtonText).Value);
    Assert.Equal("Seed description", GetControlProperty<StringProperty>(seedControl, ControlInfoPropertyNames.Description).Value);
    Assert.False(GetControlProperty<BooleanProperty>(seedControl, ControlInfoPropertyNames.ShowHeaderLine).Value);
  }

  /// <summary>Choice-list builders apply dropdown settings on both explicit and enum lists.</summary>
  [Fact]
  public void ChoiceListBuildersApplyControlSettings() {
    var ui = new UiBuilder();
    var root = ui.Panel();
    root.ChoiceList<int>("DropDown")
      .Choices(UiChoiceListNodeChoice.Create(1, "One"))
      .Description("DropDown description")
      .ShowHeaderLine(false)
      .Multiline(false)
      .Footnote("DropDown footnote");
    root.ChoiceListFromEnum<TestTabs>("Enum")
      .Description("Enum description")
      .ShowHeaderLine(false)
      .Multiline(false)
      .Footnote("Enum footnote");

    var control = BuildControl(ui);

    var dropDownControl = GetPropertyControl(control, "Root.DropDown");
    Assert.Equal(PropertyControlType.DropDown, dropDownControl.ControlType.Value);
    Assert.Equal("DropDown description", GetControlProperty<StringProperty>(dropDownControl, ControlInfoPropertyNames.Description).Value);
    Assert.False(GetControlProperty<BooleanProperty>(dropDownControl, ControlInfoPropertyNames.ShowHeaderLine).Value);
    Assert.False(GetControlProperty<BooleanProperty>(dropDownControl, ControlInfoPropertyNames.Multiline).Value);
    Assert.Equal("DropDown footnote", GetControlProperty<StringProperty>(dropDownControl, ControlInfoPropertyNames.Footnote).Value);

    var enumControl = GetPropertyControl(control, "Root.Enum");
    Assert.Equal(PropertyControlType.DropDown, enumControl.ControlType.Value);
    Assert.Equal("Enum description", GetControlProperty<StringProperty>(enumControl, ControlInfoPropertyNames.Description).Value);
    Assert.False(GetControlProperty<BooleanProperty>(enumControl, ControlInfoPropertyNames.ShowHeaderLine).Value);
    Assert.False(GetControlProperty<BooleanProperty>(enumControl, ControlInfoPropertyNames.Multiline).Value);
    Assert.Equal("Enum footnote", GetControlProperty<StringProperty>(enumControl, ControlInfoPropertyNames.Footnote).Value);
  }

  /// <summary>Invalid control setting ranges are rejected.</summary>
  [Fact]
  public void ControlConfigurationValidatesRanges() {
    var ui = new UiBuilder();
    var root = ui.Panel();
    var intBuilder = root.Int("Int").Range(0, 10);
    Assert.Throws<ArgumentOutOfRangeException>(() => intBuilder.SliderSmallChange(0));
    Assert.Throws<ArgumentOutOfRangeException>(() => intBuilder.SliderLargeChange(-1));
    Assert.Throws<ArgumentOutOfRangeException>(() => intBuilder.UpDownIncrement(0));

    var doubleBuilder = root.Double("Double").Range(0d, 1d);
    Assert.Throws<ArgumentOutOfRangeException>(() => doubleBuilder.DecimalPlaces(-1));
    Assert.Throws<ArgumentOutOfRangeException>(() => doubleBuilder.DecimalPlaces(16));
    Assert.Throws<ArgumentOutOfRangeException>(() => doubleBuilder.SliderSmallChange(0d));
    Assert.Throws<ArgumentOutOfRangeException>(() => doubleBuilder.SliderLargeChange(double.NaN));
    Assert.Throws<ArgumentOutOfRangeException>(() => doubleBuilder.UpDownIncrement(double.PositiveInfinity));
    Assert.Throws<ArgumentOutOfRangeException>(() => doubleBuilder.ExponentialScale(0d));
  }

  /// <summary>Control settings reject duplicate configuration.</summary>
  [Fact]
  public void ControlConfigurationRejectsDuplicateSettings() {
    var ui = new UiBuilder();
    var root = ui.Panel();
    var intBuilder = root.Int("Int")
      .Range(0, 10)
      .Description("Description")
      .ShowHeaderLine(false)
      .SliderSmallChange(2)
      .SliderLargeChange(5);
    Assert.Throws<InvalidOperationException>(() => intBuilder.Description("Other"));
    Assert.Throws<InvalidOperationException>(() => intBuilder.ShowHeaderLine(true));
    Assert.Throws<InvalidOperationException>(() => intBuilder.SliderSmallChange(3));
    Assert.Throws<InvalidOperationException>(() => intBuilder.SliderLargeChange(6));

    var checkboxBuilder = root.Checkbox("Check").Footnote("Note");
    Assert.Throws<InvalidOperationException>(() => checkboxBuilder.Footnote("Other"));

    var choiceBuilder = root.ChoiceList<int>("Choice")
      .Choices(UiChoiceListNodeChoice.Create(1, "One"))
      .Multiline(false)
      .Description("Description");
    Assert.Throws<InvalidOperationException>(() => choiceBuilder.Multiline(true));
    Assert.Throws<InvalidOperationException>(() => choiceBuilder.Description("Other"));
  }
}
