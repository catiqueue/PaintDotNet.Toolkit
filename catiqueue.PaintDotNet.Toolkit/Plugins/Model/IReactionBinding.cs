using System;
using System.Collections.Generic;
using catiqueue.PaintDotNet.Toolkit.Binding;

namespace catiqueue.PaintDotNet.Toolkit.Plugins;

/// <summary>
/// Non-generic view of a reaction binding that observes a provider output during token apply.
/// </summary>
internal interface IReactionBinding<in TOptions> {
  /// <summary>
  /// Evaluates the source and appends a pending invocation when the output changed or this is
  /// the initial token apply. Pending actions run after the model lock is released.
  /// </summary>
  void Evaluate(ProviderRuntime runtime, TOptions options, List<Action> pendingActions);
}
