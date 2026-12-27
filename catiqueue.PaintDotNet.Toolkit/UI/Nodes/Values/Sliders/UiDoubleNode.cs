using catiqueue.PaintDotNet.Toolkit.Math;
using catiqueue.PaintDotNet.Toolkit.UI;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values.Sliders;

/// <summary>
/// A floating-point slider node backed by a Paint.NET <see cref="DoubleProperty"/>.
/// The range is validated/default-checked by the slider base class.
/// </summary>
public sealed class UiDoubleNode : UiSliderNodeBase<double> {
  /// <summary>Creates a double slider with its key, default value, range, and optional display name.</summary>
  public UiDoubleNode(UiKey key, double defaultValue, InclusiveRange<double> valueRange, string? displayName = null)
    : this(key, defaultValue, valueRange, displayName, null) { }

  internal UiDoubleNode(
      UiKey key, double defaultValue, InclusiveRange<double> valueRange, string? displayName,
      UiControlConfiguration? controlConfiguration)
    : base(key, defaultValue, valueRange, displayName, controlConfiguration) {
    Property = new DoubleProperty(key.Value, defaultValue, valueRange.Min, valueRange.Max);
  }

  /// <summary>Creates a double slider with a full key string, default value, range, and optional display name.</summary>
  public UiDoubleNode(string key, double defaultValue, InclusiveRange<double> valueRange, string? displayName = null)
    : this(UiKey.Create(key, nameof(key)), defaultValue, valueRange, displayName) { }

  /// <summary>Creates a double slider whose default is the lower bound of the range.</summary>
  public UiDoubleNode(UiKey key, InclusiveRange<double> valueRange, string? displayName = null)
    : this(key, valueRange.Min, valueRange, displayName) { }

  /// <summary>Creates a double slider with a full key string whose default is the lower bound.</summary>
  public UiDoubleNode(string key, InclusiveRange<double> valueRange, string? displayName = null)
    : this(UiKey.Create(key, nameof(key)), valueRange, displayName) { }

  /// <inheritdoc />
  public override Property Property { get; }
}
