using System;
using System.Collections.Generic;
using System.Linq;
using catiqueue.PaintDotNet.Toolkit.Math;
using catiqueue.PaintDotNet.Toolkit.UI;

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
/// position. For example, adding <c>Int(new("Seed"), ...)</c> as the first child and then an
/// implicit child produces <c>Root.Seed</c> followed by <c>Root.1</c>.
/// </para>
/// <para>
/// Keys become Paint.NET property names for the current compiled UI and identify nodes in
/// diagnostics. They are runtime identifiers, not a persisted schema or cross-version
/// compatibility contract. Builders normally allocate implicit positional keys; explicit
/// local-key overloads are optional readable naming overrides. Because implicit keys depend on
/// child order, inserting, removing, or reordering controls changes implicit keys. Local keys
/// must be non-empty, non-whitespace, and dot-free.
/// </para>
/// </remarks>
public abstract class UiContainerBuilder : UiBuilderBase {
  private readonly List<UiBuilderBase> _children = new();

  /// <summary>
  /// Creates a custom container builder with the supplied full key. The builder is attached
  /// to its parent context by <c>AddBuilder(...)</c>; allocate children after it is attached.
  /// </summary>
  protected UiContainerBuilder(UiKey key) : base(key) { }

  /// <summary>Creates a custom container builder with a validated full key string.</summary>
  protected UiContainerBuilder(string key) : this(UiKey.Create(key, nameof(key))) { }

  internal UiContainerBuilder(UiBuildContext context, UiKey key) : base(context, key) { }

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
  /// Shared helper for value nodes with an explicit local key: rejects null and allocates
  /// the child key before creating the value builder.
  /// </summary>
  private UiValueBuilder<TNode, TValue> AddExplicitValue<TNode, TValue>(UiLocalKey localKey, Func<UiKey, string?, TNode> factory)
    where TNode : IUiValueNode<TValue> {
    Guard.ArgumentNull(localKey);
    return AddValue<TNode, TValue>(localKey, factory);
  }

  /// <summary>
  /// Shared helper for value nodes: allocates the child key, creates the value builder,
  /// and stores it as a child. The factory receives the final key and display name when
  /// the builder materializes.
  /// </summary>
  private UiValueBuilder<TNode, TValue> AddValue<TNode, TValue>(UiLocalKey? localKey, Func<UiKey, string?, TNode> factory)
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
  public UiValueBuilder<TNode, TValue> AddNode<TNode, TValue>(UiLocalKey localKey, Func<UiKey, string?, TNode> factory)
    where TNode : IUiValueNode<TValue> {
    Guard.ArgumentNull(localKey);
    return AddExplicitValue<TNode, TValue>(localKey, factory);
  }

  /// <summary>Adds a custom value node with a local key string.</summary>
  public UiValueBuilder<TNode, TValue> AddNode<TNode, TValue>(string localKey, Func<UiKey, string?, TNode> factory)
    where TNode : IUiValueNode<TValue>
    => AddNode<TNode, TValue>(UiLocalKey.Create(localKey, nameof(localKey)), factory);

  /// <summary>
  /// Adds a custom value node using the next sequential child key. The factory receives the
  /// allocated full key and optional display name when the node is materialized once.
  /// </summary>
  public UiValueBuilder<TNode, TValue> AddNode<TNode, TValue>(Func<UiKey, string?, TNode> factory)
    where TNode : IUiValueNode<TValue>
    => AddValue<TNode, TValue>(null, factory);

  /// <summary>
  /// Adds a custom non-value node with an explicit local key. The factory receives the
  /// allocated full key when the node is materialized once; key allocation and duplicate
  /// checks use this container's build context.
  /// </summary>
  public void AddNode<TNode>(UiLocalKey localKey, Func<UiKey, TNode> factory)
    where TNode : IUiNode {
    Guard.ArgumentNull(localKey);
    AddCustomNode(localKey, factory);
  }

  /// <summary>Adds a custom non-value node with a local key string.</summary>
  public void AddNode<TNode>(string localKey, Func<UiKey, TNode> factory)
    where TNode : IUiNode
    => AddNode(UiLocalKey.Create(localKey, nameof(localKey)), factory);

