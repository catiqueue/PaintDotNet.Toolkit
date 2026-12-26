# NoiseGeneratorPlugin

Example Paint.NET effect that fills the image with deterministic noise. Each output pixel is
generated from its absolute position, optionally colored, and quantized to the selected color
depth.

## What it demonstrates

- **Implicit keys:** most controls are added without naming them (`root.Int(...)`,
  `noiseGen.Page()`, `.Seed()`, `.Checkbox(false)`). The builder derives property keys from the
  child positions, so the plugin code never deals with property names.
- **An enum-valued tab set** (`Tabset<NoiseGenTabs>` -> `UiPageNode<TEnum>`): one tab per enum
  member, with the `Default` page holding the generator controls.
- **A seed control** (`UiSeedNode`, `.Seed()`): a button that increments a hidden counter. The
  counter is bound like any other integer, so pressing it changes the options value and triggers
  regeneration.
- **A checkbox** combined with the seed through `BindDerived(seed, colored, ...)` to rebuild the
  `NoiseGenerator` only when either control changes.
- **A plain binding** for the color depth slider (`Precision`, 2..255), read directly during
  rendering.
- **Raw `ColorBgra32` output:** unlike [XorPlugin](../XorPlugin/README.md), this plugin never
  uses `ManagedColor`; it writes
  `ColorBgra32` pixels directly and quantizes channels in `WithPrecision`.
- **Deterministic generators** in `Generator/` and `ByteGenerator/` (hash-based and PRNG-based
  byte streams seeded from the pixel position) so the same options and position always yield the
  same pixel, including across render tiles.

## Files

- `Plugin.cs` - UI tree, bindings, and per-pixel rendering.
- `Options.cs` - bound options (`Precision`, `Generator`).
- `NoiseGenTabs.cs` - the tab enum for `Tabset<NoiseGenTabs>`.
- `Generator/` - `IGenerator` and `NoiseGenerator`.
- `ByteGenerator/` - byte generators used by `NoiseGenerator`.
- `Extensions.cs` - small helpers used by the generator.
