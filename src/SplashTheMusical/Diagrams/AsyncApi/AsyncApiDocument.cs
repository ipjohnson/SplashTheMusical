namespace SplashTheMusical.Diagrams.AsyncApi;

/// <summary>
/// An AsyncAPI 2.x or 3.x document, in YAML or JSON, drawn one level at a time. The type is STM's own, and a document draws
/// unchanged: <see cref="Schemas.DocumentKey"/> knows it by its first key, <c>asyncapi</c>, or by a JSON object with that
/// key.
/// </summary>
/// <remarks>
/// It keeps the source text, which the writer writes back as it is, and the model the reader made of it, which
/// <see cref="AsyncApiLevels"/> maps onto the levels.
/// </remarks>
internal sealed class AsyncApiDocument : LevelDocument
{
	public const string Type = "asyncapi";

	public override string DiagramType => Type;

	/// <summary>The document's text, from its first character after the front matter and directives to the end.</summary>
	public required string Text { get; init; }

	/// <summary>The value of the <c>asyncapi</c> key, such as <c>3.0.0</c>.</summary>
	public required string Version { get; init; }

	/// <summary>The <c>title</c> of the document's <c>info</c>, or <c>null</c>.</summary>
	public string? ApiTitle { get; init; }

	/// <summary>The <c>version</c> of the document's <c>info</c>, or <c>null</c>.</summary>
	public string? ApiVersion { get; init; }

	internal required AsyncApiModel Model { get; init; }
}
