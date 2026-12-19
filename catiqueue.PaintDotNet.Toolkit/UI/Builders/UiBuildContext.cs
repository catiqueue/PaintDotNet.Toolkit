using System;
using System.Collections.Generic;

namespace catiqueue.PaintDotNet.Toolkit.UI.Builders;

/// <summary>
/// Tracks every key allocated in a UI builder tree so duplicate keys are rejected
/// immediately rather than resulting in ambiguous property names later.
/// </summary>
internal sealed class UiBuildContext {
  private readonly HashSet<string> _keys = new(StringComparer.Ordinal);

  /// <summary>Registers a new key, throwing if it has already been used in this tree.</summary>
  public void Register(string key) {
    if (!_keys.Add(key))
      throw new InvalidOperationException(
        $"Duplicate UI node key '{key}'. Every node key in the UI tree must be unique.");
  }
}
