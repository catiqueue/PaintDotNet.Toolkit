using System.Numerics;
using catiqueue.PaintDotNet.Toolkit.Math;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;

public abstract record UiSliderNodeBase<T>(string Name, T Default, Range<T> ValueRange) : UiValueNodeBase<T>(Name, Default) where T : INumber<T> {
  public UiSliderNodeBase(string Name, Range<T> ValueRange) : this(Name, ValueRange.Min, ValueRange) { }
}