  /// <summary>
  /// Adds a custom non-value node using the next sequential child key. The factory receives
  /// the allocated full key when the node is materialized once.
  /// </summary>
  public void AddNode<TNode>(Func<UiKey, TNode> factory)
    where TNode : IUiNode
    => AddCustomNode(null, factory);

  /// <summary>
  /// Adds a custom builder with an explicit local key. The factory receives the allocated
  /// full key; its returned builder must use that key, is attached to the shared build context,
  /// and is materialized once with the rest of the tree.
  /// </summary>
  public TBuilder AddBuilder<TBuilder>(UiLocalKey localKey, Func<UiKey, TBuilder> factory)
    where TBuilder : UiBuilderBase {
    Guard.ArgumentNull(localKey);
    return AddBuilderCore(localKey, factory);
  }

  /// <summary>Adds a custom builder with a local key string.</summary>
  public TBuilder AddBuilder<TBuilder>(string localKey, Func<UiKey, TBuilder> factory)
    where TBuilder : UiBuilderBase
    => AddBuilder(UiLocalKey.Create(localKey, nameof(localKey)), factory);

  /// <summary>
  /// Adds a custom builder using the next sequential child key. The factory receives the
  /// allocated full key; its returned builder must use that key, is attached to the shared
  /// build context, and is materialized once with the rest of the tree.
  /// </summary>
  public TBuilder AddBuilder<TBuilder>(Func<UiKey, TBuilder> factory)
    where TBuilder : UiBuilderBase
    => AddBuilderCore(null, factory);

  /// <summary>Shared implementation for the custom node extension hook.</summary>
  private void AddCustomNode<TNode>(UiLocalKey? localKey, Func<UiKey, TNode> factory)
    where TNode : IUiNode {
    ArgumentNullException.ThrowIfNull(factory);
    var key = AllocateChildKey(localKey);
    AddChild(new UiCustomNodeBuilder<TNode>(Context, key, factory));
  }

  /// <summary>Shared implementation for the custom builder extension hook.</summary>
  private TBuilder AddBuilderCore<TBuilder>(UiLocalKey? localKey, Func<UiKey, TBuilder> factory)
    where TBuilder : UiBuilderBase {
    ArgumentNullException.ThrowIfNull(factory);
    var key = AllocateChildKey(localKey);
    var builder = factory(key)
      ?? throw new InvalidOperationException($"Custom builder factory for key '{key}' returned null.");
    if (builder.Key != key) {
      throw new InvalidOperationException(
        $"Custom builder factory for key '{key}' returned builder '{builder.Key}'; " +
        "the returned builder's key must match the allocated key.");
    }
    builder.AttachContext(Context);
    AddChild(builder);
    return builder;
  }

  /// <summary>Adds a nested enum-valued tab set with an explicit local key.</summary>
  public TabsetBuilder<TEnum> Tabset<TEnum>(UiLocalKey localKey) where TEnum : struct, Enum {
    Guard.ArgumentNull(localKey);
    var key = AllocateChildKey(localKey);
    var builder = new TabsetBuilder<TEnum>(Context, key);
    AddChild(builder);
    return builder;
  }

  /// <summary>Adds a nested enum-valued tab set with a local key string.</summary>
  public TabsetBuilder<TEnum> Tabset<TEnum>(string localKey) where TEnum : struct, Enum
    => Tabset<TEnum>(UiLocalKey.Create(localKey, nameof(localKey)));

  /// <summary>Adds a nested enum-valued tab set using the next sequential child key.</summary>
  public TabsetBuilder<TEnum> Tabset<TEnum>() where TEnum : struct, Enum {
    var key = AllocateChildKey(null);
    var builder = new TabsetBuilder<TEnum>(Context, key);
    AddChild(builder);
    return builder;
  }

  /// <summary>Adds a nested tool selector with an explicit local key.</summary>
  public ToolSelectBuilder<TResult> ToolSelect<TResult>(UiLocalKey localKey) {
    Guard.ArgumentNull(localKey);
    var key = AllocateChildKey(localKey);
    var builder = new ToolSelectBuilder<TResult>(Context, key);
    AddChild(builder);
    return builder;
  }

