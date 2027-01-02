using System.Text;
using SplashTheMusical.Animations;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Class;

/// <summary>
/// The class diagram of <c>packages/mermaid/src/diagrams/class</c>: the detector <c>/^\s*classDiagram/</c> of
/// <c>classDetector-V2.ts</c>, which takes <c>classDiagram</c> and <c>classDiagram-v2</c>, the parser of
/// <see cref="ClassParser"/> and the writer of <see cref="ClassWriter"/>. <see cref="ClassLayoutStep"/> lays it out with
/// the engine <see cref="GraphLayoutChoice"/> picks, as flowchart does, and <see cref="Flowchart.FlowchartRenderer"/>
/// draws it.
/// </summary>
public sealed class ClassModule : DiagramModule<ClassDocument, ClassLayout>
{
	/// <summary>The instance of <see cref="Mermaid.CoreModules"/>.</summary>
	internal static ClassModule Instance { get; } = new();

	internal override MermaidDocument Strip(MermaidDocument document, StrictStyler styler) => ClassStrict.Strip((ClassDocument)document, styler);

	internal override bool Animated => true;

	internal override AnimationScope AnimationScope(MermaidDocument document) => Animations.AnimationScope.Of(ClassData.From((ClassDocument)document));

	/// <remarks>A namespace comes with the first of its classes and namespaces.</remarks>
	internal override AnimationOrder NaturalOrder(MermaidDocument document, AnimationScope scope, string? from)
	{
		var children = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal);
		foreach (var space in ClassData.From((ClassDocument)document).Namespaces.Values)
		{
			children.TryAdd(space.Id, [.. space.Classes, .. space.Children]);
		}

		return AnimationOrder.Graph(scope, children, from);
	}

	internal override string Auto(MermaidDocument document, AnimationScope scope) => "build";

	internal override AnimationTarget Target(DiagramLayout layout, DiagramRenderContext context, AnimationElement element)
	{
		var drawn = (ClassLayout)layout;
		return Flowchart.FlowchartRenderer.TargetOf(drawn.Root, drawn.Style, element);
	}

	internal override AttentionPlace? Place(DiagramLayout layout, AnimationElement element) =>
		Flowchart.FlowchartRenderer.PlaceOf(((ClassLayout)layout).Root, element, 0, 0);

	internal override IReadOnlyList<PartNote> PartNotes(MermaidDocument document)
	{
		var diagram = (ClassDocument)document;
		return ClassNotes.Any(diagram.Statements) ? ClassData.From(diagram).PartNotes() : [];
	}

	/// <remarks>A member's mark stands at its row, and a relation's beside its label.</remarks>
	internal override MarkPlace? MarkPlace(DiagramLayout layout, DiagramRenderContext context, PartNote note)
	{
		ArgumentNullException.ThrowIfNull(note);
		var root = ((ClassLayout)layout).Root;
		return note.Element.Kind switch
		{
			AnimationElementKind.Edge => Flowchart.FlowchartMarks.OfEdge(root, note.Element.Id),
			AnimationElementKind.Group => Flowchart.FlowchartMarks.OfGroup(root, note.Element.Id),
			_ when note.Part >= 0 => ClassBox.RowOf(root, note.Element.Id, note.Part),
			_ => Flowchart.FlowchartMarks.OfNode(root, note.Element.Id),
		};
	}

	internal override MarkSurroundings MarkSurroundings(DiagramLayout layout, DiagramRenderContext context)
	{
		var drawn = (ClassLayout)layout;
		var around = new MarkSurroundings();
		Flowchart.FlowchartMarks.Surround(drawn.Root, around);
		if (drawn.TitleBox is { } title)
		{
			around.Texts.Add(title);
		}

		return around;
	}

	internal override IReadOnlyList<CssRule> StyleRules(Config.MermaidConfig config) => ClassStyles.Rules(config);

	public override string DiagramType => "classDiagram";

	public override bool Detect(ReadOnlySpan<char> text) => text.StartsWith("classDiagram", StringComparison.Ordinal);

	protected override ClassDocument? AsDocument(MermaidDocument document) => document as ClassDocument;

	protected override ClassLayout? AsLayout(DiagramLayout layout) => layout as ClassLayout;

	public override ClassDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return ClassParser.Parse(source, context);
	}

	public override void Write(ClassDocument document, StringBuilder output) => ClassWriter.Write(document, output);

	/// <summary>
	/// <c>classRenderer-v3-unified.ts</c>'s <c>draw</c> with the layout <see cref="GraphLayoutChoice"/> picks for the
	/// <c>layout</c> config: namespaces are compound nodes.
	/// </summary>
	public override ClassLayout Layout(ClassDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(context);
		return ClassLayoutStep.Run(document, context);
	}

	public override void Render(ClassDocument document, ClassLayout layout, SvgWriter svg, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(layout);
		ArgumentNullException.ThrowIfNull(svg);
		ArgumentNullException.ThrowIfNull(context);
		Flowchart.FlowchartRenderer.Render(layout.Root, layout.Title, Flowchart.EdgeLabelBackground.InLook(layout.Style, context, layout.Root), svg, context.SvgId, context.Checkpoint, styles: context.Styles, animation: context.Animation, states: context.States, messages: context.Messages);
	}
}
