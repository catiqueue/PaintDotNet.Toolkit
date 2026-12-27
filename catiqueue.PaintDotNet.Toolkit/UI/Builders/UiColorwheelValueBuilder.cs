using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values;
using PaintDotNet.Imaging;

namespace catiqueue.PaintDotNet.Toolkit.UI.Builders;

/// <summary>Concrete color-wheel builder that constructs its immutable node directly.</summary>
public sealed class UiColorwheelValueBuilder : UiDefaultValueBuilder<UiColorwheelNode, ManagedColor> {
  internal UiColorwheelValueBuilder(UiBuildContext context, UiKey key) : base(context, key) { }

  /// <summary>Sets the description shown for this color wheel.</summary>
  public override UiColorwheelValueBuilder Description(string description) {
    base.Description(description);
    return this;
  }

  /// <summary>Sets whether Paint.NET shows this color wheel's header line.</summary>
  public override UiColorwheelValueBuilder ShowHeaderLine(bool showHeaderLine) {
    base.ShowHeaderLine(showHeaderLine);
    return this;
  }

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

  /// <summary>Sets whether Paint.NET shows the color wheel's reset button.</summary>
  public UiColorwheelValueBuilder ShowResetButton(bool showResetButton) {
    ThrowIfBuilt();
    ControlConfiguration.SetShowResetButton(showResetButton);
    return this;
  }

  /// <inheritdoc />
  protected override UiColorwheelNode CreateDefaultNode(
      bool hasConfiguredDefault, ManagedColor configuredDefault)
    => new(
      Key,
      hasConfiguredDefault ? configuredDefault : ManagedColor.Create(SrgbColors.Black),
      DisplayName,
      ControlConfiguration);
}
