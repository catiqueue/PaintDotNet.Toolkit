using System;
using System.Collections.Generic;
using System.Linq;
using catiqueue.PaintDotNet.Toolkit.Binding;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.Plugins;

public sealed class BindingTable<TOptions>
  where TOptions : class, IPluginOptions<TOptions>, ICloneable, new() {
  private readonly IBinder<TOptions>[] _binders;

  internal BindingTable(IEnumerable<IBinder<TOptions>> binders) {
    ArgumentNullException.ThrowIfNull(binders);
    _binders = binders.ToArray();
  }

  public int Count => _binders.Length;

  public void Apply(PropertyCollection properties, TOptions options) {
    ArgumentNullException.ThrowIfNull(properties);
    ArgumentNullException.ThrowIfNull(options);
    foreach (var binder in _binders)
      binder.Invoke(properties, options);
  }
}
