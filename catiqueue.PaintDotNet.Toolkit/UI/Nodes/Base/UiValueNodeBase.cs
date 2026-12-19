using System;
using System.Collections.Generic;
using catiqueue.PaintDotNet.Toolkit.Binding;
using PaintDotNet.IndirectUI;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;

/// <summary>
/// Base class for leaf nodes that represent a single editable value. Concrete nodes
/// create their specific <see cref="Property"/> in the constructor; this base handles
/// defaults, display-name customization, and exposing the property as a bind source.
/// </summary>
public abstract class UiValueNodeBase<T> : UiNodeBase, IUiValueNode<T> {
  /// <summary>The initial value used when creating the property.</summary>
  public T Default { get; }

  /// <summary>Optional label shown by Paint.NET for this value control.</summary>
  public string? DisplayName { get; }

  /// <summary>Control configuration actions applied when the control is built.</summary>
  protected ControlCustomizer<PropertyControlInfo> controlCustomizer = new();

  /// <summary>
  /// How a display name is applied to this node's control. Most controls use the standard
  /// DisplayName control property; special nodes like the seed button override this.
  /// </summary>
  protected virtual Action<PropertyControlInfo, string> DisplayNameAction
    => (control, name) => control.ControlProperties[ControlInfoPropertyNames.DisplayName]!.Value = name;

  /// <summary>The single Paint.NET property backing this node.</summary>
  protected abstract Property Property { get; }

  /// <summary>A value node contributes exactly its backing property.</summary>
  public override IEnumerable<Property> Properties => [Property];

  /// <summary>
  /// Reads this node's current value directly from the property collection. Because each
  /// node owns its property shape, this source keeps node-specific extraction in one place.
  /// </summary>
  public INamedBindSource<T> BindSource { get; }

  protected UiValueNodeBase(string key, T defaultValue, string? displayName = null) : base(key) {
    Default = defaultValue;
    DisplayName = displayName;
    if (displayName is not null)
      controlCustomizer.AddConfig(nameof(DisplayName), control => DisplayNameAction(control, displayName));
    // The property name is the node key, so the bind source reads props[Key] lazily.
    BindSource = new NamedBindSource<T>(Key, BindSource<T>.ForPropertyName(Key));
  }

  /// <summary>Finds the property control for this node and applies any customizations.</summary>
  public override ControlInfo BuildControl(PropertyCollection props)
    => controlCustomizer.ApplyConfig(PropertyControlInfo.CreateFor(props[Key]!));
}
