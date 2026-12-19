using System;
using System.Collections.Generic;
using System.Globalization;

using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;

namespace catiqueue.PaintDotNet.Toolkit.UI.Builders;

internal sealed class UiBuildContext {
  private readonly HashSet<string> _keys = new(StringComparer.Ordinal);

  public void Register(string key) {
    if (!_keys.Add(key))
      throw new InvalidOperationException(
        $"Duplicate UI node key '{key}'. Every node key in the UI tree must be unique.");
  }
}

public abstract class UiBuilderBase {
  private readonly UiBuildContext _context;
  private int _childCount;
  private IUiNode? _builtNode;

  internal UiBuildContext Context => _context;
  public string Key { get; }

  internal UiBuilderBase(UiBuildContext context, string key) {
    ArgumentNullException.ThrowIfNull(context);
    Key = ValidateKey(key);
    _context = context;
  }

  protected string AllocateChildKey(string? localKey) {
    ThrowIfBuilt();
    string segment;
    if (localKey is null) {
      segment = _childCount.ToString(CultureInfo.InvariantCulture);
    } else {
      ValidateLocalKey(localKey);
      segment = localKey;
    }

    _childCount++;
    var childKey = $"{Key}.{segment}";
    _context.Register(childKey);
    return childKey;
  }

  internal IUiNode BuildNode() => _builtNode ??= CreateNode();

  protected abstract IUiNode CreateNode();

  protected void ThrowIfBuilt() {
    if (_builtNode is not null)
      throw new InvalidOperationException($"UI builder '{Key}' has already been materialized.");
  }

  internal static string ValidateKey(string key) {
    if (string.IsNullOrWhiteSpace(key))
      throw new ArgumentException("A UI node key cannot be null, empty, or whitespace.", nameof(key));
    return key;
  }

  private static void ValidateLocalKey(string localKey) {
    if (string.IsNullOrWhiteSpace(localKey))
      throw new ArgumentException("A local key cannot be null, empty, or whitespace.", nameof(localKey));
    if (localKey.Contains('.'))
      throw new ArgumentException($"A local key cannot contain '.': '{localKey}'.", nameof(localKey));
  }
}

public sealed class UiBuilder {
  private readonly UiBuildContext _context = new();
  private UiBuilderBase? _rootBuilder;

  public PanelBuilder Panel(string key = "Root") {
    EnsureRootNotCreated();
    UiBuilderBase.ValidateKey(key);
    _context.Register(key);
    var builder = new PanelBuilder(_context, key);
    _rootBuilder = builder;
    return builder;
  }

  public TabsetBuilder<TEnum> Tabset<TEnum>(string key = "Root") where TEnum : struct, Enum {
    EnsureRootNotCreated();
    UiBuilderBase.ValidateKey(key);
    _context.Register(key);
    var builder = new TabsetBuilder<TEnum>(_context, key);
    _rootBuilder = builder;
    return builder;
  }

  public ToolSelectBuilder<TResult> ToolSelect<TResult>(string key = "Root") {
    EnsureRootNotCreated();
    UiBuilderBase.ValidateKey(key);
    _context.Register(key);
    var builder = new ToolSelectBuilder<TResult>(_context, key);
    _rootBuilder = builder;
    return builder;
  }

  internal IUiNode RootNode
    => (_rootBuilder ?? throw new InvalidOperationException("No root UI node has been created. Call Panel(...) or Tabset(...) first."))
      .BuildNode();

  private void EnsureRootNotCreated() {
    if (_rootBuilder is not null)
      throw new InvalidOperationException("A root UI node has already been created for this builder.");
  }
}
