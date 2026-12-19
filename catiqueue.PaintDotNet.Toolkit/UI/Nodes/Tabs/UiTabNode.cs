using System;
using System.Collections.Generic;
using System.Linq;
using catiqueue.PaintDotNet.Toolkit.Binding;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;
using PaintDotNet.IndirectUI;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Tabs;

/// <summary>
/// A page inside a tab set or tool selector. It acts as a container node whose control
/// is a <see cref="TabPageControlInfo"/>; its optional display name becomes the tab text.
/// </summary>
public class UiTabPageNode : UiContainerNodeBase {
  private readonly ControlContainerBuilder<TabPageControlInfo, ControlInfo> containerBuilder;
  private readonly ControlCustomizer<TabPageControlInfo> controlCustomizer = new();

  /// <summary>The text shown on this tab page, if any.</summary>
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

  /// <summary>Builds the tab page control with its display text and child controls.</summary>
  public override ControlInfo BuildControl(PropertyCollection props)
    => controlCustomizer.ApplyConfig(containerBuilder.BuildControl(props));
}

/// <summary>
/// Common base for tool tabs that produce a result value. A tool tab is a tab page with
/// an associated <see cref="BindSource"/>; concrete variants either read that value from
/// child properties or return a fixed constant.
/// </summary>
public abstract class UiTabToolNodeBase<TResult> : UiTabPageNode, IBindSourceProvider<TResult> {
  /// <summary>The source used to read this tool tab's selected result value.</summary>
  public abstract INamedBindSource<TResult> BindSource { get; }

  protected UiTabToolNodeBase(string key, string? displayName, params IUiNode[] nodes)
    : base(key, displayName, nodes) { }
}

/// <summary>
/// A tool tab whose result is derived from its child UI properties through a source.
/// It can contain any child nodes, including the value nodes that the source reads.
/// </summary>
public sealed class UiTabToolNode<TResult> : UiTabToolNodeBase<TResult> {
  public override INamedBindSource<TResult> BindSource { get; }

  public UiTabToolNode(string key, string? displayName, IBindSourceProvider<TResult> source, params IUiNode[] nodes)
    : base(key, displayName, nodes) {
    ArgumentNullException.ThrowIfNull(source);
    BindSource = source.BindSource;
  }
}

/// <summary>
/// A childless tool tab that always produces the same value. It is intentionally separate
/// from <see cref="UiTabToolNode{TResult}"/> and takes no child nodes, matching the
/// builder-level restriction that constant tools cannot contain UI controls.
/// </summary>
public sealed class UiConstantTabToolNode<TResult> : UiTabToolNodeBase<TResult> {
  /// <summary>The fixed value returned by this tool tab.</summary>
  public TResult Constant { get; }

  public override INamedBindSource<TResult> BindSource { get; }

  public UiConstantTabToolNode(string key, string? displayName, TResult constant)
    : base(key, displayName) {
    Constant = constant;
    // Constant sources ignore the property collection and simply return the stored value.
    BindSource = new NamedBindSource<TResult>(key, new(() => constant));
  }
}

/// <summary>
/// Marker for arity-generated <c>From</c> factories that combine one to five value nodes
/// into a tool tab node. The generated overloads live in Arity.UiTabToolNode.g.cs.
/// </summary>
public static partial class UiTabToolNode { }
