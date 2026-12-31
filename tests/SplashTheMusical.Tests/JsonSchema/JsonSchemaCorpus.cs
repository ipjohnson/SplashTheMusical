using SplashTheMusical.Benchmarks;
using SplashTheMusical.Diagrams.JsonSchema;
using SplashTheMusical.Levels;

namespace SplashTheMusical.Tests.JsonSchema;

/// <summary>The schemas of <c>corpus/jsonschema</c>, and the levels of a schema's source.</summary>
internal static class JsonSchemaCorpus
{
	public static IEnumerable<string> Cases() =>
		Directory.EnumerateFiles(Repository.Resolve("corpus/jsonschema"))
			.Where(f => !f.EndsWith(".md", StringComparison.Ordinal))
			.Select(Path.GetFileName)
			.OfType<string>()
			.Order(StringComparer.Ordinal);

	public static string Source(string name) => File.ReadAllText(Path.Combine(Repository.Resolve("corpus/jsonschema"), name)).ReplaceLineEndings("\n");

	/// <summary>The levels of <paramref name="source"/>, which reads with no error and with the warnings <paramref name="warnings"/>.</summary>
	public static LevelTree Tree(string source, params string[] warnings)
	{
		Mermaid.Default.TryParse(source, out var document, out var diagnostics);
		diagnostics.Select(d => d.ToString()).Should().Equal(warnings);
		return JsonSchemaLevels.Build(NotNull(document as JsonSchemaDocument).Schema);
	}

	/// <summary>The trail of the level that <paramref name="focus"/> names.</summary>
	public static LevelTrail Trail(LevelTree tree, string focus)
	{
		var trail = LevelTrail.TryResolve(tree, focus, out var why);
		why.Should().BeNull();
		return NotNull(trail);
	}
}
