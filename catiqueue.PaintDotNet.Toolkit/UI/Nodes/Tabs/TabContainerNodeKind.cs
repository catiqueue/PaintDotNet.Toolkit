/// <summary>
/// Identifies which kind of tab-container node owns a
/// <c>TabContainerStateHelper</c>. The value selects the descriptive label used in
/// the helper's diagnostic messages.
/// </summary>
internal enum TabContainerNodeKind {
  /// <summary>An enum-valued tab container (<c>UiPageNode&lt;TEnum&gt;</c>).</summary>
  TabContainer,

  /// <summary>A tool selector container (<c>UiToolSelectNode&lt;TResult&gt;</c>).</summary>
  ToolSelect
}
