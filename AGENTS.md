# AGENTS.md

Project guidance for agents working in `catiqueue.PaintDotNet.Toolkit`. Read this before editing; inspect the live repository state and relevant source files first.

## Workflow and validation

- Check `git status --short --branch` and `git log --oneline -5` before starting.
- There is no remote configured; do not push or create PRs unless the user asks or adds one.
- There is no test project. Validate changes with:
  ```powershell
  dotnet build PaintDotNet.Toolkit.slnx -c Debug --no-restore
  dotnet build PaintDotNet.Toolkit.slnx -c Release --no-restore
  ```
  Both must finish with **0 warnings and 0 errors**. Release runs ILRepack for the example output.
- Prefer constructor/build-time fail-fast validation. Use temporary harnesses outside the repository when behavior checks are needed.
- Preserve unrelated user work and untracked files.
- `.opencode/` is local/untracked; do not commit it unless asked. `ROADMAP.md` is tracked: after a roadmap branch merges, keep its header and replace the details beneath it with `completed.`; while unmerged, preserve the details.

## Git conventions

- Main integration branch: `main`. Feature branches use the `ai/` prefix.
- Do not commit or merge without explicit user direction.
- Use the AI identity per commit without changing global Git config:
  ```powershell
  git -c user.name="OpenCode Agent" -c user.email="agent@opencode.local" commit -m "..."
  ```
- Default integration is a merge into `main`; use fast-forward when possible. Rebase only local/unshared branches if `main` advanced. Never force-push or rewrite shared history.

## Architecture invariants

- **UI nodes** are pure immutable, construct-only data with validation. All data arrives through constructors; nodes expose only `Key`, `Properties`, `BuildControl(PropertyCollection)`, and (for value nodes) `BindSource`. No mutation APIs, naming inference, builder bookkeeping, or live UI behavior. No `IUiDisplayable`; display labels are applied through `ControlCustomizer`.
- **Builders** own all mutable construction state and are the only naming authority. They register keys in `UiBuildContext`, materialize nodes once via `BuildNode()`, and throw on mutation after build. Root creation is only through `UiBuilder.Panel` / `Tabset<TEnum>` / `ToolSelect<TResult>`; only one root is allowed. `UiContainerBuilder` intentionally has no `Panel(...)` (root-only). Add methods return handles; no `Up()` navigation or `out` parameters. Public extension hooks `UiContainerBuilder.AddNode`/`AddBuilder` add custom `IUiNode`/`IUiValueNode<T>` implementations or custom `UiBuilderBase` subclasses while preserving key allocation, duplicate checks, and materialization-once; `UiBuilder.Build()`/`RootNode` expose the materialized root for non-plugin consumers.
- **Keys** are dot-separated path segments from the root (default `Root`). Root and local keys must be non-empty, non-whitespace, and dot-free; raw-node/full keys are validated through the same segment rules. Implicit child segments count **child position** across all siblings (`Parent.0`, `Parent.1`, ...), including siblings given explicit local keys, so explicit-key siblings still consume positions; explicit local keys are appended instead. Full keys must be unique. Display names are never keys or property names. Keys become Paint.NET property names and affect token/serialization compatibility; implicit positional keys are the normal builder default (so inserting or reordering controls can change persisted keys), and explicit local keys are optional overrides.
- Keep builders options-agnostic; keep model, provider graph, binding, and reactions separate from UI construction.
- No general callback/event framework; only declarative build-time `BindReaction` bindings to provider outputs, which run during token apply only. No GPU rendering classes unless explicitly requested.
- **One top-level type per file.** Group related concepts in shared directories; keep namespaces/API stable when moving files. Promote nested public types to files; widen helpers only as needed (`internal`) and document why.
- Prefer enums over strings for predefined value sets. Validate invalid input early.
- **Comment everything:** XML docs on public types/members and concise comments for non-obvious mechanics/invariants. Keep comments accurate.
- Preserve existing file encoding and line endings; the repository mixes UTF-8 BOM, LF, and CRLF. When splitting a file, match the source style.

## UI details

