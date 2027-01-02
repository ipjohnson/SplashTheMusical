namespace SplashTheMusical.Diagrams.Flowchart;

/// <summary>
/// A flowchart without the styling <see cref="StrictStyling"/> drops: the <c>classDef</c> classes, the declarations of
/// <c>style</c>, the declarations and curves of <c>linkStyle</c>, and the classes of nodes, edges and subgraphs
/// outside the allowed ones. A node's <c>clickable</c> stays while it has a <c>click</c>. An edge whose curve a
/// <c>linkStyle</c> set takes the curve of its <c>@{ curve }</c>, or none.
/// </summary>
internal static class FlowchartStrict
{
	private const string Clickable = "clickable";

	public static FlowchartDocument Strip(FlowchartDocument document, StrictStyler styler)
	{
		var stripped = FlowchartDocument.OfType(document.DiagramType);
		stripped.Keyword = document.Keyword;
		stripped.Direction = document.Direction;
		var copy = document.CopyPreambleTo(stripped);
		foreach (var definition in document.Classes)
		{
			styler.Drop("classDef " + definition.Id);
		}

		if (document.DefaultEdgeStyles is not null || document.DefaultInterpolate is not null)
		{
			styler.Drop("linkStyle default");
		}

		foreach (var node in document.Nodes)
		{
			copy.Nodes.Add(Node(node, styler));
		}

		for (var i = 0; i < document.Edges.Count; i++)
		{
			copy.Edges.Add(Edge(document.Edges[i], i, styler));
		}

		foreach (var subgraph in document.Subgraphs)
		{
			var classes = styler.Classes(subgraph.Classes, subgraph.Id)!;
			var styled = subgraph;
			if (!ReferenceEquals(classes, subgraph.Classes))
			{
				styled = new FlowchartSubgraph(subgraph.Id, subgraph.Title)
				{
					LabelType = subgraph.LabelType,
					Nodes = subgraph.Nodes,
					Direction = subgraph.Direction,
					Classes = classes,
					Metadata = subgraph.Metadata,
					Annotations = subgraph.Annotations,
				};
			}

			copy.Subgraphs.Add(styled);
		}

		return copy;
	}

	private static FlowchartNode Node(FlowchartNode node, StrictStyler styler)
	{
		if (node.Styles.Count > 0)
		{
			styler.Drop("style on " + node.Id);
		}

		var clicks = node.Link is not null || node.Callback is not null;
		var classes = node.Classes;
		if (!classes.TrueForAll(c => styler.Allows(c) || (clicks && c == Clickable)))
		{
			classes = new List<string>(node.Classes.Count);
			foreach (var className in node.Classes)
			{
				if (styler.Allows(className) || (clicks && className == Clickable))
				{
					classes.Add(className);
				}
				else
				{
					styler.Drop($"class {className} on {node.Id}");
				}
			}
		}

		if (node.Styles.Count == 0 && ReferenceEquals(classes, node.Classes))
		{
			return node;
		}

		return new FlowchartNode(node.Id)
		{
			Label = node.Label,
			LabelType = node.LabelType,
			Shape = node.Shape,
			Classes = classes,
			Property = node.Property,
			Link = node.Link,
			LinkTarget = node.LinkTarget,
			Callback = node.Callback,
			CallbackArguments = node.CallbackArguments,
			Tooltip = node.Tooltip,
			Icon = node.Icon,
			Form = node.Form,
			LabelPosition = node.LabelPosition,
			Image = node.Image,
			Constraint = node.Constraint,
			AssetWidth = node.AssetWidth,
			AssetHeight = node.AssetHeight,
			Annotations = node.Annotations,
		};
	}

	private static FlowchartEdge Edge(FlowchartEdge edge, int index, StrictStyler styler)
	{
		if (edge.Styles is not null || edge.CurveSource == FlowchartCurveSource.LinkStyle)
		{
			styler.Drop("linkStyle " + index.ToString(System.Globalization.CultureInfo.InvariantCulture));
		}

		var linkStyleCurve = edge.CurveSource is FlowchartCurveSource.LinkStyle or FlowchartCurveSource.LinkStyleDefault;
		var classes = styler.Classes(edge.Classes, edge.Id)!;
		if (edge.Styles is null && !linkStyleCurve && ReferenceEquals(classes, edge.Classes))
		{
			return edge;
		}

		return new FlowchartEdge(edge.Start, edge.End, edge.Id)
		{
			IsUserDefinedId = edge.IsUserDefinedId,
			Type = edge.Type,
			Stroke = edge.Stroke,
			Length = edge.Length,
			Label = edge.Label,
			LabelType = edge.LabelType,
			Interpolate = linkStyleCurve ? edge.DataCurve : edge.Interpolate,
			CurveSource = linkStyleCurve ? (edge.DataCurve is null ? FlowchartCurveSource.None : FlowchartCurveSource.Data) : edge.CurveSource,
			DataCurve = edge.DataCurve,
			Classes = classes,
			Animate = edge.Animate,
			Animation = edge.Animation,
			Step = edge.Step,
			Annotations = edge.Annotations,
		};
	}
}
