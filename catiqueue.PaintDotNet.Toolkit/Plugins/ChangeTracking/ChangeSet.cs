using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace catiqueue.PaintDotNet.Toolkit.Plugins;

/// <summary>
/// Result of one <see cref="ChangeTracker.Update"/> call. Reports either the initial
/// baseline snapshot or the set of tracked property keys whose canonical values changed.
/// </summary>
public sealed class ChangeSet {
  private readonly ReadOnlySet<string> _changedKeys;

  /// <summary>
  /// <see langword="true"/> for the first snapshot after a <see cref="ChangeTracker"/> is created or reset.
  /// This establishes the baseline without reporting any changed keys, so callers can still react to the first token.
  /// </summary>
  public bool IsInitial { get; }

  /// <summary>
  /// A read-only view over a private copy of the keys of tracked properties whose values differ
  /// from the previous snapshot. Callers cannot mutate the tracker's set through this property.
  /// </summary>
  public IReadOnlySet<string> ChangedKeys => _changedKeys;

  /// <summary>True when at least one tracked property changed since the previous snapshot.</summary>
  public bool HasChanges => _changedKeys.Count > 0;

  internal ChangeSet(bool isInitial, HashSet<string>? changedKeys = null) {
    IsInitial = isInitial;
    // Copy the caller's set so later mutations cannot leak into this result, then expose it
    // only through the read-only set interface.
    var copy = changedKeys is null
      ? new HashSet<string>(StringComparer.Ordinal)
      : new HashSet<string>(changedKeys, StringComparer.Ordinal);
    _changedKeys = new ReadOnlySet<string>(copy);
  }

  /// <summary>Checks whether a specific tracked property key appears in <see cref="ChangedKeys"/>.</summary>
  public bool Contains(string key) => _changedKeys.Contains(key);
}
