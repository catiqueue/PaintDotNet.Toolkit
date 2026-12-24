using System;
using System.Collections.Generic;
using System.Linq;
using catiqueue.PaintDotNet.Toolkit.Math;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values.Sliders;
using PaintDotNet.Imaging;

namespace catiqueue.PaintDotNet.Toolkit.UI.Builders;

/// <summary>
/// Base builder for nodes that contain child builders. It manages child allocation and
/// recursively materializes children when its own node is created. This layer also offers
/// convenience methods for adding the standard value nodes, each returning a builder for
/// further configuration (for example, a display name).
/// </summary>
/// <remarks>
/// <para>
/// Every child key is a path segment appended to this builder's key. The parameterless and
/// explicit-key overloads share one child-position counter: implicit children use their
/// zero-based position among all children, and an explicit-key child still consumes that
/// position. For example, adding <c>Int("Seed", ...)</c> as the first child and then an
/// implicit child produces <c>Root.Seed</c> followed by <c>Root.1</c>.
/// </para>
/// <para>
/// Keys become Paint.NET property names and therefore affect configuration
/// token/serialization compatibility. Builders normally allocate implicit positional keys;
/// explicit local-key overloads are optional overrides when a specific key is desired.
/// Because implicit keys depend on child order, inserting, removing, or reordering controls
/// can change persisted keys. Local keys must be non-empty, non-whitespace, and dot-free.
/// </para>
/// </remarks>
public abstract class UiContainerBuilder : UiBuilderBase {
  private readonly List<UiBuilderBase> _children = new();

  /// <summary>
  /// Creates a custom container builder with the supplied full key. The builder is attached
  /// to its parent context by <c>AddBuilder(...)</c>; allocate children after it is attached.
  /// </summary>
  protected UiContainerBuilder(string key) : base(key) { }

  internal UiContainerBuilder(UiBuildContext context, string key) : base(context, key) { }

  /// <summary>
  /// Adds a child builder to be materialized with this container. The child's key must
  /// already have been allocated through this container's child-position sequence.
  /// </summary>
  protected void AddChild(UiBuilderBase child) {
    ArgumentNullException.ThrowIfNull(child);
    _children.Add(child);
  }

  /// <summary>Materializes all children in insertion order.</summary>
  protected IUiNode[] BuildChildren() => _children.Select(child => child.BuildNode()).ToArray();

  /// <summary>
  /// Shared helper for value nodes: allocates the child key, creates the value builder,
  /// and stores it as a child. The factory receives the final key and display name when
  /// the builder materializes.
  /// </summary>
  private UiValueBuilder<TNode, TValue> AddValue<TNode, TValue>(string? localKey, Func<string, string?, TNode> factory)
    where TNode : IUiValueNode<TValue> {
    ArgumentNullException.ThrowIfNull(factory);
    var key = AllocateChildKey(localKey);
    var builder = new UiValueBuilder<TNode, TValue>(Context, key, factory);
    AddChild(builder);
    return builder;
  }

  /// <summary>
  /// Adds a custom value node with an explicit local key. The factory receives the allocated
  /// full key and optional display name when the node is materialized once, and the returned
  /// builder supports <c>Display(...)</c> and binding.
  /// </summary>
  public UiValueBuilder<TNode, TValue> AddNode<TNode, TValue>(string localKey, Func<string, string?, TNode> factory)
    where TNode : IUiValueNode<TValue>
    => AddValue<TNode, TValue>(localKey, factory);

  /// <summary>
  /// Adds a custom value node using the next sequential child key. The factory receives the
  /// allocated full key and optional display name when the node is materialized once.
  /// </summary>
  public UiValueBuilder<TNode, TValue> AddNode<TNode, TValue>(Func<string, string?, TNode> factory)
    where TNode : IUiValueNode<TValue>
    => AddValue<TNode, TValue>(null, factory);

  /// <summary>
  /// Adds a custom non-value node with an explicit local key. The factory receives the
  /// allocated full key when the node is materialized once; key allocation and duplicate
  /// checks use this container's build context.
  /// </summary>
  public void AddNode<TNode>(string localKey, Func<string, TNode> factory)
    where TNode : IUiNode
    => AddCustomNode(localKey, factory);

