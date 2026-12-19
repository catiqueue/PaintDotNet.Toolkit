using System;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;

namespace catiqueue.PaintDotNet.Toolkit.Generators;

[Generator(LanguageNames.CSharp)]
public sealed class ArityGenerator : IIncrementalGenerator {
  public const int MaxArity = 5;
  private const string ToolkitAssemblyName = "catiqueue.PaintDotNet.Toolkit";

  public void Initialize(IncrementalGeneratorInitializationContext context) {
    context.RegisterSourceOutput(context.CompilationProvider, static (spc, compilation) => {
      if (!string.Equals(compilation.AssemblyName, ToolkitAssemblyName, StringComparison.Ordinal))
        return;

      AddSource(spc, "Arity.BindSourceGroup.g.cs", GenerateBindSourceGroup());
      AddSource(spc, "Arity.BindingExtensions.g.cs", GenerateBindingExtensions());
      AddSource(spc, "Arity.UiTabToolNode.g.cs", GenerateUiTabToolNode());
      AddSource(spc, "Arity.ToolTabBuilder.g.cs", GenerateToolTabBuilder());
      AddSource(spc, "Arity.PluginModelBuilder.g.cs", GeneratePluginModelBuilder());
    });
  }

  private static void AddSource(SourceProductionContext context, string hintName, string source)
    => context.AddSource(hintName, SourceText.From(source, Encoding.UTF8));

  private static string GenerateBindSourceGroup() {
    var sb = StartFile("catiqueue.PaintDotNet.Toolkit.Binding", "System");
    sb.AppendLine("public static partial class BindSourceGroup {");
    for (var arity = 2; arity <= MaxArity; arity++) {
      var typeParameters = TypeParameters(arity);
      var tupleType = TupleType(arity);
      var parameters = Join(arity, ", ", i => $"{ProviderType(i)} p{i}");
      sb.AppendLine($"  public static NamedBindSource<{tupleType}> FromProviders<{typeParameters}>({parameters}) {{");
      for (var i = 1; i <= arity; i++)
        sb.AppendLine($"    ArgumentNullException.ThrowIfNull(p{i});");
      for (var i = 1; i <= arity; i++)
        sb.AppendLine($"    var s{i} = p{i}.BindSource;");
      var names = Join(arity, ", ", i => $"s{i}.Name");
      var values = Join(arity, ", ", i => $"s{i}.Get(props)");
      sb.AppendLine($"    return new NamedBindSource<{tupleType}>($\"({names})\", new(props => ({values})));");
      sb.AppendLine("  }");
      sb.AppendLine();
    }
    sb.AppendLine("}");
    return sb.ToString();
  }

  private static string GenerateBindingExtensions() {
    var sb = StartFile("catiqueue.PaintDotNet.Toolkit.Binding", "System");
    sb.AppendLine("public static partial class BindingExtensions {");
    for (var arity = 2; arity <= MaxArity; arity++) {
      var typeParameters = TypeParameters(arity, "TResult");
      var tupleType = TupleType(arity);
      var mapParameters = Join(arity, ", ", i => $"T{i}");
      sb.AppendLine($"  public static IBindSourceProvider<TResult> Map<{typeParameters}>(");
      sb.AppendLine($"      this IBindSourceProvider<{tupleType}> provider,");
      sb.AppendLine($"      Func<{mapParameters}, TResult> map) {{");
      sb.AppendLine("    ArgumentNullException.ThrowIfNull(provider);");
      sb.AppendLine("    ArgumentNullException.ThrowIfNull(map);");
      sb.AppendLine("    var resolved = provider.BindSource;");
      sb.AppendLine("    return new NamedBindSource<TResult>(");
      sb.AppendLine("      $\"({resolved.Name} to {typeof(TResult).Name})\",");
      sb.AppendLine("      new(props => {");
      sb.AppendLine("        var values = resolved.Get(props);");
      sb.AppendLine($"        return map({Join(arity, ", ", i => $"values.Item{i}")});");
      sb.AppendLine("      }));");
      sb.AppendLine("  }");
      sb.AppendLine();
    }
    sb.AppendLine("}");
    return sb.ToString();
  }

  private static string GenerateUiTabToolNode() {
    var sb = StartFile(
      "catiqueue.PaintDotNet.Toolkit.UI.Nodes.Tabs",
      "System",
      "catiqueue.PaintDotNet.Toolkit.Binding",
      "catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base");
    sb.AppendLine("public static partial class UiTabToolNode {");
    for (var arity = 1; arity <= MaxArity; arity++) {
      var typeParameters = TypeParameters(arity, "TResult");
      var nodeParameters = Join(arity, ", ", i => $"IUiValueNode<T{i}> n{i}");
      var mapParameters = Join(arity, ", ", i => $"T{i}");
      var map = arity == 1 ? "n1.Map(map)" : $"BindSourceGroup.FromProviders({Join(arity, ", ", i => $"n{i}")}).Map(map)";
      var arguments = Join(arity, ", ", i => $"n{i}");
      sb.AppendLine($"  public static UiTabToolNode<TResult> From<{typeParameters}>(");
      sb.AppendLine($"      string key, {nodeParameters}, Func<{mapParameters}, TResult> map)");
      sb.AppendLine($"    => new(key, null, {map}, {arguments});");
      sb.AppendLine();
    }
    sb.AppendLine("}");
    return sb.ToString();
  }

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
      sb.AppendLine($"  public ToolTabBuilder<TResult> Value<{typeParameters}>(");
      sb.AppendLine($"      {nodeParameters}, Func<{mapParameters}, TResult> map)");
      sb.AppendLine($"    => ApplySource({map});");
      sb.AppendLine();
    }
    sb.AppendLine("}");
    return sb.ToString();
  }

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

  private static string ProviderType(int index) => $"IBindSourceProvider<T{index}>";

  private static string TypeParameters(int arity, string? trailing = null) {
    var names = new string[arity + (trailing is null ? 0 : 1)];
    for (var i = 0; i < arity; i++)
      names[i] = $"T{i + 1}";
    if (trailing is not null)
      names[arity] = trailing;
    return string.Join(", ", names);
  }

  private static string TupleType(int arity) => $"({Join(arity, ", ", i => $"T{i}")})";

  private static string Join(int count, string separator, Func<int, string> selector) {
    var parts = new string[count];
    for (var i = 0; i < count; i++)
      parts[i] = selector(i + 1);
    return string.Join(separator, parts);
  }
}
