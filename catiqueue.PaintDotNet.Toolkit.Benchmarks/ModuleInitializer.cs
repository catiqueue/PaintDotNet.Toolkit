using System;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace catiqueue.PaintDotNet.Toolkit.Benchmarks;

/// <summary>
/// Loads Paint.NET runtime assemblies copied beside the benchmark output. The SDK package
/// supplies reference assemblies only, so the benchmark process resolves them from its base
/// directory when the host does not list them in the dependency manifest.
/// </summary>
internal static class ModuleInitializer {
  /// <summary>Registers the base-directory assembly resolver before benchmark startup.</summary>
  [ModuleInitializer]
  internal static void Initialize() {
    AppDomain.CurrentDomain.AssemblyResolve += (_, args) => {
      var fileName = new AssemblyName(args.Name).Name + ".dll";
      var path = Path.Combine(AppContext.BaseDirectory, fileName);
      return File.Exists(path) ? Assembly.LoadFrom(path) : null;
    };
  }
}
