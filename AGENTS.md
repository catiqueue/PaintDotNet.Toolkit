# AGENTS.md

Onboarding guide for `catiqueue.PaintDotNet.Toolkit`. Inspect `git status --short --branch`,
recent history, and relevant files before editing. Deeper docs: `README.md` (usage/layout),
`CONTRIBUTING.md` (full invariants and versioning), `CHANGELOG.md` (release notes via
`scripts/Changelog.ps1`), `TODO.md` (tasks via `scripts/Todo.ps1`), `.opencode/skills/`.

## Workflow, build, debug, tooling

- **Validate:** `build.bat` / `build.ps1` restores, builds Debug + Release with warnings as
  errors, verifies Release ILLink/ILRepack output and runs `scripts/Verify-ReleasePlugin.ps1`
  (merged-plugin smoke test), verifies the toolkit NuGet package, and runs xUnit tests. Both
  builds must have **0 warnings and 0 errors**. Manual:
  `dotnet build PaintDotNet.Toolkit.slnx -c Debug|Release --no-restore` and
  `dotnet test catiqueue.PaintDotNet.Toolkit.Tests/... -c Debug --no-build`.
- **Paint.NET runtime:** SDK package is compile-time only; tests/benchmarks copy runtime
  assemblies from a local install (`PaintDotNetRuntimeDir` / `PAINTDOTNET_DIR` or
  `scripts/Find-PaintDotNet.ps1`). `run-tests.bat` / `run-benchmarks.bat` discover Paint.NET and
  forward args. F5 runs `scripts/Deploy-Debug.ps1` (after Debug build): discovers Paint.NET,
  elevates only to copy Debug output into `Effects\catiqueue-examples`, launches Paint.NET
  non-elevated, and attaches the debugger.
- **Build/tooling:** shared properties/package versions live in `Directory.Build.props` /
  `Directory.Packages.props`; keep non-deterministic four-part versioning
  (`ToolkitFileVersion` stores `MAJOR.(MINOR*100+PATCH)`; `AssemblyVersion`/`FileVersion`/
  `ProductVersion` add time-based build/revision). The toolkit NuGet package bundles the generator
  at `analyzers/dotnet/cs`; the generator project is not separately packable. `CleanMergedOutput`
  removes only build intermediates and ILLink `output` inside the Release target directory.
- **Git:** integrate feature work on `dev`; feature branches use `ai/` and target `dev`. `main`
  is release-only and protected: only the repository owner/maintainer explicitly cutting a
  release merges `dev` into `main`. Never commit directly to `main` or try to bypass branch
  protection; agents without main access should target `dev` via branches/PRs. Do not commit/merge
  without explicit user direction. Commit with
  `git -c user.name="OpenCode Agent" -c user.email="agent@opencode.local" commit -m "..."`;
  fast-forward merges when possible; never force-push/rewrite shared history. Follow remote branch
  protection and do not push/create PRs unless asked.
- **TODO:** agent tasks live in `TODO.md` with descriptive non-numbered text IDs; use
  `scripts/Todo.ps1` (see `.opencode/skills/todo-management`). `.opencode/skills/` is tracked;
  preserve unrelated user work and untracked files.
- **Changelog/versioning:** add release entries with
  `scripts/Changelog.ps1 -Action patch|minor|major`; use `-Action amend` to retitle or append to
  the newest unreleased section. It keeps `CHANGELOG.md`, `<Version>`, and `<ToolkitFileVersion>`
  together (see `.opencode/skills/changelog-management`).
- **Publishing (maintainer-only release step):** only the repository owner/maintainer needs this
  workflow; external agents targeting `dev` can ignore it. Pushes to `main` run
  `.github/workflows/publish.yml`, which validates with `build.ps1` and publishes via NuGet Trusted
  Publishing (`NuGet/login@v1` OIDC with `id-token: write` and the `NUGET_USER` secret; no
  long-lived API key secret is needed for CI). Manual local publishing uses
  `scripts/Publish-NuGet.ps1` with `NUGET_API_KEY` or `-ApiKey`. Publish only by merging `dev`
  into `main`.
- **Open questions:** if an open design question has high-impact answers that could change
  architecture, public APIs, or scope significantly, ask the user for input before proceeding
  with the `question` tool (present concrete options and a recommendation); do not guess.
- Prefer fail-fast constructor/build validation; use temporary harnesses outside the repository.
  Internal `Guard`/BCL throw helpers preserve exception categories, parameter names, and
  contextual diagnostics.

## Architecture summary

- **Nodes:** immutable construct-only validated data exposing only `Key`, `Properties`,
  `BuildControl(PropertyCollection)`, and (value nodes) `BindSource`; no mutation APIs, naming
  inference, builder bookkeeping, or live UI behavior. Labels use `ControlCustomizer` (no
  `IUiDisplayable`).
- **Builders:** own mutable state/naming. Single root via `UiBuilder.Panel` / `Tabset<TEnum>` /
  `ToolSelect<TResult>` (`UiContainerBuilder` has no root `Panel`). Keys are registered in
  `UiBuildContext`, nodes materialize once via `BuildNode()`, and mutation after build throws.
  `AddNode`/`AddBuilder` hooks preserve key allocation, duplicate checks, and materialization;
  `Build()`/`RootNode` expose roots to non-plugin consumers. Handles only (no `Up()`/`out`).
- **Keys/names:** `UiKey` (full dot-separated path), `UiLocalKey` (dot-free local/root key), and
  `BindName` (non-whitespace diagnostic name) are immutable sealed classes with ordinal
  equality/hash/`ToString`/`.Value`, no implicit string conversions. Author-facing builder/binding
  APIs and raw node constructors accept plain strings via overloads that validate into the typed
  values; typed overloads remain for advanced callers. Builders validate/allocate at public
  boundaries; nodes trust `UiKey`; `UiBuildContext` owns uniqueness. Segments are
  non-empty/non-whitespace/dot-free; implicit child positions count all siblings; display names
  are never keys; parameterless roots default to `Root`. Keys are runtime identifiers within a
  compiled UI model, not a persisted schema or cross-version compatibility contract; explicit
  local keys are optional readable naming overrides.
- Keep builders options-agnostic; keep model, provider graph, binding, and reactions separate.
  No general callback/event framework; only declarative build-time `BindReaction` to provider
  outputs during token apply. No GPU rendering classes unless explicitly requested.
- **Organization/style:** one top-level type per file; keep namespaces/API stable; promote nested
  public types; widen helpers only as needed (`internal`) and document why. Prefer enums over
  strings for predefined sets; validate early. XML docs on public types/members and concise
  comments for non-obvious mechanics. Text files are ASCII, UTF-8 without BOM, LF (`.bat` CRLF);
  see `.opencode/skills/text-encoding` and `scripts/Check-TextEncoding.ps1`.
- **Detailed rules:** see `CONTRIBUTING.md` for the implementation invariants covering value-node
  lookup, choice lists/enums, tab/tool state, color/seed controls, bindings/provider graph,
  `PluginModel.Apply`, CPU row-span rendering, generators, math types, and examples.
