namespace SplashTheMusical.Schemas;

/// <summary>
/// A JSON Schema as <see cref="SchemaResolver"/> gives it, apart from any drawing: its tree, where each <c>$ref</c> is a
/// JSON pointer from the root that resolves or else leaves the document, and the names of its schemas.
/// </summary>
/// <remarks>
/// A schema has one of two forms where the drafts differ, <c>$ref</c> with no keyword beside it that describes fields,
/// or no <c>$ref</c>. The other differences stay as they are written, and <see cref="SchemaKeywords"/> reads them.
/// </remarks>
internal sealed class ResolvedSchema
{
	/// <summary>The name of a root schema with no title and no <c>$id</c>.</summary>
	public const string Untitled = "root";

	/// <summary>The keywords at the root that hold named schemas: <c>$defs</c>, and <c>definitions</c> before draft 2019-09.</summary>
	public static readonly string[] Places = BuildPlaces();

	private static string[] BuildPlaces() => ["$defs", "definitions"];

	public required MermaidValue Root { get; init; }

	public required SchemaDraft Draft { get; init; }

	public required SchemaReferences References { get; init; }

	/// <summary>
	/// The names of the schemas under <see cref="Places"/>, of the root and of each other schema that a <c>$ref</c>
	/// refers to.
	/// </summary>
	public required SchemaNames Names { get; init; }

	/// <summary>The root's <c>title</c>, or the file its <c>$id</c> names, or the schema it refers to, or <see cref="Untitled"/>.</summary>
	public required string Title { get; init; }

	/// <summary>The name <see cref="Names"/> has for the root, which a <c>$ref</c> to it gives.</summary>
	public required string RootName { get; init; }
}
