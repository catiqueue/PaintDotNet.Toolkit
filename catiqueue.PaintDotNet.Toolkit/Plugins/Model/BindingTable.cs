using System;
using System.Collections.Generic;
using System.Linq;
using catiqueue.PaintDotNet.Toolkit.Binding;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.Plugins;

/// <summary>
/// Immutable collection of bindings that copy current UI property values into a plugin's
/// options object. A table erases the different bound value types behind <see cref="IBinder{TOptions}"/>.
/// </summary>
public sealed class BindingTable<TOptions>
  where TOptions : class, IPluginOptions<TOptions>, ICloneable, new() {
  private readonly IBinder<TOptions>[] _binders;

  internal BindingTable(IEnumerable<IBinder<TOptions>> binders) {
    ArgumentNullException.ThrowIfNull(binders);
    _binders = binders.ToArray();
  }

  /// <summary>The number of bindings in this table.</summary>
  public int Count => _binders.Length;

  /// <summary>Runs every binding in order, reading from <paramref name="properties"/> and writing to <paramref name="options"/>.</summary>
  public void Apply(PropertyCollection properties, TOptions options) {
    ArgumentNullException.ThrowIfNull(properties);
    ArgumentNullException.ThrowIfNull(options);
    foreach (var binder in _binders)
      binder.Invoke(properties, options);
  }
}
