# catiqueue.PaintDotNet.Toolkit

A small toolkit for building configurable Paint.NET effects: build the UI with a fluent builder
instead of hand-wired properties and string keys, bind controls to an options class, and render
pixels with helpers for coordinates, strides, and cancellation. A bundled source generator handles
plugin metadata and multi-source overloads.

## Quick start

```powershell
dotnet add package catiqueue.PaintDotNet.Toolkit
```

Then:

- derive your plugin from `CpuPluginBase<TOptions>` (use `ColorBgra32` or a custom `TPixel`);
- build the UI with `UiBuilder` (`Panel`, `Tabset<TEnum>`, or `ToolSelect<T>`);
- connect controls to an options class with `PluginModelBuilder<TOptions>` (`Bind`,
  `BindDerived`, `BindReaction`, `BindSource.From`);
- render in `OnPixelRender` (per pixel) or `OnRowRender` (per row span).

The package README lists every node type and the idea behind it:
[`catiqueue.PaintDotNet.Toolkit/README.md`](catiqueue.PaintDotNet.Toolkit/README.md). Project
folders each link to their own README below.

## Why this library exists

Paint.NET effects are wired together from `Property` objects, `ControlInfo` controls, and string
property names. The usual pattern is an enum of property names that gets converted to strings
with `ToString()` in several places: once to create the property, again to read it in
`OnSetToken`, and again wherever it is needed. Each lookup comes with null-forgiving operators and
casts, and the UI layout is built separately from the properties it refers to. The toolkit removes
that boilerplate:

- **No keys to name by hand.** Controls are added through a fluent UI builder and automatically
  given their Paint.NET properties, so there is no name enum, no repeated `ToString()`, and no
  casts or null-forgiving lookups. Keys are still generated under the hood, but you rarely see
  them.
- **Controls and options are one declaration.** Binding a control to a property on an options
  class replaces reading properties in `OnSetToken`, and an option can be derived from several
  controls or built as an object (a filter, a painter, a generator) when they change.
- **A structured UI tree** that is validated and testable without Paint.NET running, instead of
  properties and controls kept in sync by hand.
- **Values from outside the controls**, such as document size, can be bound alongside UI values
  and stay fresh between configuration changes and render tiles.
- **A safer CPU render loop** that handles locking, strides, document coordinates on any tile, and
  cancellation checks for you.
- **Early, descriptive validation** that names the offending control instead of failing later as a
  null reference or invalid cast. These are runtime checks thrown when the UI is built and when
  bindings are registered.

## UI nodes at a glance

Layout: `UiPanelNode` (root), `UiTabPageNode`, `UiPageNode<TEnum>` (enum-valued tabs),
`UiToolSelectNode<TResult>` (tab per tool, each producing a result), and the two tool-tab kinds
(`UiTabToolNode<TResult>` with child controls, `UiConstantTabToolNode<TResult>` childless).

Value controls: `UiIntNode`, `UiDoubleNode`, `UiCheckboxNode`, `UiChoiceListNode<TValue>`,
`UiColorwheelNode`, and `UiSeedNode` (a "reseed" button). See the package README for what each
one is for.

## Source generator

The toolkit ships a Roslyn source generator inside the package, so one install covers both:

- **Plugin support info:** emits the `[PluginSupportInfo]` attribute on partial classes derived
  from `CpuPluginBase<...>`, so you do not have to write it yourself. Nested plugin classes are
  not supported and produce warning `PDTGEN001`.
- **Arity overloads:** generates the 1-to-5 source overloads behind `BindDerived`,
  `BindSourceGroup.FromProviders`, tuple `Map`, `ToolTabBuilder.Value`, and `UiTabToolNode.From`.

## Repository layout

- [`catiqueue.PaintDotNet.Toolkit/`](catiqueue.PaintDotNet.Toolkit/README.md) - the library and its
  NuGet package.
