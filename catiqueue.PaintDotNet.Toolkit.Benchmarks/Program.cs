using BenchmarkDotNet.Running;
using catiqueue.PaintDotNet.Toolkit.Benchmarks;

BenchmarkSwitcher.FromAssembly(typeof(RenderingBenchmarks).Assembly).Run(args);
