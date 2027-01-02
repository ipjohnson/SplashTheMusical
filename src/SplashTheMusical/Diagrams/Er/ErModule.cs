using System.Text;
using SplashTheMusical.Animations;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Er;

/// <summary>
/// The entity relationship diagram of <c>packages/mermaid/src/diagrams/er</c>: the detector <c>/^\s*erDiagram/</c> of
/// <c>erDetector.ts</c>, the parser of <see cref="ErParser"/> and the writer of <see cref="ErWriter"/>. <see cref="ErLayoutStep"/>
/// lays it out with the engine <see cref="GraphLayoutChoice"/> picks, as flowchart does, and
/// <see cref="Flowchart.FlowchartRenderer"/> draws it. In a look that enhances the type, <see cref="ErEnhancedLayoutStep"/>
/// and <see cref="ErEnhancedRenderer"/> draw it.
/// </summary>
public sealed class ErModule : DiagramModule<ErDocument, ErLayout>
{
	/// <summary>The instance of <see cref="Mermaid.CoreModules"/>.</summary>
	internal static ErModule Instance { get; } = new();

	internal override MermaidDocument Strip(MermaidDocument document, StrictStyler styler) => ErStrict.Strip((ErDocument)document, styler);

	internal override bool Animated => true;

	internal override AnimationScope AnimationScope(MermaidDocument document) => Animations.AnimationScope.Of(ErDb.From((ErDocument)document));

	/// <remarks>A subgraph comes with the first of its entities and subgraphs.</remarks>
	internal override AnimationOrder NaturalOrder(MermaidDocument document, AnimationScope scope, string? from)
	{
		var children = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal);
		foreach (var subgraph in ErDb.From((ErDocument)document).Subgraphs)
		{
			children.TryAdd(subgraph.Id, subgraph.Nodes);
		}

		return AnimationOrder.Graph(scope, children, from);
	}

	internal override string Auto(MermaidDocument document, AnimationScope scope) => "build";

	internal override AnimationTarget Target(DiagramLayout layout, DiagramRenderContext context, AnimationElement element)
	{
		var drawn = (ErLayout)layout;
		if (drawn.Enhanced is { } enhanced)
		{
			return ErAnimation.Target(enhanced, element);
		}

		return Flowchart.FlowchartRenderer.TargetOf(drawn.Root, drawn.Style, element);
	}

	internal override AttentionPlace? Place(DiagramLayout layout, AnimationElement element)
	{
		var drawn = (ErLayout)layout;
		return drawn.Enhanced is { } enhanced
			? ErAnimation.Place(enhanced, element)
			: Flowchart.FlowchartRenderer.PlaceOf(drawn.Root, element, 0, 0);
	}

	internal override IReadOnlyList<CssRule> StyleRules(Config.MermaidConfig config) => ErStyles.Rules(config);

	public override string DiagramType => "er";

	public override bool Detect(ReadOnlySpan<char> text) => text.StartsWith("erDiagram", StringComparison.Ordinal);

	protected override ErDocument? AsDocument(MermaidDocument document) => document as ErDocument;

	protected override ErLayout? AsLayout(DiagramLayout layout) => layout as ErLayout;

	public override ErDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return ErParser.Parse(source, context);
	}

	public override void Write(ErDocument document, StringBuilder output) => ErWriter.Write(document, output);

	internal override bool DrawsFrame(DiagramRenderContext context) => context.Look.Enhances(DiagramType) && context.Config.Look != "handDrawn";

	/// <summary>
	/// <c>erRenderer-unified.ts</c>'s <c>draw</c> with the layout <see cref="GraphLayoutChoice"/> picks for the
	/// <c>layout</c> config: subgraphs are compound nodes. In a look that enhances the type it is the enhanced layout,
	/// unless the config asks for mermaid.js's <c>handDrawn</c> look, which only mermaid.js's layout draws.
	/// </summary>
	public override ErLayout Layout(ErDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(context);
		return DrawsFrame(context)
			? ErEnhancedLayoutStep.Run(document, context)
			: ErLayoutStep.Run(document, context);
	}

	public override void Render(ErDocument document, ErLayout layout, SvgWriter svg, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(layout);
		ArgumentNullException.ThrowIfNull(svg);
		ArgumentNullException.ThrowIfNull(context);
		if (layout.Enhanced is { } enhanced)
		{
			ErEnhancedRenderer.Render(enhanced, svg, context.SvgId, Mermaid.FontFamily(context.Config), context.TextMeasurer, context.Checkpoint, new AnimationPlayers(context.Animation, context.States, context.Messages, context.Scaled, svg.RecordsLayers));
			return;
		}

		Flowchart.FlowchartRenderer.Render(layout.Root, layout.Title, Flowchart.EdgeLabelBackground.InLook(layout.Style, context, layout.Root), svg, context.SvgId, context.Checkpoint, styles: context.Styles, animation: context.Animation, states: context.States, messages: context.Messages);
	}
}
