# Changelog

## 2.0.0

- Pinned Paint.NET.Plugin.SDK to 5.2.1 for reproducible builds.
- Adopted four-part file/assembly/product versions while keeping SemVer package versions.
- Added deferred builder configuration APIs for sliders, checkboxes, color wheels, seed buttons, and choice lists: `.Display(...)`, `.Range(...)`, `.Default(...)`, `.Choices(...)`, and `.Values(...)` configure builders before immutable node materialization, with validation at build time.
- Added low-argument builder entry points (`Int()`, `Double()`, `Checkbox()`, `Colorwheel()`, `Seed()`, and empty choice-list builders) and `UiChoiceListNodeChoice.Create(...)` for inferred choice entries.
- Added concrete public builder types (`UiIntSliderValueBuilder`, `UiDoubleSliderValueBuilder`, `UiCheckboxValueBuilder`, `UiColorwheelValueBuilder`, `UiSeedValueBuilder`, `UiChoiceListValueBuilder<T>`, and `UiEnumChoiceListValueBuilder<T>`) plus the shared `UiChoiceListBuilder<T>` base; built-in `UiContainerBuilder` methods now return concrete builder types.
- Changed builder configuration to reject duplicate calls to `.Display(...)`, `.Default(...)`, `.Range(...)`, `.Choices(...)`, and `.Values(...)`, including conflicting choice/value configuration; previously repeated `.Display(...)` calls overwrote the existing value.
- Added initial-value constructors to `UiSeedNode` for explicit seed defaults.
- Breaking migration: recompile plugins against the updated toolkit, remove repeated builder configuration calls, and configure each setting at most once before building the UI.
- Added safe concept-specific control configuration methods to typed builders: slider settings (changes, up/down increments, tick marks, range wrapping, reset/header lines, decimal places, exponential scaling, slider styles), button text on seed buttons, color-wheel reset/header settings, and descriptions/footnotes/multiline dropdown settings; invalid value ranges and duplicate configuration are rejected.

## 1.0.0

- Added public validated `UiKey`, `UiLocalKey`, and `BindName` types; migrated builders, nodes,
  bindings, generated overloads, examples, and tests (breaking key/bind-name API change).
- Added internal `Guard` validation helpers and tightened repeated validation diagnostics.
- Added `PluginOptions<TSelf>` base for automatic shallow option cloning; simplified example
  options models to derive from it.
- Added memoized provider-graph bindings, render-refresh getter sources, and token-apply
  `BindReaction` bindings.
- Added CPU row-span rendering with cancellation checks, rendering tests, and benchmarks.
- Added MathGen weight presets, block-sampled render-quality proxies, normalized rescale handling,
  explicit unbound sampler validation, and expression invariant tests.
- Improved Xor example enum/filter/painter validation and Noise example precision validation and
  raw-node tests.
- Added centralized build properties/package versions, local build/verification script, CI
  workflow, toolkit NuGet metadata with bundled generator analyzer and SourceLink, hardened Release
  cleanup, and the VS Code F5 Debug deployment workflow.
