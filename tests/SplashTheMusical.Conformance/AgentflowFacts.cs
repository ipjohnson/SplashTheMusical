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
	public static void Add(List<string> facts, AgentflowDocument document)
	{
		if (document.Title is { Length: > 0 } title)
		{
			facts.Add(ConfigLines.Line("title", Decode(title)));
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
				facts.Add(ConfigLines.Line("connector", node.Id, node.Label == node.Id ? "" : Decode(node.Label)));
				continue;
			}

			var shape = node.Shape is null ? "" : StmFactsProvider.ShortShapeName(AgentflowShapes.Resolve(node.Shape));
			facts.Add(ConfigLines.Line("node", node.Id, Decode(node.Label), shape, AgentflowShapes.VertexKind(node.Shape)));
		}

		foreach (var flow in document.Flows)
		{
			var members = flow.Nodes.ToList();
			members.Sort(StringComparer.Ordinal);
			facts.Add(ConfigLines.Line("flow", flow.Id, Decode(flow.Title), string.Join(',', members)));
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
		}
	}

	private static string Decode(string text) => FlowchartLabels.HtmlTextOf(text);
}
