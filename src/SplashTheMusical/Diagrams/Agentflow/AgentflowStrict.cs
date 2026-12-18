namespace SplashTheMusical.Diagrams.Agentflow;

/// <summary>
/// An agentflow diagram without the styling <see cref="StrictStyling"/> drops: the <c>classDef</c> classes, the
/// declarations of <c>style</c> and <c>linkStyle</c>, <c>linkStyle default</c>, and the classes of nodes, edges and
/// flows outside the allowed ones. An edge keeps its curve, because the model does not say whether <c>linkStyle</c>
/// or its <c>@{ curve }</c> set it.
/// </summary>
internal static class AgentflowStrict
{
	public static AgentflowDocument Strip(AgentflowDocument document, StrictStyler styler)
	{
		var copy = document.CopyPreambleTo(new AgentflowDocument { Direction = document.Direction });
		foreach (var definition in document.Classes)
		{
			styler.Drop("classDef " + definition.Id);
		}

		if (document.DefaultEdgeStyles is not null || document.DefaultInterpolate is not null)
		{
			styler.Drop("linkStyle default");
		}

		copy.GlobalNodes.AddRange(document.GlobalNodes);
		foreach (var node in document.Nodes)
		{
			copy.Nodes.Add(Node(node, styler));
		}

		for (var i = 0; i < document.Edges.Count; i++)
		{
			copy.Edges.Add(Edge(document.Edges[i], i, styler));
		}

		foreach (var flow in document.Flows)
		{
			var classes = styler.Classes(flow.Classes, flow.Id)!;
			if (ReferenceEquals(classes, flow.Classes))
			{
				copy.Flows.Add(flow);
				continue;
			}

			var styled = new AgentflowFlow(flow.Id)
			{
				Title = flow.Title,
				LabelType = flow.LabelType,
				Nodes = flow.Nodes,
				Direction = flow.Direction,
				Metadata = flow.Metadata,
				Classes = classes,
			};
			copy.Flows.Add(styled);
		}

		return copy;
	}

	private static AgentflowNode Node(AgentflowNode node, StrictStyler styler)
	{
		if (node.Styles.Count > 0)
		{
			styler.Drop("style on " + node.Id);
		}

		var classes = styler.Classes(node.Classes, node.Id)!;
		if (node.Styles.Count == 0 && ReferenceEquals(classes, node.Classes))
		{
			return node;
		}

		return new AgentflowNode(node.Id)
		{
			Label = node.Label,
			LabelType = node.LabelType,
			Shape = node.Shape,
			IsConnector = node.IsConnector,
			Metadata = node.Metadata,
			Classes = classes,
			Link = node.Link,
			LinkTarget = node.LinkTarget,
			Tooltip = node.Tooltip,
		};
	}

	private static AgentflowEdge Edge(AgentflowEdge edge, int index, StrictStyler styler)
	{
		if (edge.Styles is not null)
		{
			styler.Drop("linkStyle " + index.ToString(System.Globalization.CultureInfo.InvariantCulture));
		}

		var classes = styler.Classes(edge.Classes, edge.Id)!;
		if (edge.Styles is null && ReferenceEquals(classes, edge.Classes))
		{
			return edge;
		}

		return new AgentflowEdge(edge.Start, edge.End, edge.Id)
		{
			IsUserDefinedId = edge.IsUserDefinedId,
			Kind = edge.Kind,
			Length = edge.Length,
			Label = edge.Label,
			LabelType = edge.LabelType,
			Metadata = edge.Metadata,
			Classes = classes,
			Interpolate = edge.Interpolate,
		};
	}
}
