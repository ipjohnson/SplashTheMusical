using System.Text;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Figure;

/// <summary>
/// The module of the diagram type <c>figure</c>, STM's own type that <c>docs/figure.md</c> designs. It parses and writes
/// a figure with a main path, with questions over their outcomes or with tracks on shared stages.
/// <see cref="FigureLayoutStep"/> lays a path or tracks out with the frame around it, and <see cref="FigureRenderer"/>
/// draws it, the same in every look. Questions are not drawn yet.
/// </summary>
internal sealed class FigureModule : DiagramModule<FigureDocument, FigureLayout>
{
	/// <summary>The instance of <see cref="Mermaid.CoreModules"/>.</summary>
	internal static FigureModule Instance { get; } = new();

	public override string DiagramType => FigureDocument.Type;

	public override bool Detect(ReadOnlySpan<char> text) => FigureDocument.StartsWithType(text);

	protected override FigureDocument? AsDocument(MermaidDocument document) => document as FigureDocument;

	protected override FigureLayout? AsLayout(DiagramLayout layout) => layout as FigureLayout;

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

	/// <exception cref="DiagramNotDrawnException">The figure has questions.</exception>
	public override FigureLayout Layout(FigureDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		return document.Questions is null
			? FigureLayoutStep.Run(document, context)
			: throw new DiagramNotDrawnException(DiagramType, "a figure with 'questions:'");
	}

	public override void Render(FigureDocument document, FigureLayout layout, SvgWriter svg, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		FigureRenderer.Render(layout, svg, Mermaid.FontFamily(context.Config), context.TextMeasurer, context.Checkpoint);
	}
}
