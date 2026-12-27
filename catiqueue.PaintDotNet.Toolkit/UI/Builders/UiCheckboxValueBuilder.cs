using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values;

namespace catiqueue.PaintDotNet.Toolkit.UI.Builders;

/// <summary>Concrete checkbox builder that constructs its immutable node directly.</summary>
internal sealed class UiCheckboxValueBuilder : UiDefaultValueBuilder<UiCheckboxNode, bool> {
  public UiCheckboxValueBuilder(UiBuildContext context, UiKey key) : base(context, key) { }

  /// <inheritdoc />
  protected override UiCheckboxNode CreateDefaultNode(bool hasConfiguredDefault, bool configuredDefault)
    => new(Key, hasConfiguredDefault ? configuredDefault : false, DisplayName);
}
