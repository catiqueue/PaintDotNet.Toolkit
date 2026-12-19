using System;
using System.Collections.Generic;
using System.Linq;
using catiqueue.PaintDotNet.Toolkit.Math;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values.Sliders;
using PaintDotNet.Imaging;

namespace catiqueue.PaintDotNet.Toolkit.UI.Builders;

public abstract class UiContainerBuilder : UiBuilderBase {
  private readonly List<UiBuilderBase> _children = new();

  internal UiContainerBuilder(UiBuildContext context, string key) : base(context, key) { }

  protected void AddChild(UiBuilderBase child) {
    ArgumentNullException.ThrowIfNull(child);
    _children.Add(child);
  }

  protected IUiNode[] BuildChildren() => _children.Select(child => child.BuildNode()).ToArray();

  private UiValueBuilder<TNode, TValue> AddValue<TNode, TValue>(string? localKey, Func<string, string?, TNode> factory)
    where TNode : IUiValueNode<TValue> {
    var key = AllocateChildKey(localKey);
    var builder = new UiValueBuilder<TNode, TValue>(Context, key, factory);
    AddChild(builder);
    return builder;
  }

  public TabsetBuilder<TEnum> Tabset<TEnum>(string localKey) where TEnum : struct, Enum {
    var key = AllocateChildKey(localKey);
    var builder = new TabsetBuilder<TEnum>(Context, key);
    AddChild(builder);
    return builder;
  }

  public TabsetBuilder<TEnum> Tabset<TEnum>() where TEnum : struct, Enum {
    var key = AllocateChildKey(null);
    var builder = new TabsetBuilder<TEnum>(Context, key);
    AddChild(builder);
    return builder;
  }

  public ToolSelectBuilder<TResult> ToolSelect<TResult>(string localKey) {
    var key = AllocateChildKey(localKey);
    var builder = new ToolSelectBuilder<TResult>(Context, key);
    AddChild(builder);
    return builder;
  }

  public ToolSelectBuilder<TResult> ToolSelect<TResult>() {
    var key = AllocateChildKey(null);
    var builder = new ToolSelectBuilder<TResult>(Context, key);
    AddChild(builder);
    return builder;
  }

  public UiValueBuilder<UiIntNode, int> Int(string localKey, int defaultValue, int min, int max)
    => AddValue<UiIntNode, int>(localKey, (key, display) => new UiIntNode(key, defaultValue, new InclusiveRange<int>(min, max), display));

  public UiValueBuilder<UiIntNode, int> Int(int defaultValue, int min, int max)
    => AddValue<UiIntNode, int>(null, (key, display) => new UiIntNode(key, defaultValue, new InclusiveRange<int>(min, max), display));

  public UiValueBuilder<UiIntNode, int> Int(string localKey, int defaultValue, InclusiveRange<int> valueRange)
    => AddValue<UiIntNode, int>(localKey, (key, display) => new UiIntNode(key, defaultValue, valueRange, display));

  public UiValueBuilder<UiIntNode, int> Int(int defaultValue, InclusiveRange<int> valueRange)
    => AddValue<UiIntNode, int>(null, (key, display) => new UiIntNode(key, defaultValue, valueRange, display));

  public UiValueBuilder<UiIntNode, int> Int(string localKey, InclusiveRange<int> valueRange)
    => AddValue<UiIntNode, int>(localKey, (key, display) => new UiIntNode(key, valueRange, display));

  public UiValueBuilder<UiIntNode, int> Int(InclusiveRange<int> valueRange)
    => AddValue<UiIntNode, int>(null, (key, display) => new UiIntNode(key, valueRange, display));

  public UiValueBuilder<UiDoubleNode, double> Double(string localKey, double defaultValue, double min, double max)
    => AddValue<UiDoubleNode, double>(localKey, (key, display) => new UiDoubleNode(key, defaultValue, new InclusiveRange<double>(min, max), display));

  public UiValueBuilder<UiDoubleNode, double> Double(double defaultValue, double min, double max)
    => AddValue<UiDoubleNode, double>(null, (key, display) => new UiDoubleNode(key, defaultValue, new InclusiveRange<double>(min, max), display));