  /// <summary>Adds a nested tool selector with a local key string.</summary>
  public ToolSelectBuilder<TResult> ToolSelect<TResult>(string localKey)
    => ToolSelect<TResult>(UiLocalKey.Create(localKey, nameof(localKey)));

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
  public UiValueBuilder<UiIntNode, int> Int(UiLocalKey localKey, int defaultValue, int min, int max)
    => AddExplicitValue<UiIntNode, int>(localKey, (key, display) => new UiIntNode(key, defaultValue, new InclusiveRange<int>(min, max), display));

  /// <summary>Adds an integer slider with a local key string, default, and min/max bounds.</summary>
  public UiValueBuilder<UiIntNode, int> Int(string localKey, int defaultValue, int min, int max)
    => Int(UiLocalKey.Create(localKey, nameof(localKey)), defaultValue, min, max);

  /// <summary>Adds an integer slider with default and min/max bounds using the next sequential child key.</summary>
  public UiValueBuilder<UiIntNode, int> Int(int defaultValue, int min, int max)
    => AddValue<UiIntNode, int>(null, (key, display) => new UiIntNode(key, defaultValue, new InclusiveRange<int>(min, max), display));

  /// <summary>Adds an integer slider with an explicit local key, default, and range object.</summary>
  public UiValueBuilder<UiIntNode, int> Int(UiLocalKey localKey, int defaultValue, InclusiveRange<int> valueRange)
    => AddExplicitValue<UiIntNode, int>(localKey, (key, display) => new UiIntNode(key, defaultValue, valueRange, display));

  /// <summary>Adds an integer slider with a local key string, default, and range object.</summary>
  public UiValueBuilder<UiIntNode, int> Int(string localKey, int defaultValue, InclusiveRange<int> valueRange)
    => Int(UiLocalKey.Create(localKey, nameof(localKey)), defaultValue, valueRange);

  /// <summary>Adds an integer slider with default and range object using the next sequential child key.</summary>
  public UiValueBuilder<UiIntNode, int> Int(int defaultValue, InclusiveRange<int> valueRange)
    => AddValue<UiIntNode, int>(null, (key, display) => new UiIntNode(key, defaultValue, valueRange, display));

  /// <summary>Adds an integer slider defaulting to the range minimum, with an explicit local key.</summary>
  public UiValueBuilder<UiIntNode, int> Int(UiLocalKey localKey, InclusiveRange<int> valueRange)
    => AddExplicitValue<UiIntNode, int>(localKey, (key, display) => new UiIntNode(key, valueRange, display));

  /// <summary>Adds an integer slider defaulting to the range minimum, with a local key string.</summary>
  public UiValueBuilder<UiIntNode, int> Int(string localKey, InclusiveRange<int> valueRange)
    => Int(UiLocalKey.Create(localKey, nameof(localKey)), valueRange);

  /// <summary>Adds an integer slider defaulting to the range minimum, using the next sequential child key.</summary>
  public UiValueBuilder<UiIntNode, int> Int(InclusiveRange<int> valueRange)
    => AddValue<UiIntNode, int>(null, (key, display) => new UiIntNode(key, valueRange, display));

  /// <summary>Adds a double slider with an explicit local key, default, and min/max bounds.</summary>
  public UiValueBuilder<UiDoubleNode, double> Double(UiLocalKey localKey, double defaultValue, double min, double max)
    => AddExplicitValue<UiDoubleNode, double>(localKey, (key, display) => new UiDoubleNode(key, defaultValue, new InclusiveRange<double>(min, max), display));

  /// <summary>Adds a double slider with a local key string, default, and min/max bounds.</summary>
  public UiValueBuilder<UiDoubleNode, double> Double(string localKey, double defaultValue, double min, double max)
    => Double(UiLocalKey.Create(localKey, nameof(localKey)), defaultValue, min, max);

  /// <summary>Adds a double slider with default and min/max bounds using the next sequential child key.</summary>
  public UiValueBuilder<UiDoubleNode, double> Double(double defaultValue, double min, double max)
    => AddValue<UiDoubleNode, double>(null, (key, display) => new UiDoubleNode(key, defaultValue, new InclusiveRange<double>(min, max), display));

  /// <summary>Adds a double slider with an explicit local key, default, and range object.</summary>
  public UiValueBuilder<UiDoubleNode, double> Double(UiLocalKey localKey, double defaultValue, InclusiveRange<double> valueRange)
    => AddExplicitValue<UiDoubleNode, double>(localKey, (key, display) => new UiDoubleNode(key, defaultValue, valueRange, display));

