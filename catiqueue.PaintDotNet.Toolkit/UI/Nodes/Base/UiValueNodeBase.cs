using System;
using System.Collections.Generic;
using catiqueue.PaintDotNet.Toolkit.Binding;
using catiqueue.PaintDotNet.Toolkit.UI;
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
  protected readonly ControlCustomizer<PropertyControlInfo> controlCustomizer = new();

  /// <summary>
  /// How a display name is applied to this node's control. Most controls use the standard
  /// DisplayName control property; special nodes like the seed button override this.
  /// </summary>
  protected virtual Action<PropertyControlInfo, string> DisplayNameAction
    => (control, name) => RequireControlProperty(control, ControlInfoPropertyNames.DisplayName).Value = name;

  /// <summary>
  /// Looks up a required control property on a built Paint.NET control and throws a descriptive
  /// exception when the control type does not provide that property.
  /// </summary>
  protected static Property RequireControlProperty(PropertyControlInfo control, ControlInfoPropertyNames name) {
    ArgumentNullException.ThrowIfNull(control);
    if (!control.ControlProperties.TryGetProperty(name, out var property) || property is null) {
      throw new InvalidOperationException(
        $"Control for property '{control.Property.Name}' does not provide a '{name}' control property.");
    }
    return property;
  }

  /// <summary>
  /// The single Paint.NET property backing this node. Exposed publicly for diagnostics
  /// and tests; node construction still owns the property shape.
  /// </summary>
  public abstract Property Property { get; }

  /// <summary>A value node contributes exactly its backing property.</summary>
  public override IEnumerable<Property> Properties => [Property];

  /// <summary>
  /// Reads this node's current value directly from the property collection. Because each
  /// node owns its property shape, this source keeps node-specific extraction in one place.
  /// </summary>
  public INamedBindSource<T> BindSource { get; }

  /// <summary>Creates a leaf value node with its key, initial default value, and optional display name.</summary>
  protected UiValueNodeBase(UiKey key, T defaultValue, string? displayName = null)
    : this(key, defaultValue, displayName, null) { }

  /// <summary>Creates a leaf value node with optional internal control configuration.</summary>
  private protected UiValueNodeBase(
      UiKey key, T defaultValue, string? displayName, UiControlConfiguration? controlConfiguration)
    : base(key) {
    Default = defaultValue;
    DisplayName = displayName;
    // Apply control-type changes before display-name and other control-specific settings because
    // Paint.NET replaces the control-properties bag when the control type changes.
    if (controlConfiguration is not null && !controlConfiguration.IsEmpty)
      controlCustomizer.AddConfig("ControlConfiguration", control => controlConfiguration.Apply(control));
    if (displayName is not null)
      controlCustomizer.AddConfig(nameof(DisplayName), control => DisplayNameAction(control, displayName));
    // The property name is the node key, so the bind source reads that property lazily
    // and reports lookup/type failures with this node's key as the source name.
    var bindName = new BindName(Key.Value);
    BindSource = new GraphBindSource<T>(bindName, new PropertyNode<T>(bindName, bindName));
  }

  /// <summary>Creates a leaf value node with a full key string, default value, and optional display name.</summary>
  protected UiValueNodeBase(string key, T defaultValue, string? displayName = null)
    : this(UiKey.Create(key, nameof(key)), defaultValue, displayName) { }

  /// <summary>
  /// Finds the property control for this node and applies any customizations. Missing or
  /// wrong-typed properties throw a descriptive <see cref="InvalidOperationException"/>
  /// naming this node, its key, the expected property type, and the actual type.
  /// </summary>
  public override ControlInfo BuildControl(PropertyCollection props) {
    ArgumentNullException.ThrowIfNull(props);
    if (!props.TryGetProperty(Key.Value, out var property) || property is null) {
      throw new InvalidOperationException(
        $"Value node '{Key.Value}' requires a '{Property.GetType().Name}' property named '{Key.Value}', " +
        "but the property collection does not contain that property.");
    }
    if (!Property.GetType().IsInstanceOfType(property)) {
      throw new InvalidOperationException(
        $"Value node '{Key.Value}' requires a '{Property.GetType().Name}' property named '{Key.Value}', " +
        $"but the property collection contains '{property.GetType().Name}'.");
    }
    return controlCustomizer.ApplyConfig(PropertyControlInfo.CreateFor(property));
  }
}
