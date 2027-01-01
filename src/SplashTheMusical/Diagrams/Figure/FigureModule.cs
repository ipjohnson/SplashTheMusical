using System.Text;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Figure;

/// <summary>
/// The module of the diagram type <c>figure</c>, STM's own type that <c>docs/figure.md</c> designs. It parses and writes
/// a figure with a main path. <see cref="FigureRouter"/> lays one out, and nothing draws the layout yet.
/// </summary>
internal sealed class FigureModule : DiagramModule<FigureDocument, DiagramLayout>
{
	/// <summary>The instance of <see cref="Mermaid.CoreModules"/>.</summary>
	internal static FigureModule Instance { get; } = new();

	public override string DiagramType => FigureDocument.Type;

	public override bool Detect(ReadOnlySpan<char> text) => FigureDocument.StartsWithType(text);

	protected override FigureDocument? AsDocument(MermaidDocument document) => document as FigureDocument;

	protected override DiagramLayout? AsLayout(DiagramLayout layout) => layout;

	public override FigureDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return FigureReader.Read(source, context);
	}

	public override void Write(FigureDocument document, StringBuilder output)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(output);
		new FigureWriter(document, output).Write();
	}

	/// <exception cref="DiagramNotDrawnException">Always.</exception>
	public override DiagramLayout Layout(FigureDocument document, DiagramRenderContext context) => throw new DiagramNotDrawnException(DiagramType);

	/// <exception cref="DiagramNotDrawnException">Always.</exception>
	public override void Render(FigureDocument document, DiagramLayout layout, SvgWriter svg, DiagramRenderContext context) =>
		throw new DiagramNotDrawnException(DiagramType);
}
