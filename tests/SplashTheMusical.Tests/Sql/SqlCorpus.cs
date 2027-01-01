using SplashTheMusical.Benchmarks;
using SplashTheMusical.Diagrams.Er;
using SplashTheMusical.Diagrams.Sql;

namespace SplashTheMusical.Tests.Sql;

/// <summary>The cases of <c>corpus/sql</c>, and the entities and the lines of a file.</summary>
internal static class SqlCorpus
{
	/// <summary>A host that adds the type.</summary>
	public static readonly Mermaid Stm = new(new MermaidOptions { Limits = ResourceLimits.Default with { RenderDeadline = null } }, [SchemaModules.Sql]);

	public static IEnumerable<string> Cases() =>
		Directory.EnumerateFiles(Repository.Resolve("corpus/sql"))
			.Where(f => !f.EndsWith(".md", StringComparison.Ordinal))
			.Select(Path.GetFileName)
			.OfType<string>()
			.Order(StringComparer.Ordinal);

	public static string File(string name) => System.IO.File.ReadAllText(Path.Combine(Repository.Resolve("corpus/sql"), name)).ReplaceLineEndings("\n");

	/// <summary>The case as a source: a <c>.sql</c> file after the keyword line, and any other as it is.</summary>
	public static string Source(string name) => name.EndsWith(".sql", StringComparison.Ordinal) ? "sql\n" + File(name) : File(name);

	/// <summary>The ER diagram of <paramref name="text"/>, a file that reads without a problem.</summary>
	public static ErDocument Entities(string text)
	{
		Stm.TryParse("sql\n" + text, out var document, out var diagnostics);
		diagnostics.Should().BeEmpty($"{string.Join('\n', diagnostics)}");
		return NotNull(document as SqlDocument).Entities;
	}

	/// <summary>Each entity with its rows, as <c>name: type name keys - comment</c>.</summary>
	public static List<string> Rows(ErDocument document)
	{
		var rows = new List<string>();
		foreach (var entity in document.Statements.OfType<ErEntity>())
		{
			rows.Add(entity.Alias is null ? entity.Name : $"{entity.Name} as {entity.Alias}");
			rows.AddRange((entity.Attributes ?? []).Select(a =>
				$"  {a.Type} {a.Name}{(a.Keys.Count > 0 ? " " + string.Join(',', a.Keys) : "")}{(a.Comment is null ? "" : " - " + a.Comment)}"));
		}

		return rows;
	}

	/// <summary>Each line as Mermaid writes it, from the table that is referenced, such as <c>a ||--o{ b : a_id</c>.</summary>
	public static List<string> Lines(ErDocument document) =>
		[.. document.Statements.OfType<ErRelationship>().Select(r =>
			$"{r.EntityA} {(r.CardinalityA == ErCardinality.OnlyOne ? "||" : r.CardinalityA == ErCardinality.ZeroOrOne ? "|o" : "??")}{(r.Identifying ? "--" : "..")}"
				+ $"{(r.CardinalityB == ErCardinality.ZeroOrMore ? "o{" : r.CardinalityB == ErCardinality.ZeroOrOne ? "o|" : "??")} {r.EntityB} : {r.Role}")];
}
