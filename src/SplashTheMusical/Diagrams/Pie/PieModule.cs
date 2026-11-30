using System.Text;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Pie;

/// <summary>
/// The pie chart of <c>packages/mermaid/src/diagrams/pie</c>: the detector <c>/^\s*pie/</c> of <c>pieDetector.ts</c>,
/// the parser of <see cref="PieParser"/> and the writer of <see cref="PieWriter"/>, the layout of
/// <see cref="PieLayoutStep"/> and the renderer of <see cref="PieRenderer"/>, which port <c>pieRenderer.ts</c>.
/// </summary>
public sealed class PieModule : DiagramModule<PieDocument, PieLayout>, IDiagramStyles
{
	IReadOnlyList<CssRule> IDiagramStyles.StyleRules(Config.MermaidConfig config) => PieStyles.Rules(config);

	public override string DiagramType => "pie";

	public override bool Detect(ReadOnlySpan<char> text) => text.StartsWith("pie", StringComparison.Ordinal);

	public override PieDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return PieParser.Parse(source, context);
	}

	public override void Write(PieDocument document, StringBuilder output) => PieWriter.Write(document, output);

	public override PieLayout Layout(PieDocument document, DiagramRenderContext context) => PieLayoutStep.Run(document, context);

	public override void Render(PieDocument document, PieLayout layout, SvgWriter svg, DiagramRenderContext context) => PieRenderer.Render(layout, svg);
}
