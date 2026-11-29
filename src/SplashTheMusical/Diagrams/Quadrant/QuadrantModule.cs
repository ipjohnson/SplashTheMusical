using System.Text;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Quadrant;

/// <summary>
/// The quadrant chart of <c>packages/mermaid/src/diagrams/quadrant-chart</c>: the detector <c>/^\s*quadrantChart/</c>
/// of <c>quadrantDetector.ts</c>, the parser of <see cref="QuadrantParser"/> and the writer of
/// <see cref="QuadrantWriter"/>. It lays out and draws nothing yet.
/// </summary>
public sealed class QuadrantModule : DiagramModule<QuadrantDocument, QuadrantLayout>
{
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
		ArgumentNullException.ThrowIfNull(document);
		return new QuadrantLayout();
	}

	public override void Render(QuadrantDocument document, QuadrantLayout layout, SvgWriter svg, DiagramRenderContext context) { }
}

/// <summary>The layout of a quadrant chart. It has no parts yet.</summary>
public sealed class QuadrantLayout() : DiagramLayout(0, 0);
