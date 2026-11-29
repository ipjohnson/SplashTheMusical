using System.Text;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Pie;

/// <summary>
/// The pie chart of <c>packages/mermaid/src/diagrams/pie</c>: the detector <c>/^\s*pie/</c> of <c>pieDetector.ts</c>,
/// the parser of <see cref="PieParser"/> and the writer of <see cref="PieWriter"/>. The layout and the renderer draw
/// nothing yet.
/// </summary>
public sealed class PieModule : DiagramModule<PieDocument, PieLayout>
{
	public override string DiagramType => "pie";

	public override bool Detect(ReadOnlySpan<char> text) => text.StartsWith("pie", StringComparison.Ordinal);

	public override PieDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return PieParser.Parse(source, context);
	}

	public override void Write(PieDocument document, StringBuilder output) => PieWriter.Write(document, output);

	public override PieLayout Layout(PieDocument document, DiagramRenderContext context) => new();

	public override void Render(PieDocument document, PieLayout layout, SvgWriter svg, DiagramRenderContext context) { }
}

/// <summary>The layout of a pie chart. It has no parts yet.</summary>
public sealed class PieLayout() : DiagramLayout(0, 0);
