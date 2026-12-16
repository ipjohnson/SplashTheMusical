using SplashTheMusical.Animations;
using SplashTheMusical.Config;

namespace SplashTheMusical.Diagrams.Agentflow;

/// <summary>
/// What the animation names on an agentflow diagram, as <see cref="AgentflowData"/> gives its layout: the nodes and the
/// connectors by id and label in source order, then the flows, each a group of what it holds or, when collapsed, a node,
/// and each edge by its ends and its label, or by its <c>id@</c>. A node a collapsed flow hides is no element, and an
/// edge to it runs to the flow.
/// </summary>
internal static class AgentflowAnimation
{
	public static AnimationScope Scope(AgentflowDocument document)
	{
		// The config gives the nodes their palette slots, which the scope does not read.
		var (nodes, edges) = AgentflowData.Get(document, new MermaidConfig());
		var drawn = new Dictionary<string, Flowchart.FlowNode>(StringComparer.Ordinal);
		foreach (var node in nodes)
		{
			drawn.TryAdd(node.Id, node);
		}

		// addNodeFromVertex gives a flow's node the classes of a vertex with its id.
		var classes = new Dictionary<string, List<string>>(StringComparer.Ordinal);
		foreach (var flow in document.Flows)
		{
			classes[flow.Id] = flow.Classes;
		}

		foreach (var vertex in document.Nodes)
		{
			classes[vertex.Id] = vertex.Classes;
		}

		var elements = new List<ScopeElement>();
		var children = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal);
		var added = new HashSet<string>(StringComparer.Ordinal);
		var ids = new List<string>(document.Nodes.Count + document.Flows.Count);
		foreach (var node in document.Nodes)
		{
			ids.Add(node.Id);
		}

		foreach (var flow in document.Flows)
		{
			ids.Add(flow.Id);
		}

		foreach (var id in ids)
		{
			if (!drawn.TryGetValue(id, out var node) || !added.Add(id))
			{
				continue;
			}

			elements.Add(new ScopeElement(
				new AnimationElement(id, node.IsGroup ? AnimationElementKind.Group : AnimationElementKind.Node),
				id,
				node.Label,
				null,
				null,
				classes.GetValueOrDefault(id) ?? []));
			if (node.ParentId is { } parent)
			{
				if (!children.TryGetValue(parent, out var members))
				{
					children[parent] = members = new List<string>();
				}

				((List<string>)members).Add(id);
			}
		}

		var raw = new Dictionary<string, AgentflowEdge>(StringComparer.Ordinal);
		foreach (var edge in document.Edges)
		{
			raw.TryAdd(edge.Id, edge);
		}

		foreach (var edge in edges)
		{
			var source = raw.GetValueOrDefault(edge.Id);
			elements.Add(new ScopeElement(
				new AnimationElement(edge.Id, AnimationElementKind.Edge),
				source is { IsUserDefinedId: true } ? edge.Id : null,
				edge.Label,
				edge.Start,
				edge.End,
				source?.Classes ?? []));
		}

		return AnimationScope.Graph("agentflow diagram", elements, children);
	}
}
