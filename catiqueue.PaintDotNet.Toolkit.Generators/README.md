# catiqueue.PaintDotNet.Toolkit.Generators

Roslyn incremental source generator project for the toolkit. It is not packed on its own; the
build embeds the generator DLL in the toolkit NuGet package under `analyzers/dotnet/cs` so plugin
authors install a single package.

## Generators

- **`PluginSupportInfoGenerator`** - finds partial classes that derive from `CpuPluginBase<...>`
  (directly or through an intermediate base, including generic plugins) and emits the
  `[PluginSupportInfo]` attribute Paint.NET uses to locate the plugin's metadata class. Classes
  that already declare the attribute are skipped. Nested plugin classes are skipped with warning
  `PDTGEN001`, since a generated namespace-level partial cannot merge with a nested type.
- **`ArityGenerator`** - emits repetitive 1-to-5 source overloads for `BindDerived`,
  `BindSourceGroup.FromProviders`, tuple `Map`, `ToolTabBuilder.Value`, and `UiTabToolNode.From`.
  It only runs when compiling the toolkit assembly itself, so consumers never see duplicate
  helper types. Change `MaxArity` to support more or fewer sources.

## Build

Targets `netstandard2.0` as required for Roslyn analyzers. Build with the solution:

```powershell
dotnet build PaintDotNet.Toolkit.slnx -c Debug
```

Generator tests live in
[`catiqueue.PaintDotNet.Toolkit.Tests/Generators`](../catiqueue.PaintDotNet.Toolkit.Tests/README.md).
Analyzer diagnostics
are registered in `AnalyzerReleases.Unshipped.md` / `AnalyzerReleases.Shipped.md`.
