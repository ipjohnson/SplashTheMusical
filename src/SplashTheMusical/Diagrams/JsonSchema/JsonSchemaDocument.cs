using SplashTheMusical.Schemas;

namespace SplashTheMusical.Diagrams.JsonSchema;

/// <summary>
/// A JSON Schema of draft 4, 6, 7, 2019-09 or 2020-12, in JSON or YAML, drawn one level at a time. The type is STM's own.
/// A schema draws unchanged when <see cref="JsonSchemaDetector"/> knows it by its <c>$schema</c>, and after the keyword
/// line <c>jsonschema</c> otherwise.
/// </summary>
internal sealed class JsonSchemaDocument : LevelDocument
{
	public const string Type = "jsonschema";

	public override string DiagramType => Type;

	/// <summary>The schema's text, after the keyword line where the source has one. The writer writes it back as it is.</summary>
	public required string Text { get; init; }

	/// <summary>Whether the source has the keyword line <c>jsonschema</c>, which the writer writes again.</summary>
	public required bool HasKeyword { get; init; }

	/// <summary>The schema as the reader read it.</summary>
	internal required ResolvedSchema Schema { get; init; }

	/// <summary>Whether <paramref name="text"/> starts with the keyword <c>jsonschema</c>, which ends at a space or the end.</summary>
	public static bool StartsWithType(ReadOnlySpan<char> text) =>
		text.StartsWith(Type, StringComparison.Ordinal) && (text.Length == Type.Length || char.IsWhiteSpace(text[Type.Length]));
}
