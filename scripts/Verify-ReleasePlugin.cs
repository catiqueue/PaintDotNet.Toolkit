#:property EnableTrimAnalyzer=false
#:property NoWarn=IL2026;IL2072
using System.Reflection;
using System.Runtime.Loader;

if (args.Length != 2)
{
    Console.Error.WriteLine("Usage: Verify-ReleasePlugin.cs <merged-plugin-dll> <paint.net-directory>");
    return 2;
}

var pluginPath = Path.GetFullPath(args[0]);
var paintNetDir = Path.GetFullPath(args[1]);
if (!File.Exists(pluginPath))
{
    Console.Error.WriteLine($"Merged plugin DLL not found: {pluginPath}");
    return 1;
}
if (!Directory.Exists(paintNetDir))
{
    Console.Error.WriteLine($"Paint.NET directory not found: {paintNetDir}");
    return 1;
}

AssemblyLoadContext.Default.Resolving += (context, name) =>
{
    if (string.IsNullOrEmpty(name.Name))
        return null;
    var candidate = Path.Combine(paintNetDir, name.Name + ".dll");
    return File.Exists(candidate) ? context.LoadFromAssemblyPath(candidate) : null;
};

var assembly = AssemblyLoadContext.Default.LoadFromAssemblyPath(pluginPath);
var expectedPlugins = new[]
{
    "catiqueue.PaintDotNet.Toolkit.Examples.XorPlugin.Plugin",
    "catiqueue.PaintDotNet.Toolkit.Examples.NoiseGeneratorPlugin.Plugin",
    "catiqueue.PaintDotNet.Toolkit.Examples.MathGenPlugin.Plugin"
};

foreach (var pluginName in expectedPlugins)
{
    var pluginType = assembly.GetType(pluginName, throwOnError: true)!;
    var hasSupportInfoAttribute = pluginType.GetCustomAttributesData()
        .Any(attribute => attribute.AttributeType.FullName == "PaintDotNet.PluginSupportInfoAttribute");
    if (!hasSupportInfoAttribute)
        throw new InvalidOperationException($"Generated PluginSupportInfoAttribute is missing from {pluginName}.");

    // Constructing the plugin runs OnModelCreating and compiles the expression-tree bindings.
    var instance = Activator.CreateInstance(pluginType)
        ?? throw new InvalidOperationException($"Could not construct {pluginName}.");
    (instance as IDisposable)?.Dispose();
    Console.WriteLine($"Verified merged plugin: {pluginName}");
}

var references = assembly.GetReferencedAssemblies()
    .Select(reference => reference.Name ?? string.Empty)
    .ToArray();
if (references.Any(name => name.StartsWith("catiqueue.PaintDotNet.Toolkit", StringComparison.Ordinal)))
{
    throw new InvalidOperationException(
        $"Merged plugin still references toolkit assembly: {string.Join(", ", references)}");
}

var mergedBclTypes = assembly.GetTypes()
    .Where(type => type.Namespace is not null &&
                   (type.Namespace == "System" || type.Namespace.StartsWith("System.", StringComparison.Ordinal)))
    .Select(type => type.FullName)
    .ToArray();
if (mergedBclTypes.Length > 0)
{
    throw new InvalidOperationException(
        $"Merged plugin contains merged BCL types: {string.Join(", ", mergedBclTypes.Take(5))}");
}

Console.WriteLine("Release merged plugin smoke test passed.");
return 0;
