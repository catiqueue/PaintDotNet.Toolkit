using catiqueue.PaintDotNet.Toolkit.Binding;

namespace catiqueue.PaintDotNet.Toolkit.Plugins;

/// <summary>Non-generic view of a graph-aware options binding used by <see cref="BindingTable{TOptions}"/>.</summary>
internal interface IBinding<in TOptions> {
  /// <summary>The options property name targeted by this binding, used for duplicate checks.</summary>
  string TargetProperty { get; }

  /// <summary>Evaluates the binding source and writes the value into the options object.</summary>
  void Apply(ProviderRuntime runtime, TOptions options);
}
