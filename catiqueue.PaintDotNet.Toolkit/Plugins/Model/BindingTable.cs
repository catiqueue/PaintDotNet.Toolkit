using System;
using System.Collections.Generic;
using System.Linq;
using catiqueue.PaintDotNet.Toolkit.Binding;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.Plugins;

/// <summary>
/// Immutable collection of graph-aware bindings that copy provider outputs into a plugin's
/// options object. A table erases the different bound value types behind <see cref="IBinding{TOptions}"/>.
/// </summary>
public sealed class BindingTable<TOptions>
  where TOptions : class, IPluginOptions<TOptions>, ICloneable, new() {
  private readonly IBinding<TOptions>[] _bindings;

  internal BindingTable(IEnumerable<IBinding<TOptions>> bindings) {
    ArgumentNullException.ThrowIfNull(bindings);
    var seenTargets = new HashSet<string>(StringComparer.Ordinal);
    var list = new List<IBinding<TOptions>>();
    foreach (var binding in bindings) {
      ArgumentNullException.ThrowIfNull(binding);
      if (!seenTargets.Add(binding.TargetProperty))
        throw new InvalidOperationException(
          $"Options property '{typeof(TOptions).Name}.{binding.TargetProperty}' is bound more than once.");
      list.Add(binding);
    }
    _bindings = [.. list];
  }

  /// <summary>The number of bindings in this table.</summary>
  public int Count => _bindings.Length;

  /// <summary>Runs every binding directly against a fresh token-apply runtime.</summary>
  public void Apply(PropertyCollection properties, TOptions options) {
    ArgumentNullException.ThrowIfNull(properties);
    ArgumentNullException.ThrowIfNull(options);
    var runtime = new ProviderRuntime();
    runtime.BeginTokenApply(properties);
    Apply(runtime, options);
  }

  /// <summary>Runs every binding using the supplied model-owned provider runtime.</summary>
  internal void Apply(ProviderRuntime runtime, TOptions options) {
    foreach (var binding in _bindings)
      binding.Apply(runtime, options);
  }
}
