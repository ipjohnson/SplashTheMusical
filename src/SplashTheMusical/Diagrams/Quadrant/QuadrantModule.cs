using System.Text;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Quadrant;

/// <summary>
/// The quadrant chart of <c>packages/mermaid/src/diagrams/quadrant-chart</c>: the detector <c>/^\s*quadrantChart/</c>
/// of <c>quadrantDetector.ts</c>, the parser of <see cref="QuadrantParser"/>, the writer of
/// <see cref="QuadrantWriter"/>, the layout of <see cref="QuadrantLayoutStep"/> and the renderer of
/// <see cref="QuadrantRenderer"/>. A quadrant chart has no styles of its own.
/// </summary>
public sealed class QuadrantModule : DiagramModule<QuadrantDocument, QuadrantLayout>, IStrictStylingModule
{
	MermaidDocument IStrictStylingModule.Strip(MermaidDocument document, StrictStyler styler) => QuadrantStrict.Strip((QuadrantDocument)document, styler);

	public override string DiagramType => "quadrantChart";

	public override bool Detect(ReadOnlySpan<char> text) => text.StartsWith("quadrantChart", StringComparison.Ordinal);

	public override QuadrantDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return QuadrantParser.Parse(source, context);
	}

	public override void Write(QuadrantDocument document, StringBuilder output) => QuadrantWriter.Write(document, output);

	public override QuadrantLayout Layout(QuadrantDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return QuadrantLayoutStep.Run(document, context.Config);
	}

	public override void Render(QuadrantDocument document, QuadrantLayout layout, SvgWriter svg, DiagramRenderContext context) =>
		QuadrantRenderer.Render(layout, svg);
}
