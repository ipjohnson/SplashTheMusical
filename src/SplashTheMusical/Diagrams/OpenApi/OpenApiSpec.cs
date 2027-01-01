using SplashTheMusical.Levels;
using SplashTheMusical.Schemas;

namespace SplashTheMusical.Diagrams.OpenApi;

/// <summary>
/// What a spec gives <see cref="SchemaLevels"/>: its named schemas are those of <c>components.schemas</c>, and the switch
/// of a schema's level also has the fields of a request, which leaves out readOnly ones, and the fields of a response,
/// which leaves out writeOnly ones. The reader has checked every <c>$ref</c>, so each one resolves.
/// </summary>
internal sealed class OpenApiSpec
{
	private const string SchemasPlace = "#/components/schemas";

	public OpenApiSpec(MermaidValue root)
	{
		References = new SchemaReferences(root);
		Names = new SchemaNames(References, [SchemasPlace]);
		Schemas = new SchemaLevels(References, Names, Filters());
	}

	public SchemaReferences References { get; }

	public SchemaNames Names { get; }

	public SchemaLevels Schemas { get; }

	private static SchemaFilter[] Filters() =>
	[
		SchemaFilter.Required(),
		SchemaFilter.All(),
		new SchemaFilter("request", without: LevelRowFlags.ReadOnly),
		new SchemaFilter("response", without: LevelRowFlags.WriteOnly),
	];
}
