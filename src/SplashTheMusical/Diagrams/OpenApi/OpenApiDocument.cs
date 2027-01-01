namespace SplashTheMusical.Diagrams.OpenApi;

/// <summary>
/// An OpenAPI 3.0 or 3.1 spec, in YAML or JSON, drawn one level at a time. The type is STM's own, and a spec draws
/// unchanged: <see cref="Schemas.DocumentKey"/> knows it by its first key, <c>openapi</c>, or by a JSON object with that key.
/// </summary>
/// <remarks>
/// The document keeps the spec's text, which the writer writes back as it is, and the tree the reader made of it, which
/// the layout maps onto the levels of <see cref="Levels.LevelTree"/>.
/// </remarks>
internal sealed class OpenApiDocument : LevelDocument
{
	public const string Type = "openapi";

	public override string DiagramType => Type;

	/// <summary>The spec's text, from its first character after the front matter and directives to the end.</summary>
	public required string Spec { get; init; }

	public required OpenApiFormat Format { get; init; }

	/// <summary>The value of the spec's <c>openapi</c> key, such as <c>3.1.0</c>.</summary>
	public required string Version { get; init; }

	/// <summary>The <c>title</c> of the spec's <c>info</c>, or <c>null</c>.</summary>
	public string? ApiTitle { get; init; }

	/// <summary>The <c>version</c> of the spec's <c>info</c>, or <c>null</c>.</summary>
	public string? ApiVersion { get; init; }

	/// <summary>The spec as the reader read it, a mapping at its top.</summary>
	internal required MermaidValue Root { get; init; }
}

internal enum OpenApiFormat
{
	Yaml,
	Json,
}