  /// <summary>
  /// Adds a custom non-value node using the next sequential child key. The factory receives
  /// the allocated full key when the node is materialized once.
  /// </summary>
  public void AddNode<TNode>(Func<string, TNode> factory)
    where TNode : IUiNode
    => AddCustomNode(null, factory);

  /// <summary>
  /// Adds a custom builder with an explicit local key. The factory receives the allocated
  /// full key; its returned builder must use that key, is attached to the shared build context,
  /// and is materialized once with the rest of the tree.
  /// </summary>
  public TBuilder AddBuilder<TBuilder>(string localKey, Func<string, TBuilder> factory)
    where TBuilder : UiBuilderBase
    => AddBuilderCore(localKey, factory);

  /// <summary>
  /// Adds a custom builder using the next sequential child key. The factory receives the
  /// allocated full key; its returned builder must use that key, is attached to the shared
  /// build context, and is materialized once with the rest of the tree.
  /// </summary>
  public TBuilder AddBuilder<TBuilder>(Func<string, TBuilder> factory)
    where TBuilder : UiBuilderBase
    => AddBuilderCore(null, factory);

  /// <summary>Shared implementation for the custom node extension hook.</summary>
  private void AddCustomNode<TNode>(string? localKey, Func<string, TNode> factory)
    where TNode : IUiNode {
    ArgumentNullException.ThrowIfNull(factory);
    var key = AllocateChildKey(localKey);
    AddChild(new UiCustomNodeBuilder<TNode>(Context, key, factory));
  }

  /// <summary>Shared implementation for the custom builder extension hook.</summary>
  private TBuilder AddBuilderCore<TBuilder>(string? localKey, Func<string, TBuilder> factory)
    where TBuilder : UiBuilderBase {
    ArgumentNullException.ThrowIfNull(factory);
    var key = AllocateChildKey(localKey);
    var builder = factory(key)
      ?? throw new InvalidOperationException($"Custom builder factory for key '{key}' returned null.");
    if (!string.Equals(builder.Key, key, StringComparison.Ordinal)) {
      throw new InvalidOperationException(
        $"Custom builder factory for key '{key}' returned builder '{builder.Key}'; " +
        "the returned builder's key must match the allocated key.");
    }
    builder.AttachContext(Context);
    AddChild(builder);
    return builder;
  }

  /// <summary>Adds a nested enum-valued tab set with an explicit local key.</summary>
  public TabsetBuilder<TEnum> Tabset<TEnum>(string localKey) where TEnum : struct, Enum {
    var key = AllocateChildKey(localKey);
    var builder = new TabsetBuilder<TEnum>(Context, key);
    AddChild(builder);
    return builder;
  }

  /// <summary>Adds a nested enum-valued tab set using the next sequential child key.</summary>
  public TabsetBuilder<TEnum> Tabset<TEnum>() where TEnum : struct, Enum {
    var key = AllocateChildKey(null);
    var builder = new TabsetBuilder<TEnum>(Context, key);
    AddChild(builder);
    return builder;
  }

  /// <summary>Adds a nested tool selector with an explicit local key.</summary>
  public ToolSelectBuilder<TResult> ToolSelect<TResult>(string localKey) {
    var key = AllocateChildKey(localKey);
    var builder = new ToolSelectBuilder<TResult>(Context, key);
    AddChild(builder);
    return builder;
  }

  /// <summary>Adds a nested tool selector using the next sequential child key.</summary>
  public ToolSelectBuilder<TResult> ToolSelect<TResult>() {
    var key = AllocateChildKey(null);
    var builder = new ToolSelectBuilder<TResult>(Context, key);
    AddChild(builder);
    return builder;
  }

  // The following methods are thin convenience wrappers for adding the built-in value
  // node types. Each overload resolves the final key and display name lazily in a factory
  // so the node is only created when the UI builder is materialized.

  /// <summary>Adds an integer slider with an explicit local key, default, and min/max bounds.</summary>
  public UiValueBuilder<UiIntNode, int> Int(string localKey, int defaultValue, int min, int max)
    => AddValue<UiIntNode, int>(localKey, (key, display) => new UiIntNode(key, defaultValue, new InclusiveRange<int>(min, max), display));

