namespace SplashTheMusical.Schemas;

/// <summary>Reads the values of a document that holds schemas, where a value of the wrong kind is taken as missing.</summary>
internal static class SchemaValues
{
	/// <summary>The value of <paramref name="key"/> in <paramref name="mapping"/>, or <c>null</c> when it is not a mapping or has no such key.</summary>
	public static MermaidValue? Get(MermaidValue? mapping, string key) =>
		mapping is { Kind: MermaidValueKind.Mapping } ? mapping[key] : null;

	/// <summary>The text of a string, number or boolean, or <c>null</c>.</summary>
	public static string? Text(MermaidValue? value) => value is null ? null : value.Kind switch
	{
		MermaidValueKind.String => value.String,
		MermaidValueKind.Number => JsNumber.ToString(value.Number),
		MermaidValueKind.Boolean => value.Boolean ? "true" : "false",
		_ => null,
	};

	/// <summary>The first line of a text, trimmed, or <c>null</c> when it has none.</summary>
	public static string? FirstLine(MermaidValue? value) => LineOf(Text(value));

	/// <inheritdoc cref="FirstLine"/>
	public static string? LineOf(string? text)
	{
		if (text is null)
		{
			return null;
		}

		var span = text.AsSpan().Trim();
		var end = span.IndexOfAny('\r', '\n');
		var line = (end < 0 ? span : span[..end]).TrimEnd();
		return line.IsEmpty ? null : line.ToString();
	}
}
