using System;
using System.IO;
using System.Linq;
using catiqueue.PaintDotNet.Toolkit.Generators;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Xunit;

namespace catiqueue.PaintDotNet.Toolkit.Tests.Generators;

/// <summary>Tests the toolkit's incremental source generators with in-memory compilations.</summary>
public sealed class GeneratorTests {
  private static MetadataReference[] PlatformReferences()
    => ((string) AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
      .Split(Path.PathSeparator)
      .Select(path => (MetadataReference) MetadataReference.CreateFromFile(path))
      .ToArray();

  private static CSharpCompilation CreateCompilation(string assemblyName, string source) {
    var syntaxTree = CSharpSyntaxTree.ParseText(
      source,
      new CSharpParseOptions(LanguageVersion.Preview));
    return CSharpCompilation.Create(
      assemblyName,
      [syntaxTree],
      PlatformReferences(),
      new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, nullableContextOptions: NullableContextOptions.Enable));
  }

  /// <summary>ArityGenerator emits all five overload families only for the toolkit assembly.</summary>
  [Fact]
  public void ArityGeneratorEmitsToolkitOverloads() {
    var toolkitCompilation = CSharpCompilation.Create(
      "catiqueue.PaintDotNet.Toolkit",
      references: PlatformReferences(),
      options: new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
    var parseOptions = new CSharpParseOptions(LanguageVersion.Preview);
    GeneratorDriver driver = CSharpGeneratorDriver.Create([new ArityGenerator().AsSourceGenerator()], parseOptions: parseOptions);
    driver = driver.RunGeneratorsAndUpdateCompilation(toolkitCompilation, out _, out _);
    var result = driver.GetRunResult();
    var generated = result.Results.Single().GeneratedSources;
    Assert.Equal(5, generated.Length);
    Assert.Contains(generated, source => source.HintName == "Arity.BindSourceGroup.g.cs");
    Assert.Contains(generated, source => source.HintName == "Arity.BindingExtensions.g.cs");
    Assert.Contains(generated, source => source.HintName == "Arity.UiTabToolNode.g.cs");
    Assert.Contains(generated, source => source.HintName == "Arity.ToolTabBuilder.g.cs");
    Assert.Contains(generated, source => source.HintName == "Arity.PluginModelBuilder.g.cs");

    string Text(string hintName) => generated.Single(source => source.HintName == hintName).SourceText.ToString();
    var bindSourceGroup = Text("Arity.BindSourceGroup.g.cs");
    Assert.Contains("public static IBindSourceProvider<(T1, T2)> FromProviders<T1, T2>", bindSourceGroup, StringComparison.Ordinal);
    Assert.Contains("public static IBindSourceProvider<(T1, T2, T3, T4, T5)> FromProviders<T1, T2, T3, T4, T5>", bindSourceGroup, StringComparison.Ordinal);
    Assert.DoesNotContain("FromProviders<T1>(", bindSourceGroup, StringComparison.Ordinal);
    Assert.Contains("var name = new BindName($\"{s1.Name.Value}, {s2.Name.Value}\");", bindSourceGroup, StringComparison.Ordinal);

    var extensions = Text("Arity.BindingExtensions.g.cs");
    Assert.Contains("public static IBindSourceProvider<TResult> Map<T1, T2, TResult>", extensions, StringComparison.Ordinal);
    Assert.Contains("public static IBindSourceProvider<TResult> Map<T1, T2, T3, T4, T5, TResult>", extensions, StringComparison.Ordinal);

    var uiTabTool = Text("Arity.UiTabToolNode.g.cs");
    Assert.Contains("public static UiTabToolNode<TResult> From<T1, TResult>", uiTabTool, StringComparison.Ordinal);
    Assert.Contains("public static UiTabToolNode<TResult> From<T1, T2, T3, T4, T5, TResult>", uiTabTool, StringComparison.Ordinal);

    var toolTab = Text("Arity.ToolTabBuilder.g.cs");
    Assert.Contains("public ToolTabBuilder<TResult> Value<T1>(", toolTab, StringComparison.Ordinal);
    Assert.Contains("public ToolTabBuilder<TResult> Value<T1, T2, T3, T4, T5>(", toolTab, StringComparison.Ordinal);

    var modelBuilder = Text("Arity.PluginModelBuilder.g.cs");
    Assert.Contains("public PluginModelBuilder<TOptions> BindDerived<T1, TResult>", modelBuilder, StringComparison.Ordinal);
    Assert.Contains("public PluginModelBuilder<TOptions> BindDerived<T1, T2, T3, T4, T5, TResult>", modelBuilder, StringComparison.Ordinal);

    var nonToolkit = CreateCompilation("SomePluginAssembly", "namespace Other; public class X { }");
    GeneratorDriver otherDriver = CSharpGeneratorDriver.Create(
      [new ArityGenerator().AsSourceGenerator()],
      parseOptions: new CSharpParseOptions(LanguageVersion.Preview));
    otherDriver = otherDriver.RunGeneratorsAndUpdateCompilation(nonToolkit, out _, out _);
    Assert.Empty(otherDriver.GetRunResult().Results.Single().GeneratedSources);
  }

  /// <summary>PluginSupportInfoGenerator handles direct, generic, intermediate-base, existing, and nested plugins.</summary>
  [Fact]
  public void PluginSupportInfoGeneratorEmitsExpectedAttributePartials() {
    const string source = """
      using System;
      namespace PaintDotNet {
        [AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
        public sealed class PluginSupportInfoAttribute : Attribute {
          public PluginSupportInfoAttribute(Type type) { }
        }
      }
      namespace catiqueue.PaintDotNet.Toolkit.Plugins {
        public abstract class CpuPluginBase<T> { }
        public abstract class CpuPluginBase<T, TPixel> { }
      }
      namespace Sample {
        public sealed class Options { }
        public sealed class Pixel { }
        public sealed partial class DirectPlugin : catiqueue.PaintDotNet.Toolkit.Plugins.CpuPluginBase<Options> { }
        public sealed partial class PixelPlugin : catiqueue.PaintDotNet.Toolkit.Plugins.CpuPluginBase<Options, Pixel> { }
        public abstract class IntermediateBase : catiqueue.PaintDotNet.Toolkit.Plugins.CpuPluginBase<Options> { }
        public sealed partial class DerivedPlugin : IntermediateBase { }
        public sealed partial class GenericPlugin<T> : catiqueue.PaintDotNet.Toolkit.Plugins.CpuPluginBase<Options> where T : class, new() { }
        [PaintDotNet.PluginSupportInfoAttribute(typeof(ExistingPlugin))]
        public sealed partial class ExistingPlugin : catiqueue.PaintDotNet.Toolkit.Plugins.CpuPluginBase<Options> { }
        public partial class Outer {
          public partial class NestedPlugin : catiqueue.PaintDotNet.Toolkit.Plugins.CpuPluginBase<Options> { }
        }
      }
      """;
    var compilation = CreateCompilation("SamplePlugins", source);
    var parseOptions = new CSharpParseOptions(LanguageVersion.Preview);
    GeneratorDriver driver = CSharpGeneratorDriver.Create(
      [new PluginSupportInfoGenerator().AsSourceGenerator()],
      parseOptions: parseOptions);
    driver = driver.RunGeneratorsAndUpdateCompilation(compilation, out var outputCompilation, out _);
    var runResult = driver.GetRunResult();
    var generated = runResult.Results.Single().GeneratedSources;
    Assert.Equal(4, generated.Length);
    Assert.Equal(4, generated.Select(source => source.HintName).Distinct().Count());
    Assert.All(generated, source => Assert.EndsWith(".PluginAttribute.g.cs", source.HintName, StringComparison.Ordinal));

    string SourceFor(string className)
      => generated.Single(source => source.SourceText.ToString().Contains($"typeof({className})", StringComparison.Ordinal))
        .SourceText.ToString();
    Assert.Contains("typeof(DirectPlugin)", SourceFor("DirectPlugin"), StringComparison.Ordinal);
    Assert.Contains("typeof(PixelPlugin)", SourceFor("PixelPlugin"), StringComparison.Ordinal);
    Assert.Contains("typeof(DerivedPlugin)", SourceFor("DerivedPlugin"), StringComparison.Ordinal);
    var generic = SourceFor("GenericPlugin<>");
    Assert.Contains("typeof(GenericPlugin<>)", generic, StringComparison.Ordinal);
    Assert.Contains("where T : class, new()", generic, StringComparison.Ordinal);
    Assert.DoesNotContain("ExistingPlugin", string.Join("\n", generated.Select(source => source.SourceText.ToString())), StringComparison.Ordinal);

    var nestedDiagnostic = Assert.Single(runResult.Diagnostics.Where(d => d.Id == "PDTGEN001"));
    Assert.Contains("NestedPlugin", nestedDiagnostic.GetMessage(), StringComparison.Ordinal);
    Assert.DoesNotContain(outputCompilation.GetDiagnostics(), diagnostic => diagnostic.Severity == DiagnosticSeverity.Error);
  }
}
