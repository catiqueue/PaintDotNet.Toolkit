# Changelog

## 1.0.1

- Pinned Paint.NET.Plugin.SDK to 5.2.1 for reproducible builds.
- Adopted four-part file/assembly/product versions while keeping SemVer package versions.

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
