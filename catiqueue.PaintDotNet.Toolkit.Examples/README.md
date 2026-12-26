# catiqueue.PaintDotNet.Toolkit.Examples

Example Paint.NET plugins that use the toolkit, plus the Release build that shows how to ship
a plugin as a single merged DLL.

## Plugins

- [XorPlugin](XorPlugin/README.md) - XORs pixels against generated values. Shows tool selectors
  (`UiToolSelectNode` with settings and settings-free tools), camera controls, derived filters
  and painters, and the `ManagedColor` color wheel.
- [NoiseGeneratorPlugin](NoiseGeneratorPlugin/README.md) - fills the image with deterministic
  noise. Shows an enum-valued tab set (`Tabset<NoiseGenTabs>`), a `UiSeedNode` reseed button, a
  checkbox, and raw `ColorBgra32` output.
- [MathGenPlugin](MathGenPlugin/README.md) - generates and evaluates math expressions per pixel.
  Shows provider-graph caching with `Map` and `BindSourceGroup.FromProviders`, `BindSource.From`
  for document size, choice lists from enums, and block-sampled render quality.

Shared code lives in `Base/` (plugin metadata), `Extensions/` (camera helpers), and
`Randomness/` (deterministic RNG).

## Release build

In Release, the project runs ILLink (skipping the toolkit and the plugin itself) and ILRepack
to merge the plugin with its dependencies into one `catiqueue.PaintDotNet.Toolkit.Examples.dll`.
Copy that DLL into Paint.NET's `Effects` folder; no `.deps.json` or separate dependency files are
needed. `CleanMergedOutput` removes the intermediate files afterwards.

The `scripts/Deploy-Debug.ps1` script (F5 in VS Code) copies the Debug output into
`Effects\catiqueue-examples` instead.

## Running in Paint.NET

Build, then copy the Debug output folder or the Release single DLL into Paint.NET's `Effects`
folder (the VS Code debug configuration automates the Debug case). The tests compile these
plugin sources directly, so no merged output is needed to test them.
