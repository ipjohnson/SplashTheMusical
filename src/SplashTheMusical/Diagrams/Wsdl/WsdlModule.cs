using System.Text;
using SplashTheMusical.Levels;
using SplashTheMusical.Schemas;

namespace SplashTheMusical.Diagrams.Wsdl;

/// <summary>
/// The module of the diagram type <c>wsdl</c>, STM's own: a WSDL 1.1 document, drawn one level at a time.
/// <see cref="WsdlLevels"/> maps the document onto the levels, and <see cref="LevelModule{TDocument}"/> draws one.
/// </summary>
internal sealed class WsdlModule : LevelModule<WsdlDocument>
{
	/// <summary>The instance of <see cref="SchemaModules.Wsdl"/>.</summary>
	internal static WsdlModule Instance { get; } = new();

	public override string DiagramType => WsdlDocument.Type;

	public override bool Detect(ReadOnlySpan<char> text) => KeywordLine.Starts(text, WsdlDocument.Type);

	protected override WsdlDocument? AsDocument(MermaidDocument document) => document as WsdlDocument;

	public override WsdlDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context) => WsdlReader.Read(source, context);

	public override void Write(WsdlDocument document, StringBuilder output)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(output);
		output.Append(WsdlDocument.Type).Append('\n').Append(document.Text);
	}

	protected override LevelTree Tree(WsdlDocument document, ResourceLimits limits, Checkpoint checkpoint) => WsdlLevels.Build(document);
}
