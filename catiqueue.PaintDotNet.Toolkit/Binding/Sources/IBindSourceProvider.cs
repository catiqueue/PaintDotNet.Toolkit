namespace catiqueue.PaintDotNet.Toolkit.Binding;

/// <summary>Something that can expose a named bind source to the binding system.</summary>
public interface IBindSourceProvider<out TValue> {
  /// <summary>The named source exposed by this provider.</summary>
  public INamedBindSource<TValue> BindSource { get; }
}
