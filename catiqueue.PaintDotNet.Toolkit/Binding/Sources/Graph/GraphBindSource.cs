using System;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.Binding;

/// <summary>
/// Named bind source that carries internal provider graph metadata. The public
/// <see cref="NamedBindSource{T}"/> type remains untouched for custom and legacy sources.
/// </summary>
internal sealed class GraphBindSource<T> : IBindSourceProvider<T>, INamedBindSource<T>, IGraphBindSource {
  /// <summary>Creates a graph-aware named source around an immutable provider node.</summary>
  internal GraphBindSource(string name, ProviderNode<T> node) {
    ArgumentException.ThrowIfNullOrWhiteSpace(name);
    ArgumentNullException.ThrowIfNull(node);
    Name = name;
    Node = node;
  }

  /// <summary>The diagnostic name of this source.</summary>
  public string Name { get; }

  /// <summary>The immutable graph node evaluated by the model.</summary>
  internal ProviderNode<T> Node { get; }

  /// <summary>Exposes the typed node through the non-generic covariance adapter view.</summary>
  ProviderNode IGraphBindSource.UntypedNode => Node;

  /// <summary>Evaluates this source directly using a temporary token-apply runtime.</summary>
  public T Get(PropertyCollection props) {
    var runtime = new ProviderRuntime();
    runtime.BeginTokenApply(props);
    return runtime.Evaluate(Node);
  }

  /// <summary>Allows this graph source to be passed as a provider without wrapping.</summary>
  INamedBindSource<T> IBindSourceProvider<T>.BindSource => this;

  /// <summary>Returns the source name for diagnostics.</summary>
  public override string ToString() => Name;

  /// <summary>
  /// Resolves a named source to its graph node, wrapping custom/legacy sources as opaque leaves.
  /// </summary>
  internal static ProviderNode<T> ResolveNode(INamedBindSource<T> source) {
    ArgumentNullException.ThrowIfNull(source);
    if (source is IGraphBindSource graph) {
      if (graph.UntypedNode is ProviderNode<T> typed)
        return typed;

      // Covariant interface conversion: GraphBindSource<Derived> exposed as Base.
      // Adapter preserves the underlying node's identity/cache through the runtime.
      return new CompositeNode<T>(
        source.Name,
        runtime => (T)runtime.EvaluateUntyped(graph.UntypedNode)!);
    }

    return new OpaqueLeafNode<T>(source);
  }
}
