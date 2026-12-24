using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.Plugins;

/// <summary>
/// Tracks changes to a fixed set of Paint.NET properties between successive tokens.
/// It compares the canonical <see cref="Property.Value"/> snapshots, so changes are
/// detected after Paint.NET's own coercion/clamping and independently of conversions
/// performed by UI bind sources (for example, turning a checkbox into a derived generator).
/// </summary>
public sealed class ChangeTracker {
  private readonly string[] _keys;
  // The baseline is stored as typed per-property snapshots so unchanged values are compared
  // without re-boxing value-type properties on every token update.
  private Snapshot[]? _previous;

  /// <summary>Creates a tracker for the supplied property keys, deduplicating them in first-seen order.</summary>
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

    var current = new Snapshot[_keys.Length];
    for (var index = 0; index < _keys.Length; index++) {
      var key = _keys[index];
      if (!properties.TryGetProperty(key, out var property) || property is null)
        throw new InvalidOperationException(
          $"The tracked property '{key}' is missing from the property collection.");
      current[index] = Snapshot.Capture(property);
    }

    if (_previous is null) {
      // First snapshot is the baseline. Mark it initial so callers can still run first-token work.
      _previous = current;
      return new ChangeSet(isInitial: true);
    }

    HashSet<string>? changed = null;
    for (var index = 0; index < _keys.Length; index++) {
      if (!_previous[index].Equals(current[index])) {
        changed ??= new HashSet<string>(StringComparer.Ordinal);
        changed.Add(_keys[index]);
      }
    }

    _previous = current;
    return new ChangeSet(isInitial: false, changed);
  }

  /// <summary>Forgets the baseline so the next update is reported as initial again.</summary>
  public void Reset() => _previous = null;

  /// <summary>
  /// One canonical property value captured from a <see cref="Property"/>. This is a custom
  /// <see cref="UnionAttribute"/> provider so the compiler's type-pattern matching lowers to
  /// <c>TryGetValue</c>/<c>HasValue</c> without boxing. The common numeric property types use
  /// typed comparisons so repeated comparisons avoid re-boxing their values; all other values
  /// retain the previous <see cref="EqualityComparer{T}.Default"/> semantics through boxed
  /// equality.
  /// </summary>
  [Union]
  private readonly struct Snapshot : IEquatable<Snapshot>, IUnion {
    private readonly object? _reference;
    private readonly int _int32;
    private readonly double _double;
    private readonly bool _boolean;
    private readonly SnapshotKind _kind;

    /// <summary>Creates a snapshot containing an <see cref="int"/> value.</summary>
    public Snapshot(int value) {
      _kind = SnapshotKind.Int32;
      _int32 = value;
    }

    /// <summary>Creates a snapshot containing a <see cref="double"/> value.</summary>
    public Snapshot(double value) {
      _kind = SnapshotKind.Double;
      _double = value;
    }

    /// <summary>Creates a snapshot containing a <see cref="bool"/> value.</summary>
    public Snapshot(bool value) {
      _kind = SnapshotKind.Boolean;
      _boolean = value;
    }

    /// <summary>
    /// Creates a snapshot containing a reference value. A null reference is represented as the
    /// empty state so it compares equal to another null value and to a default snapshot.
    /// </summary>
    public Snapshot(object? value) {
      if (value is null) {
        _kind = SnapshotKind.None;
        _reference = null;
      } else {
        _kind = SnapshotKind.Reference;
        _reference = value;
      }
    }

    /// <summary>Captures the current canonical value from a property without changing its semantics.</summary>
    public static Snapshot Capture(Property property) => property switch {
      Int32Property int32 => new Snapshot(int32.Value),
      DoubleProperty number => new Snapshot(number.Value),
      BooleanProperty boolean => new Snapshot(boolean.Value),
      _ => new Snapshot(property.Value)
    };

    /// <summary>True when the snapshot holds an active value (including non-null reference values).</summary>
    public bool HasValue => _kind != SnapshotKind.None;

    /// <summary>Union pattern-matching accessor for the <see cref="int"/> case.</summary>
    public bool TryGetValue(out int value) {
      value = _int32;
      return _kind == SnapshotKind.Int32;
    }

    /// <summary>Union pattern-matching accessor for the <see cref="double"/> case.</summary>
    public bool TryGetValue(out double value) {
      value = _double;
      return _kind == SnapshotKind.Double;
    }

    /// <summary>Union pattern-matching accessor for the <see cref="bool"/> case.</summary>
    public bool TryGetValue(out bool value) {
      value = _boolean;
      return _kind == SnapshotKind.Boolean;
    }

    /// <summary>Union pattern-matching accessor for the reference case.</summary>
    public bool TryGetValue(out object? value) {
      value = _reference;
      return _kind == SnapshotKind.Reference;
    }

    /// <summary>
    /// Required <see cref="UnionAttribute"/> provider property. The tracker compares snapshots
    /// through <see cref="Equals(Snapshot)"/> and type patterns, so this property is not used on
    /// the hot path and does not box values there.
    /// </summary>
    public object? Value => _kind switch {
      SnapshotKind.Int32 => _int32,
      SnapshotKind.Double => _double,
      SnapshotKind.Boolean => _boolean,
      SnapshotKind.Reference => _reference,
      _ => null
    };

    /// <summary>
    /// Compares two snapshots using the same default equality semantics as boxed values.
    /// Type patterns use the union's <c>TryGetValue</c> accessors and avoid boxing primitives.
    /// </summary>
    public bool Equals(Snapshot other) => this switch {
      int value => other is int otherValue && value == otherValue,
      double value => other is double otherValue && value.Equals(otherValue),
      bool value => other is bool otherValue && value == otherValue,
      _ => _kind == other._kind &&
           (_kind != SnapshotKind.Reference ||
            EqualityComparer<object?>.Default.Equals(_reference, other._reference))
    };

    /// <summary>Routes object equality through the typed snapshot comparison.</summary>
    public override bool Equals(object? obj) => obj is Snapshot other && Equals(other);

    /// <summary>Hashes the active snapshot payload consistently with <see cref="Equals(Snapshot)"/>.</summary>
    public override int GetHashCode() => _kind switch {
      SnapshotKind.Int32 => _int32.GetHashCode(),
      SnapshotKind.Double => _double.GetHashCode(),
      SnapshotKind.Boolean => _boolean.GetHashCode(),
      SnapshotKind.Reference => _reference?.GetHashCode() ?? 0,
      _ => 0
    };

    /// <summary>Identifies which typed field a snapshot stores.</summary>
    private enum SnapshotKind : byte {
      None,
      Reference,
      Int32,
      Double,
      Boolean
    }
  }
}
