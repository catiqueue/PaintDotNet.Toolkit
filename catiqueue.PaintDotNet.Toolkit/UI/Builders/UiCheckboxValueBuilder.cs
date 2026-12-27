using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values;

namespace catiqueue.PaintDotNet.Toolkit.UI.Builders;

/// <summary>Concrete checkbox builder that constructs its immutable node directly.</summary>
public sealed class UiCheckboxValueBuilder : UiDefaultValueBuilder<UiCheckboxNode, bool> {
  internal UiCheckboxValueBuilder(UiBuildContext context, UiKey key) : base(context, key) { }

  /// <summary>Sets the default checked state for the checkbox.</summary>
  public override UiCheckboxValueBuilder Default(bool defaultValue) {
    base.Default(defaultValue);
    return this;
  }

  /// <summary>Sets the label shown by Paint.NET for this checkbox.</summary>
  public override UiCheckboxValueBuilder Display(string displayName) {
    base.Display(displayName);
    return this;
  }

  /// <inheritdoc />
  protected override UiCheckboxNode CreateDefaultNode(bool hasConfiguredDefault, bool configuredDefault)
    => new(Key, hasConfiguredDefault ? configuredDefault : false, DisplayName);
}
