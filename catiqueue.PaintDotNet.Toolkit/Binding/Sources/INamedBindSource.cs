using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.Binding;

/// <summary>A source of a value that can produce itself from a Paint.NET property collection.</summary>
public interface INamedBindSource<out T> {
  /// <summary>Diagnostic name of this source, usually the UI property key or a composed name.</summary>
  BindName Name { get; }

  /// <summary>Reads the current value from the supplied property collection.</summary>
  T Get(PropertyCollection props);
}
