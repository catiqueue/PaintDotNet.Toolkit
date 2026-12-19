using catiqueue.PaintDotNet.Toolkit.UI.Builders;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values.Sliders;

namespace catiqueue.PaintDotNet.Toolkit.Examples.Extensions;

/// <summary>The four value builders that make up a camera control group.</summary>
public sealed record PixelCameraNodes(
    UiValueBuilder<UiIntNode, int> X,
    UiValueBuilder<UiIntNode, int> Y,
    UiValueBuilder<UiDoubleNode, double> Zoom,
    UiValueBuilder<UiIntNode, int> Rotation);
