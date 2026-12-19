using System;
using System.Collections.Generic;
using catiqueue.PaintDotNet.Toolkit.Binding;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.Plugins;

/// <summary>
/// The complete runtime model of a plugin's configuration:
/// <list type="bullet">
/// <item><see cref="Ui"/> builds Paint.NET properties and controls from the immutable node tree.</item>
/// <item><see cref="Bindings"/> copies UI property values into the plugin options object.</item>
/// <item><see cref="Changes"/> detects which canonical properties changed since the previous token.</item>
/// </list>
/// </summary>
public sealed class PluginModel<TOptions>
  where TOptions : class, IPluginOptions<TOptions>, ICloneable, new() {
  /// <summary>The compiled UI tree and its property set.</summary>
  public CompiledUi Ui { get; }

  /// <summary>All bindings that populate the options object from UI properties.</summary>
  public BindingTable<TOptions> Bindings { get; }

  /// <summary>Change tracker covering every property in the compiled UI.</summary>
  public ChangeTracker Changes { get; }

  internal PluginModel(CompiledUi ui, IEnumerable<IBinder<TOptions>> binders) {
    ArgumentNullException.ThrowIfNull(ui);
    Ui = ui;
    Bindings = new BindingTable<TOptions>(binders);
    Changes = new ChangeTracker(ui.PropertyNames);
  }

  /// <summary>
  /// Applies the supplied property collection to the options object and returns the change
  /// set for this update. Bindings always run before change tracking so derived option
  /// values are refreshed even when only the raw properties are compared.
  /// </summary>
  public ChangeSet Apply(PropertyCollection properties, TOptions options) {
    ArgumentNullException.ThrowIfNull(properties);
    ArgumentNullException.ThrowIfNull(options);
    Bindings.Apply(properties, options);
    return Changes.Update(properties);
  }
}
