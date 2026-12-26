# Contributing

Thanks for helping improve `catiqueue.PaintDotNet.Toolkit`. Keep changes focused, documented, and
covered by tests, and follow the conventions below.

## Development workflow

1. Work on a feature branch from `dev` (agents use `ai/` branches and target `dev`).
2. Make the change using ASCII text, UTF-8 without BOM, and LF line endings (CRLF only for
   `.bat` files); see `.opencode/skills/text-encoding/SKILL.md`.
3. Run `.\build.ps1`. Both Debug and Release builds must finish with zero warnings and
   zero errors.
4. Update [`CHANGELOG.md`](CHANGELOG.md) when changing public APIs or behavior.
5. Merge the feature branch into `dev`. When a version is ready to publish, merge `dev` into
   `main`; pushes to `main` run the `Publish` GitHub Actions workflow, which builds/tests/validates
   the project and publishes the NuGet package. `main` is release-only and may be protected;
   contributors without main push access should target `dev`.

Individual commands:

```powershell
dotnet build PaintDotNet.Toolkit.slnx -c Debug --no-restore
dotnet build PaintDotNet.Toolkit.slnx -c Release --no-restore
dotnet test catiqueue.PaintDotNet.Toolkit.Tests/catiqueue.PaintDotNet.Toolkit.Tests.csproj -c Debug --no-build
dotnet run --project catiqueue.PaintDotNet.Toolkit.Benchmarks/catiqueue.PaintDotNet.Toolkit.Benchmarks.csproj -c Release -- --filter "*"
```

`run-tests.bat` and `run-benchmarks.bat` discover Paint.NET and forward arguments.

For Paint.NET debugging, select `Launch Paint.NET with Debugger` in VS Code and press F5. The
Debug deployment script copies output into `Effects\catiqueue-examples` and launches Paint.NET for
automatic debugger attach; see `scripts/Deploy-Debug.ps1`.

## Versioning and changelog

`catiqueue.PaintDotNet.Toolkit` uses Semantic Versioning (`MAJOR.MINOR.PATCH`) for the assembly
and NuGet package versions.

- **MAJOR** - breaking public API changes or other genuinely compatibility-sensitive changes.
  Include migration notes in the changelog entry. Runtime UI key layout or generated
  property-name changes are not compatibility-sensitive.
- **MINOR** - backward-compatible public APIs, controls, generators, or features.
- **PATCH** - backward-compatible bug fixes, performance work, documentation, tests, and build
  tooling.

Rules:

- Document public API, UI/behavior, and packaging changes under the next release heading in
  [`CHANGELOG.md`](CHANGELOG.md) as they are made.
- UI keys are runtime identifiers, not a persisted compatibility contract. Changing builder key
  layout or generated property names is an ordinary behavior change; document notable changes
  when useful, but do not treat them as compatibility breaks or automatic major bumps.
- Keep the package version (`<Version>` in
  `catiqueue.PaintDotNet.Toolkit/catiqueue.PaintDotNet.Toolkit.csproj`) and the shared file version
  (`<ToolkitFileVersion>` in `Directory.Build.props`, used for `FileVersion`/wildcard
  `AssemblyVersion`) in sync with the newest changelog entry. For example, changelog `1.0.0`
  corresponds to `<Version>1.0.0</Version>` and `<ToolkitFileVersion>1.0</ToolkitFileVersion>`.
  Use `scripts/Changelog.ps1 -Action patch|minor|major` to add a release entry and update these
  versions together. Publish a version by merging `dev` into `main`; the `Publish` GitHub Actions
  workflow validates `main` and pushes the package via NuGet Trusted Publishing (OIDC) using the
  `NUGET_USER` repository secret; no long-lived NuGet API key secret is required for CI.

## Publishing

Development integrates on `dev`; feature branches target `dev`. `main` is release-only: merge
`dev` into `main` when a version is ready to publish. Pushes to `main` run
`.github/workflows/publish.yml`, which builds/tests/validates the project and publishes the
package via NuGet Trusted Publishing (OIDC) - no long-lived NuGet API key secret is required.

Configure NuGet Trusted Publishing before the first publish:
- On nuget.org, create a Trusted Publishing policy for repository owner `catiqueue`, repository
  `PaintDotNet.Toolkit`, and workflow file `publish.yml` (file name only; leave environment empty
  unless the workflow uses one). Choose the package scope for `catiqueue.PaintDotNet.Toolkit`.
- In GitHub repository secrets, set `NUGET_USER` to your nuget.org profile name (not email).

Manual publish (still supported with a NuGet API key):

```powershell
$env:NUGET_API_KEY = '<api key>'
.\scripts\Publish-NuGet.ps1
```