- [`catiqueue.PaintDotNet.Toolkit.Generators/`](catiqueue.PaintDotNet.Toolkit.Generators/README.md) -
  the Roslyn source generator bundled into the package.
- [`catiqueue.PaintDotNet.Toolkit.Examples/`](catiqueue.PaintDotNet.Toolkit.Examples/README.md) -
  example plugins ([XorPlugin](catiqueue.PaintDotNet.Toolkit.Examples/XorPlugin/README.md),
  [NoiseGeneratorPlugin](catiqueue.PaintDotNet.Toolkit.Examples/NoiseGeneratorPlugin/README.md),
  [MathGenPlugin](catiqueue.PaintDotNet.Toolkit.Examples/MathGenPlugin/README.md)) and their
  Release trim-and-merge build that produces one plugin DLL.
- [`catiqueue.PaintDotNet.Toolkit.Tests/`](catiqueue.PaintDotNet.Toolkit.Tests/README.md) - xUnit
  tests, including generator tests.
- [`catiqueue.PaintDotNet.Toolkit.Benchmarks/`](catiqueue.PaintDotNet.Toolkit.Benchmarks/README.md) -
  BenchmarkDotNet rendering benchmarks.
- `scripts/` - Paint.NET discovery, debug deployment, encoding check, NuGet publishing, changelog
  and TODO helpers.
- `build.ps1` / `build.bat` - local restore, build, package verification, and test entry point.

Each project folder has its own README.

## Requirements

- Windows with the .NET 11 SDK.
- A local Paint.NET installation for tests, benchmarks, and the VS Code debug workflow
  (`PaintDotNetRuntimeDir` / `PAINTDOTNET_DIR` override discovery; see
  `scripts/Find-PaintDotNet.ps1`).
- `Paint.NET.Plugin.SDK` is compile-time only; Paint.NET supplies the runtime assemblies.

## Build and test

```powershell
.\build.ps1
```

This checks text encoding, restores packages, builds Debug and Release with warnings as errors,
verifies the Release merged example plugin and its smoke test, verifies the NuGet package, and
runs the tests. Flags: `-SkipRestore`, `-SkipTests`, `-PaintDotNetDir <path>`.

Individual commands:

```powershell
dotnet build PaintDotNet.Toolkit.slnx -c Debug --no-restore
dotnet build PaintDotNet.Toolkit.slnx -c Release --no-restore
dotnet test catiqueue.PaintDotNet.Toolkit.Tests/catiqueue.PaintDotNet.Toolkit.Tests.csproj -c Debug --no-build
dotnet run --project catiqueue.PaintDotNet.Toolkit.Benchmarks/catiqueue.PaintDotNet.Toolkit.Benchmarks.csproj -c Release -- --filter "*"
```

`run-tests.bat` and `run-benchmarks.bat` discover Paint.NET and forward arguments.

### Publishing the NuGet package

Development integrates on `dev`; feature branches target `dev`. `main` is release-only: merge
`dev` into `main` when a version is ready to publish. Pushes to `main` run
`.github/workflows/publish.yml`, which builds/tests/validates the project and publishes the
package via NuGet Trusted Publishing (OIDC) - no long-lived NuGet API key secret is required.

Configure NuGet Trusted Publishing before the first publish:
- On nuget.org, create a Trusted Publishing policy for repository owner `catiqueue`, repository
  `PaintDotNet.Toolkit`, and workflow file `publish.yml` (file name only; leave environment empty
  unless the workflow uses one). Choose the package scope for `catiqueue.PaintDotNet.Toolkit`.
- In GitHub repository secrets, set `NUGET_USER` to your nuget.org profile name (not email).

Manual publish (still supported with a NuGet API key):

```powershell
$env:NUGET_API_KEY = '<api key>'
.\scripts\Publish-NuGet.ps1
```

