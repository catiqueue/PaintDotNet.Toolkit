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
  /// Shared helper for custom value nodes with an explicit local key: rejects null and
  /// allocates the child key before creating the custom value builder.
  /// </summary>
  private UiValueBuilder<TNode, TValue> AddExplicitCustomValue<TNode, TValue>(
      UiLocalKey localKey, Func<UiKey, string?, TNode> factory)
    where TNode : IUiValueNode<TValue> {
    Guard.ArgumentNull(localKey);
    return AddCustomValue<TNode, TValue>(localKey, factory);
  }

  /// <summary>
  /// Shared helper for custom value nodes: allocates the child key, creates the custom value
  /// builder, and stores it as a child.
  /// </summary>
  private UiValueBuilder<TNode, TValue> AddCustomValue<TNode, TValue>(
      UiLocalKey? localKey, Func<UiKey, string?, TNode> factory)
    where TNode : IUiValueNode<TValue> {
    ArgumentNullException.ThrowIfNull(factory);
    var key = AllocateChildKey(localKey);
    var builder = new UiCustomValueBuilder<TNode, TValue>(Context, key, factory);
    AddChild(builder);
    return builder;
  }

  private UiSliderValueBuilder<UiIntNode, int> AddIntValue(
      UiLocalKey? localKey, int? defaultValue, InclusiveRange<int>? valueRange) {
    var builder = new UiIntSliderValueBuilder(Context, AllocateChildKey(localKey));
    AddChild(builder);
    if (valueRange is { } range)
      builder.Range(range);
    if (defaultValue is { } value)
      builder.Default(value);
    return builder;
  }

  private UiSliderValueBuilder<UiIntNode, int> AddExplicitIntValue(
      UiLocalKey localKey, int? defaultValue, InclusiveRange<int>? valueRange) {
    Guard.ArgumentNull(localKey);
    return AddIntValue(localKey, defaultValue, valueRange);
  }

  private UiSliderValueBuilder<UiDoubleNode, double> AddDoubleValue(
      UiLocalKey? localKey, double? defaultValue, InclusiveRange<double>? valueRange) {
    var builder = new UiDoubleSliderValueBuilder(Context, AllocateChildKey(localKey));
    AddChild(builder);
    if (valueRange is { } range)
      builder.Range(range);
    if (defaultValue is { } value)
      builder.Default(value);
    return builder;
  }

  private UiSliderValueBuilder<UiDoubleNode, double> AddExplicitDoubleValue(
      UiLocalKey localKey, double? defaultValue, InclusiveRange<double>? valueRange) {
    Guard.ArgumentNull(localKey);
    return AddDoubleValue(localKey, defaultValue, valueRange);
  }

  private UiDefaultValueBuilder<UiCheckboxNode, bool> AddCheckboxValue(
      UiLocalKey? localKey, bool? defaultValue) {
    var builder = new UiCheckboxValueBuilder(Context, AllocateChildKey(localKey));
    AddChild(builder);
    if (defaultValue is { } value)
      builder.Default(value);
    return builder;
  }

  private UiDefaultValueBuilder<UiCheckboxNode, bool> AddExplicitCheckboxValue(
      UiLocalKey localKey, bool? defaultValue) {
    Guard.ArgumentNull(localKey);
    return AddCheckboxValue(localKey, defaultValue);
  }

  private UiDefaultValueBuilder<UiColorwheelNode, ManagedColor> AddColorwheelValue(
      UiLocalKey? localKey, ManagedColor? defaultValue) {
    var builder = new UiColorwheelValueBuilder(Context, AllocateChildKey(localKey));
    AddChild(builder);
    if (defaultValue is not null)
      builder.Default(defaultValue);
    return builder;
  }

  private UiDefaultValueBuilder<UiColorwheelNode, ManagedColor> AddExplicitColorwheelValue(
      UiLocalKey localKey, ManagedColor? defaultValue) {
    Guard.ArgumentNull(localKey);
    return AddColorwheelValue(localKey, defaultValue);
  }

  private UiDefaultValueBuilder<UiSeedNode, int> AddSeedValue(UiLocalKey? localKey) {
    var builder = new UiSeedValueBuilder(Context, AllocateChildKey(localKey));
    AddChild(builder);
    return builder;
  }

  private UiDefaultValueBuilder<UiSeedNode, int> AddExplicitSeedValue(UiLocalKey localKey) {
    Guard.ArgumentNull(localKey);
    return AddSeedValue(localKey);
  }

  private UiChoiceListValueBuilder<TValue> AddChoiceListBuilder<TValue>(
      UiLocalKey? localKey) where TValue : notnull {
    var builder = new UiChoiceListValueBuilder<TValue>(Context, AllocateChildKey(localKey));
    AddChild(builder);
    return builder;
  }

  private UiChoiceListValueBuilder<TValue> AddChoiceListValue<TValue>(
      UiLocalKey? localKey, UiChoiceListNodeChoice<TValue>[] choices) where TValue : notnull {
    var builder = AddChoiceListBuilder<TValue>(localKey);
    builder.Choices(choices);
    return builder;
  }

  private UiChoiceListValueBuilder<TValue> AddExplicitChoiceListValue<TValue>(
      UiLocalKey localKey, UiChoiceListNodeChoice<TValue>[] choices) where TValue : notnull {
    Guard.ArgumentNull(localKey);
    return AddChoiceListValue(localKey, choices);
  }

  private UiChoiceListValueBuilder<TValue> AddChoiceListFromValuesValue<TValue>(
      UiLocalKey? localKey, TValue[] values) where TValue : notnull {
    var builder = AddChoiceListBuilder<TValue>(localKey);
    builder.Values(values);
    return builder;
  }

  private UiChoiceListValueBuilder<TValue> AddExplicitChoiceListFromValuesValue<TValue>(
      UiLocalKey localKey, TValue[] values) where TValue : notnull {
    Guard.ArgumentNull(localKey);
    return AddChoiceListFromValuesValue(localKey, values);
  }

  private UiValueBuilder<UiChoiceListNode<TEnum>, TEnum> AddEnumChoiceList<TEnum>(
      UiLocalKey? localKey, Func<TEnum, string>? nameMapper)
    where TEnum : struct, Enum {
    var builder = new UiEnumChoiceListValueBuilder<TEnum>(
      Context, AllocateChildKey(localKey), nameMapper);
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
    return AddExplicitCustomValue<TNode, TValue>(localKey, factory);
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
    => AddCustomValue<TNode, TValue>(null, factory);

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
  public UiSliderValueBuilder<UiIntNode, int> Int(UiLocalKey localKey, int defaultValue, int min, int max)
    => AddExplicitIntValue(localKey, defaultValue, new InclusiveRange<int>(min, max));

  /// <summary>Adds an integer slider with a local key string, default, and min/max bounds.</summary>
  public UiSliderValueBuilder<UiIntNode, int> Int(string localKey, int defaultValue, int min, int max)
    => Int(UiLocalKey.Create(localKey, nameof(localKey)), defaultValue, min, max);

  /// <summary>Adds an integer slider with default and min/max bounds using the next sequential child key.</summary>
  public UiSliderValueBuilder<UiIntNode, int> Int(int defaultValue, int min, int max)
    => AddIntValue(null, defaultValue, new InclusiveRange<int>(min, max));

  /// <summary>Adds an integer slider with an explicit local key, default, and range object.</summary>
  public UiSliderValueBuilder<UiIntNode, int> Int(UiLocalKey localKey, int defaultValue, InclusiveRange<int> valueRange)
    => AddExplicitIntValue(localKey, defaultValue, valueRange);

  /// <summary>Adds an integer slider with a local key string, default, and range object.</summary>
  public UiSliderValueBuilder<UiIntNode, int> Int(string localKey, int defaultValue, InclusiveRange<int> valueRange)
    => Int(UiLocalKey.Create(localKey, nameof(localKey)), defaultValue, valueRange);

  /// <summary>Adds an integer slider with default and range object using the next sequential child key.</summary>
  public UiSliderValueBuilder<UiIntNode, int> Int(int defaultValue, InclusiveRange<int> valueRange)
    => AddIntValue(null, defaultValue, valueRange);

  /// <summary>Adds an integer slider defaulting to the range minimum, with an explicit local key.</summary>
  public UiSliderValueBuilder<UiIntNode, int> Int(UiLocalKey localKey, InclusiveRange<int> valueRange)
    => AddExplicitIntValue(localKey, null, valueRange);

  /// <summary>Adds an integer slider defaulting to the range minimum, with a local key string.</summary>
  public UiSliderValueBuilder<UiIntNode, int> Int(string localKey, InclusiveRange<int> valueRange)
    => Int(UiLocalKey.Create(localKey, nameof(localKey)), valueRange);

  /// <summary>Adds an integer slider defaulting to the range minimum, using the next sequential child key.</summary>
  public UiSliderValueBuilder<UiIntNode, int> Int(InclusiveRange<int> valueRange)
    => AddIntValue(null, null, valueRange);

  /// <summary>Adds an integer slider with an explicit local key; configure range/default before building.</summary>
  public UiSliderValueBuilder<UiIntNode, int> Int(UiLocalKey localKey)
    => AddExplicitIntValue(localKey, null, null);

  /// <summary>Adds an integer slider with a local key string; configure range/default before building.</summary>
  public UiSliderValueBuilder<UiIntNode, int> Int(string localKey)
    => Int(UiLocalKey.Create(localKey, nameof(localKey)));

  /// <summary>Adds an integer slider using the next sequential child key; configure range/default before building.</summary>
  public UiSliderValueBuilder<UiIntNode, int> Int()
    => AddIntValue(null, null, null);

  /// <summary>Adds a double slider with an explicit local key, default, and min/max bounds.</summary>
  public UiSliderValueBuilder<UiDoubleNode, double> Double(UiLocalKey localKey, double defaultValue, double min, double max)
    => AddExplicitDoubleValue(localKey, defaultValue, new InclusiveRange<double>(min, max));

  /// <summary>Adds a double slider with a local key string, default, and min/max bounds.</summary>
  public UiSliderValueBuilder<UiDoubleNode, double> Double(string localKey, double defaultValue, double min, double max)
    => Double(UiLocalKey.Create(localKey, nameof(localKey)), defaultValue, min, max);

  /// <summary>Adds a double slider with default and min/max bounds using the next sequential child key.</summary>
  public UiSliderValueBuilder<UiDoubleNode, double> Double(double defaultValue, double min, double max)
    => AddDoubleValue(null, defaultValue, new InclusiveRange<double>(min, max));

  /// <summary>Adds a double slider with an explicit local key, default, and range object.</summary>
  public UiSliderValueBuilder<UiDoubleNode, double> Double(UiLocalKey localKey, double defaultValue, InclusiveRange<double> valueRange)
    => AddExplicitDoubleValue(localKey, defaultValue, valueRange);

  /// <summary>Adds a double slider with a local key string, default, and range object.</summary>
  public UiSliderValueBuilder<UiDoubleNode, double> Double(string localKey, double defaultValue, InclusiveRange<double> valueRange)
    => Double(UiLocalKey.Create(localKey, nameof(localKey)), defaultValue, valueRange);

  /// <summary>Adds a double slider with default and range object using the next sequential child key.</summary>
  public UiSliderValueBuilder<UiDoubleNode, double> Double(double defaultValue, InclusiveRange<double> valueRange)
    => AddDoubleValue(null, defaultValue, valueRange);

  /// <summary>Adds a double slider defaulting to the range minimum, with an explicit local key.</summary>
  public UiSliderValueBuilder<UiDoubleNode, double> Double(UiLocalKey localKey, InclusiveRange<double> valueRange)
    => AddExplicitDoubleValue(localKey, null, valueRange);

  /// <summary>Adds a double slider defaulting to the range minimum, with a local key string.</summary>
  public UiSliderValueBuilder<UiDoubleNode, double> Double(string localKey, InclusiveRange<double> valueRange)
    => Double(UiLocalKey.Create(localKey, nameof(localKey)), valueRange);

  /// <summary>Adds a double slider defaulting to the range minimum, using the next sequential child key.</summary>
  public UiSliderValueBuilder<UiDoubleNode, double> Double(InclusiveRange<double> valueRange)
    => AddDoubleValue(null, null, valueRange);

  /// <summary>Adds a double slider with an explicit local key; configure range/default before building.</summary>
  public UiSliderValueBuilder<UiDoubleNode, double> Double(UiLocalKey localKey)
    => AddExplicitDoubleValue(localKey, null, null);

  /// <summary>Adds a double slider with a local key string; configure range/default before building.</summary>
  public UiSliderValueBuilder<UiDoubleNode, double> Double(string localKey)
    => Double(UiLocalKey.Create(localKey, nameof(localKey)));

  /// <summary>Adds a double slider using the next sequential child key; configure range/default before building.</summary>
  public UiSliderValueBuilder<UiDoubleNode, double> Double()
    => AddDoubleValue(null, null, null);

  /// <summary>Adds a checkbox with an explicit local key and default value.</summary>
  public UiDefaultValueBuilder<UiCheckboxNode, bool> Checkbox(UiLocalKey localKey, bool defaultValue)
    => AddExplicitCheckboxValue(localKey, defaultValue);

  /// <summary>Adds a checkbox with a local key string and default value.</summary>
  public UiDefaultValueBuilder<UiCheckboxNode, bool> Checkbox(string localKey, bool defaultValue)
    => Checkbox(UiLocalKey.Create(localKey, nameof(localKey)), defaultValue);

  /// <summary>Adds a checkbox with a default value using the next sequential child key.</summary>
  public UiDefaultValueBuilder<UiCheckboxNode, bool> Checkbox(bool defaultValue)
    => AddCheckboxValue(null, defaultValue);

  /// <summary>Adds a checkbox with an explicit local key; default is false unless configured.</summary>
  public UiDefaultValueBuilder<UiCheckboxNode, bool> Checkbox(UiLocalKey localKey)
    => AddExplicitCheckboxValue(localKey, null);

  /// <summary>Adds a checkbox with a local key string; default is false unless configured.</summary>
  public UiDefaultValueBuilder<UiCheckboxNode, bool> Checkbox(string localKey)
    => Checkbox(UiLocalKey.Create(localKey, nameof(localKey)));

  /// <summary>Adds a checkbox using the next sequential child key; default is false unless configured.</summary>
  public UiDefaultValueBuilder<UiCheckboxNode, bool> Checkbox()
    => AddCheckboxValue(null, null);

  /// <summary>Adds a color wheel with an explicit local key and default managed color.</summary>
  public UiDefaultValueBuilder<UiColorwheelNode, ManagedColor> Colorwheel(UiLocalKey localKey, ManagedColor defaultValue)
    => AddExplicitColorwheelValue(localKey, defaultValue);

  /// <summary>Adds a color wheel with a local key string and default managed color.</summary>
  public UiDefaultValueBuilder<UiColorwheelNode, ManagedColor> Colorwheel(string localKey, ManagedColor defaultValue)
    => Colorwheel(UiLocalKey.Create(localKey, nameof(localKey)), defaultValue);

  /// <summary>Adds a color wheel with a default managed color using the next sequential child key.</summary>
  public UiDefaultValueBuilder<UiColorwheelNode, ManagedColor> Colorwheel(ManagedColor defaultValue)
    => AddColorwheelValue(null, defaultValue);

  /// <summary>Adds a color wheel with an explicit local key; default is black unless configured.</summary>
  public UiDefaultValueBuilder<UiColorwheelNode, ManagedColor> Colorwheel(UiLocalKey localKey)
    => AddExplicitColorwheelValue(localKey, null);

  /// <summary>Adds a color wheel with a local key string; default is black unless configured.</summary>
  public UiDefaultValueBuilder<UiColorwheelNode, ManagedColor> Colorwheel(string localKey)
    => Colorwheel(UiLocalKey.Create(localKey, nameof(localKey)));

  /// <summary>Adds a color wheel using the next sequential child key; default is black unless configured.</summary>
  public UiDefaultValueBuilder<UiColorwheelNode, ManagedColor> Colorwheel()
    => AddColorwheelValue(null, null);

  /// <summary>Adds a reseed button node with an explicit local key.</summary>
  public UiDefaultValueBuilder<UiSeedNode, int> Seed(UiLocalKey localKey)
    => AddExplicitSeedValue(localKey);

  /// <summary>Adds a reseed button node with a local key string.</summary>
  public UiDefaultValueBuilder<UiSeedNode, int> Seed(string localKey)
    => Seed(UiLocalKey.Create(localKey, nameof(localKey)));

  /// <summary>Adds a reseed button node using the next sequential child key.</summary>
  public UiDefaultValueBuilder<UiSeedNode, int> Seed()
    => AddSeedValue(null);

  /// <summary>Adds a choice list built from explicit display/value choices and an explicit local key.</summary>
  public UiChoiceListValueBuilder<TValue> ChoiceList<TValue>(UiLocalKey localKey, params UiChoiceListNodeChoice<TValue>[] choices)
    where TValue : notnull
    => AddExplicitChoiceListValue(localKey, choices);

  /// <summary>Adds a choice list built from explicit display/value choices and a local key string.</summary>
  public UiChoiceListValueBuilder<TValue> ChoiceList<TValue>(string localKey, params UiChoiceListNodeChoice<TValue>[] choices)
    where TValue : notnull
    => ChoiceList(UiLocalKey.Create(localKey, nameof(localKey)), choices);

  /// <summary>Adds a choice list from explicit choices using the next sequential child key.</summary>
  public UiChoiceListValueBuilder<TValue> ChoiceList<TValue>(params UiChoiceListNodeChoice<TValue>[] choices)
    where TValue : notnull
    => AddChoiceListValue(null, choices);

  /// <summary>Adds a choice list populated from an enum, with an explicit local key.</summary>
  public UiValueBuilder<UiChoiceListNode<TEnum>, TEnum> ChoiceListFromEnum<TEnum>(UiLocalKey localKey, Func<TEnum, string>? nameMapper = null)
    where TEnum : struct, Enum {
    Guard.ArgumentNull(localKey);
    return AddEnumChoiceList(localKey, nameMapper);
  }

  /// <summary>Adds a choice list populated from an enum, with a local key string.</summary>
  public UiValueBuilder<UiChoiceListNode<TEnum>, TEnum> ChoiceListFromEnum<TEnum>(string localKey, Func<TEnum, string>? nameMapper = null)
    where TEnum : struct, Enum
    => ChoiceListFromEnum<TEnum>(UiLocalKey.Create(localKey, nameof(localKey)), nameMapper);

  /// <summary>Adds a choice list populated from an enum using the next sequential child key.</summary>
  public UiValueBuilder<UiChoiceListNode<TEnum>, TEnum> ChoiceListFromEnum<TEnum>(Func<TEnum, string>? nameMapper = null)
    where TEnum : struct, Enum
    => AddEnumChoiceList(null, nameMapper);

  /// <summary>Adds a choice list populated from values, with an explicit local key.</summary>
  public UiChoiceListValueBuilder<TValue> ChoiceListFromValues<TValue>(UiLocalKey localKey, params TValue[] values)
    where TValue : notnull
    => AddExplicitChoiceListFromValuesValue(localKey, values);

  /// <summary>
  /// Adds a choice list populated from values, with a local key string. For string-valued lists,
  /// pass an explicit <see cref="UiLocalKey"/> to avoid overload ambiguity with the values-only
  /// overload.
  /// </summary>
  public UiChoiceListValueBuilder<TValue> ChoiceListFromValues<TValue>(string localKey, params TValue[] values)
    where TValue : notnull
    => ChoiceListFromValues<TValue>(UiLocalKey.Create(localKey, nameof(localKey)), values);

  /// <summary>Adds a choice list populated from values using the next sequential child key.</summary>
  public UiChoiceListValueBuilder<TValue> ChoiceListFromValues<TValue>(params TValue[] values)
    where TValue : notnull
    => AddChoiceListFromValuesValue(null, values);
}