using System;
using System.Collections.Generic;
using System.Linq;
using catiqueue.PaintDotNet.Toolkit.Binding;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;
using PaintDotNet.IndirectUI;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Tabs;

public class UiTabPageNode : UiContainerNodeBase {
  private readonly ControlContainerBuilder<TabPageControlInfo, ControlInfo> containerBuilder;
  private readonly ControlCustomizer<TabPageControlInfo> controlCustomizer = new();

  public string? DisplayName { get; }

  public UiTabPageNode(string key, string? displayName, params IUiNode[] nodes) : base(key, nodes) {
    DisplayName = displayName;
    if (displayName is not null)
      controlCustomizer.AddConfig(nameof(DisplayName), control => control.Text = displayName);
    containerBuilder = new(
      props => new TabPageControlInfo(),
      props => ChildNodes.Select(n => n.BuildControl(props)),
      (parent, child) => parent.AddChildControl(child)
    );
  }

  public UiTabPageNode(string key, params IUiNode[] nodes) : this(key, null, nodes) { }

  public override ControlInfo BuildControl(PropertyCollection props)
    => controlCustomizer.ApplyConfig(containerBuilder.BuildControl(props));
}

public abstract class UiTabToolNodeBase<TResult> : UiTabPageNode, IBindSourceProvider<TResult> {
  public abstract INamedBindSource<TResult> BindSource { get; }

  protected UiTabToolNodeBase(string key, string? displayName, params IUiNode[] nodes)
    : base(key, displayName, nodes) { }
}

public sealed class UiTabToolNode<TResult> : UiTabToolNodeBase<TResult> {
  public override INamedBindSource<TResult> BindSource { get; }

  public UiTabToolNode(string key, string? displayName, IBindSourceProvider<TResult> source, params IUiNode[] nodes)
    : base(key, displayName, nodes) {
    ArgumentNullException.ThrowIfNull(source);
    BindSource = source.BindSource;
  }
}

public sealed class UiConstantTabToolNode<TResult> : UiTabToolNodeBase<TResult> {
  public TResult Constant { get; }
  public override INamedBindSource<TResult> BindSource { get; }

  public UiConstantTabToolNode(string key, string? displayName, TResult constant)
    : base(key, displayName) {
    Constant = constant;
    BindSource = new NamedBindSource<TResult>(key, new(() => constant));
  }
}

public static partial class UiTabToolNode { }
