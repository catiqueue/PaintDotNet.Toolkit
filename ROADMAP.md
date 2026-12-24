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
- Files: `UI/Builders/UiBuilderBase.cs`, `UI/Builders/UiContainerBuilder.cs`,
  `UI/Nodes/Base/UiNodeBase.cs`, `Plugins/Model/CompiledUi.cs`.
- **Decision:** Keep implicit suffixes counting **child position** (current behavior:
  explicit-key siblings still consume positions); document the rule and add tests.
- Keys become Paint.NET property names and therefore affect token/serialization compatibility.
  **Decision:** Add a documented warning/guide that custom user-visible controls should use
  stable explicit local keys, and add a key-schema snapshot test for the examples (defer an
  analyzer check unless needed later).
- **Decision:** Root keys follow the same dot-free rule as local keys (reject dots); validate
  root and raw-node keys through the same rules.

### 2.2 Validate raw-node UI trees as strictly as builder trees — P1
- Files: `UI/Nodes/Containers/UiContainerNodeBase.cs`,
  `UI/Nodes/Tabs/UiPageNode.cs`, `UI/Nodes/Tabs/UiToolSelectNode.cs`,
  `Plugins/Model/CompiledUi.cs`.
- Builder paths register keys in `UiBuildContext` and reject duplicate keys immediately. Raw
  node construction (`new UiPanelNode(...)`, used by the Noise example) bypasses that
  validation; `CompiledUi` only rejects duplicate property names, so duplicate non-value node
  keys (panels/tab pages/tool selects sharing a key) can slip through.
- **Decision:** Add a reusable node-tree validation pass invoked by `CompiledUi` (not eager
  constructor validation) that checks:
  - unique keys across all nodes and tab pages;
  - non-empty key segments and valid hierarchy/key format;
  - value node property names equal their node keys;
  - expected child control types for containers/tab pages/tool tabs.
- Make `CompiledUi.BuildControl(props)` validate that `props` is compatible (contains every
  required property, especially tab state properties) and throw a clear exception instead of
  letting `props[Key]!` fail with null dereferences.

### 2.3 Validate container child control types at build time — P1
- Files: `UI/Nodes/Containers/UiPanelNode.cs`, `UI/Nodes/Tabs/UiTabPageNode.cs`,
  `UI/Nodes/Tabs/UiPageNode.cs`, `UI/Nodes/Tabs/UiToolSelectNode.cs`.
- `UiPageNode`/`UiToolSelectNode` cast child `BuildControl` results with `as TabPageControlInfo`
  followed by `!`; a custom/faulty node produces a null cast and an opaque failure from
  `AddTab`. `UiPanelNode`/`UiTabPageNode` similarly assume child controls are acceptable. Check
  the built control type and throw a descriptive exception naming the offending child node/key.
- Add null checks around `props[key]` dereferences in control builders.

### 2.4 Improve builder configuration guards and customizer determinism — P1
- Files: `UI/Builders/Tabs/ToolTabBuilder.cs`, `UI/Nodes/Base/ControlCustomizer.cs`,
  `UI/Nodes/Base/UiValueNodeBase.cs`.
- **Decision:** `ToolTabBuilder.ApplySource` throws if a source is already assigned (no
  last-write-wins).
- **Decision:** `ControlCustomizer<T>` uses an ordered list of `(key, action)` pairs with
  replace-by-key semantics so insertion order is a real contract; validate null keys/actions.
- `UiValueNodeBase.controlCustomizer` is a mutable `protected` field; make it `readonly`/
  protected property if subclasses do not need to replace the instance.
- `UiValueNodeBase.DisplayName`/`Default` are exposed but the backing `Property` is protected;
  **Decision:** expose a public `Property` accessor for diagnostics/tests and document it.

### 2.5 Expose a clear extension point for custom UI nodes/builders — P2
- Files: `UI/Builders/Containers/UiContainerBuilder.cs`, `UI/Builders/UiBuilderBase.cs`,
  `UI/Builders/UiBuilder.cs`, `UI/Nodes/Base/`.
