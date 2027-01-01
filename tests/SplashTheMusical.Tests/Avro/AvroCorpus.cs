using SplashTheMusical.Benchmarks;
using SplashTheMusical.Diagrams.Avro;
using SplashTheMusical.Levels;
using SplashTheMusical.Tests.Levels;

namespace SplashTheMusical.Tests.Avro;

/// <summary>The cases of <c>corpus/avro</c>, and the levels of a schema's source.</summary>
internal static class AvroCorpus
{
	/// <summary>A host that adds the type.</summary>
	public static readonly Mermaid Stm = new(new MermaidOptions { Limits = ResourceLimits.Default with { RenderDeadline = null } }, [SchemaModules.Avro]);

	public static IEnumerable<string> Cases() =>
		Directory.EnumerateFiles(Repository.Resolve("corpus/avro"))
			.Where(f => !f.EndsWith(".md", StringComparison.Ordinal))
			.Select(Path.GetFileName)
			.OfType<string>()
			.Order(StringComparer.Ordinal);

	public static string File(string name) => System.IO.File.ReadAllText(Path.Combine(Repository.Resolve("corpus/avro"), name)).ReplaceLineEndings("\n");

	/// <summary>The case as a source: an <c>.avsc</c> file after the keyword line, and any other as it is.</summary>
	public static string Source(string name) => name.EndsWith(".avsc", StringComparison.Ordinal) ? "avro\n" + File(name) : File(name);

	/// <summary>The levels of <paramref name="source"/>, which reads with the problems <paramref name="warnings"/> alone.</summary>
	public static LevelTree Tree(string source, params string[] warnings)
	{
		Stm.TryParse(source, out var document, out var diagnostics);
		diagnostics.Select(d => d.ToString()).Should().Equal(warnings);
		return AvroLevels.Build(NotNull(document as AvroDocument));
	}

	public static LevelTrail Trail(LevelTree tree, string focus)
	{
		var trail = LevelTrail.TryResolve(tree, focus, out var why);
		why.Should().BeNull();
		return NotNull(trail);
	}

	public static List<string> Rows(LevelTree tree, string focus) => LevelRowText.Describe(Trail(tree, focus).Level.Rows);
}
