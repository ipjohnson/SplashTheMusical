using System.Text;
using SplashTheMusical.Animations;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.EventModeling;

/// <summary>
/// The event modeling diagram of <c>packages/mermaid/src/diagrams/eventmodeling</c>: the detector
/// <c>/^\s*eventmodeling/</c>, the parser of <see cref="EventModelingParser"/> and the writer of
/// <see cref="EventModelingWriter"/>, the layout of <see cref="EventModelingLayoutStep"/>, which ports the db's
/// <c>getState</c>, the renderer of <see cref="EventModelingRenderer"/> and the styles of
/// <see cref="EventModelingStyles"/>. The layout refuses the diagrams whose data text mermaid.js's measuring refuses,
/// as <see cref="EventModelingText"/> says.
/// </summary>
public sealed class EventModelingModule : DiagramModule<EventModelingDocument, EventModelingLayout>
{
	/// <summary>The instance of <see cref="Mermaid.CoreModules"/>.</summary>
	internal static EventModelingModule Instance { get; } = new();

	internal override bool Animated => true;

	internal override AnimationScope AnimationScope(MermaidDocument document) => EventModelingAnimation.Scope((EventModelingDocument)document);

	internal override AnimationOrder NaturalOrder(MermaidDocument document, AnimationScope scope, string? from) => EventModelingAnimation.Order(scope);

	internal override string Auto(MermaidDocument document, AnimationScope scope) => "build";

	internal override AnimationTarget Target(DiagramLayout layout, DiagramRenderContext context, AnimationElement element) =>
		EventModelingAnimation.Target((EventModelingLayout)layout, element);

	internal override AttentionPlace? Place(DiagramLayout layout, AnimationElement element) => EventModelingAnimation.Place((EventModelingLayout)layout, element);

	internal override IReadOnlyList<PartNote> PartNotes(MermaidDocument document) => EventModelingMarks.Notes((EventModelingDocument)document);

	internal override MarkSurroundings MarkSurroundings(DiagramLayout layout, DiagramRenderContext context) =>
		EventModelingMarks.Surroundings((EventModelingLayout)layout, context.TextMeasurer);

	internal override IReadOnlyList<CssRule> StyleRules(Config.MermaidConfig config) => EventModelingStyles.Rules(config);

	public override string DiagramType => "eventmodeling";

	public override bool Detect(ReadOnlySpan<char> text) => text.StartsWith("eventmodeling", StringComparison.Ordinal);

	protected override EventModelingDocument? AsDocument(MermaidDocument document) => document as EventModelingDocument;

	protected override EventModelingLayout? AsLayout(DiagramLayout layout) => layout as EventModelingLayout;

	public override EventModelingDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return EventModelingParser.Parse(source, context);
	}

	public override void Write(EventModelingDocument document, StringBuilder output) => EventModelingWriter.Write(document, output);

	public override EventModelingLayout Layout(EventModelingDocument document, DiagramRenderContext context) => EventModelingLayoutStep.Run(document, context);

	public override void Render(EventModelingDocument document, EventModelingLayout layout, SvgWriter svg, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		EventModelingRenderer.Render(layout, svg, context.Checkpoint, context.Animation, context.States, context.Messages);
	}
}
