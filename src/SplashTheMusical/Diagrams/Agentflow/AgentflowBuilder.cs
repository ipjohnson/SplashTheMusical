namespace SplashTheMusical.Diagrams.Agentflow;

/// <summary>Builds an <see cref="AgentflowDocument"/> of nodes, connectors, edges and flows.</summary>
public sealed class AgentflowBuilder
{
	private readonly AgentflowDocument _document = new();
	private readonly Dictionary<string, int> _edgeCounts = new(StringComparer.Ordinal);

	/// <param name="direction"><c>TB</c>, <c>BT</c>, <c>LR</c> or <c>RL</c>.</param>
	public AgentflowBuilder Direction(string direction)
	{
		_document.Direction = direction;
		return this;
	}

	/// <summary>A node with a quoted label and, when given, the <c>shape</c> of a <c>@{ }</c> block, such as <c>tool</c>.</summary>
	public AgentflowBuilder Node(string id, string label, string? shape = null)
	{
		var node = new AgentflowNode(id) { Label = label, LabelType = AgentflowLabelType.String, Shape = "square" };
		if (shape is not null)
		{
			node.Shape = AgentflowShapes.Resolve(shape);
			node.Metadata = MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue>(StringComparer.Ordinal) { ["shape"] = MermaidValue.FromString(shape) });
		}

		_document.Nodes.Add(node);
		return this;
	}

	/// <summary>A connector, titled when <paramref name="title"/> is given.</summary>
	public AgentflowBuilder Connector(string id, string? title = null)
	{
		_document.Nodes.Add(new AgentflowNode(id) { IsConnector = true, Label = title ?? id });
		return this;
	}

	/// <summary>An edge, <c>--&gt;</c> by default, with an optional label.</summary>
	public AgentflowBuilder Edge(string start, string end, AgentflowEdgeKind kind = AgentflowEdgeKind.Sequence, string? label = null)
	{
		var key = start + "\u0000" + end;
		var count = _edgeCounts.GetValueOrDefault(key);
		_edgeCounts[key] = count + 1;
		var counter = count == 0 ? 0 : count + 1;
		var edge = new AgentflowEdge(start, end, $"L_{start}_{end}_{counter}") { Kind = kind };
		if (label is not null)
		{
			edge.Label = label;
			edge.LabelType = AgentflowLabelType.String;
		}

		_document.Edges.Add(edge);
		return this;
	}

	/// <summary>A flow holding <paramref name="members"/>, which no earlier flow holds.</summary>
	public AgentflowBuilder Flow(string id, string title, params string[] members)
	{
		var flow = new AgentflowFlow(id) { Title = title, LabelType = AgentflowLabelType.String };
		flow.Nodes.AddRange(members);
		_document.Flows.Add(flow);
		return this;
	}

	public AgentflowDocument Build() => _document;
}
