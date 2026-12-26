# MathGenPlugin

Example Paint.NET effect that generates deterministic math expressions and evaluates them per
pixel. It is the largest example and shows how the binding layer and rendering hooks fit
together for a non-trivial effect: expression settings and camera controls are combined into an
immutable sampler through a memoized provider graph, and rendering uses document coordinates so
output tiles agree.

## What it demonstrates

- **A provider graph with caching:** several controls are grouped with
  `BindSourceGroup.FromProviders(...).Map(...)` and `BindDerived(...)`. Changing the camera or
  document size does not rebuild the expression generator; changing a generator setting does not
  rebuild the camera. The chain ends in `ExpressionSampler` built from the document size, camera,
  and generator.
- **Ambient document size:** `BindSource.From("DocumentSize", GetDocumentSize)` registers a
  getter source that is refreshed on each configuration apply and each render tile, while the
  other sources reuse their applied values.
- **Explicit local keys** (`root.Int("Seed", ...)`, `BindSource.From("DocumentSize", ...)`) where
  a readable name helps, mixed with implicit positional keys for the rest.
- **Enum choice lists** for `InterpreterKind` (HSV, RGB, Grayscale), `CoordinateMapping`
  (viewport bounds, 0..1, radians), `RenderQuality`, and `ExpressionWeightPreset` (22 presets),
  each with a display-name mapper.
- **Reusable camera controls** (`AddSymmetricPixelCamera`, `ToPixelCameraSource`) from
  `../Extensions`, shared with [XorPlugin](../XorPlugin/README.md), that depend on the
  document-size source.
- **Overriding `OnRender`:** full quality falls back to the base row-by-row path; reduced quality
  evaluates one sample per block and fills the block. Blocks are aligned to absolute document
  coordinates and the block size is chosen from the full document size, never a single output
  tile, so adjacent tiles and edge tiles agree. Cancellation is checked between blocks.
- **Deterministic expression generation and evaluation** in `Expressions/`: a node-budgeted
  generator driven by complexity, constant range, separate constant seed stream, rescale factor,
  coordinate mapping, and weights; random constants are generated in the maximum range and
  scaled to the selected range; compiled postfix evaluation with a stack buffer.
- **Safe per-pixel code:** `OnPixelRender` maps the pixel through the camera, samples the
  channels, and converts them to the selected color format using safe division and normalized
  color conversion in `Interpreter/ExpressionColorizer`.

## Files

- `Plugin.cs` - UI tree, provider-graph bindings, render loop override with block sampling.
- `Options.cs` - bound options (`Camera`, `Sampler`, `Interpreter`, `Quality`).
- `Expressions/` - generator, expression tree types, weights and presets, compiled evaluation,
  and `ExpressionSampler`.
- `Interpreter/` - `InterpreterKind` and `ExpressionColorizer` (channel values to color).
- `CoordinateMapping.cs` - viewport/unit-interval/radian coordinate mapping modes.
- `RenderQuality.cs` - the quality enum and its block sizes.
