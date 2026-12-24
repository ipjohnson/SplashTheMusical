namespace SplashTheMusical.Diagrams.Data;

/// <summary>The format of a <see cref="DataDocument"/>, which its keyword line names.</summary>
internal enum DataFormat
{
	Json,
	Yaml,
	Toml,
}

/// <summary>
/// A data document: a keyword line <c>json</c>, <c>yaml</c> or <c>toml</c>, then a document of that format, which STM
/// draws one level at a time. A map's rows are its keys, a list's rows are its items, and a row that holds a map or a
/// list drills into it. docs/data-documents.md describes it.
/// </summary>
internal sealed class DataDocument : MermaidDocument
{
	public override string DiagramType => "data";

	public DataFormat Format { get; init; }

	/// <summary>
	/// The document after the keyword line, each line ending in LF. The writer writes it back as it is, so its comments
	/// and its layout stay.
	/// </summary>
	public string Text { get; init; } = "";

	/// <summary>The tree the reader read from <see cref="Text"/>, or <c>null</c> for a document a host built.</summary>
	internal DataTree? Tree { get; init; }

	/// <summary>The keyword of <paramref name="format"/>, such as <c>toml</c>.</summary>
	public static string Keyword(DataFormat format) => format switch
	{
		DataFormat.Json => "json",
		DataFormat.Yaml => "yaml",
		_ => "toml",
	};
}
