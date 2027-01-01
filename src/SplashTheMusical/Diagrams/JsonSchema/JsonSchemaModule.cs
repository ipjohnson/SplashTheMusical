using System.Text;
using SplashTheMusical.Levels;
using SplashTheMusical.Schemas;

namespace SplashTheMusical.Diagrams.JsonSchema;

/// <summary>
/// The module of the diagram type <c>jsonschema</c>, STM's own: a JSON Schema, drawn one level at a time.
/// <see cref="JsonSchemaLevels"/> maps the schema onto the levels, and <see cref="LevelModule{TDocument}"/> draws one.
/// </summary>
internal sealed class JsonSchemaModule : LevelModule<JsonSchemaDocument>
{
	/// <summary>The instance of <see cref="Mermaid.CoreModules"/>.</summary>
	internal static JsonSchemaModule Instance { get; } = new();

	public override string DiagramType => JsonSchemaDocument.Type;

	public override bool Detect(ReadOnlySpan<char> text) =>
		JsonSchemaDocument.StartsWithType(text) || JsonSchemaDetector.IsSchema(text, allowMarker: false);

	protected override JsonSchemaDocument? AsDocument(MermaidDocument document) => document as JsonSchemaDocument;

	public override JsonSchemaDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context) => JsonSchemaReader.Read(source, context);

	/// <summary>
	/// Writes the keyword line where the source had it, then the schema as it is. A schema known by its content that
	/// starts with the YAML document marker gets the front matter <c>{}</c> before it when the preamble wrote none, so the
	/// marker is not read as the start of front matter.
	/// </summary>
	public override void Write(JsonSchemaDocument document, StringBuilder output)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(output);
		if (document.HasKeyword)
		{
			output.Append(JsonSchemaDocument.Type).Append('\n');
		}
		else if (JsonSchemaDetector.StartsWithMarker(document.Text) && !DocumentKey.HasFrontMatter(output.ToString()))
		{
			output.Insert(0, "---\n{}\n---\n");
		}

		output.Append(document.Text);
	}

	protected override LevelTree Tree(JsonSchemaDocument document, ResourceLimits limits, Checkpoint checkpoint) => JsonSchemaLevels.Build(document.Schema);

	protected override LevelTree Tree(JsonSchemaDocument document, LevelFrame frame, bool outline, ResourceLimits limits, Checkpoint checkpoint) => JsonSchemaLevels.Build(document.Schema, frame);
}
