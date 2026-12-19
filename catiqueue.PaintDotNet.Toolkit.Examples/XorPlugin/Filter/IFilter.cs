namespace catiqueue.PaintDotNet.Toolkit.Examples.XorPlugin;

/// <summary>Decides whether a given XOR/AND/OR result should use the painter's color or keep the source pixel.</summary>
public interface IFilter {
  /// <summary>Returns true when the computed magic value passes the filter.</summary>
  bool Filter(int magic);
}
