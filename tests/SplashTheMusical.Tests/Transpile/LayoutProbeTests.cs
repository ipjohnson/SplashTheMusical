using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Severity = Microsoft.CodeAnalysis.DiagnosticSeverity;
using SplashTheMusical.Benchmarks;
using SplashTheMusical.Conformance;
using SplashTheMusical.Tests.Transpile.Probe;

namespace SplashTheMusical.Tests.Transpile;

/// <summary>
/// <see cref="LayoutProbe"/> against Transpile/layout-probe.txt, the lines InauguralSwim's targets of the layout project
/// are held to. <c>STM_WRITE_PROBE=1</c> rewrites the file.
/// </summary>
public class LayoutProbeTests
{
	private const string WriteVariable = "STM_WRITE_PROBE";

	/// <summary>The namespace of the engine of the layout <c>dread</c>, the one part of the layout project its probe may call.</summary>
	private const string EngineNamespace = "SplashTheMusical.Layout.DeathRattleDazzle";

	/// <summary>
	/// The types of .NET the probe may use beside the layout project's, each of which InauguralSwim lowers. The tuple is
	/// what the layout project's dagre points and fcose centres are. Math and BitConverter write the engine's
	/// doubles.
	/// </summary>
	private static readonly HashSet<string> DotNetTypes =
	[
		"System.String",
		"System.Math",
		"System.BitConverter",
		"System.Text.StringBuilder",
		"System.Collections.Generic.List`1",
		"System.Collections.Generic.IReadOnlyList`1",
		"System.Collections.Generic.Dictionary`2",
		"System.Nullable`1",
		"System.ValueTuple`2",
	];

	/// <summary>The implicit usings of an SDK project, which the tests' project and InauguralSwim compile the probe with.</summary>
	private const string ImplicitUsings = """
		global using System;
		global using System.Collections.Generic;
		global using System.IO;
		global using System.Linq;
		global using System.Net.Http;
		global using System.Threading;
		global using System.Threading.Tasks;
		""";

	[VerifyTest]
	public void TheProbesLinesAreTheCommittedLines()
	{
		var path = Path.Combine(Repository.Root(), "tests", "SplashTheMusical.Tests", "Transpile", "layout-probe.txt");
		var lines = LayoutProbe.Lines();
		if (Environment.GetEnvironmentVariable(WriteVariable) is { Length: > 0 })
		{
			File.WriteAllText(path, string.Join('\n', lines) + "\n");
		}

		var committed = File.Exists(path) ? File.ReadAllText(path).ReplaceLineEndings("\n").TrimEnd('\n').Split('\n') : [];
		LineAssert.Equal(lines, committed, $"the probe's lines changed. Run with {WriteVariable}=1 to rewrite {path} and commit it");
	}

	[VerifyTest]
	public void EveryLayoutGivesLines()
	{
		var lines = LayoutProbe.Lines();
		string[] layouts = ["dagre", "cose", "fcose", "swimlane", "venn", "sankey", "treemap", "rough", "path"];

		var missing = new List<string>();
		foreach (var layout in layouts)
		{
			if (!lines.Exists(line => line.StartsWith(layout + " ", StringComparison.Ordinal)))
			{
				missing.Add(layout);
			}
		}

		missing.Should().BeEmpty($"{string.Join('\n', missing)}");
	}

	[VerifyTest]
	public void TwoRunsGiveTheSameLines()
	{
		LineAssert.Equal(LayoutProbe.Lines(), LayoutProbe.Lines());
	}

