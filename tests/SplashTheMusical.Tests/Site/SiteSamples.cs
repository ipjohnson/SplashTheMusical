using System.Globalization;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using Severity = Microsoft.CodeAnalysis.DiagnosticSeverity;

namespace SplashTheMusical.Tests.Site;

/// <summary>A fenced C# block of a page under <c>site/</c>. <see cref="Line"/> is the line of its opening fence.</summary>
public sealed record SiteBlock(string Page, int Line, string Text);

/// <summary>
/// A C# block of a site page with the blocks that continue it, compiled as one program. <see cref="Problem"/> says why a
/// block cannot be compiled at all, such as a marker the reader does not know.
/// </summary>
public sealed record SiteSample(string Page, int Line, IReadOnlyList<SiteBlock> Blocks, string? Problem = null)
{
	public override string ToString() => $"{Page}:{Line}";
}

/// <summary>
/// Reads the fenced C# blocks of the site's Markdown and compiles each against the built assemblies. A block compiles
/// on its own, with the usings and the names of <see cref="Prelude"/>. A block marked <c>continues</c> is appended to
/// the sample of the compiled block before it on the page, and one marked <c>no-compile</c> is skipped.
/// </summary>
public static class SiteSamples
{
	public const string Continues = "continues";

	public const string NoCompile = "no-compile";

	/// <summary>
	/// What a sample may use without declaring it: the namespaces of a web app's implicit usings that the samples need,
	/// the root namespace, a Mermaid <c>source</c> and the app's <c>services</c>.
	/// </summary>
	public const string Prelude = """
		global using System;
		global using System.Collections.Generic;
		global using System.IO;
		global using System.Linq;
		global using System.Net.Http;
		global using System.Threading;
		global using System.Threading.Tasks;
		global using Microsoft.Extensions.DependencyInjection;
		global using SplashTheMusical;
		global using static SiteSampleGivens;

		static class SiteSampleGivens
		{
			public static readonly string source = "flowchart LR\n  a --> b";

			public static readonly IServiceCollection services = new ServiceCollection();
		}
		""";

	private static readonly string[] CSharpLanguages = ["csharp", "cs", "c#"];

	private static readonly string[] HostAssemblies =
	[
		"SplashTheMusical",
		"SplashTheMusical.IconPacks",
		"SplashTheMusical.Layout",
		"SplashTheMusical.Layout.Sugiyama",
		"SplashTheMusical.Raster",
		"Sugiyama",
		"Microsoft.Extensions.DependencyInjection",
		"Microsoft.Extensions.DependencyInjection.Abstractions",
	];

	private static readonly CSharpParseOptions ParseOptions = new(LanguageVersion.CSharp14);

	private static readonly CSharpCompilation Program = CSharpCompilation.Create(
		"SiteSample",
		[CSharpSyntaxTree.ParseText(Prelude, ParseOptions, "site-sample-prelude.cs")],
		References(),
		new CSharpCompilationOptions(OutputKind.ConsoleApplication, nullableContextOptions: NullableContextOptions.Enable));

	private static readonly CSharpCompilation Library = Program.WithOptions(Program.Options.WithOutputKind(OutputKind.DynamicallyLinkedLibrary));

	/// <summary>The samples of every Markdown file under <c>site/</c>, in the order of their paths.</summary>
	public static IReadOnlyList<SiteSample> All()
	{
		var root = Repository();
		var samples = new List<SiteSample>();
		foreach (var file in Pages(Path.Combine(root, "site")).Order(StringComparer.Ordinal))
		{
			samples.AddRange(Read(Path.GetRelativePath(root, file).Replace('\\', '/'), File.ReadAllText(file)));
		}

		return samples;
	}

	/// <summary>The samples of one page, whose path <paramref name="page"/> the problems name.</summary>
	public static IReadOnlyList<SiteSample> Read(string page, string markdown)
	{
		var lines = markdown.Split('\n');
		var samples = new List<(int Line, List<SiteBlock> Blocks, string? Problem)>();
		for (var i = 0; i < lines.Length; i++)
		{
			var line = lines[i].TrimEnd('\r');
			var indent = line.Length - line.TrimStart(' ').Length;
			var fence = line[indent..];
			if (!fence.StartsWith("```", StringComparison.Ordinal) && !fence.StartsWith("~~~", StringComparison.Ordinal))
			{
				continue;
			}

			var fenceLength = fence.Length - fence.TrimStart(fence[0]).Length;
			var info = fence[fenceLength..].Trim();
			var body = new StringBuilder();
			var j = i + 1;
			for (; j < lines.Length; j++)
			{
				var content = lines[j].TrimEnd('\r');
				var closing = content.Trim();
				if (closing.Length >= fenceLength && closing.All(c => c == fence[0]))
				{
					break;
				}

				body.Append(content[Math.Min(indent, content.Length - content.TrimStart(' ').Length)..]).Append('\n');
			}

			var fenceLine = i + 1;
			i = j;
			var (isCSharp, markers, problem) = ReadInfo(info);
			if (!isCSharp || (problem is null && markers.Contains(NoCompile)))
			{
				continue;
			}

			var block = new SiteBlock(page, fenceLine, body.ToString());
			if (problem is not null)
			{
				samples.Add((fenceLine, [block], $"{page}:{fenceLine}: {problem}"));
			}
			else if (!markers.Contains(Continues))
			{
				samples.Add((fenceLine, [block], null));
			}
			else if (samples.Count == 0)
			{
				samples.Add((fenceLine, [block], $"{page}:{fenceLine}: the block continues no C# block before it on the page."));
			}
			else
			{
				samples[^1].Blocks.Add(block);
			}
		}

		return [.. samples.Select(s => new SiteSample(page, s.Line, s.Blocks, s.Problem))];
	}

