using SplashTheMusical.Benchmarks;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Sql;

namespace SplashTheMusical.Tests.Sql;

/// <summary>Reads a source with <see cref="SqlReader"/>, and writes each table it gives as lines.</summary>
internal static class SqlText
{
	public static string Corpus(string name) =>
		"sql\n" + File.ReadAllText(Path.Combine(Repository.Resolve("corpus/sql"), name)).ReplaceLineEndings("\n");

	public static SqlDocument? Read(string source, out string[] problems, ResourceLimits? limits = null, CancellationToken cancellation = default)
	{
		var diagnostics = new List<MermaidDiagnostic>();
		var context = new DiagramParseContext(SqlDocument.Type, 0, limits ?? ResourceLimits.Default with { RenderDeadline = null }, diagnostics, cancellation);
		var document = SqlReader.Read(source, context);
		problems = [.. diagnostics.Select(d => d.ToString())];
		return document;
	}

	/// <summary>The tables of <paramref name="text"/> after the keyword line, which reads with the problems <paramref name="warnings"/> alone.</summary>
	public static IReadOnlyList<SqlTable> Tables(string text, params string[] warnings)
	{
		var document = Read("sql\n" + text, out var problems);
		problems.Should().Equal(warnings);
		return NotNull(document).Tables;
	}

	/// <summary>
	/// Each table with its place, and under it its columns, keys and foreign keys. A column that may be null has a <c>?</c>,
	/// a comment stands after a dash, and a foreign key whose table the file creates has <c>-></c> and not <c>-x</c>.
	/// </summary>
	public static List<string> Describe(IEnumerable<SqlTable> tables)
	{
		static string Comment(string? text) => text is null ? "" : " - " + text;
		var lines = new List<string>();
		foreach (var table in tables)
		{
			lines.Add($"{table.Line}:{table.Column} {table.Name}{Comment(table.Comment)}");
			lines.AddRange(table.Columns.Select(c => $"  {c.Line}:{c.Column} {c.Name}: {c.Type}{(c.IsNullable ? "?" : "")}{Comment(c.Comment)}"));
			lines.AddRange(table.Keys.Select(k => $"  {(k.IsPrimary ? "PK" : "UK")} {string.Join(", ", k.Columns)}"));
			lines.AddRange(table.ForeignKeys.Select(k =>
				$"  {k.Line}:{k.Column} FK {string.Join(", ", k.Columns)} {(k.Target is null ? "-x" : "->")} {k.Target?.Name ?? k.Table}({string.Join(", ", k.References)})"));
		}

		return lines;
	}
}
