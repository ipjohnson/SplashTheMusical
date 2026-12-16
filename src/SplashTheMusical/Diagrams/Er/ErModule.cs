using System.Text;
using SplashTheMusical.Animations;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Er;

/// <summary>
/// The entity relationship diagram of <c>packages/mermaid/src/diagrams/er</c>: the detector <c>/^\s*erDiagram/</c> of
/// <c>erDetector.ts</c>, the parser of <see cref="ErParser"/> and the writer of <see cref="ErWriter"/>. <see cref="ErLayoutStep"/>
/// lays it out with the engine <see cref="GraphLayoutChoice"/> picks, as flowchart does, and
/// <see cref="Flowchart.FlowchartRenderer"/> draws it.
/// </summary>
public sealed class ErModule : DiagramModule<ErDocument, ErLayout>, IDiagramStyles, IStrictStylingModule, IAnimatedModule, IAnimationOrder, IAnimatedRenderer
{
	/// <summary>The instance of <see cref="Mermaid.CoreModules"/>.</summary>
	internal static ErModule Instance { get; } = new();

	MermaidDocument IStrictStylingModule.Strip(MermaidDocument document, StrictStyler styler) => ErStrict.Strip((ErDocument)document, styler);

	AnimationScope IAnimatedModule.AnimationScope(MermaidDocument document) => Animations.AnimationScope.Of(ErDb.From((ErDocument)document));

	/// <remarks>A subgraph comes with the first of its entities and subgraphs.</remarks>
	AnimationOrder IAnimationOrder.NaturalOrder(MermaidDocument document, AnimationScope scope, string? from)
	{
		var children = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal);
		foreach (var subgraph in ErDb.From((ErDocument)document).Subgraphs)
		{
			children.TryAdd(subgraph.Id, subgraph.Nodes);
		}

		return AnimationOrder.Graph(scope, children, from);
	}

	string IAnimationOrder.Auto(MermaidDocument document, AnimationScope scope) => "build";

	AnimationTarget IAnimatedRenderer.Target(DiagramLayout layout, DiagramRenderContext context, AnimationElement element)
	{
		var drawn = (ErLayout)layout;
		return Flowchart.FlowchartRenderer.TargetOf(drawn.Root, drawn.Style, element);
	}

	AttentionPlace? IAnimatedRenderer.Place(DiagramLayout layout, AnimationElement element) =>
		Flowchart.FlowchartRenderer.PlaceOf(((ErLayout)layout).Root, element, 0, 0);

	IReadOnlyList<CssRule> IDiagramStyles.StyleRules(Config.MermaidConfig config) => ErStyles.Rules(config);

	public override string DiagramType => "er";

	public override bool Detect(ReadOnlySpan<char> text) => text.StartsWith("erDiagram", StringComparison.Ordinal);

	public override ErDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return ErParser.Parse(source, context);
	}

	public override void Write(ErDocument document, StringBuilder output) => ErWriter.Write(document, output);

	/// <summary>
	/// <c>erRenderer-unified.ts</c>'s <c>draw</c> with the layout <see cref="GraphLayoutChoice"/> picks for the
	/// <c>layout</c> config: subgraphs are compound nodes.
	/// </summary>
	public override ErLayout Layout(ErDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(context);
		return ErLayoutStep.Run(document, context);
	}

	public override void Render(ErDocument document, ErLayout layout, SvgWriter svg, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(layout);
		ArgumentNullException.ThrowIfNull(svg);
		ArgumentNullException.ThrowIfNull(context);
		Flowchart.FlowchartRenderer.Render(layout.Root, layout.Title, Flowchart.EdgeLabelBackground.InLook(layout.Style, context), svg, context.SvgId, context.Checkpoint, styles: context.Styles, animation: context.Animation, states: context.States, messages: context.Messages);
	}
}
