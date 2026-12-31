using SplashTheMusical.Layout.Elk;

namespace SplashTheMusical.Diagrams.Flowchart;

/// <summary>The result of an ELK layout as the output step of <see cref="FlowchartElk"/> reads it.</summary>
internal sealed class ElkResult(IReadOnlyDictionary<string, ElkResultBox> nodes, IReadOnlyDictionary<string, ElkResultRoute> edges)
{
	/// <summary>
	/// The box of every node, the root included, with x and y relative to the node's parent, by its id in the graph. Empty
	/// for a result <see cref="From"/> reads, whose boxes are on the graph's nodes.
	/// </summary>
	public IReadOnlyDictionary<string, ElkResultBox> Nodes { get; } = nodes;

	/// <summary>The route of every edge, by its id.</summary>
	public IReadOnlyDictionary<string, ElkResultRoute> Edges { get; } = edges;

	private static Dictionary<string, ElkResultBox> NoNodes => [];

	/// <summary>Whether each node's box is on the <see cref="ElkGraphNode.Engine"/> of its node, as <see cref="From"/> leaves it.</summary>
	private bool OnEngineNodes { get; init; }

	/// <summary>
	/// The result an <see cref="IElkLayoutEngine"/> wrote into <paramref name="graph"/>, which
	/// <see cref="FlowchartElk.EngineGraph"/> built: every edge's first section with its labels' boxes in the order of the
	/// edge's labels, and each node's box on its node's <see cref="ElkGraphNode.Engine"/>. An edge without sections has no
	/// points, and a value the engine did not set is NaN.
	/// </summary>
	public static ElkResult From(ElkNode graph)
	{
		ArgumentNullException.ThrowIfNull(graph);
		var edges = new Dictionary<string, ElkResultRoute>(CountEdges(graph), StringComparer.Ordinal);
		ReadEdges(graph, edges);
		return new ElkResult(NoNodes, edges) { OnEngineNodes = true };
	}

	/// <summary>The box of <paramref name="node"/> of <paramref name="graph"/>, relative to its parent, or false when the layout has none.</summary>
	public bool TryGetBox(ElkGraph graph, ElkGraphNode node, out ElkResultBox box)
	{
		if (!OnEngineNodes)
		{
			return Nodes.TryGetValue(graph.EngineId(node), out box);
		}

		if (node.Engine is { } engine)
		{
			box = Box(engine.X, engine.Y, engine.Width, engine.Height);
			return true;
		}

		box = default;
		return false;
	}

	private static int CountEdges(ElkNode node)
	{
		var edges = node.Edges?.Count ?? 0;
		if (node.Children is { } children)
		{
			for (var i = 0; i < children.Count; i++)
			{
				edges += CountEdges(children[i]);
			}
		}

		return edges;
	}

	private static void ReadEdges(ElkNode node, Dictionary<string, ElkResultRoute> edges)
	{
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
			for (var i = 0; i < children.Count; i++)
			{
				ReadEdges(children[i], edges);
			}
		}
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

internal readonly struct ElkResultBox(double x, double y, double width, double height)
{
	public double X { get; } = x;

	public double Y { get; } = y;

	public double Width { get; } = width;

	public double Height { get; } = height;
}

internal sealed class ElkResultRoute(string container, IReadOnlyList<ElkPoint> points, IReadOnlyList<ElkResultBox> labels)
{
	/// <summary>The id of the node whose coordinates the points and labels are in.</summary>
	public string Container { get; } = container;

	/// <summary>The route's start, bends and end.</summary>
	public IReadOnlyList<ElkPoint> Points { get; } = points;

	/// <summary>The box of each label of the edge, in the order of the edge's labels.</summary>
	public IReadOnlyList<ElkResultBox> Labels { get; } = labels;
}
