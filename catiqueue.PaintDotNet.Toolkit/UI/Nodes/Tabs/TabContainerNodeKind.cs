/// <summary>
/// Identifies which kind of tab-container node owns a
/// <see cref="TabContainerStateHelper"/>. The value selects the descriptive label used in
/// the helper's diagnostic messages.
/// </summary>
internal enum TabContainerNodeKind {
  /// <summary>An enum-valued tab container (<c>UiPageNode&lt;T&gt;</c>).</summary>
  TabContainer,

  /// <summary>A tool selector container (<c>UiToolSelectNode&lt;T&gt;</c>).</summary>
  ToolSelect
}
