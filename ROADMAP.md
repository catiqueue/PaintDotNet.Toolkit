# Roadmap

This roadmap captures correctness fixes, architectural improvements, performance work, example
cleanups, and missing engineering infrastructure identified while reviewing the repository at
`main` (`e7f2577`).

Priorities: **P0** = correctness/data-loss/runtime crash risk, **P1** = important quality or
performance issue, **P2** = maintainability/ergonomics/documentation.

---

## 1. Correctness bugs and hardening

### 1.1 Fix `HashByteGenerator.Next()` so it actually advances state — P0
completed.

### 1.2 Fix equality implementations on `NamedBindSource<T>` and `NamedBindTarget<TClass,T>` — P0
completed.

### 1.3 Fix `PluginInfoBase` image decoding and caching — P0
completed.

### 1.4 Harden `PluginSupportInfoGenerator` — P0/P1
completed.

### 1.5 Cache the tab-state property and harden tab container casts — P0
completed.

### 1.6 Validate choice-list contents — P1
completed.

### 1.7 Guard `DivisibleFilter` against invalid divisors — P1
completed.

### 1.8 Fix numeric/helper edge cases — P1
completed.

### 1.9 Harden binding source property lookup errors — P1
completed.

### 1.10 Harden `ChangeTracker`/`ChangeSet` - P2
completed.

---

## 2. UI builders, nodes, and model architecture

### 2.1 Make key allocation and persistence semantics explicit — P1
completed.

### 2.2 Validate raw-node UI trees as strictly as builder trees - P1
completed.

### 2.3 Validate container child control types at build time - P1
completed.

### 2.4 Improve builder configuration guards and customizer determinism - P1
completed.

### 2.5 Expose a clear extension point for custom UI nodes/builders - P2
completed.

### 2.6 Resolve dynamic document-size invalidation — P0/P1 design issue
completed.

### 2.7 Clean up `OnRegenerationRequired`/token lifecycle documentation — P2
completed.

### 2.8 API consistency cleanup - P2
completed.

---

## 3. Binding and model runtime

### 3.1 Stop rebuilding expensive derived objects on every token apply - P0 performance/UX
completed.

### 3.2 Bound expression complexity before evaluating — P0/P1
completed.

### 3.3 Improve binding diagnostics and validation - P2
completed.

---

## 4. Rendering and performance

### 4.1 Expand `IRenderingContext` for row/span fast paths - P1
completed.

### 4.2 Add rendering benchmarks and correctness tests — P1
completed.

---

## 5. Examples cleanup and feature polish

### 5.1 Implement the pending camera default-value TODO — P1
completed.

### 5.2 Xor example improvements — P2
- `DivisibleFilter` validation (see §1.7).
- Ensure `Operation`/filter/painter enum validation and invalid enum handling are covered (the choice list validates enum contiguity).
- `HsvPainter` uses `MathF.Sin(magic)`/`MathF.Cos(magic)` with `int` implicitly converted to
  `float`; verify/document precision for large world coordinates in tests.
- **Decision:** Document that `Options.Clone()` is a shallow clone sharing camera/filter/
  painter references and that those implementations are expected to be immutable/stateless; do
  not add equality/diagnostics support unless a concrete need arises.

### 5.3 Noise example improvements — P2
- `NoiseGenerator.Execute(coordinate)` receives no precision; precision is applied in the
  plugin. **Decision:** Validate `Options.Precision` on its setter (require 2..255) so
  standalone Options cannot store an invalid precision.
- Raw-node keys in `Plugin.OnModelCreating` mirror builder hierarchy manually; once §2.2 adds
  node-tree validation, cover this path with tests and document the raw-node construction
  pattern.

### 5.4 MathGen improvements — P1/P2
- Performance/rebuild/complexity fixes in §3.1 and §3.2.
- **Decision:** Expose `ExpressionWeights` through a UI choice list of curated
  `ExpressionWeightPreset` profiles (`ExpressionWeightPresets`), covering focused operation
  families and combinations.
- **Decision:** In normalized mode, apply `RescaleFactor` as well (normalized coordinates are
  multiplied by the rescale factor, rather than ignoring it); document the interaction and
  update the UI label/README accordingly. Keep degenerate `1x1` documents safe.
