using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.AsyncApi;
using SplashTheMusical.Diagrams.JsonSchema;
using SplashTheMusical.Diagrams.OpenApi;
using SplashTheMusical.Schemas;

namespace SplashTheMusical.Commands;

/// <summary>
/// The keyword line <c>stm</c> gives a file's text by the file's ending, so the file is read as the diagram type of that
/// keyword. A file whose first line is one of the keywords already is read as it is, and so is an OpenAPI spec, an
/// AsyncAPI document or a JSON Schema, which <see cref="DocumentKey"/> and <see cref="JsonSchemaDetector"/> know by their
/// content.
/// </summary>
internal static class FileKeywords
{
	/// <summary>
	/// Each file ending with the keyword of the type a file of it is read as. The first that a path has is taken. An
	/// ending of a JSON Schema is taken only for a text with no <c>$schema</c> at its top, because a tool's config may
	/// have that ending and name the tool's schema. <c>.schema.yml</c> is not one, because Drupal's modules describe their config in files of that ending, which are no
	/// JSON Schemas.
	/// </summary>
	private static readonly (string Ending, string Keyword)[] Table = BuildTable();

	private static (string Ending, string Keyword)[] BuildTable() =>
	[
		(".schema.json", JsonSchemaDocument.Type),
		(".schema.yaml", JsonSchemaDocument.Type),
		(".json", "json"),
		(".yaml", "yaml"),
		(".yml", "yaml"),
		(".toml", "toml"),
		(".avsc", AddedTypes.Avro),
		(".graphql", AddedTypes.GraphQL),
		(".graphqls", AddedTypes.GraphQL),
		(".gql", AddedTypes.GraphQL),
		(".proto", AddedTypes.Protobuf),
		(".sql", AddedTypes.Sql),
		(".xsd", AddedTypes.Xsd),
		(".wsdl", AddedTypes.Wsdl),
	];

	/// <summary>
	/// The keyword line <paramref name="text"/>, the text of the file at <paramref name="path"/>, is read with, such as
	/// <c>"toml\n"</c>, or <c>null</c> when it is read as it is.
	/// </summary>
	public static string? KeywordLine(string path, string text)
	{
		var keyword = KeywordOf(path, DocumentKey.ValueOf(text, JsonSchemaDetector.Key, allowMarker: true) >= 0);
		if (keyword is null || StartsWithKeyword(text)
			|| DocumentKey.IsFirst(text, OpenApiDocument.Type, allowMarker: false)
			|| DocumentKey.IsFirst(text, AsyncApiDocument.Type, allowMarker: false)
			|| JsonSchemaDetector.IsSchema(text, allowMarker: false))
		{
			return null;
		}

		// The keyword line stands before the marker --- of a YAML file, so the marker starts no front matter.
		return (JsonSchemaDetector.StartsWithMarker(text) ? JsonSchemaDocument.Type : keyword) + "\n";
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

	private static string? KeywordOf(string path, bool namesSchema)
	{
		foreach (var (ending, keyword) in Table)
		{
			if (path.EndsWith(ending, StringComparison.OrdinalIgnoreCase) && !(namesSchema && keyword == JsonSchemaDocument.Type))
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
