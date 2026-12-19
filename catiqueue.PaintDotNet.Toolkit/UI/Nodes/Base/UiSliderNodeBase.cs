using System.Numerics;
using catiqueue.PaintDotNet.Toolkit.Math;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;

public abstract class UiSliderNodeBase<T> : UiValueNodeBase<T> where T : INumber<T> {
  public InclusiveRange<T> ValueRange { get; }

  protected UiSliderNodeBase(string key, T defaultValue, InclusiveRange<T> valueRange, string? displayName = null)
    : base(key, defaultValue, displayName) {
    if (!valueRange.Contains(defaultValue))
      throw new System.ArgumentOutOfRangeException(
        nameof(defaultValue), defaultValue, $"The default value must be within the range [{valueRange.Min}, {valueRange.Max}].");
    ValueRange = valueRange;
  }

  protected UiSliderNodeBase(string key, InclusiveRange<T> valueRange, string? displayName = null)
    : this(key, valueRange.Min, valueRange, displayName) { }
}
