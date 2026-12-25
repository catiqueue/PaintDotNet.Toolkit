using System;
using System.Collections.Generic;
using catiqueue.PaintDotNet.Toolkit.Binding;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.Plugins;

/// <summary>
/// The complete runtime model of a plugin's configuration:
/// <list type="bullet">
/// <item><see cref="Ui"/> builds Paint.NET properties and controls from the immutable node tree.</item>
/// <item><see cref="Bindings"/> copies provider outputs into the plugin options object.</item>
/// <item>Provider reactions observe changed outputs during token apply.</item>
/// </list>
/// </summary>
public sealed class PluginModel<TOptions>
  where TOptions : class, IPluginOptions<TOptions>, ICloneable, new() {
  private readonly object _sync = new();
  private readonly ProviderRuntime _runtime = new();
  private readonly IReactionBinding<TOptions>[] _reactions;
  private bool _hasTokenApplied;

  /// <summary>The compiled UI tree and its property set.</summary>
  public CompiledUi Ui { get; }

  /// <summary>All bindings that populate the options object from provider sources.</summary>
  public BindingTable<TOptions> Bindings { get; }

  internal PluginModel(
      CompiledUi ui,
      IEnumerable<IBinding<TOptions>> bindings,
      IEnumerable<IReactionBinding<TOptions>> reactions) {
    ArgumentNullException.ThrowIfNull(ui);
    ArgumentNullException.ThrowIfNull(bindings);
    ArgumentNullException.ThrowIfNull(reactions);
    Ui = ui;
    Bindings = new BindingTable<TOptions>(bindings);
    _reactions = System.Linq.Enumerable.ToArray(reactions);
  }

  /// <summary>
  /// Applies the supplied property collection to the options object using the memoized provider
  /// graph, then runs reaction bindings whose provider output changed (including initial runs).
  /// </summary>
  public void Apply(PropertyCollection properties, TOptions options) {
    ArgumentNullException.ThrowIfNull(properties);
    ArgumentNullException.ThrowIfNull(options);

    List<Action>? pendingReactions = null;
    lock (_sync) {
      _runtime.BeginTokenApply(properties);
      Bindings.Apply(_runtime, options);
      _hasTokenApplied = true;

      if (_reactions.Length > 0) {
        pendingReactions = new List<Action>(_reactions.Length);
        foreach (var reaction in _reactions)
          reaction.Evaluate(_runtime, options, pendingReactions);
      }
    }

    // User reactions run after the model lock is released and receive cloned options snapshots.
    if (pendingReactions is not null) {
      foreach (var action in pendingReactions)
        action();
    }
  }

  /// <summary>
  /// Creates a cloned options snapshot for a render tile. Token property leaves and opaque
  /// sources reuse their token-applied values while token-untracked getter leaves are
  /// re-evaluated, so document-size and other ambient values refresh without running reactions.
  /// </summary>
  internal TOptions CreateRenderOptions(TOptions options) {
    ArgumentNullException.ThrowIfNull(options);

    lock (_sync) {
      var snapshot = (TOptions)options.Clone();
      if (!_hasTokenApplied)
        return snapshot;

      _runtime.BeginRenderRefresh();
      Bindings.Apply(_runtime, snapshot);
      return snapshot;
    }
  }
}
