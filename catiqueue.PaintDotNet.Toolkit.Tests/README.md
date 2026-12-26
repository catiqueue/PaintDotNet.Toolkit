# catiqueue.PaintDotNet.Toolkit.Tests

xUnit tests for the toolkit, the source generators, and the example plugins. The example plugin
sources are compiled directly into the test assembly, so tests do not depend on the merged
Release output.

## Layout

- `UI/` - builders, nodes, key types, tab/tool selectors, choice lists and enum validation.
- `Binding/` - bindings, provider graph caching, reactions, `BindName`, options cloning.
- `Rendering/` - `CpuPluginBase` render loop, rendering context, canvas wrappers.
- `Math/` - geometry, ranges, angles, camera, helpers.
- `Generators/` - `PluginSupportInfoGenerator` and `ArityGenerator` output.
- `Examples/` - tests for [XorPlugin](../../catiqueue.PaintDotNet.Toolkit.Examples/XorPlugin/README.md),
  [NoiseGeneratorPlugin](../../catiqueue.PaintDotNet.Toolkit.Examples/NoiseGeneratorPlugin/README.md),
  and [MathGenPlugin](../../catiqueue.PaintDotNet.Toolkit.Examples/MathGenPlugin/README.md).

## Running

The tests need Paint.NET runtime assemblies from a local Paint.NET install; discovery can be
overridden with `PaintDotNetRuntimeDir` / `PAINTDOTNET_DIR`.

```powershell
.\run-tests.bat
```

or, after a Debug build (`build.ps1` builds and runs them):

```powershell
dotnet build PaintDotNet.Toolkit.slnx -c Debug --no-restore
dotnet test catiqueue.PaintDotNet.Toolkit.Tests/catiqueue.PaintDotNet.Toolkit.Tests.csproj -c Debug --no-build
```
