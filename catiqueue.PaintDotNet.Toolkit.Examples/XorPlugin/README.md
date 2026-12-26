# XorPlugin

Example Paint.NET effect that XORs each pixel against a value derived from its position. Each
output pixel is mapped through a camera to world space, the selected bitwise operation combines
the coordinate components into a pattern value, the selected filter decides whether the pixel is
painted, and the selected painter decides the color.

## What it demonstrates

- **`UiPanelNode` root with several children** built through the fluent `UiBuilder` and
  `UiContainerBuilder` helpers (`root.ToolSelect<T>("Filter")`, `root.ChoiceListFromEnum<T>()`).
- **Nested tool selectors** (`UiToolSelectNode<T>`), each mixing the two tool tab kinds:
  - a **constant tool** with no settings: `Prime` filter, `Hsv` painter;
  - a **source-backed tool** with its own controls and a result built from them:
    `Divisible` with a `Divisor` slider mapped to `DivisibleFilter`, and `Solid` with a color
    wheel mapped to `SolidPainter`.
- **Derived tool values:** `toolTab.Value(source, map)` turns the child control's source into the
  tool's result, so the rest of the model sees a single `IFilter` or `IPainter` no matter which
  tab is selected.
- **Enum choice list** (`UiChoiceListNode<Operation>` via `ChoiceListFromEnum`) for the bitwise
  operation, with display names supplied by a mapper.
- **`UiColorwheelNode`** whose value is a `ManagedColor`; `SolidPainter` converts it to
  `ColorBgra32` when the tool result is built, showing where color-space conversion belongs.
- **Reusable camera controls** (`AddZeroBasedPixelCamera` and `BindPixelCamera`) from
  `../Extensions`, shared with [MathGenPlugin](../MathGenPlugin/README.md), including a derived
  camera that depends on the current document size.
- **Per-pixel rendering** in `OnPixelRender` using absolute document coordinates and
  `ctx.Read` / `ctx.Draw`, with options passed in as a snapshot.

## Files

- `Plugin.cs` - UI tree, bindings, and per-pixel rendering.
- `Options.cs` - bound options (`Camera`, `Filter`, `Operation`, `Painter`).
- `Operation/` - the bitwise operations and their `Apply`.
- `Filter/` - `IFilter` with the constant `PrimeFilter` and configurable `DivisibleFilter`.
- `Painter/` - `IPainter` with the constant `HsvPainter` and `ManagedColor`-driven `SolidPainter`.
