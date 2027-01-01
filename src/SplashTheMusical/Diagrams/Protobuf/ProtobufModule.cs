using System.Text;
using SplashTheMusical.Levels;
using SplashTheMusical.Schemas;

namespace SplashTheMusical.Diagrams.Protobuf;

/// <summary>
/// The module of the diagram type <c>protobuf</c>, STM's own: a <c>.proto</c> file, drawn one level at a time.
/// <see cref="ProtobufLevels"/> maps the file onto the levels, and <see cref="LevelModule{TDocument}"/> draws one.
/// </summary>
internal sealed class ProtobufModule : LevelModule<ProtobufDocument>
{
	/// <summary>The instance of <see cref="SchemaModules.Protobuf"/>.</summary>
	internal static ProtobufModule Instance { get; } = new();

	public override string DiagramType => ProtobufDocument.Type;

	public override bool Detect(ReadOnlySpan<char> text) => KeywordLine.Starts(text, ProtobufDocument.Type);

	protected override ProtobufDocument? AsDocument(MermaidDocument document) => document as ProtobufDocument;

	public override ProtobufDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context) => ProtobufReader.Read(source, context);

	public override void Write(ProtobufDocument document, StringBuilder output)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(output);
		output.Append(ProtobufDocument.Type).Append('\n').Append(document.Text);
	}

	protected override LevelTree Tree(ProtobufDocument document, ResourceLimits limits, Checkpoint checkpoint) => ProtobufLevels.Build(document);
}
