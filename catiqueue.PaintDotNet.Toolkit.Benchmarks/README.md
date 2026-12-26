# catiqueue.PaintDotNet.Toolkit.Benchmarks

BenchmarkDotNet microbenchmarks for CPU rendering with the toolkit. `RenderingBenchmarks` renders
a 512x512 surface through the absolute-coordinate context API, directly through row spans, and
through the `CpuPluginBase` `OnPixelRender` and `OnRowRender` hooks, reporting time and
allocations (in-process, with memory diagnoser).

## Running

The benchmarks need Paint.NET runtime assemblies from a local Paint.NET install; discovery can be
overridden with `PaintDotNetRuntimeDir` / `PAINTDOTNET_DIR`.

```powershell
.\run-benchmarks.bat
```

or directly:

```powershell
dotnet run --project catiqueue.PaintDotNet.Toolkit.Benchmarks/catiqueue.PaintDotNet.Toolkit.Benchmarks.csproj -c Release -- --filter "*"
```

Forward BenchmarkDotNet arguments after `--`, for example `--filter "*OnRowRender*"` or
`--list flat`.
