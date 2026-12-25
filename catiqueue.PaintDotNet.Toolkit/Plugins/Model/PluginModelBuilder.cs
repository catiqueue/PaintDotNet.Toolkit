using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using catiqueue.PaintDotNet.Toolkit.Binding;
using catiqueue.PaintDotNet.Toolkit.UI.Builders;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;

namespace catiqueue.PaintDotNet.Toolkit.Plugins;

/// <summary>
/// Fluent builder for a <see cref="PluginModel{TOptions}"/>. It accepts either a
/// <see cref="UiBuilder"/> (the normal builder path) or a raw root <see cref="IUiNode"/>
/// (for code that wants to construct nodes directly). Bindings connect UI value sources
/// to readable/writable properties on the options class.
/// </summary>
/// <remarks>
/// The partial class is completed by arity-generated <c>BindDerived</c> overloads that
/// combine one to five sources into a derived value before binding it.
/// </remarks>
public sealed partial class PluginModelBuilder<TOptions>
  where TOptions : class, IPluginOptions<TOptions>, ICloneable, new() {
  private readonly UiBuilder? _ui;
  private readonly IUiNode? _rootNode;
  private readonly List<IBinding<TOptions>> _bindings = new();
  private readonly List<IReactionBinding<TOptions>> _reactions = new();
  private readonly HashSet<string> _boundTargets = new(StringComparer.Ordinal);
  private bool _isBuilt;

  /// <summary>Starts a model backed by a UI builder tree.</summary>
  public PluginModelBuilder(UiBuilder ui) {
    ArgumentNullException.ThrowIfNull(ui);
    _ui = ui;
  }

  /// <summary>Starts a model backed by an already-constructed root node.</summary>
  public PluginModelBuilder(IUiNode rootNode) {
    ArgumentNullException.ThrowIfNull(rootNode);
    _rootNode = rootNode;
  }

  /// <summary>
  /// Binds a UI value source to an options property selected by a strongly typed property
  /// expression. The expression's setter is compiled once and wrapped as a named target.
  /// </summary>
  /// <exception cref="InvalidOperationException">
  /// The builder has already been built, or the options property is already bound.
  /// </exception>
  public PluginModelBuilder<TOptions> Bind<T>(
      IBindSourceProvider<T> source,
      Expression<Func<TOptions, T>> selector) {
    ThrowIfBuilt();
    ArgumentNullException.ThrowIfNull(source);
    ArgumentNullException.ThrowIfNull(selector);
    var target = ClassPropertySelector<TOptions, T>.CreateSetter(selector);
    var propertyName = target.Name;
    if (_boundTargets.Contains(propertyName))
      throw new InvalidOperationException(
        $"Options property '{typeof(TOptions).Name}.{propertyName}' is already bound.");
    var binding = new BindingDefinition<TOptions, T>(source.BindSource, target);
    _boundTargets.Add(propertyName);
    _bindings.Add(binding);
    return this;
  }

  /// <summary>
  /// Registers a local action that observes a provider output. The action runs on the initial
  /// token apply and whenever the provider output changes, receiving the new value and a fresh
  /// cloned options snapshot. It is not an event subscription and does not run during render
  /// refresh.
  /// </summary>
  /// <exception cref="InvalidOperationException">The builder has already been built.</exception>
  public PluginModelBuilder<TOptions> BindReaction<T>(
      IBindSourceProvider<T> source,
      Action<T, TOptions> reaction) {
    ThrowIfBuilt();
    ArgumentNullException.ThrowIfNull(source);
    ArgumentNullException.ThrowIfNull(reaction);
    _reactions.Add(new ReactionBinding<TOptions, T>(source.BindSource, reaction));
    return this;
  }

  /// <summary>
  /// Compiles the UI root, validates unique property names, and produces the model.
  /// Fails if neither a UI builder nor a raw root node was supplied.
  /// </summary>
  /// <exception cref="InvalidOperationException">
  /// The builder has already been built, or no UI source was supplied.
  /// </exception>
  public PluginModel<TOptions> Build() {
    ThrowIfBuilt();
    var root = _rootNode ?? _ui?.RootNode
      ?? throw new InvalidOperationException("No UI source has been provided to the model builder.");
    var compiled = new CompiledUi(root);
    var model = new PluginModel<TOptions>(compiled, _bindings, _reactions);
    _isBuilt = true;
    return model;
  }

  /// <summary>Rejects any mutation or second build after the model has been produced.</summary>
  private void ThrowIfBuilt() {
    if (_isBuilt)
      throw new InvalidOperationException("PluginModelBuilder has already been built and cannot be modified.");
  }
}
