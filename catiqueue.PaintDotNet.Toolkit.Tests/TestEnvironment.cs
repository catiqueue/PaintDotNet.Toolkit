using System;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using PaintDotNet.IndirectUI;

namespace catiqueue.PaintDotNet.Toolkit.Tests;

/// <summary>
/// Registers the Paint.NET runtime assembly resolver and initializes IndirectUI control
/// registrations once before any test runs.
/// </summary>
internal static class TestEnvironment {
  /// <summary>Runs module initialization for all test assemblies.</summary>
  [ModuleInitializer]
  internal static void Initialize() {
    AppDomain.CurrentDomain.AssemblyResolve += (_, args) => {
      var fileName = new AssemblyName(args.Name).Name + ".dll";
      var path = Path.Combine(AppContext.BaseDirectory, fileName);
      return File.Exists(path) ? Assembly.LoadFrom(path) : null;
    };

    var controlsAssembly = Assembly.LoadFrom(Path.Combine(AppContext.BaseDirectory, "paintdotnet.dll"));
    var controlInfoType = typeof(PropertyControlInfo).Assembly.GetType("PaintDotNet.IndirectUI.ControlInfo")
      ?? throw new InvalidOperationException("Paint.NET ControlInfo type not found.");
    var initialize = controlInfoType.GetMethod("Initialize", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)
      ?? throw new InvalidOperationException("Paint.NET ControlInfo.Initialize method not found.");
    initialize.Invoke(null, [controlsAssembly]);
  }
}