`Publish-NuGet.ps1` packs the Release package and pushes both `.nupkg` and `.snupkg` to
nuget.org. Pass `-ApiKey` to supply the key directly, or use `-Source`, `-SymbolSource`,
`-OutputDirectory`, and `-SkipDuplicate` to override the defaults. The `Publish` workflow calls
it with `-SkipDuplicate` using the short-lived API key from `NuGet/login@v1`.

## Architecture invariants

- **Immutable UI nodes:** nodes are construct-only data with validation. All data arrives through
  constructors; nodes expose only `Key`, `Properties`, `BuildControl(PropertyCollection)`, and
  value-node `BindSource`. No mutation APIs, naming inference, builder bookkeeping, or live UI
  behavior.
- **Builders own mutation and keys:** builders are the only naming authority. They register keys
  in `UiBuildContext`, materialize nodes once via `BuildNode()`, and reject mutation after build.
  Root creation is only through `UiBuilder.Panel` / `Tabset<TEnum>` / `ToolSelect<TResult>`;
  `UiContainerBuilder` has no root `Panel(...)` method.
- **Key/display separation:** `UiKey`/`UiLocalKey` are validated public key types; display names
  are applied through `ControlCustomizer` and never become keys or property names. Keys are
  runtime identifiers and Paint.NET property names within the current compiled UI, not a
  persisted schema or cross-version compatibility contract; explicit local keys are optional
  readable naming overrides. Author-facing builder/binding APIs and raw node constructors accept
  plain strings via overloads that validate into the typed key/name values; typed overloads
  remain available and there are no implicit string conversions.
- **Validation and diagnostics:** prefer constructor/build-time fail-fast validation. Keep
  `ArgumentException`/`ArgumentNullException`/`ArgumentOutOfRangeException` for invalid inputs and
  `InvalidOperationException` for invalid state or missing/wrong-typed collection entries, with
  contextual messages. Prefer BCL throw helpers or the internal `Guard` helpers for repeated
  checks; keep multi-step domain validators responsible for their own invariants.
- **Binding/model separation:** builders stay options-agnostic. Keep model, provider graph,
  binding, and reactions separate from UI construction. No general callback/event framework; only
  declarative `BindReaction` bindings to provider outputs, which run during token apply only.
- **Color boundaries:** use `ManagedColor`/`ManagedColorProperty` at UI boundaries and convert
  explicitly with `GetSrgb()`/`GetBgra32(...)`; raw `ColorBgra32` generators remain raw.
- **Rendering scope:** CPU rendering only; no GPU classes are implemented unless explicitly
  approved. Keep `IRenderingContext<TPixel>`/`ICanvas<T>` compatible with a future GPU mapping.
- **Code organization:** one top-level type per file; group related concepts in shared
  directories and keep namespaces stable. Prefer enums over strings for predefined value sets.
  Comment all public types/members with XML docs and document non-obvious mechanics/invariants.
  All tracked text is ASCII, UTF-8 without BOM, and LF (CRLF for `.bat`); `scripts/Check-TextEncoding.ps1`
  enforces this.

## Detailed implementation invariants

- Value nodes own one property keyed by node key; `BuildControl` validates props and property
  existence/type with descriptive `InvalidOperationException`. `BindSource<T>.ForPropertyName`
  is the canonical lookup (`TryGetProperty` before reading; null only for nullable `T`; errors
  name source/key/expected/actual/property type). Named wrappers use name-only equality/hash.
- Choice lists are non-empty and reject null elements/values, null/whitespace labels, duplicate
  values (`EqualityComparer<T>.Default`), and duplicate labels (`StringComparer.Ordinal`);
  `FromValues` rejects nulls before `ToString()`. Enum-backed UI requires contiguous zero-based
  values `0..Count-1` with no aliases; `UiPageNode<TEnum>` requires one tab per enum value.
- Tab/tool selectors share `TabContainerStateHelper` (one cached canonical state property per
  node; validated lookup/type/index with `InvalidOperationException`; `TabContainerNodeKind`
  diagnostics). `PropertyCollection` clones properties, so `BuildControl` must use the
  collection's cloned state property. Source-backed tool tabs have children and require a source;
  constant tool tabs are childless; keep separate.
- `UiColorwheelNode` uses `ManagedColor`/`ManagedColorProperty`, converting at boundaries with
  `GetSrgb()`/`GetBgra32(...)`; `NoiseGenerator` stays raw `ColorBgra32`. `UiSeedNode` must set
  `ControlType = IncrementButton` before clearing `DisplayName`/setting `ButtonText`.
- Binding core stays small (`IBindSourceProvider`/`INamedBindSource`, `BindSource<T>`,
  `NamedBindSource<T>`, `IBinder`/`Binder`, `BindTarget`/`NamedBindTarget`, `BindingExtensions`,
  `ClassPropertySelector`). `NamedBindSource<T>` is the public/legacy wrapper; graph-aware
  sources use internal `GraphBindSource<T>` with immutable `ProviderNode`s.
