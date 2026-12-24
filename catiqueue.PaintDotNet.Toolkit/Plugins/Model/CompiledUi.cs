using System;
using System.Collections.Generic;
using System.Linq;
using catiqueue.PaintDotNet.Toolkit.UI.Builders;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;
using PaintDotNet.IndirectUI;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.Plugins;

/// <summary>
/// A validated, materialized UI tree. It freezes the root node, collects all owned
/// properties once, ensures property names are unique, and can recreate fresh property
/// collections/control trees for each configuration request.
/// </summary>
/// <remarks>
/// Property names are the keys of the contributing nodes and become Paint.NET property
/// names, so this type validates the root key with the dot-free root rule and every
/// property name with the full node-key rules before exposing them. Keys derive from the
/// tree hierarchy and child order, so changing the tree structure can change the
/// token/serialization schema.
/// </remarks>
public sealed class CompiledUi {
  private readonly Property[] _properties;

  /// <summary>The immutable root node of the compiled UI tree.</summary>
  public IUiNode Root { get; }

  /// <summary>The canonical property instances owned by the tree.</summary>
  public IReadOnlyList<Property> Properties => _properties;

  /// <summary>The unique property names in tree order; used to drive change tracking.</summary>
  public IReadOnlyList<string> PropertyNames { get; }

  public CompiledUi(IUiNode root) {
    ArgumentNullException.ThrowIfNull(root);
    UiBuilderBase.ValidateRootKey(root.Key);
    Root = root;
    _properties = root.Properties.ToArray();

    var names = new List<string>(_properties.Length);
    var seen = new HashSet<string>(StringComparer.Ordinal);
    foreach (var property in _properties) {
      UiBuilderBase.ValidateKey(property.Name);
      if (!seen.Add(property.Name))
        throw new InvalidOperationException($"Duplicate UI property key '{property.Name}'.");
      names.Add(property.Name);
    }
    PropertyNames = names;
  }

  /// <summary>Creates a fresh Paint.NET property collection containing the tree's properties.</summary>
  public PropertyCollection CreatePropertyCollection() => new(_properties);

  /// <summary>Builds a fresh control tree bound to the supplied property collection.</summary>
  public ControlInfo BuildControl(PropertyCollection properties) => Root.BuildControl(properties);
}
