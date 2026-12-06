using System;
using System.Collections.Generic;
using System.Linq;

using catiqueue.PaintDotNet.Toolkit.Binding;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;
using PaintDotNet.IndirectUI;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Tabs;

public record UiTabPageNode(string Name, params IUiNode[] Nodes) : IUiNode {
  public required string Display { get; set { field = value; controlCustomizer.AddConfig(nameof(Display), x => x.Text = field); } }

  private readonly ControlContainerBuilder<TabPageControlInfo, ControlInfo> containerBuilder = new(
    (props) => new(),
    (props) => Nodes.Select(n => n.BuildControl(props)),
    (parent, child) => parent.AddChildControl(child)
  );
  private readonly ControlCustomizer<TabPageControlInfo> controlCustomizer = new();

  public IEnumerable<Property> Properties => Nodes.SelectMany(x => x.Properties);
  public ControlInfo BuildControl(PropertyCollection props) => controlCustomizer.ApplyConfig(containerBuilder.BuildControl(props));
}

public record UiTabToolNode<TResult> : UiTabPageNode, IBindSourceProvider<TResult> {
  public INamedBindSource<TResult> BindSource { get; init; }

  // ok that's just easier and it's internal so i don't give much shit 
  internal UiTabToolNode(string name, IBindSourceProvider<TResult> provider, params IUiNode[] nodes) : base(name, nodes) {
    BindSource = provider.BindSource;
  }

  public UiTabToolNode(string name, TResult constant) 
  : this(name, new NamedBindSource<TResult>(name, new(() => constant))) { }
}

public sealed record UiTabToolNode<T, TResult>(string Name, IUiValueNode<T> Node, Func<T, TResult> map) 
    : UiTabToolNode<TResult>(Name, Node.Map(map), Node);

public sealed record UiTabToolNode<T1, T2, TResult>(string Name, IUiValueNode<T1> N1, IUiValueNode<T2> N2, Func<T1, T2, TResult> map) 
    : UiTabToolNode<TResult>(Name, BindSourceGroup.FromProviders(N1, N2).Map(map), N1, N2);

public sealed record UiTabToolNode<T1, T2, T3, TResult> (string Name, 
      IUiValueNode<T1> N1, IUiValueNode<T2> N2, IUiValueNode<T3> N3, Func<T1, T2, T3, TResult> map) 
    : UiTabToolNode<TResult>(Name, BindSourceGroup.FromProviders(N1, N2, N3).Map(map), N1, N2, N3);

public sealed record UiTabToolNode<T1, T2, T3, T4, TResult> (string Name, 
      IUiValueNode<T1> N1, IUiValueNode<T2> N2, IUiValueNode<T3> N3, IUiValueNode<T4> N4, Func<T1, T2, T3, T4, TResult> map) 
    : UiTabToolNode<TResult>(Name, BindSourceGroup.FromProviders(N1, N2, N3, N4).Map(map), N1, N2, N3, N4);

public sealed record UiTabToolNode<T1, T2, T3, T4, T5, TResult> (string Name, 
      IUiValueNode<T1> N1, IUiValueNode<T2> N2, IUiValueNode<T3> N3, IUiValueNode<T4> N4, 
      IUiValueNode<T5> N5, Func<T1, T2, T3, T4, T5, TResult> map) 
    : UiTabToolNode<TResult>(Name, BindSourceGroup.FromProviders(N1, N2, N3, N4, N5).Map(map), N1, N2, N3, N4, N5);

public sealed record UiTabToolNode<T1, T2, T3, T4, T5, T6, TResult> (string Name, 
      IUiValueNode<T1> N1, IUiValueNode<T2> N2, IUiValueNode<T3> N3, IUiValueNode<T4> N4, 
      IUiValueNode<T5> N5, IUiValueNode<T6> N6, Func<T1, T2, T3, T4, T5, T6, TResult> map) 
    : UiTabToolNode<TResult>(Name, BindSourceGroup.FromProviders(N1, N2, N3, N4, N5, N6).Map(map), N1, N2, N3, N4, N5, N6);

public sealed record UiTabToolNode<T1, T2, T3, T4, T5, T6, T7, TResult> (string Name, 
      IUiValueNode<T1> N1, IUiValueNode<T2> N2, IUiValueNode<T3> N3, IUiValueNode<T4> N4, 
      IUiValueNode<T5> N5, IUiValueNode<T6> N6, IUiValueNode<T7> N7, Func<T1, T2, T3, T4, T5, T6, T7, TResult> map) 
    : UiTabToolNode<TResult>(Name, BindSourceGroup.FromProviders(N1, N2, N3, N4, N5, N6, N7).Map(map), N1, N2, N3, N4, N5, N6, N7);

public sealed record UiTabToolNode<T1, T2, T3, T4, T5, T6, T7, T8, TResult> (string Name, 
      IUiValueNode<T1> N1, IUiValueNode<T2> N2, IUiValueNode<T3> N3, IUiValueNode<T4> N4, 
      IUiValueNode<T5> N5, IUiValueNode<T6> N6, IUiValueNode<T7> N7, IUiValueNode<T8> N8, Func<T1, T2, T3, T4, T5, T6, T7, T8, TResult> map) 
    : UiTabToolNode<TResult>(Name, BindSourceGroup.FromProviders(N1, N2, N3, N4, N5, N6, N7, N8).Map(map), N1, N2, N3, N4, N5, N6, N7, N8);