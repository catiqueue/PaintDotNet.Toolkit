using System;
using System.Collections.Generic;
using catiqueue.PaintDotNet.Toolkit.UI;

namespace catiqueue.PaintDotNet.Toolkit.UI.Builders;

/// <summary>
/// Tracks every validated key allocated in a UI builder tree so duplicate keys are rejected
/// immediately rather than resulting in ambiguous property names later.
/// </summary>
internal sealed class UiBuildContext {
  private readonly HashSet<UiKey> _keys = new();

  /// <summary>Registers a new validated key, throwing if it has already been used in this tree.</summary>
  public void Register(UiKey key) {
    Guard.ArgumentNull(key);
    if (!_keys.Add(key))
      throw new InvalidOperationException(
        $"Duplicate UI node key '{key.Value}'. Every node key in the UI tree must be unique.");
  }
}
