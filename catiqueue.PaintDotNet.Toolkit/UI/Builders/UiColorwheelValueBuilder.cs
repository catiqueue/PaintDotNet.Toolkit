using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values;
using PaintDotNet.Imaging;

namespace catiqueue.PaintDotNet.Toolkit.UI.Builders;

/// <summary>Concrete color-wheel builder that constructs its immutable node directly.</summary>
public sealed class UiColorwheelValueBuilder : UiDefaultValueBuilder<UiColorwheelNode, ManagedColor> {
  internal UiColorwheelValueBuilder(UiBuildContext context, UiKey key) : base(context, key) { }

  /// <summary>Sets the default color for the color wheel.</summary>
  public override UiColorwheelValueBuilder Default(ManagedColor defaultValue) {
    base.Default(defaultValue);
    return this;
  }

  /// <summary>Sets the label shown by Paint.NET for this color wheel.</summary>
  public override UiColorwheelValueBuilder Display(string displayName) {
    base.Display(displayName);
    return this;
  }

  /// <inheritdoc />
  protected override UiColorwheelNode CreateDefaultNode(
      bool hasConfiguredDefault, ManagedColor configuredDefault)
    => new(
      Key,
      hasConfiguredDefault ? configuredDefault : ManagedColor.Create(SrgbColors.Black),
      DisplayName);
}
