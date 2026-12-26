using System;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;

namespace catiqueue.PaintDotNet.Toolkit.Generators;

/// <summary>
/// Incremental source generator that emits mechanical arity overloads for the toolkit's
/// binding and builder APIs. Semantic/conceptual types are hand-written; only repetitive
/// overloads for arities 1..<see cref="MaxArity"/> are generated.
/// </summary>
/// <remarks>
/// Generation is restricted to the toolkit assembly so downstream plugin assemblies do not
/// receive duplicate helper types. To raise or lower the supported arity, change
/// <see cref="MaxArity"/> only.
/// </remarks>
[Generator(LanguageNames.CSharp)]
public sealed class ArityGenerator : IIncrementalGenerator {
  /// <summary>The single knob controlling the highest generated overload arity.</summary>
  public const int MaxArity = 5;

  /// <summary>Only compilations for this assembly receive generated sources.</summary>
  private const string ToolkitAssemblyName = "catiqueue.PaintDotNet.Toolkit";

  /// <summary>Registers the toolkit arity source output when compiling the toolkit assembly.</summary>
  public void Initialize(IncrementalGeneratorInitializationContext context) {
    context.RegisterSourceOutput(context.CompilationProvider, static (spc, compilation) => {
      // Avoid emitting toolkit-internal extension members into plugin/example assemblies.
      if (!string.Equals(compilation.AssemblyName, ToolkitAssemblyName, StringComparison.Ordinal))
        return;

      AddSource(spc, "Arity.BindSourceGroup.g.cs", GenerateBindSourceGroup());
      AddSource(spc, "Arity.BindingExtensions.g.cs", GenerateBindingExtensions());
      AddSource(spc, "Arity.UiTabToolNode.g.cs", GenerateUiTabToolNode());
      AddSource(spc, "Arity.ToolTabBuilder.g.cs", GenerateToolTabBuilder());
      AddSource(spc, "Arity.PluginModelBuilder.g.cs", GeneratePluginModelBuilder());
    });
  }

  /// <summary>Adds one UTF-8 generated source file to the compilation.</summary>
  private static void AddSource(SourceProductionContext context, string hintName, string source)
    => context.AddSource(hintName, SourceText.From(source, Encoding.UTF8));

  /// <summary>
  /// Generates <c>BindSourceGroup.FromProviders</c> overloads that combine 2..MaxArity
  /// providers into a single tuple-valued named source.
  /// </summary>
  private static string GenerateBindSourceGroup() {
    var sb = StartFile("catiqueue.PaintDotNet.Toolkit.Binding", "System");
    sb.AppendLine("public static partial class BindSourceGroup {");
    for (var arity = 2; arity <= MaxArity; arity++) {
      var typeParameters = TypeParameters(arity);
      var tupleType = TupleType(arity);
      var parameters = Join(arity, ", ", i => $"{ProviderType(i)} p{i}");
      sb.AppendLine($"  /// <summary>Combines {arity} bind sources into a tuple-valued named source.</summary>");
      sb.AppendLine($"  public static IBindSourceProvider<{tupleType}> FromProviders<{typeParameters}>({parameters}) {{");
      // Validate arguments before touching any provider.
      for (var i = 1; i <= arity; i++)
        sb.AppendLine($"    ArgumentNullException.ThrowIfNull(p{i});");
      // Resolve each provider's source once per call.
      for (var i = 1; i <= arity; i++)
        sb.AppendLine($"    var s{i} = p{i}.BindSource;");
      // Resolve each source to a graph node (custom sources become opaque leaves).
      for (var i = 1; i <= arity; i++)
        sb.AppendLine($"    var n{i} = GraphBindSource<T{i}>.ResolveNode(s{i});");
      // The combined source name lists all component names without extra parentheses so nested
      // compositions remain readable; reading composes a tuple lazily.
      var interpolatedNames = Join(arity, ", ", i => $"{{s{i}.Name.Value}}");
      var values = Join(arity, ", ", i => $"runtime.Evaluate(n{i})");
      sb.AppendLine($"    var name = new BindName($\"{interpolatedNames}\");");
      sb.AppendLine($"    var node = new CompositeNode<{tupleType}>(name.Value, runtime => ({values}));");
      sb.AppendLine($"    return new GraphBindSource<{tupleType}>(name, node);");
      sb.AppendLine("  }");
      sb.AppendLine();
    }
    sb.AppendLine("}");
    return sb.ToString();
  }