  /// <summary>Adds an integer slider with default and min/max bounds using the next sequential child key.</summary>
  public UiValueBuilder<UiIntNode, int> Int(int defaultValue, int min, int max)
    => AddValue<UiIntNode, int>(null, (key, display) => new UiIntNode(key, defaultValue, new InclusiveRange<int>(min, max), display));

  /// <summary>Adds an integer slider with an explicit local key, default, and range object.</summary>
  public UiValueBuilder<UiIntNode, int> Int(string localKey, int defaultValue, InclusiveRange<int> valueRange)
    => AddValue<UiIntNode, int>(localKey, (key, display) => new UiIntNode(key, defaultValue, valueRange, display));

  /// <summary>Adds an integer slider with default and range object using the next sequential child key.</summary>
  public UiValueBuilder<UiIntNode, int> Int(int defaultValue, InclusiveRange<int> valueRange)
    => AddValue<UiIntNode, int>(null, (key, display) => new UiIntNode(key, defaultValue, valueRange, display));

  /// <summary>Adds an integer slider defaulting to the range minimum, with an explicit local key.</summary>
  public UiValueBuilder<UiIntNode, int> Int(string localKey, InclusiveRange<int> valueRange)
    => AddValue<UiIntNode, int>(localKey, (key, display) => new UiIntNode(key, valueRange, display));

  /// <summary>Adds an integer slider defaulting to the range minimum, using the next sequential child key.</summary>
  public UiValueBuilder<UiIntNode, int> Int(InclusiveRange<int> valueRange)
    => AddValue<UiIntNode, int>(null, (key, display) => new UiIntNode(key, valueRange, display));

  /// <summary>Adds a double slider with an explicit local key, default, and min/max bounds.</summary>
  public UiValueBuilder<UiDoubleNode, double> Double(string localKey, double defaultValue, double min, double max)
    => AddValue<UiDoubleNode, double>(localKey, (key, display) => new UiDoubleNode(key, defaultValue, new InclusiveRange<double>(min, max), display));

  /// <summary>Adds a double slider with default and min/max bounds using the next sequential child key.</summary>
  public UiValueBuilder<UiDoubleNode, double> Double(double defaultValue, double min, double max)
    => AddValue<UiDoubleNode, double>(null, (key, display) => new UiDoubleNode(key, defaultValue, new InclusiveRange<double>(min, max), display));

  /// <summary>Adds a double slider with an explicit local key, default, and range object.</summary>
  public UiValueBuilder<UiDoubleNode, double> Double(string localKey, double defaultValue, InclusiveRange<double> valueRange)
    => AddValue<UiDoubleNode, double>(localKey, (key, display) => new UiDoubleNode(key, defaultValue, valueRange, display));

  /// <summary>Adds a double slider with default and range object using the next sequential child key.</summary>
  public UiValueBuilder<UiDoubleNode, double> Double(double defaultValue, InclusiveRange<double> valueRange)
    => AddValue<UiDoubleNode, double>(null, (key, display) => new UiDoubleNode(key, defaultValue, valueRange, display));

  /// <summary>Adds a double slider defaulting to the range minimum, with an explicit local key.</summary>
  public UiValueBuilder<UiDoubleNode, double> Double(string localKey, InclusiveRange<double> valueRange)
    => AddValue<UiDoubleNode, double>(localKey, (key, display) => new UiDoubleNode(key, valueRange, display));

  /// <summary>Adds a double slider defaulting to the range minimum, using the next sequential child key.</summary>
  public UiValueBuilder<UiDoubleNode, double> Double(InclusiveRange<double> valueRange)
    => AddValue<UiDoubleNode, double>(null, (key, display) => new UiDoubleNode(key, valueRange, display));

  /// <summary>Adds a checkbox with an explicit local key and default value.</summary>
  public UiValueBuilder<UiCheckboxNode, bool> Checkbox(string localKey, bool defaultValue)
    => AddValue<UiCheckboxNode, bool>(localKey, (key, display) => new UiCheckboxNode(key, defaultValue, display));

