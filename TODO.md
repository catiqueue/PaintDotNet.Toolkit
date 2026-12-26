# TODO

This file stores active TODO items between machine-readable markers. Use `scripts/Todo.ps1`
to list, read, add, insert, delete, or get the first/last item by descriptive text ID.

<!-- todo:item id="frictionless-key-apis" -->
## Keep key/bind-name APIs frictionless for plugin authors

- **Context:** Public key and bind-name types (`UiKey`, `UiLocalKey`, `BindName`) currently
  require plugin authors to write object creation such as `new UiLocalKey("...")` and
  `new BindName("...")` at call sites. The toolkit's goal is to make plugin authoring as easy,
  enjoyable, and frictionless as possible: users should not have to type much, and internal code
  should handle object creation and validation for them.
- **Observation / decision direction:** Users should be able to supply plain strings where
  natural (builder root/local keys, `BindSource.From`, named sources/targets, and similar
  author-facing APIs) while internal code creates and validates the key/bind-name objects. Keep
  the public types for type safety and internal boundaries if useful, but hide explicit
  construction from normal plugin authoring. Revisit the Section 8.2 choice to omit implicit
  conversions in favor of string-friendly overloads/factories or another low-ceremony API,
  while preserving fail-fast validation, clear diagnostics, and explicit key/property-name
  compatibility.
<!-- /todo:item -->