  /// <summary>
  /// Generates tuple-map overloads of <c>BindingExtensions.Map</c> for tuple sources of
  /// arity 2..MaxArity, analogous to the single-value <c>Map</c> extension.
  /// </summary>
  private static string GenerateBindingExtensions() {
    var sb = StartFile("catiqueue.PaintDotNet.Toolkit.Binding", "System");
    sb.AppendLine("public static partial class BindingExtensions {");
    for (var arity = 2; arity <= MaxArity; arity++) {
      var typeParameters = TypeParameters(arity, "TResult");
      var tupleType = TupleType(arity);
      var mapParameters = Join(arity, ", ", i => $"T{i}");
      sb.AppendLine($"  /// <summary>Maps the tuple produced by {arity} combined sources using the supplied mapping function.</summary>");
      sb.AppendLine($"  public static IBindSourceProvider<TResult> Map<{typeParameters}>(");
      sb.AppendLine($"      this IBindSourceProvider<{tupleType}> provider,");
      sb.AppendLine($"      Func<{mapParameters}, TResult> map) {{");
      sb.AppendLine("    ArgumentNullException.ThrowIfNull(provider);");
      sb.AppendLine("    ArgumentNullException.ThrowIfNull(map);");
      sb.AppendLine($"    return provider.Map(values => map({Join(arity, ", ", i => $"values.Item{i}")}));");
      sb.AppendLine("  }");
      sb.AppendLine();
    }
    sb.AppendLine("}");
    return sb.ToString();
  }

  /// <summary>
  /// Generates <c>UiTabToolNode.From</c> factories that turn 1..MaxArity value nodes into
  /// a source-backed tool tab node by combining their bind sources with the supplied map.
  /// </summary>
  private static string GenerateUiTabToolNode() {
    var sb = StartFile(
      "catiqueue.PaintDotNet.Toolkit.UI.Nodes.Tabs",
      "System",
      "catiqueue.PaintDotNet.Toolkit.Binding",
      "catiqueue.PaintDotNet.Toolkit.UI",
      "catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base");
    sb.AppendLine("public static partial class UiTabToolNode {");
    for (var arity = 1; arity <= MaxArity; arity++) {
      var typeParameters = TypeParameters(arity, "TResult");
      var nodeParameters = Join(arity, ", ", i => $"IUiValueNode<T{i}> n{i}");
      var mapParameters = Join(arity, ", ", i => $"T{i}");
      // Arity 1 can map directly; higher arities first combine sources into a tuple.
      var map = arity == 1 ? "n1.Map(map)" : $"BindSourceGroup.FromProviders({Join(arity, ", ", i => $"n{i}")}).Map(map)";
      var arguments = Join(arity, ", ", i => $"n{i}");
      sb.AppendLine($"  /// <summary>Creates a tool tab node by mapping {arity} value node source(s).</summary>");
      sb.AppendLine($"  public static UiTabToolNode<TResult> From<{typeParameters}>(");
      sb.AppendLine($"      UiKey key, {nodeParameters}, Func<{mapParameters}, TResult> map)");
      sb.AppendLine($"    => new(key, null, {map}, {arguments});");
      sb.AppendLine();
      sb.AppendLine($"  /// <summary>Creates a tool tab node from a full key string by mapping {arity} value node source(s).</summary>");
      sb.AppendLine($"  public static UiTabToolNode<TResult> From<{typeParameters}>(");
      sb.AppendLine($"      string key, {nodeParameters}, Func<{mapParameters}, TResult> map)");
      sb.AppendLine($"    => From(UiKey.Create(key, nameof(key)), {arguments}, map);");
      sb.AppendLine();
    }
    sb.AppendLine("}");
    return sb.ToString();
  }

