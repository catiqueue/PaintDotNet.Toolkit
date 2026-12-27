using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values;

namespace catiqueue.PaintDotNet.Toolkit.UI.Builders;

/// <summary>Concrete seed-button builder that constructs its immutable node directly.</summary>
public sealed class UiSeedValueBuilder : UiDefaultValueBuilder<UiSeedNode, int> {
  internal UiSeedValueBuilder(UiBuildContext context, UiKey key) : base(context, key) { }

  /// <summary>Sets the description shown for this seed button.</summary>
  public override UiSeedValueBuilder Description(string description) {
    base.Description(description);
    return this;
  }

  /// <summary>Sets whether Paint.NET shows this seed button's header line.</summary>
  public override UiSeedValueBuilder ShowHeaderLine(bool showHeaderLine) {
    base.ShowHeaderLine(showHeaderLine);
    return this;
  }

  /// <summary>Sets the initial seed value for the seed button.</summary>
  public override UiSeedValueBuilder Default(int defaultValue) {
    base.Default(defaultValue);
    return this;
  }

  /// <summary>Sets the label shown by Paint.NET for this seed button.</summary>
  public override UiSeedValueBuilder Display(string displayName) {
    base.Display(displayName);
    return this;
  }

  /// <summary>Sets the seed button text; equivalent to <see cref="Display"/> for seed buttons.</summary>
  public UiSeedValueBuilder ButtonText(string buttonText) => Display(buttonText);

  /// <inheritdoc />
  protected override UiSeedNode CreateDefaultNode(bool hasConfiguredDefault, int configuredDefault)
    => new(Key, hasConfiguredDefault ? configuredDefault : 0, DisplayName, ControlConfiguration);
}
