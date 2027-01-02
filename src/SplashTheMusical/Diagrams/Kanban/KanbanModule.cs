using System.Text;
using SplashTheMusical.Animations;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Kanban;

/// <summary>
/// The kanban diagram of <c>packages/mermaid/src/diagrams/kanban</c>: the detector <c>/^\s*kanban/</c> of
/// <c>detector.ts</c>, the parser of <see cref="KanbanParser"/> and the writer of <see cref="KanbanWriter"/>, the layout
/// of <see cref="KanbanLayoutStep"/> and the renderer of <see cref="KanbanRenderer"/>, which port
/// <c>kanbanRenderer.ts</c>, and the styles of <see cref="KanbanStyles"/>.
/// </summary>
public sealed class KanbanModule : DiagramModule<KanbanDocument, KanbanLayout>
{
	/// <summary>The instance of <see cref="Mermaid.CoreModules"/>.</summary>
	internal static KanbanModule Instance { get; } = new();

	internal override bool Animated => true;

	internal override AnimationScope AnimationScope(MermaidDocument document) => KanbanAnimation.Scope((KanbanDocument)document);

	internal override AnimationOrder NaturalOrder(MermaidDocument document, AnimationScope scope, string? from) => KanbanAnimation.Order(scope);

	internal override string Auto(MermaidDocument document, AnimationScope scope) => "point";

	/// <remarks>The busiest column.</remarks>
	internal override PointPick? Point(MermaidDocument document, AnimationScope scope) =>
		KanbanAnimation.Point(scope);

	/// <remarks>A card and a column take their paint from the stylesheet's rules, so neither has one of its own here.</remarks>
	internal override AnimationTarget Target(DiagramLayout layout, DiagramRenderContext context, AnimationElement element) => default;

	internal override AttentionPlace? Place(DiagramLayout layout, AnimationElement element) => KanbanAnimation.Place((KanbanLayout)layout, element);

	internal override IReadOnlyList<PartNote> PartNotes(MermaidDocument document) => KanbanMarks.Notes((KanbanDocument)document);

	internal override MarkPlace? MarkPlace(DiagramLayout layout, DiagramRenderContext context, PartNote note) => KanbanMarks.Place((KanbanLayout)layout, note);

	internal override MarkSurroundings MarkSurroundings(DiagramLayout layout, DiagramRenderContext context) => KanbanMarks.Surroundings((KanbanLayout)layout);

	internal override BoardGeometry Board(DiagramLayout layout, DiagramRenderContext context) => KanbanAnimation.Board((KanbanLayout)layout);

	internal override IReadOnlyList<CssRule> StyleRules(Config.MermaidConfig config) => KanbanStyles.Rules(config);

	public override string DiagramType => "kanban";

	public override bool Detect(ReadOnlySpan<char> text) => text.StartsWith("kanban", StringComparison.Ordinal);

	protected override KanbanDocument? AsDocument(MermaidDocument document) => document as KanbanDocument;

	protected override KanbanLayout? AsLayout(DiagramLayout layout) => layout as KanbanLayout;

	public override KanbanDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return KanbanParser.Parse(source, context);
	}

	public override void Write(KanbanDocument document, StringBuilder output) => KanbanWriter.Write(document, output);

	/// <summary>Fails where <c>getSection</c> fails, on a node after one indented less than the first node.</summary>
	public override KanbanLayout Layout(KanbanDocument document, DiagramRenderContext context) => KanbanLayoutStep.Run(document, context);

	public override void Render(KanbanDocument document, KanbanLayout layout, SvgWriter svg, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		KanbanRenderer.Render(layout, svg, context.SvgId, context.Animation, context.States, context.Messages);
	}
}
