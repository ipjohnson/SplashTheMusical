using System.Globalization;
using System.Text;
using SplashTheMusical.Animations;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Mindmap;

/// <summary>
/// The mindmap of <c>packages/mermaid/src/diagrams/mindmap</c>: the detector <c>/^\s*mindmap/</c> of
/// <c>detector.ts</c>, the parser of <see cref="MindmapParser"/> and the writer of <see cref="MindmapWriter"/>.
/// <see cref="MindmapLayoutStep"/> lays it out with the port of cytoscape-cose-bilkent, or the layout the config
/// names, and <see cref="FlowchartRenderer"/> draws it.
/// </summary>
public sealed class MindmapModule : DiagramModule<MindmapDocument, MindmapLayout>
{
	/// <summary>The instance of <see cref="Mermaid.CoreModules"/>.</summary>
	internal static MindmapModule Instance { get; } = new();

	internal override bool Animated => true;

	internal override AnimationScope AnimationScope(MermaidDocument document) => MindmapAnimation.Scope((MindmapDocument)document);

	internal override AnimationOrder NaturalOrder(MermaidDocument document, AnimationScope scope, string? from) => AnimationOrder.Tree(scope, from);

	internal override string Auto(MermaidDocument document, AnimationScope scope) => "build";

	/// <remarks>The root.</remarks>
	internal override PointPick? Point(MermaidDocument document, AnimationScope scope) =>
		AnimationOrder.TreePoint(scope);

	internal override AnimationTarget Target(DiagramLayout layout, DiagramRenderContext context, AnimationElement element)
	{
		var drawn = (MindmapLayout)layout;
		return drawn.Root is { } root ? FlowchartRenderer.TargetOf(root, drawn.Style, element) : default;
	}

	internal override AttentionPlace? Place(DiagramLayout layout, AnimationElement element) =>
		((MindmapLayout)layout).Root is { } root ? FlowchartRenderer.PlaceOf(root, element, 0, 0) : null;

	internal override IReadOnlyList<PartNote> PartNotes(MermaidDocument document)
	{
		var notes = new List<PartNote>();
		if (((MindmapDocument)document).Root is not { } root)
		{
			return notes;
		}

		// The ids are the numbers of the nodes in the db's order, as MindmapData.Get gives them.
		var count = 0;
		var stack = new Stack<MindmapNode>();
		stack.Push(root);
		while (stack.TryPop(out var node))
		{
			if (node.Annotations.Count > 0)
			{
				var element = new AnimationElement(count.ToString(CultureInfo.InvariantCulture), AnimationElementKind.Node);
				PartNote.Add(notes, node.Annotations, element, FlowchartLabels.Text(FlowchartLabels.Sanitized(node.Label), FlowchartLabelType.Markdown).Trim());
			}

			count++;
			for (var i = node.Children.Count - 1; i >= 0; i--)
			{
				stack.Push(node.Children[i]);
			}
		}

		return notes;
	}

	/// <remarks>The mark of a circle, a cloud or a bang stands on its outline, because its box's corner is empty.</remarks>
	internal override MarkPlace? MarkPlace(DiagramLayout layout, DiagramRenderContext context, PartNote note) =>
		((MindmapLayout)layout).Root is { } root ? FlowchartMarks.OnOutline(root, note.Element.Id) : null;

	internal override MarkSurroundings MarkSurroundings(DiagramLayout layout, DiagramRenderContext context)
	{
		var around = new MarkSurroundings();
		if (((MindmapLayout)layout).Root is { } root)
		{
			FlowchartMarks.Surround(root, around);
			FlowchartMarks.SurroundLines(root, around);
		}

		return around;
	}

	internal override IReadOnlyList<CssRule> StyleRules(Config.MermaidConfig config) => MindmapStyles.Rules(config);

	public override string DiagramType => "mindmap";

	public override bool Detect(ReadOnlySpan<char> text) => text.StartsWith("mindmap", StringComparison.Ordinal);

	protected override MindmapDocument? AsDocument(MermaidDocument document) => document as MindmapDocument;

	protected override MindmapLayout? AsLayout(DiagramLayout layout) => layout as MindmapLayout;

	public override MindmapDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return MindmapParser.Parse(source, context);
	}

	public override void Write(MindmapDocument document, StringBuilder output) => MindmapWriter.Write(document, output);

	public override MindmapLayout Layout(MindmapDocument document, DiagramRenderContext context) => MindmapLayoutStep.Run(document, context);

	public override void Render(MindmapDocument document, MindmapLayout layout, SvgWriter svg, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(layout);
		ArgumentNullException.ThrowIfNull(svg);
		ArgumentNullException.ThrowIfNull(context);
		if (layout.Root is { } root)
		{
			FlowchartRenderer.Render(root, null, layout.Style, svg, context.SvgId, context.Checkpoint, styles: context.Styles, animation: context.Animation, states: context.States, messages: context.Messages);
		}
	}
}
