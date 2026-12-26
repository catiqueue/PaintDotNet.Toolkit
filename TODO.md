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

<!-- todo:item id="keys-not-compatibility" -->
## Stop treating UI keys as a serialization/compatibility contract

- **Context:** Much of the current design, documentation, tests, and changelog guidance assumes
  UI keys become persisted Paint.NET property/token names, so changing a key layout or property
  name is treated as a breaking compatibility change. That assumption appears in positional-key
  warnings, explicit `UiLocalKey` override guidance, semver/changelog rules, exact implicit-key
  assertions in tests, and comments across the toolkit and examples.
- **Correction / direction:** UI keys are not a compatibility contract; changing them does not
  break compatibility. Discuss and redo everything built on the opposite assumption: revisit
  the key model and whether explicit local-key overrides are needed, revise XML docs, README,
  CONTRIBUTING, AGENTS, and CHANGELOG guidance, and remove compatibility-based key assertions
  from tests where they obscure intent. Tests may still use explicit keys when that improves
  readability. Agree on the intended key semantics before changing code.
<!-- /todo:item -->
