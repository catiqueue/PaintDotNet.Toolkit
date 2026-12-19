using System;
using System.Collections.Generic;
using System.Linq;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;
using PaintDotNet.IndirectUI;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.Plugins;

public sealed class CompiledUi {
  private readonly Property[] _properties;

  public IUiNode Root { get; }
  public IReadOnlyList<Property> Properties => _properties;
  public IReadOnlyList<string> PropertyNames { get; }

  public CompiledUi(IUiNode root) {
    ArgumentNullException.ThrowIfNull(root);
    Root = root;
    _properties = root.Properties.ToArray();

    var names = new List<string>(_properties.Length);
    var seen = new HashSet<string>(StringComparer.Ordinal);
    foreach (var property in _properties) {
      if (!seen.Add(property.Name))
        throw new InvalidOperationException($"Duplicate UI property key '{property.Name}'.");
      names.Add(property.Name);
    }
    PropertyNames = names;
  }

  public PropertyCollection CreatePropertyCollection() => new(_properties);
  public ControlInfo BuildControl(PropertyCollection properties) => Root.BuildControl(properties);
}