- `UiValueNodeBase<T>` owns one property keyed by the node key; its bind source is named by that key. `BuildControl` validates `props` and property existence/type with descriptive `InvalidOperationException` messages instead of null-forgiving lookups.
- `BindSource<T>.ForPropertyName` is the canonical validated lookup: check `TryGetProperty` before reading, handle nullable `Property.Value` explicitly (null is valid only for nullable `T`), and report missing/wrong-typed values with descriptive errors naming source, key, expected `typeof(T)`, actual value type, and property type. `NamedBindSource<T>.ForPropertyName` delegates to it. Named wrappers use name-only equality/hash.
- **Choice lists** must be non-empty; reject null elements/values, null/whitespace display labels, duplicate values (`EqualityComparer<T>.Default`), and duplicate labels (`StringComparer.Ordinal`). `FromValues` rejects null items before `ToString()`; `FromEnum`/`FromValues` share node validation.
- **Enum-backed UI** requires non-empty, contiguous zero-based numeric values `0..Count-1` with no duplicate aliases (numeric contiguity, not source syntax). `UiPageNode<TEnum>` requires exactly one tab per enum value. Explicit choice lists/values remain unrestricted.
- **Tabs/tool selectors** share internal `TabContainerStateHelper`, which owns one cached `TabContainerStateProperty` per node, validates lookup/type and selected-index bounds with `InvalidOperationException`, and uses the `TabContainerNodeKind` enum for diagnostics. `PropertyCollection` clones properties, so `BuildControl` must use the collection's own cloned state property.
- **Tool tabs:** source-backed `ToolTabBuilder`/`UiTabToolNode` has children and requires a source; constant `ConstantToolBuilder`/`UiConstantTabToolNode` has no children. Keep them separate.
- **Color:** `UiColorwheelNode` uses `ManagedColor`/`ManagedColorProperty`, not `ColorBgra32`. `ManagedColor` is a color plus `IColorContext`; convert at boundaries with `GetSrgb()`/`GetBgra32(...)`. Examples create colors with `ManagedColor.Create(...)`; `NoiseGenerator` remains a raw `ColorBgra32` generator.
- **Seed control:** `UiSeedNode` must switch `ControlType` to `IncrementButton` before clearing `DisplayName` and setting `ButtonText` because Paint.NET replaces the `ControlProperties` bag when control type changes.

## Model, provider graph, bindings, rendering

- Keep binding core types small: `INamedBindSource`/`IBindSourceProvider`, `BindSource<T>`, `NamedBindSource<T>`, `IBinder`/`Binder`, `BindTarget`/`NamedBindTarget`, `BindingExtensions` (`BindTo`/`BindFrom`/`Map`), and `ClassPropertySelector`. `NamedBindSource<T>` remains the public/legacy wrapper; toolkit graph-aware sources use the internal `GraphBindSource<T>` wrapper carrying immutable `ProviderNode` definitions.
- `PluginModelBuilder<TOptions>` requires `IPluginOptions<TOptions>`, `ICloneable`, and `new()`; it accepts either a `UiBuilder` or a raw root node. It is build-once (second `Build()` and `Bind`/`BindReaction`/`BindDerived` after `Build()` throw) and rejects duplicate bindings to the same options property at registration time using the selected property name, not lambda parameter spelling. Generated arity overloads provide `BindDerived` for 1..5 sources; keep semantic types hand-written.
- `CompiledUi` validates the materialized tree, collects properties, and rejects duplicate names. `BindingTable` applies graph-aware bindings in order and defensively rejects duplicate target properties. Composed source diagnostic names stay readable without nested parentheses (`"A, B -> Type"`; `Binder.ToString()` is `"source -> target"`).
- Provider graph: `Map`, `BindSourceGroup.FromProviders`, and generated overloads create memoized `DerivedNode`/`CompositeNode` graphs. `ProviderRuntime` is owned by `PluginModel` and caches typed per-node values; unchanged inputs reuse cached output references, and `EqualityComparer<T>.Default` preserves value/reference semantics (including records, `ManagedColor`, NaN, signed zero, nulls). `BindSource.From(name, getter)` creates a token-untracked `GetterNode`; capture the getter, not a value. `ProviderNode`/`ProviderRuntime` are internal; custom/legacy `NamedBindSource` sources are wrapped as `OpaqueLeafNode`.
- `PluginModel.Apply(PropertyCollection, TOptions)` returns `void`: it evaluates the provider graph, writes options bindings, and runs `BindReaction` bindings on initial and changed outputs (receiving the new value plus a fresh cloned options snapshot). Reactions are token-apply only and run outside the model lock. `ChangeTracker`, `ChangeSet`, `PluginModel.Changes`, and `OnRegenerationRequired` were removed.
- `CpuPluginBase.OnSetToken` ignores null tokens defensively and calls `_model.Apply(token.Properties, _options)`. `OnRender` refreshes token-untracked getter providers into a cloned options snapshot under the model lock (`PluginModel.CreateRenderOptions`) without running reactions; `CpuPluginBase.DocumentSize`/`GetDocumentSize()` reads the scoped `IRenderingContext.DocumentSize` during refresh and `Environment.Document.Size` during token apply. `IRenderingContext<TPixel>.DocumentSize` defaults to `RealArea.Size`. Render tiles read immutable cloned options snapshots; token property leaves/opaque leaves reuse token-applied values during refresh.
- **CPU rendering:** `CpuPluginBase<TOptions>` uses `ColorBgra32`; generic `CpuPluginBase<TOptions, TPixel>` derives the output pixel format from `TPixel` (do not hard-code it). `OnRender` locks source/destination and uses `CpuRenderingContext<TPixel>`. `IRenderingContext<TPixel>` keeps the safe absolute-coordinate API and exposes required `GetSourceRowSpan`/`GetDestinationRowSpan`; `CpuRenderingContext` provides stride-aware zero-copy spans via `RegionPtrWrapper<T>` (source anchored at document origin, destination at output block offset). The default `OnRender` chunks destination row spans at 1024 pixels and calls `OnRowRender`; default `OnRowRender` calls `OnPixelRender`, and cancellation is checked per row and before every 1024-pixel segment. Row spans are valid only while render locks are held. `RegionPtrWrapper<T>` validates coordinates/rows with descriptive `ArgumentOutOfRangeException` messages. `OnPixelRender` remains the safe per-pixel hook and default `OnRowRender` fallback.

