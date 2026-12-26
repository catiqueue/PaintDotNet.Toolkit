using System;
using System.Collections.Generic;
using System.Linq;
using catiqueue.PaintDotNet.Toolkit.UI;
using catiqueue.PaintDotNet.Toolkit.UI.Builders;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;
using PaintDotNet.IndirectUI;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.Plugins;

/// <summary>
/// A validated, materialized UI tree. It freezes the root node, collects all owned
/// properties once, ensures node keys and property names are unique and structurally valid,
/// and can recreate fresh property collections/control trees for each configuration request.
/// </summary>
/// <remarks>
/// Property names are the keys of the contributing nodes and become Paint.NET property
/// names, so this type validates the root key with the dot-free root rule and every
/// property name with the full node-key rules before exposing them. Keys derive from the
/// tree hierarchy and child order and are runtime identifiers, not a persisted schema or
/// cross-version compatibility contract; changing the tree structure changes the generated
/// property names for the current model.
/// </remarks>
public sealed class CompiledUi {
  private readonly Property[] _properties;

  /// <summary>The immutable root node of the compiled UI tree.</summary>
  public IUiNode Root { get; }

  /// <summary>The canonical property instances owned by the tree.</summary>
  public IReadOnlyList<Property> Properties => _properties;

  /// <summary>The unique property names in tree order.</summary>
  public IReadOnlyList<string> PropertyNames { get; }

  /// <summary>Validates the node tree and compiles the root UI node.</summary>
  public CompiledUi(IUiNode root) {
    ArgumentNullException.ThrowIfNull(root);
    UiNodeTreeValidator.Validate(root);
    Root = root;
    _properties = root.Properties.ToArray();

    var names = new List<string>(_properties.Length);
    var seen = new HashSet<string>(StringComparer.Ordinal);
    foreach (var property in _properties) {
      UiKeyValidation.ValidateFullKey(property.Name);
      if (!seen.Add(property.Name))
        throw new InvalidOperationException($"Duplicate UI property key '{property.Name}'.");
      names.Add(property.Name);
    }
    PropertyNames = names;
  }

  /// <summary>Creates a fresh Paint.NET property collection containing the tree's properties.</summary>
  public PropertyCollection CreatePropertyCollection() => new(_properties);

  /// <summary>
  /// Builds a fresh control tree bound to the supplied property collection. Validates that
  /// the collection contains every required property with a compatible type before building,
  /// so missing tab-state or value properties fail with a descriptive exception.
  /// </summary>
  public ControlInfo BuildControl(PropertyCollection properties) {
    ArgumentNullException.ThrowIfNull(properties);
    foreach (var property in _properties) {
      if (!properties.TryGetProperty(property.Name, out var supplied) || supplied is null) {
        throw new InvalidOperationException(
          $"Compiled UI for root '{Root.Key}' requires a '{property.GetType().Name}' property named '{property.Name}', " +
          "but the property collection does not contain that property.");
      }
      if (!property.GetType().IsInstanceOfType(supplied)) {
        throw new InvalidOperationException(
          $"Compiled UI for root '{Root.Key}' requires property '{property.Name}' to be a '{property.GetType().Name}', " +
          $"but the property collection contains '{supplied.GetType().Name}'.");
      }
    }
    return Root.BuildControl(properties);
  }
}
