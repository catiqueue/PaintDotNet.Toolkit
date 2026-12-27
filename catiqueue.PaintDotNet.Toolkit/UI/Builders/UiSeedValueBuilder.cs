using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values;

namespace catiqueue.PaintDotNet.Toolkit.UI.Builders;

/// <summary>Concrete seed-button builder that constructs its immutable node directly.</summary>
internal sealed class UiSeedValueBuilder : UiDefaultValueBuilder<UiSeedNode, int> {
  public UiSeedValueBuilder(UiBuildContext context, UiKey key) : base(context, key) { }

  /// <inheritdoc />
  protected override UiSeedNode CreateDefaultNode(bool hasConfiguredDefault, int configuredDefault)
    => new(Key, hasConfiguredDefault ? configuredDefault : 0, DisplayName);
}