- `UiContainerBuilder.AddChild` is protected and node convenience methods are non-virtual;
  custom node types require either extension methods that can instantiate builders (limited by
  internal constructors/context) or falling back to raw nodes.
- **Decision:** Add a documented public `AddNode`/`AddBuilder` extension hook for custom
  `IUiNode`/`IUiValueNode<T>` implementations while preserving key allocation,
  materialization-once, and duplicate checks.
- **Decision:** Expose a public `Build()`/`RootNode` accessor on `UiBuilder` for testing,
  diagnostics, and non-plugin consumers.

### 2.6 Resolve dynamic document-size invalidation — P0/P1 design issue
- Files: `Plugins/CpuPluginBase.cs`, `Examples/Extensions/PixelCameraUtils.cs`,
  `Examples/PaintDotGenPlugin/Plugin.cs`.
- Both the pixel camera and PaintDotGen's `ExpressionSampler` read `DynamicDocumentSize` inside
  bindings, which only run in `OnSetToken`/`PluginModel.Apply`. If Paint.NET changes the
  document size (resize/crop, etc.) without delivering a token/property change, the bound
  camera viewport and sampler bounds remain stale: camera centering and normalized coordinate
  ranges are wrong, which can cause seams/wrong scaling on the next render. Verify the actual
  Paint.NET lifecycle (does resize always call `OnSetToken` with changed properties?).
- **Decision (on hold — brainstorm later):** The user agrees the camera and sampler should
  ideally be built in the render path (not per pixel), but the mechanism isn't settled yet.
  Keep §2.6 open as a design discussion; do not implement a refresh hook until we brainstorm
  the tree/refresh approach.

### 2.7 Clean up `OnRegenerationRequired`/token lifecycle documentation — P2
- File: `Plugins/CpuPluginBase.cs`.
- Remove `// TODO: maybe coming later` and document why `OnRegenerationRequired` receives a
  clone (and that it can be called for every changed property, including camera-only changes).
- **Decision:** Change the hook signature so `OnRegenerationRequired` receives the `ChangeSet`
  (or changed keys) directly, allowing plugins to skip expensive work when unrelated controls
  change; update docs/examples accordingly.
- Verify and document null-token behavior (`OnSetToken` currently returns early for a null
  token). If Paint.NET can pass a null token initially/reset, confirm options still reflect
  defaults and the UI/model baseline is correct; otherwise document the contract.

### 2.8 API consistency cleanup — P2
- **Decision:** Remove the commented-out `IEquatable<TParams>`/`IEquatable<TSelf>` dead text in
  `Plugins/IPluginOptions.cs`, `Plugins/CpuPluginBase.cs`, `Plugins/CpuPluginBase.Bgra32.cs`,
  and `Examples/XorPlugin/Options.cs`; options remain cloneable runtime snapshots without
  equality.
- **Decision:** Standardize small immutable types on `readonly record struct` where
  appropriate (`Bounds<T>`, `DegreeAngle`, etc.) and **seal `RegionPtrWrapper<T>`** (inheritance
  is not intended).
- Standardize generic parameter names in tab nodes/builders (`UiPageNode<T>` vs
  `TabsetBuilder<TEnum>`/`UiChoiceListNode<TEnum>` where `TEnum : struct, Enum`).
- Audit XML documentation coverage against the repository's "comment everything" convention:
  missing docs exist on members such as the `PluginInfoBase` abstract properties and several
  node constructors; keep comment style consistent.

---

## 3. Binding and model runtime

### 3.1 Stop rebuilding expensive derived objects on every token apply — P0 performance/UX
- Files: `Plugins/Model/PluginModel.cs`, `Examples/PaintDotGenPlugin/Plugin.cs`,
  `Examples/Extensions/PixelCameraUtils.cs`, `Examples/XorPlugin/Plugin.cs`.
