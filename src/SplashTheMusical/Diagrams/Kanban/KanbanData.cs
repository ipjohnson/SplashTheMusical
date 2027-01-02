using SplashTheMusical.Diagrams.Flowchart;

namespace SplashTheMusical.Diagrams.Kanban;

/// <summary>
/// The port of <c>kanbanDb.ts</c>'s <c>getData</c>: each column, then the cards whose parent has the column's id, as
/// mermaid.js hands them to its renderer. The nodes are made as <c>addNode</c> and <c>decorateNode</c> make them: the
/// id is the sanitized id, or <c>kbn</c> and a counter when that is empty, and a node is a card of the last column
/// before it unless its level is the first node's. Ids, texts, icons and classes go through <c>sanitizeText</c> where
/// the db sanitizes them. Two columns of one id both get the cards of either.
/// </summary>
internal sealed class KanbanData
{
	private KanbanData(List<KanbanDataNode> nodes) => Nodes = nodes;

	/// <summary>The columns, each followed by its cards.</summary>
	public List<KanbanDataNode> Nodes { get; }

	/// <exception cref="MermaidParseException">A node follows one whose level is below the first node's, which <c>getSection</c> refuses.</exception>
	public static KanbanData From(KanbanDocument document)
	{
		ArgumentNullException.ThrowIfNull(document);
		var added = new List<KanbanDataNode>(document.Nodes.Count);
		var sections = new List<KanbanDataNode>();
		var counter = 0;
		foreach (var node in document.Nodes)
		{
			if (added.Count > 0 && added[^1].Level < added[0].Level)
			{
				throw new MermaidParseException(new MermaidDiagnostic(
					DiagnosticSeverity.Error,
					$"Items without section detected, found section (\"{AddedLabel(document.Nodes[added.Count - 1])}\")",
					0,
					0));
			}

			var id = FlowchartLabels.Sanitized(node.Id ?? node.Description!);
			if (id.Length == 0)
			{
				id = "kbn" + counter++;
			}

			var metadata = node.Metadata;
			var section = added.Count == 0 || node.Indent == added[0].Level ? null : sections[^1];
			var data = new KanbanDataNode(id, node.Indent, FlowchartLabels.Sanitized(AddedLabel(node)), added.Count)
			{
				IsGroup = section is null,
				ParentId = section?.Id,
				Icon = node.Icon is { } icon ? FlowchartLabels.Sanitized(icon) : metadata?.Icon,
				CssClasses = node.CssClasses is { } classes ? FlowchartLabels.Sanitized(classes) : null,
				Assigned = metadata?.Assigned,
				Ticket = metadata?.Ticket,
				Priority = metadata?.Priority,
			};
			if (section is null)
			{
				sections.Add(data);
			}

			added.Add(data);
		}

		var nodes = new List<KanbanDataNode>(added.Count);
		foreach (var section in sections)
		{
			nodes.Add(section);
			foreach (var item in added)
			{
				if (item.ParentId == section.Id)
				{
					nodes.Add(item);
				}
			}
		}

		return new KanbanData(nodes);
	}

	/// <summary>The <c>label</c> <c>addNode</c> gives a node: the block's label, or the node's text, sanitized.</summary>
	internal static string AddedLabel(KanbanNode node) =>
		node.Metadata?.Label ?? FlowchartLabels.Sanitized(node.Description ?? node.Id!);
}

/// <summary>A column or a card of <c>getData</c>. <see cref="Label"/> is sanitized again there, as the db sanitizes it twice.</summary>
internal sealed class KanbanDataNode(string id, int level, string label, int index)
{
	public string Id { get; } = id;

	public int Level { get; } = level;

	public string Label { get; } = label;

	/// <summary>The index of the node in <see cref="KanbanDocument.Nodes"/>, which tells two nodes of one id apart.</summary>
	public int Index { get; } = index;

	/// <summary>Whether the node is a column.</summary>
	public bool IsGroup { get; init; }

	/// <summary>The id of the card's column, or <c>null</c> for a column.</summary>
	public string? ParentId { get; init; }

	public string? Icon { get; init; }

	public string? CssClasses { get; init; }

	public string? Assigned { get; init; }

	public string? Ticket { get; init; }

	public string? Priority { get; init; }
}
