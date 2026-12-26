using System;

namespace catiqueue.PaintDotNet.Toolkit.Plugins;

/// <summary>
/// Base class for plugin options models that supplies a shallow <see cref="ICloneable"/>
/// implementation through <c>MemberwiseClone</c>. Derived options declare only their properties
/// and fields; they do not need to hand-write <c>Clone()</c>.
/// </summary>
/// <remarks>
/// <see cref="Clone"/> copies all instance fields, including private backing fields and unbound
/// state, without running constructors or setters. Reference values are shared between the
/// original and the clone, so bound values are expected to be immutable or stateless. Override
/// <see cref="Clone"/> if an options type holds mutable reference state that requires isolation.
/// </remarks>
/// <typeparam name="TSelf">The concrete options type deriving from this base class.</typeparam>
public abstract class PluginOptions<TSelf> : IPluginOptions<TSelf>, ICloneable
  where TSelf : PluginOptions<TSelf>, new() {
  /// <summary>Creates a shallow copy of these options, including private and unbound fields.</summary>
  public virtual TSelf Clone() => (TSelf) MemberwiseClone();

  /// <summary>Explicit <see cref="ICloneable"/> implementation delegating to <see cref="Clone"/>.</summary>
  object ICloneable.Clone() => Clone();
}
