using catiqueue.PaintDotNet.Toolkit.Math;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values.Sliders;

/// <summary>
/// A floating-point slider node backed by a Paint.NET <see cref="DoubleProperty"/>.
/// The range is validated/default-checked by the slider base class.
/// </summary>
public sealed class UiDoubleNode : UiSliderNodeBase<double> {
  /// <summary>Creates a double slider with its key, default value, range, and optional display name.</summary>
  public UiDoubleNode(string key, double defaultValue, InclusiveRange<double> valueRange, string? displayName = null)
    : base(key, defaultValue, valueRange, displayName) {
    Property = new DoubleProperty(key, defaultValue, valueRange.Min, valueRange.Max);
  }

  /// <summary>Creates a double slider whose default is the lower bound of the range.</summary>
  public UiDoubleNode(string key, InclusiveRange<double> valueRange, string? displayName = null)
    : this(key, valueRange.Min, valueRange, displayName) { }

  /// <inheritdoc />
  public override Property Property { get; }
}