  /// <summary>Adds a double slider with a local key string, default, and range object.</summary>
  public UiValueBuilder<UiDoubleNode, double> Double(string localKey, double defaultValue, InclusiveRange<double> valueRange)
    => Double(UiLocalKey.Create(localKey, nameof(localKey)), defaultValue, valueRange);

  /// <summary>Adds a double slider with default and range object using the next sequential child key.</summary>
  public UiValueBuilder<UiDoubleNode, double> Double(double defaultValue, InclusiveRange<double> valueRange)
    => AddValue<UiDoubleNode, double>(null, (key, display) => new UiDoubleNode(key, defaultValue, valueRange, display));

  /// <summary>Adds a double slider defaulting to the range minimum, with an explicit local key.</summary>
  public UiValueBuilder<UiDoubleNode, double> Double(UiLocalKey localKey, InclusiveRange<double> valueRange)
    => AddExplicitValue<UiDoubleNode, double>(localKey, (key, display) => new UiDoubleNode(key, valueRange, display));

  /// <summary>Adds a double slider defaulting to the range minimum, with a local key string.</summary>
  public UiValueBuilder<UiDoubleNode, double> Double(string localKey, InclusiveRange<double> valueRange)
    => Double(UiLocalKey.Create(localKey, nameof(localKey)), valueRange);

  /// <summary>Adds a double slider defaulting to the range minimum, using the next sequential child key.</summary>
  public UiValueBuilder<UiDoubleNode, double> Double(InclusiveRange<double> valueRange)
    => AddValue<UiDoubleNode, double>(null, (key, display) => new UiDoubleNode(key, valueRange, display));

  /// <summary>Adds a checkbox with an explicit local key and default value.</summary>
  public UiValueBuilder<UiCheckboxNode, bool> Checkbox(UiLocalKey localKey, bool defaultValue)
    => AddExplicitValue<UiCheckboxNode, bool>(localKey, (key, display) => new UiCheckboxNode(key, defaultValue, display));

  /// <summary>Adds a checkbox with a local key string and default value.</summary>
  public UiValueBuilder<UiCheckboxNode, bool> Checkbox(string localKey, bool defaultValue)
    => Checkbox(UiLocalKey.Create(localKey, nameof(localKey)), defaultValue);

  /// <summary>Adds a checkbox with a default value using the next sequential child key.</summary>
  public UiValueBuilder<UiCheckboxNode, bool> Checkbox(bool defaultValue)
    => AddValue<UiCheckboxNode, bool>(null, (key, display) => new UiCheckboxNode(key, defaultValue, display));

  /// <summary>Adds a color wheel with an explicit local key and default managed color.</summary>
  public UiValueBuilder<UiColorwheelNode, ManagedColor> Colorwheel(UiLocalKey localKey, ManagedColor defaultValue)
    => AddExplicitValue<UiColorwheelNode, ManagedColor>(localKey, (key, display) => new UiColorwheelNode(key, defaultValue, display));

  /// <summary>Adds a color wheel with a local key string and default managed color.</summary>
  public UiValueBuilder<UiColorwheelNode, ManagedColor> Colorwheel(string localKey, ManagedColor defaultValue)
    => Colorwheel(UiLocalKey.Create(localKey, nameof(localKey)), defaultValue);

  /// <summary>Adds a color wheel with a default managed color using the next sequential child key.</summary>
  public UiValueBuilder<UiColorwheelNode, ManagedColor> Colorwheel(ManagedColor defaultValue)
    => AddValue<UiColorwheelNode, ManagedColor>(null, (key, display) => new UiColorwheelNode(key, defaultValue, display));

  /// <summary>Adds a reseed button node with an explicit local key.</summary>
  public UiValueBuilder<UiSeedNode, int> Seed(UiLocalKey localKey)
    => AddExplicitValue<UiSeedNode, int>(localKey, (key, display) => new UiSeedNode(key, display));

  /// <summary>Adds a reseed button node with a local key string.</summary>
  public UiValueBuilder<UiSeedNode, int> Seed(string localKey)
    => Seed(UiLocalKey.Create(localKey, nameof(localKey)));

