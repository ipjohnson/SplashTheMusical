using System.Text;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Sankey;

/// <summary>
/// The sankey diagram of <c>packages/mermaid/src/diagrams/sankey</c>: the detector <c>/^\s*sankey(-beta)?/</c> of
/// <c>sankeyDetector.ts</c>, the parser of <see cref="SankeyParser"/> and the writer of <see cref="SankeyWriter"/>, the
/// layout of <see cref="SankeyLayoutStep"/> and the renderer of <see cref="SankeyRenderer"/>, which port
/// <c>sankeyRenderer.ts</c>.
/// </summary>
public sealed class SankeyModule : DiagramModule<SankeyDocument, SankeyLayout>, IDiagramStyles
{
	IReadOnlyList<CssRule> IDiagramStyles.StyleRules(Config.MermaidConfig config) => SankeyStyles.Rules(config);

	public override string DiagramType => "sankey";

	public override bool Detect(ReadOnlySpan<char> text) => text.StartsWith("sankey", StringComparison.Ordinal);

	public override SankeyDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return SankeyParser.Parse(source, context);
	}

	public override void Write(SankeyDocument document, StringBuilder output) => SankeyWriter.Write(document, output);

	/// <summary>Fails where <c>sankeyRenderer.ts</c>'s <c>draw</c> fails: where d3-sankey throws, as on links that hold a cycle.</summary>
	public override SankeyLayout Layout(SankeyDocument document, DiagramRenderContext context) => SankeyLayoutStep.Run(document, context);

	public override void Render(SankeyDocument document, SankeyLayout layout, SvgWriter svg, DiagramRenderContext context) => SankeyRenderer.Render(layout, svg);
}
