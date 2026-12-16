using System.Text;
using SplashTheMusical.Animations;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Sankey;

/// <summary>
/// The sankey diagram of <c>packages/mermaid/src/diagrams/sankey</c>: the detector <c>/^\s*sankey(-beta)?/</c> of
/// <c>sankeyDetector.ts</c>, the parser of <see cref="SankeyParser"/> and the writer of <see cref="SankeyWriter"/>, the
/// layout of <see cref="SankeyLayoutStep"/> and the renderer of <see cref="SankeyRenderer"/>, which port
/// <c>sankeyRenderer.ts</c>.
/// </summary>
public sealed class SankeyModule : DiagramModule<SankeyDocument, SankeyLayout>, IDiagramStyles, IAnimatedModule, IAnimationOrder, IAnimatedRenderer
{
	/// <summary>The instance of <see cref="Mermaid.CoreModules"/>.</summary>
	internal static SankeyModule Instance { get; } = new();

	AnimationScope IAnimatedModule.AnimationScope(MermaidDocument document) => SankeyAnimation.Scope((SankeyDocument)document);

	AnimationOrder IAnimationOrder.NaturalOrder(MermaidDocument document, AnimationScope scope, string? from) =>
		AnimationOrder.Graph(scope, scope.Children, from);

	string IAnimationOrder.Auto(MermaidDocument document, AnimationScope scope) => "flow";

	/// <remarks>The biggest flows lit, with a sheen running along them.</remarks>
	PointPick? IAnimationOrder.Point(MermaidDocument document, AnimationScope scope) =>
		PointPick.Of(scope.Biggest);

	/// <remarks>A node has its rect's fill, and a flow its path, its width and its stroke, or its source's colour under a gradient.</remarks>
	AnimationTarget IAnimatedRenderer.Target(DiagramLayout layout, DiagramRenderContext context, AnimationElement element) =>
		SankeyAnimation.Target((SankeyLayout)layout, element);

	AttentionPlace? IAnimatedRenderer.Place(DiagramLayout layout, AnimationElement element) => SankeyAnimation.Place((SankeyLayout)layout, element);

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

	public override void Render(SankeyDocument document, SankeyLayout layout, SvgWriter svg, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		SankeyRenderer.Render(layout, svg, context.Animation, context.States, context.Messages);
	}
}
