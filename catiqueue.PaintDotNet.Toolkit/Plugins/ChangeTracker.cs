using System;
using System.Collections.Generic;
using System.Linq;
using PaintDotNet.PropertySystem;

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

/// <summary>
/// Tracks changes to a fixed set of Paint.NET properties between successive tokens.
/// It compares the canonical <see cref="Property.Value"/> snapshots, so changes are
/// detected after Paint.NET's own coercion/clamping and independently of conversions
/// performed by UI bind sources (for example, turning a checkbox into a derived generator).
/// </summary>
public sealed class ChangeTracker {
  private readonly string[] _keys;
  private Dictionary<string, object?>? _previous;

  public ChangeTracker(IEnumerable<string> propertyKeys) {
    ArgumentNullException.ThrowIfNull(propertyKeys);
    // Distinct keys let callers pass overlapping lists safely; order is not significant.
    _keys = propertyKeys.Distinct(StringComparer.Ordinal).ToArray();
  }

  /// <summary>
  /// Snapshots the canonical <see cref="Property.Value"/> of each tracked property and reports changes
  /// relative to the previous snapshot. Property values are compared after Paint.NET's own coercion/clamping,
  /// and independently of any conversions performed by UI bind sources.
  /// </summary>
  public ChangeSet Update(PropertyCollection properties) {
    ArgumentNullException.ThrowIfNull(properties);

    var current = new Dictionary<string, object?>(_keys.Length, StringComparer.Ordinal);
    foreach (var key in _keys) {
      var property = properties[key]
        ?? throw new InvalidOperationException(
          $"The tracked property '{key}' is missing from the property collection.");
      current[key] = property.Value;
    }

    if (_previous is null) {
      // First snapshot is the baseline. Mark it initial so callers can still run first-token work.
      _previous = current;
      return new ChangeSet(isInitial: true);
    }

    HashSet<string>? changed = null;
    foreach (var key in _keys) {
      if (!EqualityComparer<object?>.Default.Equals(_previous[key], current[key])) {
        changed ??= new HashSet<string>(StringComparer.Ordinal);
        changed.Add(key);
      }
    }

    _previous = current;
    return new ChangeSet(isInitial: false, changed);
  }

  /// <summary>Forgets the baseline so the next update is reported as initial again.</summary>
  public void Reset() => _previous = null;
}
