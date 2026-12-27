using System;
using catiqueue.PaintDotNet.Toolkit.UI;
using PaintDotNet.IndirectUI;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;

/// <summary>
/// Safe control-property configuration collected by a builder and applied to a Paint.NET
/// <see cref="PropertyControlInfo"/> when the control is created. Each builder concept only
/// exposes the settings valid for its control type.
/// </summary>
internal sealed class UiControlConfiguration {
  private readonly UiKey _key;
  private PropertyControlType? _controlType;
  private string? _description;
  private bool? _showHeaderLine;
  private bool? _showResetButton;
  private double? _sliderSmallChange;
  private double? _sliderLargeChange;
  private double? _upDownIncrement;
  private bool? _sliderShowTickMarks;
  private bool? _rangeWraps;
  private int? _decimalPlaces;
  private bool? _useExponentialScale;
  private double? _exponentialScale;
  private string? _footnote;
  private bool? _multiline;
  private int? _sliderStyle;

  public UiControlConfiguration(UiKey key) {
    ArgumentNullException.ThrowIfNull(key);
    _key = key;
  }

  /// <summary>Whether any control configuration was requested.</summary>
  public bool IsEmpty =>
    _controlType is null &&
    _description is null &&
    _showHeaderLine is null &&
    _showResetButton is null &&
    _sliderSmallChange is null &&
    _sliderLargeChange is null &&
    _upDownIncrement is null &&
    _sliderShowTickMarks is null &&
    _rangeWraps is null &&
    _decimalPlaces is null &&
    _useExponentialScale is null &&
    _exponentialScale is null &&
    _footnote is null &&
    _multiline is null &&
    _sliderStyle is null;

  internal void SetControlType(PropertyControlType controlType) {
    ThrowIfConfigured(_controlType is not null, "control type");
    _controlType = controlType;
  }

  public void SetDescription(string description) {
    ArgumentNullException.ThrowIfNull(description);
    ThrowIfConfigured(_description is not null, "description");
    _description = description;
  }

  public void SetShowHeaderLine(bool showHeaderLine) {
    ThrowIfConfigured(_showHeaderLine is not null, "show header line");
    _showHeaderLine = showHeaderLine;
  }

  public void SetShowResetButton(bool showResetButton) {
    ThrowIfConfigured(_showResetButton is not null, "show reset button");
    _showResetButton = showResetButton;
  }

  public void SetSliderSmallChange(double smallChange) {
    ThrowIfConfigured(_sliderSmallChange is not null, "slider small change");
    _sliderSmallChange = smallChange;
  }

  public void SetSliderLargeChange(double largeChange) {
    ThrowIfConfigured(_sliderLargeChange is not null, "slider large change");
    _sliderLargeChange = largeChange;
  }

  public void SetUpDownIncrement(double increment) {
    ThrowIfConfigured(_upDownIncrement is not null, "up/down increment");
    _upDownIncrement = increment;
  }

  public void SetSliderShowTickMarks(bool showTickMarks) {
    ThrowIfConfigured(_sliderShowTickMarks is not null, "slider tick marks");
    _sliderShowTickMarks = showTickMarks;
  }

  public void SetRangeWraps(bool rangeWraps) {
    ThrowIfConfigured(_rangeWraps is not null, "range wrapping");
    _rangeWraps = rangeWraps;
  }

  public void SetDecimalPlaces(int decimalPlaces) {
    ThrowIfConfigured(_decimalPlaces is not null, "decimal places");
    _decimalPlaces = decimalPlaces;
  }

  public void SetUseExponentialScale(bool useExponentialScale) {
    ThrowIfConfigured(_useExponentialScale is not null, "exponential scale");
    _useExponentialScale = useExponentialScale;
  }

  public void SetExponentialScale(double exponentialScale) {
    ThrowIfConfigured(_exponentialScale is not null, "exponential scale");
    _exponentialScale = exponentialScale;
  }

  public void SetFootnote(string footnote) {
    ArgumentNullException.ThrowIfNull(footnote);
    ThrowIfConfigured(_footnote is not null, "footnote");
    _footnote = footnote;
  }

  public void SetMultiline(bool multiline) {
    ThrowIfConfigured(_multiline is not null, "multiline");
    _multiline = multiline;
  }

  public void SetSliderStyle(int sliderStyle) {
    ThrowIfConfigured(_sliderStyle is not null, "slider style");
    _sliderStyle = sliderStyle;
  }

