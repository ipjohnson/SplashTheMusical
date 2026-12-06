using SplashTheMusical.Diagrams.Agentflow;
using SplashTheMusical.Diagrams.Flowchart;

namespace SplashTheMusical.Conformance;

/// <summary>
/// <c>extract.mjs</c>'s agentflow extractor over <c>getSemanticModel</c>: the title, the direction with <c>TB</c>
/// written <c>TD</c>, each vertex that is not a flow with its label, resolved shape and kind, each flow with its title
/// and sorted members, each connector with its title when that is not its id, and each edge with its meaning and label.
/// Text is what the extractor's <c>decode</c> makes of the db's: entity codes and HTML read as HTML.
/// </summary>
internal static class AgentflowFacts
{
	public static void Add(List<string> facts, AgentflowDocument document, string svg)
	{
		var shown = new List<string>();
		if (document.Title is { Length: > 0 } title)
		{
			facts.Add(ConfigLines.Line("title", Decode(title)));
			shown.Add(Decode(title));
		}

		facts.Add(ConfigLines.Line("direction", document.Direction == "TB" ? "TD" : document.Direction));
		var flowIds = new HashSet<string>(document.Flows.Select(f => f.Id), StringComparer.Ordinal);
		foreach (var node in document.Nodes)
		{
			if (flowIds.Contains(node.Id))
			{
				continue;
			}

			if (node.IsConnector)
			{
				var connectorTitle = node.Label == node.Id ? "" : Decode(node.Label);
				facts.Add(ConfigLines.Line("connector", node.Id, connectorTitle));
				shown.Add(connectorTitle);
				continue;
			}

			var shape = node.Shape is null ? "" : StmFactsProvider.ShortShapeName(AgentflowShapes.Resolve(node.Shape));
			facts.Add(ConfigLines.Line("node", node.Id, Decode(node.Label), shape, AgentflowShapes.VertexKind(node.Shape)));
			shown.Add(Decode(node.Label));
		}

		foreach (var flow in document.Flows)
		{
			var members = flow.Nodes.ToList();
			members.Sort(StringComparer.Ordinal);
			facts.Add(ConfigLines.Line("flow", flow.Id, Decode(flow.Title), string.Join(',', members)));
			shown.Add(Decode(flow.Title));
		}

		foreach (var edge in document.Edges)
		{
			var meaning = edge.Kind switch
			{
				AgentflowEdgeKind.Failure => "failure",
				AgentflowEdgeKind.Reference => "reference",
				_ => "sequence",
			};
			facts.Add(ConfigLines.Line("edge", edge.Start, edge.End, meaning, Decode(edge.Label)));
			shown.Add(Decode(edge.Label));
		}

		ErFacts.Labels(facts, shown, svg);
	}

	/// <summary>
	/// The extractor's agentflow boxes from the module's layout: the title, each node that is not a connector and each
	/// flow by its id, a collapsed flow too, and each edge's path and label by its ends after a collapsed flow took them
	/// over. The canvas is the viewBox.
	/// </summary>
	public static string Boxes(List<string> boxes, AgentflowDocument document, AgentflowLayout layout)
	{
		var flows = document.Flows.Select(f => f.Id).ToHashSet(StringComparer.Ordinal);
		var vertices = document.Nodes.Where(n => !n.IsConnector).Select(n => n.Id).ToHashSet(StringComparer.Ordinal);
		if (layout.Title is { } title)
		{
			var box = layout.TitleBox;
			boxes.Add(StmFactsProvider.Box("title", Decode(title.Text), box.MinX, box.MinY, box.Width, box.Height));
		}

		foreach (var box in FlowchartLayout.BoxesOf(layout.Root, selfLoopSegments: false))
		{
			var kind = box.Kind switch
			{
				"group" => "flow",
				"node" when flows.Contains(box.Name) => "flow",
				"node" when vertices.Contains(box.Name) => "node",
				"edge" or "edge-label" => box.Kind,
				_ => null,
			};
			if (kind is not null)
			{
				boxes.Add(StmFactsProvider.Box(kind, box.Name, box.X, box.Y, box.Width, box.Height));
			}
		}

		var viewBox = layout.ViewBox!.Value;
		return string.Join('\t', "canvas", StmFactsProvider.Number(viewBox.X), StmFactsProvider.Number(viewBox.Y), StmFactsProvider.Number(viewBox.Width), StmFactsProvider.Number(viewBox.Height));
	}

	private static string Decode(string text) => FlowchartLabels.HtmlTextOf(text);
}
