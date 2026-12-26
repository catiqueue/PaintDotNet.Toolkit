# catiqueue.PaintDotNet.Toolkit

A small toolkit for building configurable Paint.NET effects with immutable UI nodes, fluent
builders, validated keys, a memoized provider-graph binding model, and CPU rendering helpers.

## Repository layout

- `catiqueue.PaintDotNet.Toolkit/` - toolkit library and its NuGet package (`README.md` included).
- `catiqueue.PaintDotNet.Toolkit.Generators/` - Roslyn incremental generators bundled as an
  analyzer in the toolkit package.
- `catiqueue.PaintDotNet.Toolkit.Examples/` - example plugins: Xor, Noise, and MathGen.
- `catiqueue.PaintDotNet.Toolkit.Tests/` - xUnit tests (example sources are compiled directly
  into the test assembly).
- `catiqueue.PaintDotNet.Toolkit.Benchmarks/` - BenchmarkDotNet rendering benchmarks.
- `scripts/` - Paint.NET discovery and VS Code Debug deployment helpers.
- `build.ps1` / `build.bat` - local restore/build/verify/test entry point.
- `.github/workflows/ci.yml` - Windows CI build, package verification, and test workflow.

## Requirements

- Windows with the .NET 11 SDK.
- A local Paint.NET installation for tests, benchmarks, and the VS Code debug workflow
  (`PaintDotNetRuntimeDir` / `PAINTDOTNET_DIR` can override discovery; see
  `scripts/Find-PaintDotNet.ps1`).
- The `Paint.NET.Plugin.SDK` NuGet package is compile-time only; Paint.NET supplies the runtime
  assemblies.

## Build, test, and package

```powershell
.\build.ps1
```

`build.ps1` checks text encoding, restores packages, builds Debug and Release with warnings as
errors, verifies the Release ILLink/ILRepack single-DLL example output and runs the merged-plugin
smoke test, verifies the toolkit `.nupkg`/`.snupkg` contents, and runs the xUnit tests. Useful
flags: `-SkipRestore`, `-SkipTests`, `-PaintDotNetDir <path>`.

Individual commands:

```powershell
dotnet build PaintDotNet.Toolkit.slnx -c Debug --no-restore
dotnet build PaintDotNet.Toolkit.slnx -c Release --no-restore
dotnet test catiqueue.PaintDotNet.Toolkit.Tests/catiqueue.PaintDotNet.Toolkit.Tests.csproj -c Debug --no-build
dotnet run --project catiqueue.PaintDotNet.Toolkit.Benchmarks/catiqueue.PaintDotNet.Toolkit.Benchmarks.csproj -c Release -- --filter "*"
```

`run-tests.bat` and `run-benchmarks.bat` discover Paint.NET and forward arguments.

### Debugging the example plugin in Paint.NET (VS Code)

Press F5 with the `Launch Paint.NET with Debugger` configuration selected. The pre-launch
tasks build the Debug example plugin and run `scripts/Deploy-Debug.ps1`, which:

1. Finds Paint.NET (`scripts/Find-PaintDotNet.ps1`).
2. Stops any running Paint.NET instance.
3. Requests UAC elevation only to copy the Debug output files into
   `Effects\catiqueue-examples`.
4. Launches Paint.NET from the non-elevated session and waits for its window.
5. Lets VS Code attach the `coreclr` debugger automatically.

## NuGet package

The toolkit project packs as `catiqueue.PaintDotNet.Toolkit` with package metadata, symbols, and
SourceLink. The source generator is bundled at `analyzers/dotnet/cs` so plugin authors install one
package; the generator project itself is not separately packable.

```powershell
dotnet add package catiqueue.PaintDotNet.Toolkit
```

See [`catiqueue.PaintDotNet.Toolkit/README.md`](catiqueue.PaintDotNet.Toolkit/README.md) and
[`CHANGELOG.md`](CHANGELOG.md) for package notes and the versioning convention.

## Usage examples

### 1. Minimal configurable effect

This plugin adds a slider to Paint.NET and brightens every pixel by the selected amount.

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

Use `BindDerived` when one options property is computed from several controls. Use
`BindSource.From` for values that should be read again when the token is applied or a render tile
starts, such as the current document size.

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

For complete, runnable plugins, see the [example plugins](#example-plugins) below.

## Architecture summary

- **UI construction:** `UiBuilder` creates a single root panel, tab set, or tool selector.
  Builders own mutable construction state, allocate validated `UiKey`/`UiLocalKey` paths, and
  materialize immutable nodes once. Nodes expose only `Key`, `Properties`,
  `BuildControl(PropertyCollection)`, and (for value nodes) `BindSource`.
- **Keys vs. display names:** keys are dot-separated runtime identifiers from a dot-free root
  (default `Root`) and become Paint.NET property names for the current compiled UI; they are not
  a persisted schema or cross-version compatibility contract. Display labels are separate and
  never affect keys. Author-facing builders, binding APIs, and raw node constructors accept plain
  strings for keys and names; explicit typed `UiLocalKey`/`UiKey`/`BindName` overloads remain
  available. Implicit child positions count all siblings. Changing tree order or keys changes
  generated property names for the current model but is not a compatibility break.
- **Bindings and model:** `PluginModelBuilder<TOptions>` connects UI value sources to options
  properties. `Map`, `BindSourceGroup.FromProviders`, and generated arity overloads create
  memoized provider graphs; `BindSource.From` creates token-untracked getter sources for ambient
  values such as document size. `BindReaction` runs on token apply only.
- **Rendering:** `CpuPluginBase<TOptions>` uses `ColorBgra32`; the generic base derives the output
  pixel format from `TPixel`. `CpuRenderingContext<TPixel>` exposes safe coordinate APIs plus
  stride-aware source/destination row spans, chunked at 1024 pixels with cancellation checks.
  No GPU rendering classes are implemented; future context mapping is documented on the
  rendering interfaces.
- **Diagnostics:** internal `Guard` helpers provide concise runtime validation; public `UiKey`,
  `UiLocalKey`, and `BindName` types validate once and expose ordinal equality/hash/`Value`.

## Example plugins

- [`XorPlugin`](catiqueue.PaintDotNet.Toolkit.Examples/XorPlugin/Plugin.cs) - fluent builder, tool
  selectors, camera controls, derived filters/painters, and `ManagedColor`.
- [`NoiseGeneratorPlugin`](catiqueue.PaintDotNet.Toolkit.Examples/NoiseGeneratorPlugin/Plugin.cs) -
  builder-allocated implicit keys, a tab set with seed/checkbox controls, and deterministic
  hash/PRNG byte generators.
- [`MathGenPlugin`](catiqueue.PaintDotNet.Toolkit.Examples/MathGenPlugin/Plugin.cs) - deterministic
  expression generation, compiled postfix evaluation, provider-graph caching, weight presets, and
  block-sampled render quality proxies.

## Additional documentation

- [`CONTRIBUTING.md`](CONTRIBUTING.md) - architecture invariants and contribution notes.
- [`AGENTS.md`](AGENTS.md) - detailed project guidance and validation conventions.
- [`CHANGELOG.md`](CHANGELOG.md) - toolkit versioning convention and release notes.
