using catiqueue.PaintDotNet.Toolkit.Binding;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Tabs;

/// <summary>
/// A childless tool tab that always produces the same value. It is intentionally separate
/// from <see cref="UiTabToolNode{TResult}"/> and takes no child nodes, matching the
/// builder-level restriction that constant tools cannot contain UI controls.
/// </summary>
public sealed class UiConstantTabToolNode<TResult> : UiTabToolNodeBase<TResult> {
  /// <summary>The fixed value returned by this tool tab.</summary>
  public TResult Constant { get; }

  public override INamedBindSource<TResult> BindSource { get; }

  public UiConstantTabToolNode(string key, string? displayName, TResult constant)
    : base(key, displayName) {
    Constant = constant;
    // Constant sources ignore the property collection and simply return the stored value.
    BindSource = new NamedBindSource<TResult>(key, new(() => constant));
  }
}
