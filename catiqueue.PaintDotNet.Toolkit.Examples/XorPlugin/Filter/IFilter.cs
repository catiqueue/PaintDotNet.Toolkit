namespace catiqueue.PaintDotNet.Toolkit.Examples.XorPlugin;

/// <summary>Decides whether a pattern value should be painted or the source pixel preserved.</summary>
public interface IFilter {
  /// <summary>Returns true when <paramref name="patternValue"/> passes the filter.</summary>
  bool Filter(int patternValue);
}
