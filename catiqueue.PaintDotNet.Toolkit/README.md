# catiqueue.PaintDotNet.Toolkit

A small toolkit for building configurable Paint.NET effects with immutable UI nodes, fluent
builders, validated keys, provider-graph bindings, and CPU rendering helpers.

## Requirements

- Paint.NET 5.x (the matching `Paint.NET.Plugin.SDK` is referenced at compile time only; Paint.NET
  supplies the runtime assemblies)
- .NET 11 Windows SDK for building

## Installation

```powershell
dotnet add package catiqueue.PaintDotNet.Toolkit
```

The package includes the toolkit assembly and its Roslyn source generator analyzer. The generator
emits `PluginSupportInfo` attributes for plugins deriving from `CpuPluginBase` and arity overloads
for toolkit APIs.

## Quick start

Derive from `CpuPluginBase<TOptions>`, build a UI tree with `UiBuilder`, bind controls with
`PluginModelBuilder<TOptions>`, and implement `OnPixelRender` or `OnRowRender`. See the example
plugins in the repository (`XorPlugin`, `NoiseGeneratorPlugin`, and `MathGenPlugin`) for complete
usage patterns.

See the repository's `CHANGELOG.md` for the toolkit versioning convention and release notes.

## Notes

- UI keys become Paint.NET property names and affect token/serialization compatibility. Builders
  allocate implicit positional keys by default; explicit `UiLocalKey` overrides are available when
  a stable name is needed.
- Paint.NET runtime assemblies are host-provided; the package does not redistribute them.
