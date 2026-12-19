using System;
using System.Collections.Generic;
using System.Linq;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.Plugins;

public sealed class ChangeSet {
  private readonly HashSet<string> _changedKeys;

  /// <summary>
  /// <see langword="true"/> for the first snapshot after a <see cref="ChangeTracker"/> is created or reset.
  /// This establishes the baseline without reporting any changed keys, so callers can still react to the first token.
  /// </summary>
  public bool IsInitial { get; }

  public IReadOnlySet<string> ChangedKeys => _changedKeys;
  public bool HasChanges => _changedKeys.Count > 0;

  internal ChangeSet(bool isInitial, HashSet<string>? changedKeys = null) {
    IsInitial = isInitial;
    _changedKeys = changedKeys ?? new HashSet<string>(StringComparer.Ordinal);
  }

  public bool Contains(string key) => _changedKeys.Contains(key);
}

public sealed class ChangeTracker {
  private readonly string[] _keys;
  private Dictionary<string, object?>? _previous;

  public ChangeTracker(IEnumerable<string> propertyKeys) {
    ArgumentNullException.ThrowIfNull(propertyKeys);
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

  public void Reset() => _previous = null;
}
