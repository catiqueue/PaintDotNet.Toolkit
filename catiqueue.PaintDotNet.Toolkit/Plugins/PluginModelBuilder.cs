using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using catiqueue.PaintDotNet.Toolkit.Binding;
using catiqueue.PaintDotNet.Toolkit.UI.Builders;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;

namespace catiqueue.PaintDotNet.Toolkit.Plugins;

public sealed partial class PluginModelBuilder<TOptions>
  where TOptions : class, IPluginOptions<TOptions>, ICloneable, new() {
  private readonly UiBuilder? _ui;
  private readonly IUiNode? _rootNode;
  private readonly List<IBinder<TOptions>> _binders = new();

  public PluginModelBuilder(UiBuilder ui) {
    ArgumentNullException.ThrowIfNull(ui);
    _ui = ui;
  }

  public PluginModelBuilder(IUiNode rootNode) {
    ArgumentNullException.ThrowIfNull(rootNode);
    _rootNode = rootNode;
  }

  public PluginModelBuilder<TOptions> Bind<T>(
      IBindSourceProvider<T> source,
      Expression<Func<TOptions, T>> selector) {
    ArgumentNullException.ThrowIfNull(source);
    ArgumentNullException.ThrowIfNull(selector);
    var target = ClassPropertySelector<TOptions, T>.CreateSetter(selector);
    _binders.Add(source.BindTo(target));
    return this;
  }

  public PluginModel<TOptions> Build() {
    var root = _rootNode ?? _ui?.RootNode
      ?? throw new InvalidOperationException("No UI source has been provided to the model builder.");
    var compiled = new CompiledUi(root);
    return new PluginModel<TOptions>(compiled, _binders);
  }
}