	/// <summary>The compiler's errors for a sample, each as the page, the line in it, the error's id and its message.</summary>
	public static IReadOnlyList<string> Compile(SiteSample sample)
	{
		if (sample.Problem is not null)
		{
			return [sample.Problem];
		}

		var problems = new List<string>();
		var usings = new StringBuilder();
		var statements = new StringBuilder();
		var types = new StringBuilder();
		foreach (var block in sample.Blocks)
		{
			var tree = CSharpSyntaxTree.ParseText(block.Text, ParseOptions);
			var text = tree.GetText();
			var errors = tree.GetDiagnostics().Where(d => d.Severity == Severity.Error).ToList();
			if (errors.Count > 0)
			{
				problems.AddRange(errors.Select(e => Describe(block.Page, block.Line + 1 + e.Location.GetLineSpan().StartLinePosition.Line, e)));
				continue;
			}

			var root = tree.GetCompilationUnitRoot();
			foreach (var directive in root.Usings)
			{
				Append(usings, block, text, directive.Span);
			}

			// Top-level statements come before the types in the program, so a later block's statements may use an
			// earlier block's types. Within a block the order stays as written, which the compiler checks.
			var members = root.Members;
			var lastStatement = members.LastIndexOf(m => m is GlobalStatementSyntax);
			if (lastStatement >= 0)
			{
				Append(statements, block, text, TextSpan.FromBounds(members[0].SpanStart, members[lastStatement].Span.End));
			}

			if (lastStatement < members.Count - 1)
			{
				Append(types, block, text, TextSpan.FromBounds(members[lastStatement + 1].SpanStart, members[^1].Span.End));
			}
		}

		if (problems.Count > 0)
		{
			return problems;
		}

		var program = CSharpSyntaxTree.ParseText($"{usings}{statements}{types}", ParseOptions, sample.Page);
		var compilation = (statements.Length > 0 ? Program : Library).AddSyntaxTrees(program);
		return
		[
			.. compilation.GetDiagnostics()
				.Where(d => d.Severity == Severity.Error)
				.Select(d =>
				{
					var span = d.Location.GetMappedLineSpan();
					return Describe(span.Path, span.StartLinePosition.Line + 1, d);
				}),
		];
	}

	private static (bool IsCSharp, IReadOnlyList<string> Markers, string? Problem) ReadInfo(string info)
	{
		var end = info.IndexOfAny([' ', '\t', '{', '[', ':']);
		var language = end < 0 ? info : info[..end];
		if (!CSharpLanguages.Contains(language, StringComparer.OrdinalIgnoreCase))
		{
			return (false, [], null);
		}

		var rest = end < 0 ? "" : info[end..];
		var words = new List<string>();
		var word = new StringBuilder();
		var closer = '\0';
		foreach (var c in rest + " ")
		{
			if (closer != '\0')
			{
				closer = c == closer ? '\0' : closer;
			}
			else if (c is '{' or '[')
			{
				closer = c == '{' ? '}' : ']';
			}
			else if (char.IsWhiteSpace(c))
			{
				if (word.Length > 0)
				{
					words.Add(word.ToString());
					word.Clear();
				}
			}
			else
			{
				word.Append(c);
			}
		}

		var unknown = words.Where(w => w is not (Continues or NoCompile or ":line-numbers" or ":no-line-numbers")).ToList();
		if (unknown.Count > 0)
		{
			return (true, words, $"the fence '{info}' has the word '{unknown[0]}', and a C# fence knows only '{Continues}' and '{NoCompile}' after a space.");
		}

		if (words.Contains(Continues) && words.Contains(NoCompile))
		{
			return (true, words, $"the fence '{info}' is both '{Continues}' and '{NoCompile}'.");
		}

		return (true, words, null);
	}

	private static void Append(StringBuilder program, SiteBlock block, SourceText text, TextSpan span)
	{
		var first = text.Lines.GetLineFromPosition(span.Start);
		program.Append(CultureInfo.InvariantCulture, $"#line {block.Line + 1 + first.LineNumber} \"{block.Page}\"\n");
		program.Append(text.ToString(TextSpan.FromBounds(first.Start, span.End))).Append('\n');
	}

	private static string Describe(string page, int line, Diagnostic diagnostic) =>
		$"{page}:{line}: {diagnostic.Id}: {diagnostic.GetMessage(CultureInfo.InvariantCulture)}";

	private static IEnumerable<string> Pages(string folder) =>
		Directory.EnumerateFiles(folder, "*.md").Concat(
			Directory.EnumerateDirectories(folder)
				.Where(d => Path.GetFileName(d) is var name && name != "node_modules" && !name.StartsWith('.'))
				.SelectMany(Pages));

	private static List<MetadataReference> References()
	{
		var runtime = Path.GetDirectoryName(typeof(object).Assembly.Location);
		var trusted = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!).Split(Path.PathSeparator);
		return
		[
			.. trusted
				.Where(p => Path.GetDirectoryName(p) == runtime || HostAssemblies.Contains(Path.GetFileNameWithoutExtension(p)))
				.Select(p => MetadataReference.CreateFromFile(p)),
		];
	}

	internal static string Repository()
	{
		for (var folder = AppContext.BaseDirectory; folder is not null; folder = Path.GetDirectoryName(folder))
		{
			if (File.Exists(Path.Combine(folder, "SplashTheMusical.slnx")))
			{
				return folder;
			}
		}

		throw new InvalidOperationException("SplashTheMusical.slnx not found above " + AppContext.BaseDirectory);
	}
}
