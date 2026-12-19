using System;
using System.Collections.Generic;
using catiqueue.PaintDotNet.Toolkit.Binding;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.Plugins;

public sealed class PluginModel<TOptions>
  where TOptions : class, IPluginOptions<TOptions>, ICloneable, new() {
  public CompiledUi Ui { get; }
  public BindingTable<TOptions> Bindings { get; }
  public ChangeTracker Changes { get; }

  internal PluginModel(CompiledUi ui, IEnumerable<IBinder<TOptions>> binders) {
    ArgumentNullException.ThrowIfNull(ui);
    Ui = ui;
    Bindings = new BindingTable<TOptions>(binders);
    Changes = new ChangeTracker(ui.PropertyNames);
  }

  public ChangeSet Apply(PropertyCollection properties, TOptions options) {
    ArgumentNullException.ThrowIfNull(properties);
    ArgumentNullException.ThrowIfNull(options);
    Bindings.Apply(properties, options);
    return Changes.Update(properties);
  }
}