- `PluginModel.Apply` executes all bindings first and then `ChangeTracker.Update`; derived
  sources are recomputed on every `Apply` regardless of which property changed. In
  PaintDotGen, `generatorSource` constructs a new `ExpressionGenerator` (random expression
  trees for four channels and range computation) on every token apply, even when only camera
  or unrelated controls changed; `cameraSource` also rebuilds a `PixelCamera` and sampler on
  every apply. Xor similarly rebuilds `DivisibleFilter`/`SolidPainter`/camera on every apply.
- **Decision:** Build a dependency/index graph that allows traversing from the final bound
  provider down to its defining property-reader providers; when at least one defining property
  changes, rebuild the derived object, otherwise reuse the cached version. Combine this with
  the dirty-property tracking (i.e. track dirty properties and memoize unaffected derived
  sources). At minimum in PaintDotGen, separate/cache the compiled generator from
  camera/document-size sampling so camera moves do not regenerate expression trees.
- Add measurements (allocation count/time) for dragging a slider and moving the camera; ensure
  stable controls do not regenerate unchanged derived objects.

### 3.2 Bound expression complexity before evaluating — P0/P1
- Files: `Examples/PaintDotGenPlugin/Expressions/ExpressionFactory.cs`,
  `ExpressionGenerator.cs`, `Plugin.cs`.
- Complexity is a UI slider `2..16` while `ExpressionGenerator` accepts `1..32`. With the
  weighted binary/unary recursive factory, the worst-case tree for depth `d` is a full binary
  tree of `2^d - 1` nodes per channel; depth 16 is up to ~65,535 nodes × 4 channels
  (~262k nodes) created on an apply and recursively evaluated per pixel. That can produce
  multi-second renders or UI stalls at high settings.
- **Decision:** Do **both**: optimize evaluation/representation (flatten/compile/iteratively
  evaluate expressions, share/cache work) while also bounding/aligning allowed complexity and
  showing a cost/depth warning in the UI.
- **Decision:** Write an explicit deterministic PRNG and provide it as a random source for
  `NoiseGeneratorPlugin` **alongside the existing `System.Random`-based one**; use the stable
  PRNG where generated images must be reproducible across .NET versions, and document/test its
  fixed sequence.
- Add performance tests/benchmarks at low/medium/high complexity and document expected cost.

### 3.3 Improve binding diagnostics and validation — P2
- Files: `Plugins/Model/PluginModelBuilder.cs`, `Plugins/Model/BindingTable.cs`,
  `Binding/Binders/Binder.cs`.
- **Decision:** Reject multiple bindings targeting the same options property (fail fast at
  model build/registration time).
- Expose or test `Binder.ToString()`/binding graph names; ensure source names in composed
  `Map`/`BindSourceGroup` diagnostics stay readable (currently nested parenthesized strings can
  become long).
- **Decision:** `PluginModelBuilder` is **build-once**: building or mutating after `Build()`
  throws.

---

## 4. Rendering and performance

### 4.1 Expand `IRenderingContext` for row/span fast paths — P1
- Files: `Plugins/Rendering/IRenderingContext.cs`, `CpuRenderingContext.cs`,
  `Canvases/RegionPtrWrapper.cs`, `Plugins/CpuPluginBase.cs`.
- Remove the `// TODO :)` comment in `CpuRenderingContext.cs` and document the coordinate
  contract (source anchored at document origin, destination anchored at output block offset).
- **Decision:** Add row/span fast-path APIs and optimize the default `OnRender` loop using row
  spans/pointers where valid, while keeping the safe absolute-coordinate API.
- **Decision:** Check `IsCancelRequested` per row and periodically inside long rows so wide
  rows cancel promptly; document cancellation semantics.
- Verify `RegionPtr` stride/offset behavior for source/destination locks and add tests for
  non-zero output block offsets and clipped regions. Improve `ArgumentOutOfRangeException`
  messages with the invalid coordinate and bounds.