## Generators, math, examples

- `ArityGenerator` has a single `MaxArity = 5` knob and emits only for the toolkit assembly. Generated members are mechanical overloads/factories (`BindSourceGroup.FromProviders`, tuple `Map`, `UiTabToolNode.From`, `ToolTabBuilder.Value`, `PluginModelBuilder.BindDerived`); semantic concepts stay hand-written.
- `PluginSupportInfoGenerator` finds partial classes deriving from `CpuPluginBase` (direct/intermediate/generic arities 1..3), skips existing attributes and nested types (diagnostic `PDTGEN001`), preserves accessibility/constraints/nullability, and emits unique sanitized hint names.
- **Math:** `Vector2<T>`, `Size<T>`, `Bounds<T>`; `InclusiveRange<T>` is a closed interval supporting descending ranges, rejecting equal endpoints/NaN, with overflow-safe midpoint; `DegreeAngle`/`Radian` are validated; `PixelCamera` validates finite position/viewport and zoom `> 0.5f`; `MathHelpers` provides `Scale`, `ScaleClamped`, `SafeDivide`, `Round` (halves away from zero, checked), `Precision`, `Array2DAccessTo1D`, and `IsPrime`. `Bounds<T>` is a `readonly record struct` captured to avoid hot-path copies.
- **Examples:** XorPlugin demonstrates the builder path, tool selectors, camera helpers, and `ManagedColor`; NoiseGeneratorPlugin demonstrates raw nodes/direct constructors and a raw `ColorBgra32` generator, with `HashByteGenerator` plus `DeterministicRandomByteGenerator`; MathGenPlugin demonstrates expression generation with memoized generator/camera/sampler providers, a document-size getter provider and render refresh, per-channel seeded `DeterministicRandom` factory, `ComplexityRange` 2..16 and a 256-nodes-per-channel budget, compiled flat postfix expressions evaluated iteratively with a stack buffer (see `ExpressionGenerator` remarks for measured low/medium/high cost), `RenderQuality` block-sampled low-resolution proxies (2x2, 4x4, 8x8, 16x16, and 32x32 blocks, falling back to full resolution when the full document is smaller than the selected block), selectable `ExpressionWeightPreset` profiles via `ExpressionWeightPresets` exposed in the UI, finite/sanitized expression ranges, tile-safe sampler, and opaque color output. `Examples/Randomness/DeterministicRandom` is the shared SplitMix64 PRNG with a documented fixed sequence for cross-.NET reproducibility. Camera helpers add zero-based `[0, max]` or symmetric `[-max, max]` position ranges with rotation `0` and zoom `[1, max]`.
