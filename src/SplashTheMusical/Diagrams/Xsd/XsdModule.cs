using System.Text;
using SplashTheMusical.Levels;
using SplashTheMusical.Schemas;

namespace SplashTheMusical.Diagrams.Xsd;

/// <summary>
/// The module of the diagram type <c>xsd</c>, STM's own: an XML Schema, drawn one level at a time. <see cref="XsdLevels"/>
/// maps the schema onto the levels, and <see cref="LevelModule{TDocument}"/> draws one.
/// </summary>
internal sealed class XsdModule : LevelModule<XsdDocument>
{
	/// <summary>The instance of <see cref="SchemaModules.Xsd"/>.</summary>
	internal static XsdModule Instance { get; } = new();

	public override string DiagramType => XsdDocument.Type;

	public override bool Detect(ReadOnlySpan<char> text) => KeywordLine.Starts(text, XsdDocument.Type);

	protected override XsdDocument? AsDocument(MermaidDocument document) => document as XsdDocument;

	public override XsdDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context) => XsdReader.Read(source, context);

	public override void Write(XsdDocument document, StringBuilder output)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(output);
		output.Append(XsdDocument.Type).Append('\n').Append(document.Text);
	}

	protected override LevelTree Tree(XsdDocument document, ResourceLimits limits, Checkpoint checkpoint) => XsdLevels.Build(document);
}