  /// <summary>Adds a reseed button node using the next sequential child key.</summary>
  public UiValueBuilder<UiSeedNode, int> Seed()
    => AddValue<UiSeedNode, int>(null, (key, display) => new UiSeedNode(key, display));

  /// <summary>Adds a choice list built from explicit display/value choices and an explicit local key.</summary>
  public UiValueBuilder<UiChoiceListNode<TValue>, TValue> ChoiceList<TValue>(UiLocalKey localKey, params UiChoiceListNodeChoice<TValue>[] choices)
    where TValue : notnull
    => AddExplicitValue<UiChoiceListNode<TValue>, TValue>(localKey, (key, display) => new UiChoiceListNode<TValue>(key, choices, display));

  /// <summary>Adds a choice list built from explicit display/value choices and a local key string.</summary>
  public UiValueBuilder<UiChoiceListNode<TValue>, TValue> ChoiceList<TValue>(string localKey, params UiChoiceListNodeChoice<TValue>[] choices)
    where TValue : notnull
    => ChoiceList(UiLocalKey.Create(localKey, nameof(localKey)), choices);

  /// <summary>Adds a choice list from explicit choices using the next sequential child key.</summary>
  public UiValueBuilder<UiChoiceListNode<TValue>, TValue> ChoiceList<TValue>(params UiChoiceListNodeChoice<TValue>[] choices)
    where TValue : notnull
    => AddValue<UiChoiceListNode<TValue>, TValue>(null, (key, display) => new UiChoiceListNode<TValue>(key, choices, display));

  /// <summary>Adds a choice list populated from an enum, with an explicit local key.</summary>
  public UiValueBuilder<UiChoiceListNode<TEnum>, TEnum> ChoiceListFromEnum<TEnum>(UiLocalKey localKey, Func<TEnum, string>? nameMapper = null)
    where TEnum : struct, Enum
    => AddExplicitValue<UiChoiceListNode<TEnum>, TEnum>(localKey, (key, display) => UiChoiceListNode.FromEnum<TEnum>(key, nameMapper, display));

  /// <summary>Adds a choice list populated from an enum, with a local key string.</summary>
  public UiValueBuilder<UiChoiceListNode<TEnum>, TEnum> ChoiceListFromEnum<TEnum>(string localKey, Func<TEnum, string>? nameMapper = null)
    where TEnum : struct, Enum
    => ChoiceListFromEnum<TEnum>(UiLocalKey.Create(localKey, nameof(localKey)), nameMapper);

  /// <summary>Adds a choice list populated from an enum using the next sequential child key.</summary>
  public UiValueBuilder<UiChoiceListNode<TEnum>, TEnum> ChoiceListFromEnum<TEnum>(Func<TEnum, string>? nameMapper = null)
    where TEnum : struct, Enum
    => AddValue<UiChoiceListNode<TEnum>, TEnum>(null, (key, display) => UiChoiceListNode.FromEnum<TEnum>(key, nameMapper, display));

  /// <summary>Adds a choice list populated from values, with an explicit local key.</summary>
  public UiValueBuilder<UiChoiceListNode<TValue>, TValue> ChoiceListFromValues<TValue>(UiLocalKey localKey, params TValue[] values)
    where TValue : notnull
    => AddExplicitValue<UiChoiceListNode<TValue>, TValue>(localKey, (key, display) => UiChoiceListNode.FromValues<TValue>(key, values, display));

  /// <summary>
  /// Adds a choice list populated from values, with a local key string. For string-valued lists,
  /// pass an explicit <see cref="UiLocalKey"/> to avoid overload ambiguity with the values-only
  /// overload.
  /// </summary>
  public UiValueBuilder<UiChoiceListNode<TValue>, TValue> ChoiceListFromValues<TValue>(string localKey, params TValue[] values)
    where TValue : notnull
    => ChoiceListFromValues<TValue>(UiLocalKey.Create(localKey, nameof(localKey)), values);

  /// <summary>Adds a choice list populated from values using the next sequential child key.</summary>
  public UiValueBuilder<UiChoiceListNode<TValue>, TValue> ChoiceListFromValues<TValue>(params TValue[] values)
    where TValue : notnull
    => AddValue<UiChoiceListNode<TValue>, TValue>(null, (key, display) => UiChoiceListNode.FromValues<TValue>(key, values, display));
}