  /// <summary>
  /// Generates <c>ToolTabBuilder.Value</c> overloads taking 1..MaxArity source providers and
  /// a mapping function, storing the resulting source through <c>ApplySource</c>.
  /// </summary>
  private static string GenerateToolTabBuilder() {
    var sb = StartFile(
      "catiqueue.PaintDotNet.Toolkit.UI.Builders",
      "System",
      "catiqueue.PaintDotNet.Toolkit.Binding",
      "catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base");
    sb.AppendLine("public sealed partial class ToolTabBuilder<TResult> {");
    for (var arity = 1; arity <= MaxArity; arity++) {
      var typeParameters = TypeParameters(arity);
      var nodeParameters = Join(arity, ", ", i => $"IBindSourceProvider<T{i}> provider{i}");
      var mapParameters = Join(arity, ", ", i => $"T{i}");
      var map = arity == 1 ? "provider1.Map(map)" : $"BindSourceGroup.FromProviders({Join(arity, ", ", i => $"provider{i}")}).Map(map)";
      sb.AppendLine($"  /// <summary>Assigns a value source mapped from {arity} source provider(s).</summary>");
      sb.AppendLine($"  public ToolTabBuilder<TResult> Value<{typeParameters}>(");
      sb.AppendLine($"      {nodeParameters}, Func<{mapParameters}, TResult> map)");
      sb.AppendLine($"    => ApplySource({map});");
      sb.AppendLine();
    }
    sb.AppendLine("}");
    return sb.ToString();
  }

  /// <summary>
  /// Generates <c>PluginModelBuilder.BindDerived</c> overloads that combine 1..MaxArity
  /// sources through a mapping function and bind the result to an options property.
  /// </summary>
  private static string GeneratePluginModelBuilder() {
    var sb = StartFile(
      "catiqueue.PaintDotNet.Toolkit.Plugins",
      "System",
      "System.Linq.Expressions",
      "catiqueue.PaintDotNet.Toolkit.Binding");
    sb.AppendLine("public sealed partial class PluginModelBuilder<TOptions>");
    sb.AppendLine("    where TOptions : class, IPluginOptions<TOptions>, ICloneable, new() {");
    for (var arity = 1; arity <= MaxArity; arity++) {
      var typeParameters = TypeParameters(arity, "TResult");
      var sourceParameters = Join(arity, ", ", i => $"IBindSourceProvider<T{i}> source{i}");
      var mapParameters = Join(arity, ", ", i => $"T{i}");
      var map = arity == 1 ? "source1.Map(map)" : $"BindSourceGroup.FromProviders({Join(arity, ", ", i => $"source{i}")}).Map(map)";
      sb.AppendLine($"  /// <summary>Binds a derived value computed from {arity} source provider(s) to an options property.</summary>");
      sb.AppendLine($"  public PluginModelBuilder<TOptions> BindDerived<{typeParameters}>(");
      sb.AppendLine($"      {sourceParameters},");
      sb.AppendLine($"      Func<{mapParameters}, TResult> map,");
      sb.AppendLine("      Expression<Func<TOptions, TResult>> selector)");
      sb.AppendLine($"    => Bind({map}, selector);");
      sb.AppendLine();
    }
    sb.AppendLine("}");
    return sb.ToString();
  }

  /// <summary>Starts a generated file with the auto-generated marker, nullable enable, and usings.</summary>
  private static StringBuilder StartFile(string namespaceName, params string[] usings) {
    var sb = new StringBuilder();
    sb.AppendLine("// <auto-generated/>");
    sb.AppendLine("#nullable enable");
    sb.AppendLine();
    foreach (var @using in usings)
      sb.AppendLine($"using {@using};");
    sb.AppendLine();
    sb.AppendLine($"namespace {namespaceName};");
    sb.AppendLine();
    return sb;
  }

  /// <summary>Formats the provider type for the given 1-based arity index.</summary>
  private static string ProviderType(int index) => $"IBindSourceProvider<T{index}>";

  /// <summary>Builds a comma-separated generic type parameter list T1..Tn, optionally plus a trailing type.</summary>
  private static string TypeParameters(int arity, string? trailing = null) {
    var names = new string[arity + (trailing is null ? 0 : 1)];
    for (var i = 0; i < arity; i++)
      names[i] = $"T{i + 1}";
    if (trailing is not null)
      names[arity] = trailing;
    return string.Join(", ", names);
  }

  /// <summary>Formats a tuple type of the form (T1, T2, ...).</summary>
  private static string TupleType(int arity) => $"({Join(arity, ", ", i => $"T{i}")})";

  /// <summary>Joins the results of a selector called with 1-based indices 1..count.</summary>
  private static string Join(int count, string separator, Func<int, string> selector) {
    var parts = new string[count];
    for (var i = 0; i < count; i++)
      parts[i] = selector(i + 1);
    return string.Join(separator, parts);
  }
}