`Publish-NuGet.ps1` packs the Release package and pushes both `.nupkg` and `.snupkg` to
nuget.org. Pass `-ApiKey` to supply the key directly, or use `-Source`, `-SymbolSource`,
`-OutputDirectory`, and `-SkipDuplicate` to override the defaults. The `Publish` workflow calls
it with `-SkipDuplicate` using the short-lived API key from `NuGet/login@v1`.

### Debugging in Paint.NET (VS Code)

Press F5 with `Launch Paint.NET with Debugger`. It builds the Debug example plugin, deploys it
with `scripts/Deploy-Debug.ps1` (elevating only to copy files into `Effects\catiqueue-examples`),
launches Paint.NET non-elevated, and attaches the debugger.

## Usage examples

### 1. Minimal configurable effect

Adds a slider and brightens every pixel by the selected amount.

```csharp
using System;
using catiqueue.PaintDotNet.Toolkit.Math;
using catiqueue.PaintDotNet.Toolkit.Plugins;
using catiqueue.PaintDotNet.Toolkit.Plugins.Rendering;
using catiqueue.PaintDotNet.Toolkit.UI.Builders;
using PaintDotNet.Imaging;

public sealed class Options : PluginOptions<Options> {
  public int Amount { get; set; } = 32;
}

public sealed class Info : PluginInfoBase {
  public override string DisplayName => "My Effect";
  public override string Author => "Me";
  public override string VersionString => "1.0.0";
}

public sealed partial class MyPlugin() : CpuPluginBase<Options>(new Info()) {
  protected override PluginModel<Options> OnModelCreating() {
    var ui = new UiBuilder();
    var root = ui.Panel();
    var amount = root.Int(32, 0, 255).Display("Amount");

    return new PluginModelBuilder<Options>(ui)
      .Bind(amount, options => options.Amount)
      .Build();
  }

  protected override void OnPixelRender(
      IRenderingContext<ColorBgra32> ctx, Options options, Vector2<int> position) {
    var source = ctx.Read(position);
    var amount = (byte)options.Amount;
    ctx.Draw(position, new ColorBgra32(
      (byte)Math.Min(255, source.R + amount),
      (byte)Math.Min(255, source.G + amount),
      (byte)Math.Min(255, source.B + amount),
      source.A));
  }
}
```

### 2. Derived bindings and ambient values

Use `BindDerived` when one option is computed from several controls. Use `BindSource.From` for
values that should be read again when the configuration is applied or a render tile starts, such
as the current document size.

```csharp
// Add: using catiqueue.PaintDotNet.Toolkit.Binding;

// Options:
public Size<int> TileSize { get; set; } = new(4, 4);
public Size<int> DocumentSize { get; set; } = new(1, 1);

// Inside OnModelCreating:
var width = root.Int(4, 1, 64).Display("Tile width");
var height = root.Int(4, 1, 64).Display("Tile height");

var model = new PluginModelBuilder<Options>(ui);
model.BindDerived(width, height, (w, h) => new Size<int>(w, h), options => options.TileSize);

// GetDocumentSize() is inherited from CpuPluginBase<TOptions>.
var documentSize = BindSource.From("DocumentSize", GetDocumentSize);
model.Bind(documentSize, options => options.DocumentSize);
return model.Build();
```

## Example plugins

- [`XorPlugin`](catiqueue.PaintDotNet.Toolkit.Examples/XorPlugin/README.md) - tool selectors,
  camera controls, derived filters and painters, and `ManagedColor`.
- [`NoiseGeneratorPlugin`](catiqueue.PaintDotNet.Toolkit.Examples/NoiseGeneratorPlugin/README.md) -
  a tab set with seed and checkbox controls and deterministic noise generators.
- [`MathGenPlugin`](catiqueue.PaintDotNet.Toolkit.Examples/MathGenPlugin/README.md) - generated
  expressions, provider-graph caching, weight presets, and block-sampled render quality.

## Additional documentation

- [`CONTRIBUTING.md`](CONTRIBUTING.md) - architecture invariants and contribution notes.
- [`CHANGELOG.md`](CHANGELOG.md) - versioning convention and release notes.
