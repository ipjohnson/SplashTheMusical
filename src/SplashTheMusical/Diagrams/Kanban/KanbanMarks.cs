using SplashTheMusical.Animations;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Rendering;
using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Diagrams.Kanban;

/// <summary>
/// The notes above the columns and the cards of a kanban board, and where their marks stand: half over the edge of the
/// card or of the column. Two cards often have one title and so one id, so a note names its node by its index in
/// <see cref="KanbanDocument.Nodes"/> too. An animation moves only the first node of an id, so the mark of a later one
/// has an id that no animation names.
/// </summary>
internal static class KanbanMarks
{
	public static List<PartNote> Notes(KanbanDocument document)
	{
		var notes = new List<PartNote>();
		if (!document.Nodes.Exists(static node => node.Annotations.Count > 0))
		{
			return notes;
		}

		// The nodes of a column stand after it, so the notes are read by index to keep the order of the source.
		var byIndex = new KanbanDataNode[document.Nodes.Count];
		foreach (var node in KanbanData.From(document).Nodes)
		{
			byIndex[node.Index] = node;
		}

		var ids = new HashSet<string>(StringComparer.Ordinal);
		for (var i = 0; i < byIndex.Length; i++)
		{
			var node = byIndex[i];
			var element = new AnimationElement(ElementId(ids, node.Id, i), node.IsGroup ? AnimationElementKind.Group : AnimationElementKind.Node);
			PartNote.Add(notes, document.Nodes[i].Annotations, element, FlowchartLabels.Text(node.Label, FlowchartLabelType.Markdown).Trim(), i);
		}

		return notes;
	}

	public static MarkPlace? Place(KanbanLayout layout, PartNote note)
	{
		foreach (var section in layout.Sections)
		{
			if (section.Index == note.Part)
			{
				return MarkPlace.AroundArea(BoxOf(section));
			}
		}

		foreach (var card in layout.Cards)
		{
			if (card.Index == note.Part)
			{
				return MarkPlace.Around(BoxOf(card));
			}
		}

		return null;
	}

	public static MarkSurroundings Surroundings(KanbanLayout layout)
	{
		var around = new MarkSurroundings();
		foreach (var section in layout.Sections)
		{
			Add(section.Label, 0, 0);
		}

		var ids = new HashSet<string>(StringComparer.Ordinal);
		foreach (var card in layout.Cards)
		{
			foreach (var section in layout.Sections)
			{
				if (section.Index < card.Index)
				{
					_ = ids.Add(section.Id);
				}
			}

			around.Shapes.Add((ElementId(ids, card.Id, card.Index), BoxOf(card)));
			Add(card.Title, card.X, card.Y);
			Add(card.Ticket, card.X, card.Y);
			Add(card.Assigned, card.X, card.Y);
		}

		return around;

		void Add(KanbanLabel label, double x, double y)
		{
			if (label.Box.HasText)
			{
				around.Texts.Add(new ShapeBounds(x + label.X, y + label.Y, x + label.X + label.Box.Width, y + label.Y + label.Box.Height));
			}
		}
	}

	/// <param name="ids">The ids of the nodes before, which gets this one.</param>
	private static string ElementId(HashSet<string> ids, string id, int index) => ids.Add(id) ? id : $"{id}~{index}";

	private static ShapeBounds BoxOf(KanbanSectionDrawing section) => new(section.X, section.Y, section.X + section.Width, section.Y + section.Height);

	private static ShapeBounds BoxOf(KanbanCardDrawing card) =>
		new(card.X - (card.Width / 2), card.Y - (card.Height / 2), card.X + (card.Width / 2), card.Y + (card.Height / 2));
}
