using SplashTheMusical.Diagrams.AsyncApi;
using SplashTheMusical.Diagrams.OpenApi;
using SplashTheMusical.Schemas;

namespace SplashTheMusical.Commands;

/// <summary>
/// The keyword line <c>stm</c> gives a file's text by the file's ending, so the file is read as the diagram type of that
/// keyword. A file whose first line is one of the keywords already is read as it is, and so is an OpenAPI spec or an
/// AsyncAPI document, which <see cref="DocumentKey"/> knows by its first key.
/// </summary>
internal static class FileKeywords
{
	/// <summary>Each file ending with the keyword of the type a file of it is read as.</summary>
	private static readonly (string Ending, string Keyword)[] Table = BuildTable();

	private static (string Ending, string Keyword)[] BuildTable() =>
	[
		(".json", "json"),
		(".yaml", "yaml"),
		(".yml", "yaml"),
		(".toml", "toml"),
	];

	/// <summary>
	/// The keyword line <paramref name="text"/>, the text of the file at <paramref name="path"/>, is read with, such as
	/// <c>"toml\n"</c>, or <c>null</c> when it is read as it is.
	/// </summary>
	public static string? KeywordLine(string path, string text)
	{
		var keyword = KeywordOf(path);
		return keyword is null || StartsWithKeyword(text)
			|| DocumentKey.IsFirst(text, OpenApiDocument.Type, allowMarker: false)
			|| DocumentKey.IsFirst(text, AsyncApiDocument.Type, allowMarker: false) ? null : keyword + "\n";
	}

	/// <summary>
	/// <paramref name="problem"/> at its place in the file, for a problem of a text that <see cref="KeywordLine"/> gave a
	/// line.
	/// </summary>
	public static MermaidDiagnostic InFile(MermaidDiagnostic problem) =>
		problem.Line > 1 && problem.File is null ? problem with { Line = problem.Line - 1 } : problem;

	/// <summary><paramref name="written"/>, the text of a document that <see cref="KeywordLine"/> gave a line, without that line.</summary>
	public static string WithoutKeywordLine(string written)
	{
		var end = written.IndexOf('\n', StringComparison.Ordinal);
		return end < 0 ? "" : written.Substring(end + 1);
	}

	private static string? KeywordOf(string path)
	{
		foreach (var (ending, keyword) in Table)
		{
			if (path.EndsWith(ending, StringComparison.OrdinalIgnoreCase))
			{
				return keyword;
			}
		}

		return null;
	}

	/// <summary>Whether the first line of <paramref name="text"/> that is not blank is a keyword of the table alone.</summary>
	private static bool StartsWithKeyword(string text)
	{
		var start = 0;
		while (start < text.Length && text[start] is ' ' or '\t' or '\r' or '\n')
		{
			start++;
		}

		var end = start;
		while (end < text.Length && text[end] is not ('\r' or '\n'))
		{
			end++;
		}

		var line = text.Substring(start, end - start).TrimEnd();
		foreach (var (_, keyword) in Table)
		{
			if (line == keyword)
			{
				return true;
			}
		}

		return false;
	}
}