	[VerifyTest]
	public void TheProbeCallsOnlyTheLayoutProject()
	{
		var problems = Problems([.. Sources("Probe"), .. Sources("DeathRattleDazzle")], null);

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	[VerifyTest]
	public void TheEnginesProbeCallsOnlyTheEngine()
	{
		var problems = Problems(Sources("DeathRattleDazzle"), EngineNamespace);

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	[VerifyTest]
	public void TheCheckFindsACallOutsideTheEngine()
	{
		const string Source = """
			using SplashTheMusical.Layout.Paths;
			using SplashTheMusical.Layout.DeathRattleDazzle;

			internal static class Outside
			{
				public static string Run(DreadOptions options) => JsNumber.ToString(options.NodeSep);
			}
			""";

		var problems = Problems([("Outside.cs", Source)], EngineNamespace);

		LineAssert.Equal(problems, "Outside.cs:6: SplashTheMusical.Layout.Paths.JsNumber.ToString(double)");
	}

	[VerifyTest]
	public void TheCheckFindsACallOutsideTheLayoutProject()
	{
		const string Source = """
			using SplashTheMusical.Layout.Paths;

			internal static class Outside
			{
				public static string Run(List<double> values)
				{
					Console.WriteLine(values.Count);
					var first = values.First();
					return first.ToString() + JsNumber.ToString(first);
				}
			}
			""";

		var problems = Problems([("Outside.cs", Source)], null);

		LineAssert.Equal(
			problems,
			"Outside.cs:7: System.Console.WriteLine(int)",
			"Outside.cs:8: System.Collections.Generic.IEnumerable<double>.First<double>()",
			"Outside.cs:9: double.ToString()");
	}

	/// <summary>The C# files of a folder of Transpile.</summary>
	private static List<(string Path, string Text)> Sources(string folder)
	{
		var path = Path.Combine(Repository.Root(), "tests", "SplashTheMusical.Tests", "Transpile", folder);
		var sources = new List<(string Path, string Text)>();
		foreach (var file in Directory.EnumerateFiles(path, "*.cs", SearchOption.AllDirectories))
		{
			sources.Add((file, File.ReadAllText(file)));
		}

		return sources;
	}

	/// <summary>
	/// Each error of the sources' compilation, and each member they use outside the layout project and
	/// <see cref="DotNetTypes"/>, or outside <paramref name="layoutNamespace"/> of the layout project when it is given.
	/// </summary>
	private static List<string> Problems(List<(string Path, string Text)> sources, string? layoutNamespace)
	{
		var options = new CSharpParseOptions(LanguageVersion.Preview);
		var trees = new List<SyntaxTree>();
		foreach (var (path, text) in sources)
		{
			trees.Add(CSharpSyntaxTree.ParseText(text, options, path));
		}

		trees.Add(CSharpSyntaxTree.ParseText(ImplicitUsings, options, "implicit-usings.cs"));

		// The name lets the compilation see the layout project's internals, as the tests' assembly does.
		var compilation = CSharpCompilation.Create(
			"SplashTheMusical.Tests",
			trees,
			References(),
			new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, nullableContextOptions: NullableContextOptions.Enable));
		var problems = new List<string>();
		foreach (var diagnostic in compilation.GetDiagnostics())
		{
			if (diagnostic.Severity == Severity.Error)
			{
				problems.Add(diagnostic.ToString());
			}
		}

		foreach (var tree in trees)
		{
			var model = compilation.GetSemanticModel(tree);
			foreach (var node in tree.GetRoot().DescendantNodes())
			{
				var symbol = model.GetSymbolInfo(node).Symbol;
				if (symbol is IMethodSymbol { MethodKind: not MethodKind.BuiltinOperator } or IPropertySymbol or IFieldSymbol or IEventSymbol
					&& !Allowed(symbol, compilation.Assembly, layoutNamespace))
				{
					// An invocation and the member access it holds name the same member.
					var problem = $"{Path.GetFileName(tree.FilePath)}:{node.GetLocation().GetLineSpan().StartLinePosition.Line + 1}: {symbol.ToDisplayString()}";
					if (!problems.Contains(problem))
					{
						problems.Add(problem);
					}
				}
			}
		}

		return problems;
	}

	private static bool Allowed(ISymbol symbol, IAssemblySymbol probe, string? layoutNamespace)
	{
		var assembly = symbol.ContainingAssembly;
		if (SymbolEqualityComparer.Default.Equals(assembly, probe))
		{
			return true;
		}

		if (assembly?.Name == "SplashTheMusical.Layout")
		{
			return layoutNamespace is null || symbol.ContainingNamespace.ToDisplayString() == layoutNamespace;
		}

		var type = symbol.ContainingType?.OriginalDefinition;
		return type is not null && DotNetTypes.Contains($"{type.ContainingNamespace.ToDisplayString()}.{type.MetadataName}");
	}

	private static List<MetadataReference> References()
	{
		var runtime = Path.GetDirectoryName(typeof(object).Assembly.Location);
		var references = new List<MetadataReference>();
		foreach (var path in ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!).Split(Path.PathSeparator))
		{
			if (Path.GetDirectoryName(path) == runtime || Path.GetFileNameWithoutExtension(path) == "SplashTheMusical.Layout")
			{
				references.Add(MetadataReference.CreateFromFile(path));
			}
		}

		return references;
	}
}