  public UiValueBuilder<UiDoubleNode, double> Double(string localKey, double defaultValue, InclusiveRange<double> valueRange)
    => AddValue<UiDoubleNode, double>(localKey, (key, display) => new UiDoubleNode(key, defaultValue, valueRange, display));

  public UiValueBuilder<UiDoubleNode, double> Double(double defaultValue, InclusiveRange<double> valueRange)
    => AddValue<UiDoubleNode, double>(null, (key, display) => new UiDoubleNode(key, defaultValue, valueRange, display));

  public UiValueBuilder<UiDoubleNode, double> Double(string localKey, InclusiveRange<double> valueRange)
    => AddValue<UiDoubleNode, double>(localKey, (key, display) => new UiDoubleNode(key, valueRange, display));

  public UiValueBuilder<UiDoubleNode, double> Double(InclusiveRange<double> valueRange)
    => AddValue<UiDoubleNode, double>(null, (key, display) => new UiDoubleNode(key, valueRange, display));

  public UiValueBuilder<UiCheckboxNode, bool> Checkbox(string localKey, bool defaultValue)
    => AddValue<UiCheckboxNode, bool>(localKey, (key, display) => new UiCheckboxNode(key, defaultValue, display));

  public UiValueBuilder<UiCheckboxNode, bool> Checkbox(bool defaultValue)
    => AddValue<UiCheckboxNode, bool>(null, (key, display) => new UiCheckboxNode(key, defaultValue, display));

  public UiValueBuilder<UiColorwheelNode, ManagedColor> Colorwheel(string localKey, ManagedColor defaultValue)
    => AddValue<UiColorwheelNode, ManagedColor>(localKey, (key, display) => new UiColorwheelNode(key, defaultValue, display));

  public UiValueBuilder<UiColorwheelNode, ManagedColor> Colorwheel(ManagedColor defaultValue)
    => AddValue<UiColorwheelNode, ManagedColor>(null, (key, display) => new UiColorwheelNode(key, defaultValue, display));

  public UiValueBuilder<UiSeedNode, int> Seed(string localKey)
    => AddValue<UiSeedNode, int>(localKey, (key, display) => new UiSeedNode(key, display));

  public UiValueBuilder<UiSeedNode, int> Seed()
    => AddValue<UiSeedNode, int>(null, (key, display) => new UiSeedNode(key, display));

  public UiValueBuilder<UiChoiceListNode<T>, T> ChoiceList<T>(string localKey, params UiChoiceListNodeChoice<T>[] choices)
    where T : notnull
    => AddValue<UiChoiceListNode<T>, T>(localKey, (key, display) => new UiChoiceListNode<T>(key, choices, display));

  public UiValueBuilder<UiChoiceListNode<T>, T> ChoiceList<T>(params UiChoiceListNodeChoice<T>[] choices)
    where T : notnull
    => AddValue<UiChoiceListNode<T>, T>(null, (key, display) => new UiChoiceListNode<T>(key, choices, display));

  public UiValueBuilder<UiChoiceListNode<TEnum>, TEnum> ChoiceListFromEnum<TEnum>(string localKey, Func<TEnum, string>? nameMapper = null)
    where TEnum : struct, Enum
    => AddValue<UiChoiceListNode<TEnum>, TEnum>(localKey, (key, display) => UiChoiceListNode.FromEnum<TEnum>(key, nameMapper, display));

  public UiValueBuilder<UiChoiceListNode<TEnum>, TEnum> ChoiceListFromEnum<TEnum>(Func<TEnum, string>? nameMapper = null)
    where TEnum : struct, Enum
    => AddValue<UiChoiceListNode<TEnum>, TEnum>(null, (key, display) => UiChoiceListNode.FromEnum<TEnum>(key, nameMapper, display));

  public UiValueBuilder<UiChoiceListNode<T>, T> ChoiceListFromValues<T>(string localKey, params T[] values)
    where T : notnull
    => AddValue<UiChoiceListNode<T>, T>(localKey, (key, display) => UiChoiceListNode.FromValues<T>(key, values, display));

  public UiValueBuilder<UiChoiceListNode<T>, T> ChoiceListFromValues<T>(params T[] values)
    where T : notnull
    => AddValue<UiChoiceListNode<T>, T>(null, (key, display) => UiChoiceListNode.FromValues<T>(key, values, display));
}
