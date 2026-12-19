using System;
using System.Collections.Generic;

namespace catiqueue.PaintDotNet.Toolkit.Plugins;

/// <summary>
/// Result of one <see cref="ChangeTracker.Update"/> call. Reports either the initial
/// baseline snapshot or the set of tracked property keys whose canonical values changed.
/// </summary>
public sealed class ChangeSet {
  private readonly HashSet<string> _changedKeys;

  /// <summary>
  /// <see langword="true"/> for the first snapshot after a <see cref="ChangeTracker"/> is created or reset.
  /// This establishes the baseline without reporting any changed keys, so callers can still react to the first token.
  /// </summary>
  public bool IsInitial { get; }

  /// <summary>The keys of tracked properties whose values differ from the previous snapshot.</summary>
  public IReadOnlySet<string> ChangedKeys => _changedKeys;

  /// <summary>True when at least one tracked property changed since the previous snapshot.</summary>
  public bool HasChanges => _changedKeys.Count > 0;

  internal ChangeSet(bool isInitial, HashSet<string>? changedKeys = null) {
    IsInitial = isInitial;
    _changedKeys = changedKeys ?? new HashSet<string>(StringComparer.Ordinal);
  }

  /// <summary>Checks whether a specific tracked property key appears in <see cref="ChangedKeys"/>.</summary>
  public bool Contains(string key) => _changedKeys.Contains(key);
}