### 4.2 Add rendering benchmarks and correctness tests — P1
- **Decision:** Add a dedicated **BenchmarkDotNet benchmark project** for rendering plus a
  **correctness test project** (see §6.1) covering tiled output, cancellation, pixel format,
  and bounds enforcement.
- Add tests that render tiles/blocks in different orders and compare against a full-frame
  render (no seams, consistent camera/viewport), and test cancellation, alpha/pixel format
  behavior, and bounds enforcement.
- Keep the abstract surface compatible with a future GPU path without implementing GPU classes
  (explicit project constraint); document how a GPU context would map onto the context/canvas
  interfaces.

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

### 5.4 PaintDotGen improvements — P1/P2
- Performance/rebuild/complexity fixes in §3.1 and §3.2.
- **Decision (postponed):** Consider exposing `ExpressionWeights` through plugin UI controls
  in a separate tab, but only if binding is easy; otherwise keep weights source-only. Do this
  later/after the core roadmap.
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
- There is currently no test project; validation has relied on temporary harnesses and clean
  builds. **Decision:** Use **xUnit**. Add a test project (e.g.
  `catiqueue.PaintDotNet.Toolkit.Tests`, `net11.0-windows`, referencing the toolkit and
  Paint.NET SDK) covering:
  - math: `InclusiveRange` ascending/descending/projection/clamping/midpoint/operators,
    `MathHelpers` rounding/scaling/precision/safe divide, `PixelCamera` transforms/zoom
    validation, angles and conversions, geometry bounds;
  - UI: enum validation rejection cases (empty, offset, gap, alias), builder key allocation and
    duplicate detection, materialization-once/mutation-after-build errors, tab/tool select
    validation, control building and property uniqueness, raw-node validation;
  - binding/model: source/target equality, property missing/type errors, derived map arities,
    duplicate targets, change tracking initial/change/reset/missing key, `ManagedColor`/
    value-type snapshots;
  - rendering: `RegionPtrWrapper` bounds and offset translation, tiled output consistency,
    cancellation, pixel format/alpha behavior;
  - examples/expression engine: deterministic generation, all operations finite, range
    normalization invariants, colorizer outputs for all `InterpreterKind`s, HashByteGenerator
    sequence, DivisibleFilter validation;
  - generators: compile sample inputs with `CSharpCompilation` + driver and assert generated
    source shapes (arity overloads, plugin attribute for arity 1/2, intermediate bases,
    generic/nested/constraint cases, existing attribute skip).
- Add tests for each exception message/contract fixed in §1–§2 and keep tests independent of
  machine state.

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
  `PaintDotGenPlugin/Plugin.cs` `"DynamicDocumentSize hack"` wording (after §2.6), commented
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
- **Context:** Several validation sites repeat verbose `if (...) throw ...` blocks with
  null/key/range/collection checks, especially in constructors and materialization helpers
  added by §1.5/§1.6. The detailed messages and fail-fast behavior are useful, but the
  vertical footprint and duplicated patterns are becoming noisy.
- **Goal:** short, consistent one-line guard calls without losing descriptive diagnostics or
  exception categories.
- **Decision:** add internal one-line `Guard`/`Require` helpers (for example
  `Guard.Argument(condition, message)` -> `ArgumentException`,
  `Guard.State(condition, message)` -> `InvalidOperationException`, plus null/whitespace/range
  helpers) and use them for repeated validation patterns only.
  - Do **not** name or model them as debug/test asserts: release builds must still throw, and
    `Assert` suggests a check stripped in Release or a test-only assertion.
  - Prefer BCL helpers (`ArgumentNullException.ThrowIfNull`,
    `ArgumentException.ThrowIfNullOrWhiteSpace`, range throw helpers) when their default
    message is sufficient.
  - Keep domain validators/materializers (such as `MaterializeChoices`, enum validation, and
    `TabContainerStateHelper` lookup/type validation) responsible for multi-step invariants;
    do not mechanically wrap every one-off condition in a generic guard if that hides intent.
  - Preserve exception contracts: `ArgumentException`/`ArgumentNullException`/
    `ArgumentOutOfRangeException` for invalid inputs, `InvalidOperationException` for invalid
    state or missing/wrong-typed collection entries. Keep contextual messages (node kind, key,
    expected type, index). `[CallerArgumentExpression]` can remove `nameof` noise where it
    does not hide the parameter name.
