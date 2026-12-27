using System;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Values;

namespace catiqueue.PaintDotNet.Toolkit.UI.Builders;

/// <summary>Concrete checkbox builder that constructs its immutable node directly.</summary>
public sealed class UiCheckboxValueBuilder : UiDefaultValueBuilder<UiCheckboxNode, bool> {
  internal UiCheckboxValueBuilder(UiBuildContext context, UiKey key) : base(context, key) { }

  /// <summary>Sets the description shown for this checkbox.</summary>
  public override UiCheckboxValueBuilder Description(string description) {
    base.Description(description);
    return this;
  }

  /// <summary>Sets whether Paint.NET shows this checkbox's header line.</summary>
  public override UiCheckboxValueBuilder ShowHeaderLine(bool showHeaderLine) {
    base.ShowHeaderLine(showHeaderLine);
    return this;
  }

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

  /// <summary>Sets the footnote shown with this checkbox.</summary>
  public UiCheckboxValueBuilder Footnote(string footnote) {
    ArgumentNullException.ThrowIfNull(footnote);
    ThrowIfBuilt();
    ControlConfiguration.SetFootnote(footnote);
    return this;
  }

  /// <inheritdoc />
  protected override UiCheckboxNode CreateDefaultNode(bool hasConfiguredDefault, bool configuredDefault)
    => new(Key, hasConfiguredDefault ? configuredDefault : false, DisplayName, ControlConfiguration);
}
