using SplashTheMusical.Layout.Elk;

namespace SplashTheMusical.Diagrams.Flowchart;

/// <summary>The result of an ELK layout as the output step of <see cref="FlowchartElk"/> reads it.</summary>
/// <param name="Nodes">The box of every node, the root included, with x and y relative to the node's parent, by its id in the graph.</param>
/// <param name="Edges">The route of every edge, by its id.</param>
internal sealed record ElkResult(
	IReadOnlyDictionary<string, ElkResultBox> Nodes,
	IReadOnlyDictionary<string, ElkResultRoute> Edges)
{
	/// <summary>
	/// The result an <see cref="IElkLayoutEngine"/> wrote into <paramref name="graph"/>: every node's box, and every edge's
	/// first section with its labels' boxes in the order of the edge's labels. An edge without sections has no points,
	/// and a value the engine did not set is NaN.
	/// </summary>
	public static ElkResult From(ElkNode graph)
	{
		ArgumentNullException.ThrowIfNull(graph);
		var nodes = new Dictionary<string, ElkResultBox>(StringComparer.Ordinal);
		var edges = new Dictionary<string, ElkResultRoute>(StringComparer.Ordinal);
		var pending = new Stack<ElkNode>();
		pending.Push(graph);
		while (pending.Count > 0)
		{
			var node = pending.Pop();
			nodes.TryAdd(node.Id, Box(node.X, node.Y, node.Width, node.Height));
			if (node.Edges is { } held)
			{
				for (var i = 0; i < held.Count; i++)
				{
					var edge = held[i];
					edges.TryAdd(edge.Id, Route(edge));
				}
			}

			if (node.Children is { } children)
			{
				for (var i = children.Count - 1; i >= 0; i--)
				{
					pending.Push(children[i]);
				}
			}
		}

		return new ElkResult(nodes, edges);
	}

	private static ElkResultRoute Route(ElkEdge edge)
	{
		ElkPoint[] points = [];
		if (edge.Sections is { Count: > 0 } sections)
		{
			var section = sections[0];
			var bends = section.BendPoints;
			var count = bends?.Count ?? 0;
			points = new ElkPoint[count + 2];
			points[0] = section.StartPoint;
			for (var i = 0; i < count; i++)
			{
				points[i + 1] = bends![i];
			}

			points[^1] = section.EndPoint;
		}

		var labels = edge.Labels is { } given ? new ElkResultBox[given.Count] : [];
		for (var i = 0; i < labels.Length; i++)
		{
			var label = edge.Labels![i];
			labels[i] = Box(label.X, label.Y, label.Width, label.Height);
		}

		return new ElkResultRoute(edge.Container ?? "", points, labels);
	}

	private static ElkResultBox Box(double? x, double? y, double? width, double? height) =>
		new(x ?? double.NaN, y ?? double.NaN, width ?? double.NaN, height ?? double.NaN);
}

internal readonly record struct ElkResultBox(double X, double Y, double Width, double Height);

/// <param name="Container">The id of the node whose coordinates the points and labels are in.</param>
/// <param name="Points">The route's start, bends and end.</param>
/// <param name="Labels">The box of each label of the edge, in the order of the edge's labels.</param>
internal sealed record ElkResultRoute(
	string Container,
	IReadOnlyList<ElkPoint> Points,
	IReadOnlyList<ElkResultBox> Labels);
