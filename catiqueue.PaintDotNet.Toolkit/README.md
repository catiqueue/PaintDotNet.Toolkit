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

- UI keys are runtime identifiers and Paint.NET property names within the current compiled UI,
  not a persisted schema or cross-version compatibility contract. Builders allocate implicit
  positional keys by default; author-facing builder/binding APIs and raw node constructors accept
  plain key/name strings, while explicit `UiLocalKey`/`UiKey`/`BindName` overloads remain
  available. Changing tree order or keys is not a compatibility break.
- Paint.NET runtime assemblies are host-provided; the package does not redistribute them.
