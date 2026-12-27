using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values;
using PaintDotNet.Imaging;

namespace catiqueue.PaintDotNet.Toolkit.UI.Builders;

/// <summary>Concrete color-wheel builder that constructs its immutable node directly.</summary>
internal sealed class UiColorwheelValueBuilder : UiDefaultValueBuilder<UiColorwheelNode, ManagedColor> {
  public UiColorwheelValueBuilder(UiBuildContext context, UiKey key) : base(context, key) { }

  /// <inheritdoc />
  protected override UiColorwheelNode CreateDefaultNode(
      bool hasConfiguredDefault, ManagedColor configuredDefault)
    => new(
      Key,
      hasConfiguredDefault ? configuredDefault : ManagedColor.Create(SrgbColors.Black),
      DisplayName);
}
