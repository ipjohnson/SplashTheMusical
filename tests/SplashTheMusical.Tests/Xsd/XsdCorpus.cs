using SplashTheMusical.Benchmarks;
using SplashTheMusical.Diagrams.Xsd;
using SplashTheMusical.Levels;
using SplashTheMusical.Tests.Levels;

namespace SplashTheMusical.Tests.Xsd;

/// <summary>The cases of <c>corpus/xsd</c>, and the levels of a schema's source.</summary>
internal static class XsdCorpus
{
	/// <summary>A host that adds the type.</summary>
	public static readonly Mermaid Stm = new(new MermaidOptions { Limits = ResourceLimits.Default with { RenderDeadline = null } }, [SchemaModules.Xsd]);

	public static IEnumerable<string> Cases() =>
		Directory.EnumerateFiles(Repository.Resolve("corpus/xsd"))
			.Where(f => !f.EndsWith(".md", StringComparison.Ordinal))
			.Select(Path.GetFileName)
			.OfType<string>()
			.Order(StringComparer.Ordinal);

	public static string File(string name) => System.IO.File.ReadAllText(Path.Combine(Repository.Resolve("corpus/xsd"), name)).ReplaceLineEndings("\n");

	/// <summary>The case as a source: an <c>.xsd</c> file after the keyword line, and any other as it is.</summary>
	public static string Source(string name) => name.EndsWith(".xsd", StringComparison.Ordinal) ? "xsd\n" + File(name) : File(name);

	/// <summary>The levels of <paramref name="source"/>, which reads without an error.</summary>
	public static LevelTree Tree(string source)
	{
		Stm.TryParse(source, out var document, out var diagnostics);
		diagnostics.Where(d => d.Severity == DiagnosticSeverity.Error).Should().BeEmpty($"{string.Join('\n', diagnostics)}");
		return XsdLevels.Build(NotNull(document as XsdDocument));
	}

	public static LevelTrail Trail(LevelTree tree, string focus)
	{
		var trail = LevelTrail.TryResolve(tree, focus, out var why);
		why.Should().BeNull();
		return NotNull(trail);
	}

	public static List<string> Rows(LevelTree tree, string focus) => LevelRowText.Describe(Trail(tree, focus).Level.Rows);
}