- Review/verify expression range heuristics with property-based/fuzz tests: every evaluated
  value must be finite and `Normalize` must return `[0,1]`; check `Modulo`/`Divide` edge cases,
  extreme `constantRange`/`complexity`, and all unary/binary operators against a direct
  evaluator (including `Cosh`/`Cube` clamping and NaN avoidance).
- **Decision:** Cache compiled/evaluated expressions and precomputed channel ranges for
  unchanged settings; add tests for camera rotation/zoom corner bounds (including descending
  ranges and `1xN`/`Nx1` documents).
- **Decision:** `Options.Sampler` must be explicitly bound before rendering; standalone
  construction should not silently render a `1x1` sampler. Make unbound state explicit/invalid
  or otherwise require binding initialization, and test/document that contract.

---

## 6. Engineering infrastructure, tests, and build hygiene

### 6.1 Add a real test project — P0/P1
completed.

### 6.2 Build, package, and CI automation — P1
- **Decision:** Centralize shared build properties via `Directory.Build.props`/
  `Directory.Packages.props` (and the Paint.NET SDK version), but **keep the existing wildcard
  assembly version / non-deterministic behavior**; reproducible/deterministic release builds
  are not required yet.
- Remove unused `AutoConstructor` PackageReference from both toolkit and examples csproj files
  (search shows no attribute usage) and clean up commented-out `ComputeSharp.D2D1` references
  if not planned.
- **Decision:** Add a **local build script and a CI workflow** that builds Debug/Release with
  warnings as errors, runs tests, and verifies the Release ILLink/ILRepack output; document the
  trim/merge target's `CleanMergedOutput` deletion behavior and make sure it cannot delete user
  files or outputs unexpectedly.
- Update `.vscode/launch.json` to avoid a hard-coded `C:\Program Files\paint.net\PaintDotNet.exe`
  path (use a configurable environment variable/documentation) and add a solution-level build
  task in `tasks.json` alongside the examples project build.
- **Decision:** The toolkit is intended as a **NuGet package** for plugin authors; add package
  metadata (version, authors, license, README, symbols/source link) and verify the
  toolkit/generator packaging story.

### 6.3 Documentation and cleanup — P2
- Add a root `README.md` with repository layout, build/debug instructions, architecture
  summary, binding/UI model overview, and links to example plugins; add a short
  CONTRIBUTING/architecture note documenting the invariants (immutable nodes, builders own
  mutation, key/display separation, color boundary conversions, no GPU classes yet, no general
  callback/event system unless approved).
- Remove stale/TODO comments: `CpuRenderingContext.cs` `// TODO :)`,
  `CpuPluginBase.cs` `// TODO: maybe coming later`,
  `MathGenPlugin/Plugin.cs` `"DynamicDocumentSize hack"` wording (after §2.6), commented
  `IEquatable` constraints, and the unprofessional banner in
  `PluginSupportInfoGenerator.cs`.
- Keep the existing XML-comment-everything convention in sync with fixes; run a documentation
  coverage check (or audit manually) for public types/members and add missing summaries.
- **Decision:** Add a concise **changelog/versioning convention** for toolkit API changes
  (semver-style), especially because key/property-name changes affect Paint.NET
  token/serialization compatibility.

---

## 7. Open questions to verify against Paint.NET runtime behavior

These assumptions could not be settled from static inspection alone and should be tested when
the test/integration harness exists:

- Does Paint.NET call `OnSetToken` with a non-null token on initial plugin activation and on
  document resize, or must plugins refresh document-size-dependent bindings themselves?
- Are `Property` instances from `CompiledUi.Properties` safe to reuse in multiple
  `PropertyCollection` instances, and does `TabContainerStateProperty` require a single
  canonical instance (assumed yes in §1.5)?
- What is the actual stream-lifetime requirement/behavior of Paint.NET's
  `Image.FromStream(..., true)` in the target runtime, and does the plugin loader dispose
  support-info images?
- Does `UiSeedNode`'s full-range `Int32Property` increment button handle overflow/wrapping at
  `int.MaxValue`/`int.MinValue` in Paint.NET's config UI?
- Does the Release ILLink/ILRepack pipeline preserve behavior for all reflection/expression
  tree/`typeof` usage after future refactors (especially generated attributes and source
  names)?

---

## 8. Mid-road issues

Items identified while implementing earlier roadmap work rather than from the initial review
pass.

### 8.1 Add shared validation guard helpers — P2
completed.

### 8.2 Validate node/builder keys once with public key types — P2
completed.
