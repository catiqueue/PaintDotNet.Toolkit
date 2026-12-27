using catiqueue.PaintDotNet.Toolkit.Math;
using catiqueue.PaintDotNet.Toolkit.UI;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values.Sliders;

/// <summary>
/// An integer slider node backed by a Paint.NET <see cref="Int32Property"/>.
/// The range is validated/default-checked by the slider base class.
/// </summary>
public class UiIntNode : UiSliderNodeBase<int> {
  /// <summary>Creates an integer slider with its key, default value, range, and optional display name.</summary>
  public UiIntNode(UiKey key, int defaultValue, InclusiveRange<int> valueRange, string? displayName = null)
    : this(key, defaultValue, valueRange, displayName, null) { }

  internal UiIntNode(
      UiKey key, int defaultValue, InclusiveRange<int> valueRange, string? displayName,
      UiControlConfiguration? controlConfiguration)
    : base(key, defaultValue, valueRange, displayName, controlConfiguration) {
    Property = new Int32Property(key.Value, defaultValue, valueRange.Min, valueRange.Max);
  }

  /// <summary>Creates an integer slider with a full key string, default value, range, and optional display name.</summary>
  public UiIntNode(string key, int defaultValue, InclusiveRange<int> valueRange, string? displayName = null)
    : this(UiKey.Create(key, nameof(key)), defaultValue, valueRange, displayName) { }

  /// <summary>Creates an integer slider whose default is the lower bound of the range.</summary>
  public UiIntNode(UiKey key, InclusiveRange<int> valueRange, string? displayName = null)
    : this(key, valueRange.Min, valueRange, displayName) { }

  /// <summary>Creates an integer slider with a full key string whose default is the lower bound.</summary>
  public UiIntNode(string key, InclusiveRange<int> valueRange, string? displayName = null)
    : this(UiKey.Create(key, nameof(key)), valueRange, displayName) { }

  /// <inheritdoc />
  public override Property Property { get; }
}
