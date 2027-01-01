using SplashTheMusical.Benchmarks;
using SplashTheMusical.Diagrams.Protobuf;
using SplashTheMusical.Levels;
using SplashTheMusical.Tests.Levels;

namespace SplashTheMusical.Tests.Protobuf;

/// <summary>The cases of <c>corpus/protobuf</c>, and the levels of a file's source.</summary>
internal static class ProtobufCorpus
{
	/// <summary>A host that adds the type.</summary>
	public static readonly Mermaid Stm = new(new MermaidOptions { Limits = ResourceLimits.Default with { RenderDeadline = null } }, [SchemaModules.Protobuf]);

	public static IEnumerable<string> Cases() =>
		Directory.EnumerateFiles(Repository.Resolve("corpus/protobuf"))
			.Where(f => !f.EndsWith(".md", StringComparison.Ordinal))
			.Select(Path.GetFileName)
			.OfType<string>()
			.Order(StringComparer.Ordinal);

	public static string File(string name) => System.IO.File.ReadAllText(Path.Combine(Repository.Resolve("corpus/protobuf"), name)).ReplaceLineEndings("\n");

	/// <summary>The case as a source: a <c>.proto</c> file after the keyword line, and any other as it is.</summary>
	public static string Source(string name) => name.EndsWith(".proto", StringComparison.Ordinal) ? "protobuf\n" + File(name) : File(name);

	/// <summary>The levels of <paramref name="source"/>, which reads with the problems <paramref name="warnings"/> alone.</summary>
	public static LevelTree Tree(string source, params string[] warnings)
	{
		Stm.TryParse(source, out var document, out var diagnostics);
		diagnostics.Select(d => d.ToString()).Should().Equal(warnings);
		return ProtobufLevels.Build(NotNull(document as ProtobufDocument));
	}

	public static LevelTrail Trail(LevelTree tree, string focus)
	{
		var trail = LevelTrail.TryResolve(tree, focus, out var why);
		why.Should().BeNull();
		return NotNull(trail);
	}

	public static List<string> Rows(LevelTree tree, string focus) => LevelRowText.Describe(Trail(tree, focus).Level.Rows);
}
