using System.Text;
using SplashTheMusical.Animations;
using SplashTheMusical.Rendering;
using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Diagrams.Treemap;

/// <summary>
/// The treemap of <c>packages/mermaid/src/diagrams/treemap</c>: the detector <c>/^\s*treemap/</c> of
/// <c>detector.ts</c>, the parser of <see cref="TreemapParser"/> and the writer of <see cref="TreemapWriter"/>, the
/// layout of <see cref="TreemapLayoutStep"/> and the renderer of <see cref="TreemapRenderer"/>, which port
/// <c>renderer.ts</c>, and the styles of <see cref="TreemapStyles"/>. In a look that enhances the type,
/// <see cref="TreemapBarsLayoutStep"/> and <see cref="TreemapBarsRenderer"/> draw one with <c>%% @view bars</c>.
/// </summary>
public sealed class TreemapModule : DiagramModule<TreemapDocument, TreemapLayout>
{
	/// <summary>The instance of <see cref="Mermaid.CoreModules"/>.</summary>
	internal static TreemapModule Instance { get; } = new();

	internal override bool Animated => true;

	internal override AnimationScope AnimationScope(MermaidDocument document) => TreemapAnimation.Scope((TreemapDocument)document);

	internal override AnimationOrder NaturalOrder(MermaidDocument document, AnimationScope scope, string? from) => TreemapAnimation.Order((TreemapDocument)document, scope);

	internal override string Auto(MermaidDocument document, AnimationScope scope) => "point";

	/// <remarks>The biggest tiles, ringed and breathing.</remarks>
	internal override PointPick? Point(MermaidDocument document, AnimationScope scope) =>
		PointPick.Of(scope.Biggest);

	/// <remarks>
	/// A tile has its colour scale's fill and stroke, and a section its own fill and its peer scale's stroke. Each has its bar's
	/// with <c>%% @view bars</c>.
	/// </remarks>
	internal override AnimationTarget Target(DiagramLayout layout, DiagramRenderContext context, AnimationElement element) =>
		TreemapAnimation.Target((TreemapLayout)layout, element);

	internal override AttentionPlace? Place(DiagramLayout layout, AnimationElement element) => TreemapAnimation.Place((TreemapLayout)layout, element);

	internal override IReadOnlyList<ShapeBounds> Texts(DiagramLayout layout, DiagramRenderContext context) =>
		((TreemapLayout)layout).Bars is { } bars ? bars.TextBoxes() : [];

	internal override ShapeBounds StatesBox(DiagramLayout layout, AnimationStates states, Func<string, double> pillWidth) =>
		((TreemapLayout)layout).Bars is { } bars ? TreemapAnimation.StatesBox(bars, states, pillWidth) : ShapeBounds.None;

	internal override IReadOnlyList<CssRule> StyleRules(Config.MermaidConfig config) => TreemapStyles.Rules(config);

	public override string DiagramType => "treemap";

	public override bool Detect(ReadOnlySpan<char> text) => text.StartsWith("treemap", StringComparison.Ordinal);

	protected override TreemapDocument? AsDocument(MermaidDocument document) => document as TreemapDocument;

	protected override TreemapLayout? AsLayout(DiagramLayout layout) => layout as TreemapLayout;

	public override TreemapDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return TreemapParser.Parse(source, context);
	}

	public override void Write(TreemapDocument document, StringBuilder output) => TreemapWriter.Write(document, output);

	internal override bool DrawsFrame(MermaidDocument document, DiagramRenderContext context) =>
		context.Look.Enhances(DiagramType) && TreemapAnnotations.AsksForBars((TreemapDocument)document);

	public override TreemapLayout Layout(TreemapDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(context);
		var layout = DrawsFrame(document, context)
			? TreemapBarsLayoutStep.Run(document, context)
			: TreemapLayoutStep.Run(document, context);
		layout.Document = document;
		return layout;
	}

	public override void Render(TreemapDocument document, TreemapLayout layout, SvgWriter svg, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(layout);
		ArgumentNullException.ThrowIfNull(context);
		if (layout.Bars is { } bars)
		{
			TreemapBarsRenderer.Render(bars, svg, Mermaid.FontFamily(context.Config), context.TextMeasurer, context.Checkpoint, new AnimationPlayers(context.Animation, context.States, context.Messages, context.Scaled, svg.RecordsLayers));
			return;
		}

		TreemapRenderer.Render(layout, svg, context.SvgId, context.Animation, context.States);
	}
}