- **Scope to audit during implementation:** repeated null/key checks in `UiBuilderBase`,
  `UiNodeBase`, tab/container nodes and helpers, `UiChoiceListNode`/factories,
  `NamedBindSource`/`NamedBindTarget`, `ClassPropertySelector`, binding/model constructors,
  and `ChangeTracker`/`CompiledUi`. UI construction is not a hot path, so eager message
  construction is acceptable.

### 8.2 Validate node/builder keys once with public key types — P2
- **Context:** Full node keys are validated as strings at multiple boundaries
  (`UiBuilderBase.ValidateKey`, `UiNodeBase`, tab/container node constructors and
  `TabContainerStateHelper`), while builders allocate child keys and nodes revalidate them
  after materialization. Raw node constructors and factories also accept public strings, so
  validation cannot simply move to builders. Local child keys have an additional no-`.` rule.
- **Decision:** make key validation a public, one-time validated value type instead of plain
  strings. Public APIs intentionally switch from `string` keys to public key types:
  - `UiKey` for full node keys (non-null/non-whitespace; dot-separated path semantics).
  - `UiLocalKey` for dot-free builder child/local keys (non-null/non-whitespace and no `.`).
  - The two types are non-interchangeable public types sharing internal validation helpers,
    so the compiler prevents passing a local key where a full key is required and vice versa.
  - Both are immutable sealed classes/records (not defaultable structs, since
    `default(UiKey)` would bypass validation), use ordinal equality/hash/`ToString`, and expose
    the raw string (for example `.Value`) for Paint.NET `Property` names.
  - Key syntax validity is separate from tree uniqueness: `UiBuildContext` still owns
    duplicate-key rejection and `CompiledUi` still rejects duplicate property names from the
    resulting property collection.
- **Migration surface:** `UiNodeBase.Key`, node constructors and static factories, builder
  root/local parameters (`UiBuilder`, `UiBuilderBase`, `UiContainerBuilder`, tab/tool builders,
  `UiValueBuilder`), `UiBuildContext.Register`, and all examples/XML docs. Builders create
  keys at their public boundary, context registration receives validated keys, and nodes trust
  them. `UiNodeBase.Key` exposes `UiKey`, builder local-key parameters take `UiLocalKey`, and
  default root-key behavior (`"Root"`) is preserved through parameterless overloads or a
  default `UiKey` factory rather than string optional parameters.
- **Binding names are a separate concept:** `NamedBindSource.Name` and `NamedBindTarget.Name`
  are diagnostic/composed identities (`selector.ToString()`, derived names such as
  `"({resolved.Name} to {Type})"`), not UI node keys. Do not apply `UiKey`/dot/local rules to
  them.
  - **Decision:** introduce a public immutable `BindName` validated once for non-null/
    non-whitespace only. Use it in `NamedBindSource(…)`, `NamedBindTarget(…)`,
    `INamedBindSource.Name`, `NamedBindSource.ForPropertyName`, `BindSource.ForPropertyName`
    where applicable, binding extensions/composed names, selectors, and examples. `BindName`
    exposes the raw string for `PropertyCollection` lookups and diagnostics; binding equality
    remains name-only via `BindName` ordinal equality/hash.
- **Decision:** omit implicit conversions from `string` so call sites always make key/bind-name
  creation visible and validation cannot be bypassed accidentally. Group `UiKey`/`UiLocalKey`
  and `BindName` with their respective UI/binding concepts following the repository layout,
  and migrate toolkit code, examples, generated factories, and skill/XML docs together.
- Validation should verify invalid/empty keys, local-key dots, duplicate registration,
  property-name compatibility, binding equality behavior, and Debug/Release builds.