  /// <summary>Applies the configured control type first, then all configured control properties.</summary>
  public void Apply(PropertyControlInfo control) {
    ArgumentNullException.ThrowIfNull(control);
    if (_controlType is { } controlType)
      control.ControlType.Value = controlType;
    if (_description is not null)
      SetString(control, ControlInfoPropertyNames.Description, _description);
    if (_showHeaderLine is { } showHeaderLine)
      SetBoolean(control, ControlInfoPropertyNames.ShowHeaderLine, showHeaderLine);
    if (_showResetButton is { } showResetButton)
      SetBoolean(control, ControlInfoPropertyNames.ShowResetButton, showResetButton);
    if (_sliderSmallChange is { } sliderSmallChange)
      SetNumeric(control, ControlInfoPropertyNames.SliderSmallChange, sliderSmallChange);
    if (_sliderLargeChange is { } sliderLargeChange)
      SetNumeric(control, ControlInfoPropertyNames.SliderLargeChange, sliderLargeChange);
    if (_upDownIncrement is { } upDownIncrement)
      SetNumeric(control, ControlInfoPropertyNames.UpDownIncrement, upDownIncrement);
    if (_sliderShowTickMarks is { } sliderShowTickMarks)
      SetBoolean(control, ControlInfoPropertyNames.SliderShowTickMarks, sliderShowTickMarks);
    if (_rangeWraps is { } rangeWraps)
      SetBoolean(control, ControlInfoPropertyNames.RangeWraps, rangeWraps);
    if (_decimalPlaces is { } decimalPlaces)
      SetInt(control, ControlInfoPropertyNames.DecimalPlaces, decimalPlaces);
    if (_useExponentialScale is { } useExponentialScale)
      SetBoolean(control, ControlInfoPropertyNames.UseExponentialScale, useExponentialScale);
    if (_exponentialScale is { } exponentialScale)
      SetDouble(control, ControlInfoPropertyNames.ExponentialScale, exponentialScale);
    if (_footnote is not null)
      SetString(control, ControlInfoPropertyNames.Footnote, _footnote);
    if (_multiline is { } multiline)
      SetBoolean(control, ControlInfoPropertyNames.Multiline, multiline);
    if (_sliderStyle is { } sliderStyle)
      SetInt(control, ControlInfoPropertyNames.ControlStyle, sliderStyle);
  }

  private void ThrowIfConfigured(bool configured, string settingName) {
    if (configured)
      throw new InvalidOperationException(
        $"UI builder '{_key}' {settingName} has already been configured.");
  }

  private static Property RequireProperty(PropertyControlInfo control, ControlInfoPropertyNames name) {
    if (!control.ControlProperties.TryGetProperty(name, out var property) || property is null) {
      throw new InvalidOperationException(
        $"Control for property '{control.Property.Name}' does not provide a '{name}' control property.");
    }
    return property;
  }

  private static void SetString(PropertyControlInfo control, ControlInfoPropertyNames name, string value) {
    var property = RequireProperty(control, name);
    if (property is not StringProperty stringProperty)
      throw new InvalidOperationException(
        $"Control property '{name}' for '{control.Property.Name}' is not a string property.");
    stringProperty.Value = value;
  }

  private static void SetBoolean(PropertyControlInfo control, ControlInfoPropertyNames name, bool value) {
    var property = RequireProperty(control, name);
    if (property is not BooleanProperty booleanProperty)
      throw new InvalidOperationException(
        $"Control property '{name}' for '{control.Property.Name}' is not a boolean property.");
    booleanProperty.Value = value;
  }

  private static void SetInt(PropertyControlInfo control, ControlInfoPropertyNames name, int value) {
    var property = RequireProperty(control, name);
    if (property is not Int32Property intProperty)
      throw new InvalidOperationException(
        $"Control property '{name}' for '{control.Property.Name}' is not an integer property.");
    if (value < intProperty.MinValue || value > intProperty.MaxValue) {
      throw new ArgumentOutOfRangeException(
        nameof(value), value,
        $"Control property '{name}' for '{control.Property.Name}' must be within [{intProperty.MinValue}, {intProperty.MaxValue}].");
    }
    intProperty.Value = value;
  }

  private static void SetDouble(PropertyControlInfo control, ControlInfoPropertyNames name, double value) {
    var property = RequireProperty(control, name);
    if (property is not DoubleProperty doubleProperty)
      throw new InvalidOperationException(
        $"Control property '{name}' for '{control.Property.Name}' is not a floating-point property.");
    if (!double.IsFinite(value) || value < doubleProperty.MinValue || value > doubleProperty.MaxValue) {
      throw new ArgumentOutOfRangeException(
        nameof(value), value,
        $"Control property '{name}' for '{control.Property.Name}' must be finite and within [{doubleProperty.MinValue}, {doubleProperty.MaxValue}].");
    }
    doubleProperty.Value = value;
  }

  private static void SetNumeric(PropertyControlInfo control, ControlInfoPropertyNames name, double value) {
    var property = RequireProperty(control, name);
    if (property is Int32Property intProperty) {
      if (!double.IsFinite(value) || value != System.Math.Truncate(value) ||
          value < int.MinValue || value > int.MaxValue) {
        throw new ArgumentOutOfRangeException(
          nameof(value), value,
          $"Control property '{name}' for '{control.Property.Name}' requires an integer value.");
      }
      var intValue = (int)value;
      if (intValue < intProperty.MinValue || intValue > intProperty.MaxValue) {
        throw new ArgumentOutOfRangeException(
          nameof(value), value,
          $"Control property '{name}' for '{control.Property.Name}' must be within [{intProperty.MinValue}, {intProperty.MaxValue}].");
      }
      intProperty.Value = intValue;
      return;
    }
    if (property is DoubleProperty doubleProperty) {
      if (!double.IsFinite(value) || value < doubleProperty.MinValue || value > doubleProperty.MaxValue) {
        throw new ArgumentOutOfRangeException(
          nameof(value), value,
          $"Control property '{name}' for '{control.Property.Name}' must be finite and within [{doubleProperty.MinValue}, {doubleProperty.MaxValue}].");
      }
      doubleProperty.Value = value;
      return;
    }
    throw new InvalidOperationException(
      $"Control property '{name}' for '{control.Property.Name}' is not numeric.");
  }
}
