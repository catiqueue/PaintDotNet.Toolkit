using System.Numerics;
using catiqueue.PaintDotNet.Toolkit.Math;
using catiqueue.PaintDotNet.Toolkit.UI;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;

/// <summary>
/// Shared construction-time validation for numeric slider nodes. It checks that the
/// default value is inside the slider range, since both integer and double sliders
/// rely on that invariant when creating their Paint.NET properties.
/// </summary>
public abstract class UiSliderNodeBase<T> : UiValueNodeBase<T> where T : INumber<T> {
  /// <summary>The inclusive valid range for the slider value.</summary>
  public InclusiveRange<T> ValueRange { get; }

  /// <summary>Creates a slider node with the supplied default value and validated range.</summary>
  protected UiSliderNodeBase(UiKey key, T defaultValue, InclusiveRange<T> valueRange, string? displayName = null)
    : this(key, defaultValue, valueRange, displayName, null) { }

  /// <summary>Creates a slider node with optional internal control configuration.</summary>
  private protected UiSliderNodeBase(
      UiKey key, T defaultValue, InclusiveRange<T> valueRange, string? displayName,
      UiControlConfiguration? controlConfiguration)
    : base(key, defaultValue, displayName, controlConfiguration) {
    if (!valueRange.Contains(defaultValue))
      throw new System.ArgumentOutOfRangeException(
        nameof(defaultValue), defaultValue, $"The default value must be within the range [{valueRange.Min}, {valueRange.Max}].");
    ValueRange = valueRange;
  }

  /// <summary>Creates a slider that defaults to the lower bound of its range.</summary>
  protected UiSliderNodeBase(UiKey key, InclusiveRange<T> valueRange, string? displayName = null)
    : this(key, valueRange.Min, valueRange, displayName) { }

  /// <summary>Creates a slider node with a full key string, default value, and validated range.</summary>
  protected UiSliderNodeBase(string key, T defaultValue, InclusiveRange<T> valueRange, string? displayName = null)
    : this(UiKey.Create(key, nameof(key)), defaultValue, valueRange, displayName) { }

  /// <summary>Creates a slider node with a full key string that defaults to the range minimum.</summary>
  protected UiSliderNodeBase(string key, InclusiveRange<T> valueRange, string? displayName = null)
    : this(UiKey.Create(key, nameof(key)), valueRange, displayName) { }
}
