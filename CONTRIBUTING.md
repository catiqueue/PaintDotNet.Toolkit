# Contributing

Thanks for helping improve `catiqueue.PaintDotNet.Toolkit`. Keep changes focused, documented, and
covered by tests, and follow the conventions below.

## Development workflow

1. Create a feature branch with the `ai/` prefix.
2. Make the change and keep existing encoding/line-ending style.
3. Run `.\build.ps1` (or the individual Debug/Release build and test commands in
   [`README.md`](README.md)). Both Debug and Release builds must finish with zero warnings and
   zero errors.
4. Update [`CHANGELOG.md`](CHANGELOG.md) when changing public APIs, default keys, or persisted
   property names.
5. Do not commit or merge until requested.

For Paint.NET debugging, select `Launch Paint.NET with Debugger` in VS Code and press F5. The
Debug deployment script copies output into `Effects\catiqueue-examples` and launches Paint.NET for
automatic debugger attach; see [`README.md`](README.md) for details.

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
  are applied through `ControlCustomizer` and never become keys or property names. Keys become
  Paint.NET property names and affect token/serialization compatibility; preserve implicit key
  ordering unless a compatibility note and changelog entry are included.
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
