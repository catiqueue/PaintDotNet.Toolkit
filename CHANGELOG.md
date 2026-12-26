# Changelog and versioning

`catiqueue.PaintDotNet.Toolkit` uses Semantic Versioning (`MAJOR.MINOR.PATCH`) for both the
assembly/package version and the documented API surface.

## Versioning convention

- **MAJOR** — breaking public API changes, or changes that alter the default builder key layout,
  property names, or persisted Paint.NET configuration-token compatibility. Include migration
  notes in the changelog entry.
- **MINOR** — backward-compatible public APIs, controls, generators, or features. Adding new
  optional overloads or UI controls that do not reorder existing implicit keys fits here.
- **PATCH** — backward-compatible bug fixes, performance work, documentation, tests, and build
  tooling that do not change public API or key/property behavior.

Notes:

- Keys become Paint.NET property names and affect token/serialization compatibility. Adding,
  removing, or reordering implicit builder children changes implicit positional keys even when the
  public API is otherwise compatible; call this out explicitly in the changelog and treat it as a
  compatibility-sensitive change.
- Keep the package version in `catiqueue.PaintDotNet.Toolkit/catiqueue.PaintDotNet.Toolkit.csproj`
  in sync with the newest changelog entry.
- Document public API, key-layout, and packaging changes under the next release heading as they
  are made.

## 1.0.0

- Added public validated `UiKey`, `UiLocalKey`, and `BindName` types; migrated builders, nodes,
  bindings, generated overloads, examples, and tests (breaking key/bind-name API change).
- Added internal `Guard` validation helpers and tightened repeated validation diagnostics.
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
