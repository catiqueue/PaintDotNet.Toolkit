using PaintDotNet.IndirectUI;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;

/// <summary>Anything that can turn a property collection into a Paint.NET control.</summary>
public interface IControlBuilder {
  /// <summary>Builds the UI control using the supplied property collection.</summary>
  public ControlInfo BuildControl(PropertyCollection props);
}
