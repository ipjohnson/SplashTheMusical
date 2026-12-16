using System.Text;
using SplashTheMusical.Animations;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Requirement;

/// <summary>
/// The requirement diagram of <c>packages/mermaid/src/diagrams/requirement</c>: the detector
/// <c>/^\s*requirement(Diagram)?/</c> of <c>requirementDetector.ts</c>, the parser of <see cref="RequirementParser"/>
/// and the writer of <see cref="RequirementWriter"/>. <see cref="RequirementLayoutStep"/> lays it out with the engine
/// <see cref="GraphLayoutChoice"/> picks, as flowchart does, and <see cref="Flowchart.FlowchartRenderer"/> draws it.
/// </summary>
public sealed class RequirementModule : DiagramModule<RequirementDocument, RequirementLayout>, IDiagramStyles, IStrictStylingModule, IAnimatedModule, IAnimationOrder, IAnimatedRenderer
{
	/// <summary>The instance of <see cref="Mermaid.CoreModules"/>.</summary>
	internal static RequirementModule Instance { get; } = new();

	MermaidDocument IStrictStylingModule.Strip(MermaidDocument document, StrictStyler styler) => RequirementStrict.Strip((RequirementDocument)document, styler);

	AnimationScope IAnimatedModule.AnimationScope(MermaidDocument document) => Animations.AnimationScope.Of(RequirementDb.From((RequirementDocument)document));

	AnimationOrder IAnimationOrder.NaturalOrder(MermaidDocument document, AnimationScope scope, string? from) =>
		AnimationOrder.Graph(scope, new Dictionary<string, IReadOnlyList<string>>(), from);

	string IAnimationOrder.Auto(MermaidDocument document, AnimationScope scope) => "build";

	AnimationTarget IAnimatedRenderer.Target(DiagramLayout layout, DiagramRenderContext context, AnimationElement element)
	{
		var drawn = (RequirementLayout)layout;
		return Flowchart.FlowchartRenderer.TargetOf(drawn.Root, drawn.Style, element);
	}

	AttentionPlace? IAnimatedRenderer.Place(DiagramLayout layout, AnimationElement element) =>
		Flowchart.FlowchartRenderer.PlaceOf(((RequirementLayout)layout).Root, element, 0, 0);

	// The edge labels are HTML as FlowchartMeasure.EdgeHtmlLabels reads them.
	IReadOnlyList<CssRule> IDiagramStyles.StyleRules(Config.MermaidConfig config) =>
		RequirementStyles.Rules(config, config.HtmlLabels ?? config.Flowchart.HtmlLabels ?? true);

	public override string DiagramType => "requirement";

	public override bool Detect(ReadOnlySpan<char> text) => text.StartsWith("requirement", StringComparison.Ordinal);

	public override RequirementDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return RequirementParser.Parse(source, context);
	}

	public override void Write(RequirementDocument document, StringBuilder output) => RequirementWriter.Write(document, output);

	/// <summary>
	/// <c>requirementRenderer.ts</c>'s <c>draw</c> with the layout <see cref="GraphLayoutChoice"/> picks for the
	/// <c>layout</c> config.
	/// </summary>
	public override RequirementLayout Layout(RequirementDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(context);
		return RequirementLayoutStep.Run(document, context);
	}

	public override void Render(RequirementDocument document, RequirementLayout layout, SvgWriter svg, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(layout);
		ArgumentNullException.ThrowIfNull(svg);
		ArgumentNullException.ThrowIfNull(context);
		Flowchart.FlowchartRenderer.Render(layout.Root, layout.Title, Flowchart.EdgeLabelBackground.InLook(layout.Style, context), svg, context.SvgId, context.Checkpoint, styles: context.Styles, animation: context.Animation, states: context.States, messages: context.Messages);
	}
}
