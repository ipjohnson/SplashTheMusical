using SplashTheMusical.Animations;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Flowchart;

/// <summary>The notes above the statements of a flowchart or a swimlane diagram, each with the part the drawing has for it.</summary>
internal static class FlowchartNotes
{
	/// <summary>
	/// The notes of the nodes, the edges and the subgraphs of <paramref name="document"/>. A part that a collapsed subgraph
	/// hides has none, because the picture shows its note once the subgraph opens.
	/// </summary>
	/// <param name="closed">What <see cref="FlowchartCollapse.Closed"/> gives.</param>
	public static List<PartNote> Of(FlowchartDocument document, HashSet<string>? closed)
	{
		var hidden = FlowchartCollapse.Hidden(document, closed);
		var groups = new HashSet<string>(StringComparer.Ordinal);
		var names = new Dictionary<string, string>(StringComparer.Ordinal);
		foreach (var subgraph in document.Subgraphs)
		{
			_ = groups.Add(subgraph.Id);
			names[subgraph.Id] = Name(FlowchartLabels.SubgraphTitle(subgraph.Title), subgraph.LabelType, subgraph.Id);
		}

		foreach (var node in document.Nodes)
		{
			_ = names.TryAdd(node.Id, Name(FlowchartLabels.Sanitized(node.Label), node.LabelType, node.Id));
		}

		var notes = new List<PartNote>();
		foreach (var node in document.Nodes)
		{
			if (!hidden.ContainsKey(node.Id))
			{
				Add(notes, node.Annotations, new AnimationElement(node.Id, groups.Contains(node.Id) ? AnimationElementKind.Group : AnimationElementKind.Node), names[node.Id]);
			}
		}

		for (var i = 0; i < document.Edges.Count; i++)
		{
			var edge = document.Edges[i];
			if (edge.Annotations.Count == 0 || IsHidden(edge, hidden))
			{
				continue;
			}

			var ends = $"{names.GetValueOrDefault(edge.Start, edge.Start)} and {names.GetValueOrDefault(edge.End, edge.End)}";
			var label = Plain(FlowchartLabels.Sanitized(edge.Label), edge.LabelType);
			var part = edge.Start == edge.End ? i : PartNote.Whole;
			Add(notes, edge.Annotations, new AnimationElement(edge.Id, AnimationElementKind.Edge), label.Length == 0 ? ends : $"{ends}: {label}", part);
		}

		foreach (var subgraph in document.Subgraphs)
		{
			if (!hidden.ContainsKey(subgraph.Id))
			{
				Add(notes, subgraph.Annotations, new AnimationElement(subgraph.Id, AnimationElementKind.Group), names[subgraph.Id]);
			}
		}

		return notes;
	}

	/// <summary>The place of the mark of <paramref name="note"/>. A collapsed subgraph and an empty one are drawn as nodes.</summary>
	public static MarkPlace? PlaceOf(FlowchartDrawing drawing, PartNote note) => note.Element.Kind switch
	{
		AnimationElementKind.Edge => FlowchartMarks.OfEdge(drawing, note.Element.Id, note.Part),
		AnimationElementKind.Group => FlowchartMarks.OfGroup(drawing, note.Element.Id) ?? FlowchartMarks.OfNode(drawing, note.Element.Id),
		_ => FlowchartMarks.OfNode(drawing, note.Element.Id),
	};

	/// <summary>Adds each <c>@note</c> of <paramref name="annotations"/> that the picture shows.</summary>
	/// <param name="loop">The place among the edges of one that starts and ends at the same part, for <see cref="FlowchartMarks.OfEdge"/>.</param>
	public static void Add(List<PartNote> notes, IReadOnlyList<MermaidAnnotation> annotations, AnimationElement element, string? name, int loop = PartNote.Whole)
	{
		for (var i = 0; i < annotations.Count; i++)
		{
			if (annotations[i] is { Word: "note", Ignored: false, Value: { } value } && !string.IsNullOrWhiteSpace(value))
			{
				notes.Add(new PartNote(element, value, name, loop));
			}
		}
	}

	/// <summary>Whether the edge starts and ends in one collapsed subgraph, as <see cref="FlowchartData"/> leaves it out.</summary>
	private static bool IsHidden(FlowchartEdge edge, Dictionary<string, string> hidden) =>
		(hidden.ContainsKey(edge.Start) || hidden.ContainsKey(edge.End))
		&& hidden.GetValueOrDefault(edge.Start, edge.Start) == hidden.GetValueOrDefault(edge.End, edge.End);

	private static string Name(string label, FlowchartLabelType type, string id) => Plain(label, type) is { Length: > 0 } name ? name : id;

	/// <summary>The text of a label as the picture shows it, on one line.</summary>
	private static string Plain(string label, FlowchartLabelType type) => FlowchartLabels.Text(label, type).Trim();
}
