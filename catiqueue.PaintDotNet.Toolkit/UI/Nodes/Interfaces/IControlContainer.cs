using PaintDotNet.IndirectUI;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Interfaces;

public interface IControlContainer<TContainer, TChild> where TContainer : ControlInfo where TChild : ControlInfo {
  public TContainer CreateContainer();
  public TChild 
}