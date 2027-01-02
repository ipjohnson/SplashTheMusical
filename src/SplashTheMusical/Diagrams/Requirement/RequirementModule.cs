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
public sealed class RequirementModule : DiagramModule<RequirementDocument, RequirementLayout>
{
	/// <summary>The instance of <see cref="Mermaid.CoreModules"/>.</summary>
	internal static RequirementModule Instance { get; } = new();

	internal override MermaidDocument Strip(MermaidDocument document, StrictStyler styler) => RequirementStrict.Strip((RequirementDocument)document, styler);

	internal override bool Animated => true;

	internal override AnimationScope AnimationScope(MermaidDocument document) => Animations.AnimationScope.Of(RequirementDb.From((RequirementDocument)document));

	internal override AnimationOrder NaturalOrder(MermaidDocument document, AnimationScope scope, string? from) =>
		AnimationOrder.Graph(scope, new Dictionary<string, IReadOnlyList<string>>(), from);

	internal override string Auto(MermaidDocument document, AnimationScope scope) => "build";

	internal override AnimationTarget Target(DiagramLayout layout, DiagramRenderContext context, AnimationElement element)
	{
		var drawn = (RequirementLayout)layout;
		return Flowchart.FlowchartRenderer.TargetOf(drawn.Root, drawn.Style, element);
	}

	internal override AttentionPlace? Place(DiagramLayout layout, AnimationElement element) =>
		Flowchart.FlowchartRenderer.PlaceOf(((RequirementLayout)layout).Root, element, 0, 0);

	internal override IReadOnlyList<PartNote> PartNotes(MermaidDocument document, DiagramRenderContext context)
	{
		var diagram = (RequirementDocument)document;
		return RequirementNotes.Any(diagram.Statements) ? RequirementNotes.Of(diagram) : [];
	}

	internal override MarkPlace? MarkPlace(DiagramLayout layout, DiagramRenderContext context, PartNote note)
	{
		ArgumentNullException.ThrowIfNull(note);
		return Flowchart.FlowchartNotes.PlaceOf(((RequirementLayout)layout).Root, note);
	}

	internal override MarkSurroundings MarkSurroundings(DiagramLayout layout, DiagramRenderContext context)
	{
		var drawn = (RequirementLayout)layout;
		return Flowchart.FlowchartMarks.Surroundings(drawn.Root, drawn.Title);
	}

	// The edge labels are HTML as FlowchartMeasure.EdgeHtmlLabels reads them.
	internal override IReadOnlyList<CssRule> StyleRules(Config.MermaidConfig config) =>
		RequirementStyles.Rules(config, config.HtmlLabels ?? config.Flowchart.HtmlLabels ?? true);

	public override string DiagramType => "requirement";

	public override bool Detect(ReadOnlySpan<char> text) => text.StartsWith("requirement", StringComparison.Ordinal);

	protected override RequirementDocument? AsDocument(MermaidDocument document) => document as RequirementDocument;

	protected override RequirementLayout? AsLayout(DiagramLayout layout) => layout as RequirementLayout;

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
		Flowchart.FlowchartRenderer.Render(layout.Root, layout.Title, Flowchart.EdgeLabelBackground.InLook(layout.Style, context, layout.Root), svg, context.SvgId, context.Checkpoint, styles: context.Styles, animation: context.Animation, states: context.States, messages: context.Messages);
	}
}
