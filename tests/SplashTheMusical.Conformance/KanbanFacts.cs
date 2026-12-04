using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Diagrams.Kanban;

namespace SplashTheMusical.Conformance;

/// <summary>
/// <c>extract.mjs</c>'s kanban extractor over <see cref="KanbanData"/>, the port of <c>getData</c>: each column with
/// its id and label, and each card with its column, id, label, assignee, ticket and priority. Text is what the
/// extractor's <c>decode</c> makes of the db's: entity codes and HTML read as HTML, and a <c>br</c> tag as a space.
/// </summary>
internal static class KanbanFacts
{
	public static void Add(List<string> facts, KanbanDocument document)
	{
		foreach (var node in KanbanData.From(document).Nodes)
		{
			facts.Add(node.IsGroup
				? ConfigLines.Line("column", node.Id, Decode(node.Label))
				: ConfigLines.Line("card", node.ParentId ?? "", node.Id, Decode(node.Label), Decode(node.Assigned), Decode(node.Ticket), Decode(node.Priority)));
		}
	}

	private static string Decode(string? text) => text is null ? "" : FlowchartLabels.HtmlTextOf(text);
}
