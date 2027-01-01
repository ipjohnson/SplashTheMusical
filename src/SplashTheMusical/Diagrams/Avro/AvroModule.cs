using System.Text;
using SplashTheMusical.Levels;
using SplashTheMusical.Schemas;

namespace SplashTheMusical.Diagrams.Avro;

/// <summary>
/// The module of the diagram type <c>avro</c>, STM's own: an Avro schema, drawn one level at a time.
/// <see cref="AvroLevels"/> maps the schema onto the levels, and <see cref="LevelModule{TDocument}"/> draws one.
/// </summary>
internal sealed class AvroModule : LevelModule<AvroDocument>
{
	/// <summary>The instance of <see cref="SchemaModules.Avro"/>.</summary>
	internal static AvroModule Instance { get; } = new();

	public override string DiagramType => AvroDocument.Type;

	public override bool Detect(ReadOnlySpan<char> text) => KeywordLine.Starts(text, AvroDocument.Type);

	protected override AvroDocument? AsDocument(MermaidDocument document) => document as AvroDocument;

	public override AvroDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context) => AvroReader.Read(source, context);

	public override void Write(AvroDocument document, StringBuilder output)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(output);
		output.Append(AvroDocument.Type).Append('\n').Append(document.Text);
	}

	protected override LevelTree Tree(AvroDocument document, ResourceLimits limits, Checkpoint checkpoint) => AvroLevels.Build(document);
}
