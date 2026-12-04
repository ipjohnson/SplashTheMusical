using System.Text;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Treemap;

/// <summary>
/// The treemap of <c>packages/mermaid/src/diagrams/treemap</c>: the detector <c>/^\s*treemap/</c> of
/// <c>detector.ts</c>, the parser of <see cref="TreemapParser"/> and the writer of <see cref="TreemapWriter"/>, the
/// layout of <see cref="TreemapLayoutStep"/> and the renderer of <see cref="TreemapRenderer"/>, which port
/// <c>renderer.ts</c>, and the styles of <see cref="TreemapStyles"/>.
/// </summary>
public sealed class TreemapModule : DiagramModule<TreemapDocument, TreemapLayout>, IDiagramStyles
{
	IReadOnlyList<CssRule> IDiagramStyles.StyleRules(Config.MermaidConfig config) => TreemapStyles.Rules(config);

	public override string DiagramType => "treemap";

	public override bool Detect(ReadOnlySpan<char> text) => text.StartsWith("treemap", StringComparison.Ordinal);

	public override TreemapDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return TreemapParser.Parse(source, context);
	}

	public override void Write(TreemapDocument document, StringBuilder output) => TreemapWriter.Write(document, output);

	public override TreemapLayout Layout(TreemapDocument document, DiagramRenderContext context) => TreemapLayoutStep.Run(document, context);

	public override void Render(TreemapDocument document, TreemapLayout layout, SvgWriter svg, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		TreemapRenderer.Render(layout, svg, context.SvgId);
	}
}