  /// <summary>Adds a checkbox with a default value using the next sequential child key.</summary>
  public UiValueBuilder<UiCheckboxNode, bool> Checkbox(bool defaultValue)
    => AddValue<UiCheckboxNode, bool>(null, (key, display) => new UiCheckboxNode(key, defaultValue, display));

  /// <summary>Adds a color wheel with an explicit local key and default managed color.</summary>
  public UiValueBuilder<UiColorwheelNode, ManagedColor> Colorwheel(string localKey, ManagedColor defaultValue)
    => AddValue<UiColorwheelNode, ManagedColor>(localKey, (key, display) => new UiColorwheelNode(key, defaultValue, display));

  /// <summary>Adds a color wheel with a default managed color using the next sequential child key.</summary>
  public UiValueBuilder<UiColorwheelNode, ManagedColor> Colorwheel(ManagedColor defaultValue)
    => AddValue<UiColorwheelNode, ManagedColor>(null, (key, display) => new UiColorwheelNode(key, defaultValue, display));

  /// <summary>Adds a reseed button node with an explicit local key.</summary>
  public UiValueBuilder<UiSeedNode, int> Seed(string localKey)
    => AddValue<UiSeedNode, int>(localKey, (key, display) => new UiSeedNode(key, display));

  /// <summary>Adds a reseed button node using the next sequential child key.</summary>
  public UiValueBuilder<UiSeedNode, int> Seed()
    => AddValue<UiSeedNode, int>(null, (key, display) => new UiSeedNode(key, display));

  /// <summary>Adds a choice list built from explicit display/value choices and an explicit local key.</summary>
  public UiValueBuilder<UiChoiceListNode<TValue>, TValue> ChoiceList<TValue>(string localKey, params UiChoiceListNodeChoice<TValue>[] choices)
    where TValue : notnull
    => AddValue<UiChoiceListNode<TValue>, TValue>(localKey, (key, display) => new UiChoiceListNode<TValue>(key, choices, display));

  /// <summary>Adds a choice list from explicit choices using the next sequential child key.</summary>
  public UiValueBuilder<UiChoiceListNode<TValue>, TValue> ChoiceList<TValue>(params UiChoiceListNodeChoice<TValue>[] choices)
    where TValue : notnull
    => AddValue<UiChoiceListNode<TValue>, TValue>(null, (key, display) => new UiChoiceListNode<TValue>(key, choices, display));

  /// <summary>Adds a choice list populated from an enum, with an explicit local key.</summary>
  public UiValueBuilder<UiChoiceListNode<TEnum>, TEnum> ChoiceListFromEnum<TEnum>(string localKey, Func<TEnum, string>? nameMapper = null)
    where TEnum : struct, Enum
    => AddValue<UiChoiceListNode<TEnum>, TEnum>(localKey, (key, display) => UiChoiceListNode.FromEnum<TEnum>(key, nameMapper, display));

  /// <summary>Adds a choice list populated from an enum using the next sequential child key.</summary>
  public UiValueBuilder<UiChoiceListNode<TEnum>, TEnum> ChoiceListFromEnum<TEnum>(Func<TEnum, string>? nameMapper = null)
    where TEnum : struct, Enum
    => AddValue<UiChoiceListNode<TEnum>, TEnum>(null, (key, display) => UiChoiceListNode.FromEnum<TEnum>(key, nameMapper, display));

  /// <summary>Adds a choice list populated from values, with an explicit local key.</summary>
  public UiValueBuilder<UiChoiceListNode<TValue>, TValue> ChoiceListFromValues<TValue>(string localKey, params TValue[] values)
    where TValue : notnull
    => AddValue<UiChoiceListNode<TValue>, TValue>(localKey, (key, display) => UiChoiceListNode.FromValues<TValue>(key, values, display));

  /// <summary>Adds a choice list populated from values using the next sequential child key.</summary>
  public UiValueBuilder<UiChoiceListNode<TValue>, TValue> ChoiceListFromValues<TValue>(params TValue[] values)
    where TValue : notnull
    => AddValue<UiChoiceListNode<TValue>, TValue>(null, (key, display) => UiChoiceListNode.FromValues<TValue>(key, values, display));
}
