using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values;

namespace catiqueue.PaintDotNet.Toolkit.UI.Builders;

/// <summary>Concrete seed-button builder that constructs its immutable node directly.</summary>
public sealed class UiSeedValueBuilder : UiDefaultValueBuilder<UiSeedNode, int> {
  internal UiSeedValueBuilder(UiBuildContext context, UiKey key) : base(context, key) { }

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

  /// <inheritdoc />
  protected override UiSeedNode CreateDefaultNode(bool hasConfiguredDefault, int configuredDefault)
    => new(Key, hasConfiguredDefault ? configuredDefault : 0, DisplayName);
}
