using catiqueue.PaintDotNet.Toolkit.Binding;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Tabs;

namespace catiqueue.PaintDotNet.Toolkit.UI.Builders;

/// <summary>
/// Internal contract shared by the two kinds of tool tabs: source-backed tabs and
/// childless constant tabs. It lets <see cref="ToolSelectBuilder{TResult}"/> collect both
/// in one list and materialize them uniformly.
/// </summary>
internal interface IToolTabBuilder<TResult> : IBindSourceProvider<TResult> {
  UiTabToolNodeBase<TResult> BuildToolNode();
}
