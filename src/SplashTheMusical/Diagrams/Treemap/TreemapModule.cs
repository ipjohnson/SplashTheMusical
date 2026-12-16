using System.Text;
using SplashTheMusical.Animations;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Treemap;

/// <summary>
/// The treemap of <c>packages/mermaid/src/diagrams/treemap</c>: the detector <c>/^\s*treemap/</c> of
/// <c>detector.ts</c>, the parser of <see cref="TreemapParser"/> and the writer of <see cref="TreemapWriter"/>, the
/// layout of <see cref="TreemapLayoutStep"/> and the renderer of <see cref="TreemapRenderer"/>, which port
/// <c>renderer.ts</c>, and the styles of <see cref="TreemapStyles"/>.
/// </summary>
public sealed class TreemapModule : DiagramModule<TreemapDocument, TreemapLayout>, IDiagramStyles, IAnimatedModule, IAnimationOrder, IAnimatedRenderer
{
	/// <summary>The instance of <see cref="Mermaid.CoreModules"/>.</summary>
	internal static TreemapModule Instance { get; } = new();

	AnimationScope IAnimatedModule.AnimationScope(MermaidDocument document) => TreemapAnimation.Scope((TreemapDocument)document);

	AnimationOrder IAnimationOrder.NaturalOrder(MermaidDocument document, AnimationScope scope, string? from) => TreemapAnimation.Order((TreemapDocument)document, scope);

	string IAnimationOrder.Auto(MermaidDocument document, AnimationScope scope) => "point";

	/// <remarks>The biggest tiles, ringed and breathing.</remarks>
	PointPick? IAnimationOrder.Point(MermaidDocument document, AnimationScope scope) =>
		PointPick.Of(scope.Biggest);

	/// <remarks>A tile has its colour scale's fill and stroke, and a section its own fill and its peer scale's stroke.</remarks>
	AnimationTarget IAnimatedRenderer.Target(DiagramLayout layout, DiagramRenderContext context, AnimationElement element) =>
		TreemapAnimation.Target((TreemapLayout)layout, element);

	AttentionPlace? IAnimatedRenderer.Place(DiagramLayout layout, AnimationElement element) => TreemapAnimation.Place((TreemapLayout)layout, element);

	IReadOnlyList<CssRule> IDiagramStyles.StyleRules(Config.MermaidConfig config) => TreemapStyles.Rules(config);

	public override string DiagramType => "treemap";

	public override bool Detect(ReadOnlySpan<char> text) => text.StartsWith("treemap", StringComparison.Ordinal);

	public override TreemapDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return TreemapParser.Parse(source, context);
	}

	public override void Write(TreemapDocument document, StringBuilder output) => TreemapWriter.Write(document, output);

	public override TreemapLayout Layout(TreemapDocument document, DiagramRenderContext context)
	{
		var layout = TreemapLayoutStep.Run(document, context);
		layout.Document = document;
		return layout;
	}

	public override void Render(TreemapDocument document, TreemapLayout layout, SvgWriter svg, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		TreemapRenderer.Render(layout, svg, context.SvgId, context.Animation, context.States);
	}
}
