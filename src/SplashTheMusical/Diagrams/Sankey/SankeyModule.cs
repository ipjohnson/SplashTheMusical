using System.Text;
using SplashTheMusical.Animations;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Sankey;

/// <summary>
/// The sankey diagram of <c>packages/mermaid/src/diagrams/sankey</c>: the detector <c>/^\s*sankey(-beta)?/</c> of
/// <c>sankeyDetector.ts</c>, the parser of <see cref="SankeyParser"/> and the writer of <see cref="SankeyWriter"/>, the
/// layout of <see cref="SankeyLayoutStep"/> and the renderer of <see cref="SankeyRenderer"/>, which port
/// <c>sankeyRenderer.ts</c>. In a look that enhances the type, <see cref="SankeyEnhancedLayoutStep"/> and
/// <see cref="SankeyEnhancedRenderer"/> draw it.
/// </summary>
public sealed class SankeyModule : DiagramModule<SankeyDocument, SankeyLayout>
{
	/// <summary>The instance of <see cref="Mermaid.CoreModules"/>.</summary>
	internal static SankeyModule Instance { get; } = new();

	internal override bool Animated => true;

	internal override AnimationScope AnimationScope(MermaidDocument document) => SankeyAnimation.Scope((SankeyDocument)document);

	internal override AnimationOrder NaturalOrder(MermaidDocument document, AnimationScope scope, string? from) =>
		AnimationOrder.Graph(scope, scope.Children, from);

	internal override string Auto(MermaidDocument document, AnimationScope scope) => "flow";

	/// <remarks>The biggest flows lit, with a sheen running along them.</remarks>
	internal override PointPick? Point(MermaidDocument document, AnimationScope scope) =>
		PointPick.Of(scope.Biggest);

	/// <remarks>A node has its rect's fill, and a flow its path, its width and its stroke, or its source's colour under a gradient.</remarks>
	internal override AnimationTarget Target(DiagramLayout layout, DiagramRenderContext context, AnimationElement element) =>
		SankeyAnimation.Target((SankeyLayout)layout, element);

	internal override AttentionPlace? Place(DiagramLayout layout, AnimationElement element) => SankeyAnimation.Place((SankeyLayout)layout, element);

	internal override IReadOnlyList<CssRule> StyleRules(Config.MermaidConfig config) => SankeyStyles.Rules(config);

	public override string DiagramType => "sankey";

	public override bool Detect(ReadOnlySpan<char> text) => text.StartsWith("sankey", StringComparison.Ordinal);

	protected override SankeyDocument? AsDocument(MermaidDocument document) => document as SankeyDocument;

	protected override SankeyLayout? AsLayout(DiagramLayout layout) => layout as SankeyLayout;

	public override SankeyDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return SankeyParser.Parse(source, context);
	}

	public override void Write(SankeyDocument document, StringBuilder output) => SankeyWriter.Write(document, output);

	internal override bool DrawsFrame(DiagramRenderContext context) => context.Look.Enhances(DiagramType);

	/// <summary>Fails where <c>sankeyRenderer.ts</c>'s <c>draw</c> fails: where d3-sankey throws, as on links that hold a cycle.</summary>
	public override SankeyLayout Layout(SankeyDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return DrawsFrame(context) ? SankeyEnhancedLayoutStep.Run(document, context) : SankeyLayoutStep.Run(document, context);
	}

	public override void Render(SankeyDocument document, SankeyLayout layout, SvgWriter svg, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(layout);
		ArgumentNullException.ThrowIfNull(context);
		if (layout.Enhanced is { } enhanced)
		{
			SankeyEnhancedRenderer.Render(enhanced, svg, Mermaid.FontFamily(context.Config), context.TextMeasurer, context.Checkpoint);
			return;
		}

		SankeyRenderer.Render(layout, svg, context.Animation, context.States, context.Messages);
	}
}
