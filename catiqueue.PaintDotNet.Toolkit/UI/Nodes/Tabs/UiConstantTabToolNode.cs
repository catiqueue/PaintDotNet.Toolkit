using catiqueue.PaintDotNet.Toolkit.Binding;
using catiqueue.PaintDotNet.Toolkit.UI;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Tabs;

/// <summary>
/// A childless tool tab that always produces the same value. It is intentionally separate
/// from <see cref="UiTabToolNode{TResult}"/> and takes no child nodes, matching the
/// builder-level restriction that constant tools cannot contain UI controls.
/// </summary>
public sealed class UiConstantTabToolNode<TResult> : UiTabToolNodeBase<TResult> {
  /// <summary>The fixed value returned by this tool tab.</summary>
  public TResult Constant { get; }

  /// <summary>The constant bind source exposed by this tool tab.</summary>
  public override INamedBindSource<TResult> BindSource { get; }

  /// <summary>Creates a childless tool tab that always returns <paramref name="constant"/>.</summary>
  public UiConstantTabToolNode(UiKey key, string? displayName, TResult constant)
    : base(key, displayName) {
    Constant = constant;
    // Constant sources ignore the property collection and simply return the stored value.
    BindSource = new GraphBindSource<TResult>(new BindName(key.Value), new GetterNode<TResult>(key.Value, () => constant));
  }

  /// <summary>Creates a childless tool tab from a full key string that always returns <paramref name="constant"/>.</summary>
  public UiConstantTabToolNode(string key, string? displayName, TResult constant)
    : this(UiKey.Create(key, nameof(key)), displayName, constant) { }
}