- `PluginModelBuilder<TOptions>` requires `IPluginOptions<TOptions>`, `ICloneable`, `new()`;
  deriving options from `PluginOptions<TSelf>` supplies a shallow `MemberwiseClone`
  implementation automatically (reference values are shared and must be immutable/stateless;
  override `Clone()` for mutable reference state). It accepts `UiBuilder` or raw root; build-once;
  rejects duplicate target options properties at registration by selected property name. Generated
  `BindDerived` covers 1..5 sources; semantic types stay hand-written. `CompiledUi` validates
  tree/properties/uniqueness; `BindingTable` applies bindings in order and rejects duplicate
  targets. Diagnostic names stay readable (`"A, B -> Type"`; `Binder.ToString()` is
  `"source -> target"`).
- Provider graph: `Map`, `BindSourceGroup.FromProviders`, and generated overloads create
  memoized `DerivedNode`/`CompositeNode` graphs; `PluginModel` owns internal `ProviderRuntime`
  caching typed values and preserving `EqualityComparer<T>.Default` semantics (including records,
  `ManagedColor`, NaN, signed zero, nulls). `BindSource.From(name, getter)` creates a
  token-untracked `GetterNode` (capture getter, not value); legacy sources wrap as `OpaqueLeafNode`.
- `PluginModel.Apply(PropertyCollection, TOptions)` is `void`: evaluates graph, writes options
  bindings, runs `BindReaction` on initial/changed outputs with fresh cloned options snapshots
  outside the lock. `ChangeTracker`, `ChangeSet`, `PluginModel.Changes`, and
  `OnRegenerationRequired` were removed.
- `CpuPluginBase.OnSetToken` ignores null tokens and applies `token.Properties`. `OnRender`
  refreshes token-untracked getters into a cloned snapshot under the lock (`CreateRenderOptions`,
  no reactions); `DocumentSize`/`GetDocumentSize()` reads scoped `IRenderingContext.DocumentSize`
  during refresh and `Environment.Document.Size` on token apply; render tiles use immutable
  snapshots and reuse token-applied values for token leaves/opaque leaves.
- **CPU rendering:** `CpuPluginBase<TOptions>` uses `ColorBgra32`; generic
  `CpuPluginBase<TOptions, TPixel>` derives output format from `TPixel`. `OnRender` locks
  source/destination and uses `CpuRenderingContext<TPixel>`; `IRenderingContext<TPixel>` keeps
  safe absolute-coordinate APIs plus required `GetSourceRowSpan`/`GetDestinationRowSpan`;
  `RegionPtrWrapper<T>` provides stride-aware zero-copy spans with descriptive validation.
  Default `OnRender` chunks rows at 1024 pixels, calls `OnRowRender` (default calls
  `OnPixelRender`), checks cancellation per row/segment; spans are valid only while locks are
  held. Future GPU mapping is documented on interfaces; no GPU classes implemented.
- `ArityGenerator` (`MaxArity = 5`) emits only for the toolkit assembly and only mechanical
  overloads/factories (`BindSourceGroup.FromProviders`, tuple `Map`, `UiTabToolNode.From`,
  `ToolTabBuilder.Value`, `PluginModelBuilder.BindDerived`); semantic types stay hand-written.
- `PluginSupportInfoGenerator` finds partial `CpuPluginBase` derivations (direct/intermediate/
  generic arities 1..3), skips existing attributes and nested types (`PDTGEN001`), preserves
  accessibility/constraints/nullability, and emits unique sanitized hint names.
- Math: `Vector2<T>`, `Size<T>`, `Bounds<T>` (`readonly record struct`, capture to avoid copies),
  validated `InclusiveRange<T>` (closed, descending, rejects equal endpoints/NaN, overflow-safe
  midpoint), `DegreeAngle`/`Radian`, `PixelCamera` (finite position/viewport, zoom `> 0.5f`),
  `MathHelpers` (`Scale`, `ScaleClamped`, `SafeDivide`, `Round`, `Precision`, `Array2DAccessTo1D`,
  `IsPrime`).
- Examples: `XorPlugin` (builder/tool selectors/camera/`ManagedColor`), `NoiseGeneratorPlugin`
  (builder implicit keys/tab/seed/checkbox + raw `ColorBgra32`, hash/PRNG byte generators),
  `MathGenPlugin` (memoized generator/camera/sampler providers, document-size getter + render
  refresh, `ComplexityRange` 2..16, 256 nodes/channel, compiled postfix evaluation with stack
  buffer, block-sampled `RenderQuality` proxies 2..32 with fallback, `ExpressionWeightPreset` UI
  presets, finite/sanitized ranges, normalized rescale, tile-safe sampler, opaque output).
  Shared `DeterministicRandom` is SplitMix64 with fixed sequence; camera helpers provide
  `[0, max]` / symmetric `[-max, max]` ranges, rotation 0, zoom `[1, max]`.
