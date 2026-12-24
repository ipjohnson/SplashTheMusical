using SplashTheMusical.Diagrams.OpenApi;

namespace SplashTheMusical.Commands;

/// <summary>
/// How <c>stm</c> reads a <c>.json</c>, <c>.yaml</c>, <c>.yml</c> or <c>.toml</c> file: as a data document of its
/// format, which the file's text gets a keyword line for, unless its first line is one already or the file is an
/// OpenAPI spec, which the <c>openapi</c> type's detector claims as it is.
/// </summary>
internal static class DataFiles
{
	/// <summary>
	/// The keyword line <paramref name="text"/>, the text of the file at <paramref name="path"/>, is read with, such as
	/// <c>"toml\n"</c>, or <c>null</c> when it is read as it is.
	/// </summary>
	public static string? KeywordLine(string path, string text)
	{
		var keyword = KeywordOf(path);
		return keyword is null || StartsWithKeyword(text) || OpenApiDetector.IsSpec(text, allowMarker: false) ? null : keyword + "\n";
	}

	/// <summary>
	/// <paramref name="problem"/> at its place in the file, for a problem of a text that <see cref="KeywordLine"/> gave a
	/// line.
	/// </summary>
	public static MermaidDiagnostic InFile(MermaidDiagnostic problem) =>
		problem.Line > 1 && problem.File is null ? problem with { Line = problem.Line - 1 } : problem;

	/// <summary><paramref name="written"/>, a data document's text, without its keyword line.</summary>
	public static string WithoutKeywordLine(string written)
	{
		var end = written.IndexOf('\n', StringComparison.Ordinal);
		return end < 0 ? "" : written.Substring(end + 1);
	}

	private static string? KeywordOf(string path)
	{
		if (path.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
		{
			return "json";
		}

		if (path.EndsWith(".yaml", StringComparison.OrdinalIgnoreCase) || path.EndsWith(".yml", StringComparison.OrdinalIgnoreCase))
		{
			return "yaml";
		}

		return path.EndsWith(".toml", StringComparison.OrdinalIgnoreCase) ? "toml" : null;
	}

	/// <summary>Whether the first line of <paramref name="text"/> that is not blank is <c>json</c>, <c>yaml</c> or <c>toml</c> alone.</summary>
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
		return line is "json" or "yaml" or "toml";
	}
}
