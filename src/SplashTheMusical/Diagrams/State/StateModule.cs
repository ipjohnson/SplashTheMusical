using System.Text;
using SplashTheMusical.Animations;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.State;

/// <summary>
/// The state diagram of <c>packages/mermaid/src/diagrams/state</c>: the detector <c>/^\s*stateDiagram/</c> of
/// <c>stateDetector-V2.ts</c>, which takes <c>stateDiagram</c> and <c>stateDiagram-v2</c>, the parser of
/// <see cref="StateParser"/> and the writer of <see cref="StateWriter"/>. <see cref="StateLayoutStep"/> lays it out with the
/// engine <see cref="GraphLayoutChoice"/> picks, as flowchart does, and <see cref="Flowchart.FlowchartRenderer"/> draws it.
/// </summary>
public sealed class StateModule : DiagramModule<StateDocument, StateLayout>
{
	/// <summary>The instance of <see cref="Mermaid.CoreModules"/>.</summary>
	internal static StateModule Instance { get; } = new();

	internal override MermaidDocument Strip(MermaidDocument document, StrictStyler styler) => StateStrict.Strip((StateDocument)document, styler);

	internal override bool Animated => true;

	internal override AnimationScope AnimationScope(MermaidDocument document) => Animations.AnimationScope.Of((StateDocument)document);

	internal override AnimationOrder NaturalOrder(MermaidDocument document, AnimationScope scope, string? from) =>
		AnimationOrder.Graph(scope, scope.Children, from, scope.Entries);

	internal override string Auto(MermaidDocument document, AnimationScope scope) => "walk";

	internal override IReadOnlyList<CssRule> StyleRules(Config.MermaidConfig config) => StateStyles.Rules(config);

	public override string DiagramType => "stateDiagram";

	public override bool Detect(ReadOnlySpan<char> text) => text.StartsWith("stateDiagram", StringComparison.Ordinal);

	protected override StateDocument? AsDocument(MermaidDocument document) => document as StateDocument;

	protected override StateLayout? AsLayout(DiagramLayout layout) => layout as StateLayout;

	public override StateDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return StateParser.Parse(source, context);
	}

	public override void Write(StateDocument document, StringBuilder output) => StateWriter.Write(document, output);

	/// <summary>
	/// <c>stateRenderer-v3-unified.ts</c>'s <c>draw</c> with the layout <see cref="GraphLayoutChoice"/> picks for the
	/// <c>layout</c> config: composite states and concurrent regions are compound nodes.
	/// </summary>
	public override StateLayout Layout(StateDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(context);
		return StateLayoutStep.Run(document, context);
	}

	public override void Render(StateDocument document, StateLayout layout, SvgWriter svg, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(layout);
		ArgumentNullException.ThrowIfNull(svg);
		ArgumentNullException.ThrowIfNull(context);
		Flowchart.FlowchartRenderer.Render(
			layout.Root,
			layout.Title,
			Flowchart.EdgeLabelBackground.InLook(layout.Style, context, layout.Root),
			svg,
			context.SvgId,
			context.Checkpoint,
			styles: context.Styles,
			animation: context.Animation,
			states: context.States,
			messages: context.Messages);
	}

	/// <remarks>A state has the theme's <c>mainBkg</c> and <c>nodeBorder</c>, and a transition its <c>transitionColor</c> and path.</remarks>
	internal override AnimationTarget Target(DiagramLayout layout, DiagramRenderContext context, AnimationElement element) =>
		Flowchart.FlowchartRenderer.TargetOf(((StateLayout)layout).Root, ((StateLayout)layout).Style, element);

	internal override AttentionPlace? Place(DiagramLayout layout, AnimationElement element) =>
		Flowchart.FlowchartRenderer.PlaceOf(((StateLayout)layout).Root, element, 0, 0);

	internal override IReadOnlyList<PartNote> PartNotes(MermaidDocument document, DiagramRenderContext context)
	{
		var diagram = (StateDocument)document;
		return StateNotes.Any(diagram.Statements) ? StateData.From(diagram, null).PartNotes() : [];
	}

	internal override MarkPlace? MarkPlace(DiagramLayout layout, DiagramRenderContext context, PartNote note)
	{
		ArgumentNullException.ThrowIfNull(note);
		return Flowchart.FlowchartNotes.PlaceOf(((StateLayout)layout).Root, note);
	}

	internal override MarkSurroundings MarkSurroundings(DiagramLayout layout, DiagramRenderContext context)
	{
		var drawn = (StateLayout)layout;
		return Flowchart.FlowchartMarks.Surroundings(drawn.Root, drawn.Title);
	}
}
