namespace SplashTheMusical.Layout.Cose;

/// <summary>A node of mermaid's layout data as its cose-bilkent layout reads it: the id, the measured size and the start.</summary>
internal readonly struct CoseLayoutNode(string id, double width, double height, double? x = null, double? y = null)
{
	public string Id { get; } = id;

	public double Width { get; } = width;

	public double Height { get; } = height;

	/// <summary>The node's <c>x</c>, or <c>null</c> where mermaid leaves it undefined and cytoscape starts at 0.</summary>
	public double? X { get; } = x;

	public double? Y { get; } = y;
}

/// <summary>An edge of mermaid's layout data: its id and the ids of its <c>start</c> and <c>end</c> nodes.</summary>
internal readonly struct CoseLayoutEdge(string id, string start, string end)
{
	public string Id { get; } = id;

	public string Start { get; } = start;

	public string End { get; } = end;
}

/// <summary>A node's centre once the layout ends, as <c>extractPositionedNodes</c> reads it.</summary>
internal readonly struct CosePositionedNode(string id, double x, double y)
{
	public string Id { get; } = id;

	public double X { get; } = x;

	public double Y { get; } = y;
}

/// <summary>
/// An edge's start, middle and end points, as <c>extractPositionedEdges</c> reads them from cytoscape's
/// <c>rscratch</c>.
/// </summary>
internal readonly struct CosePositionedEdge(string id, string source, string target, double startX, double startY, double midX,
	double midY, double endX, double endY)
{
	public string Id { get; } = id;

	public string Source { get; } = source;

	public string Target { get; } = target;

	public double StartX { get; } = startX;

	public double StartY { get; } = startY;

	public double MidX { get; } = midX;

	public double MidY { get; } = midY;

	public double EndX { get; } = endX;

	public double EndY { get; } = endY;
}

/// <summary>
/// mermaid 12.3.0's <c>executeCoseBilkentLayout</c> in <c>rendering-util/layout-algorithms/cose-bilkent</c>:
/// <c>createCytoscapeInstance</c> puts the nodes and edges in a cytoscape graph without compound nodes, sizes each node
/// by its data, and runs cose-bilkent with <c>quality: "proof"</c>. <c>extractPositionedNodes</c> reads each node's
/// position and <c>extractPositionedEdges</c> each edge's points, which cytoscape 3.35.0's renderer computes for the
/// stylesheet's <c>curve-style: bezier</c> on its default node, an ellipse of 30 by 30. The port computes the points of
/// a straight edge, which cytoscape draws for the only edge between two nodes, and refuses a graph where it draws
/// another: two or more edges between the same nodes, or an edge from a node to itself.
/// </summary>
internal static class CoseBilkentLayout
{
	/// <summary>The width and height of cytoscape's default node, whose outline the edges end on.</summary>
	private const double DefaultNodeSize = 30;

	/// <summary>Lays out the layout data's nodes and edges as mermaid's cose-bilkent layout does.</summary>
	/// <param name="random">The random sources, which the layout moves on.</param>
	/// <param name="check">Stops the layout part way, or <c>null</c> for no check.</param>
	/// <exception cref="ArgumentException">Two nodes share an id, or an edge's end is not a node, which cytoscape refuses.</exception>
	/// <exception cref="NotSupportedException">cytoscape draws an edge other than straight.</exception>
	public static (CosePositionedNode[] Nodes, CosePositionedEdge[] Edges) Execute(
		IReadOnlyList<CoseLayoutNode> nodes,
		IReadOnlyList<CoseLayoutEdge> edges,
		CoseRandom random,
		LayoutCheck? check = null)
	{
		ArgumentNullException.ThrowIfNull(nodes);
		ArgumentNullException.ThrowIfNull(edges);
		var index = new Dictionary<string, int>(nodes.Count, StringComparer.Ordinal);
		var inputs = new CoseInputNode[nodes.Count];
		for (var i = 0; i < nodes.Count; i++)
		{
			var node = nodes[i];
			if (!index.TryAdd(node.Id, i))
			{
				throw new ArgumentException($"Two nodes have the id '{node.Id}'.", nameof(nodes));
			}

			var input = new CoseInputNode(node.Width, node.Height, node.X ?? 0, node.Y ?? 0) { Id = node.Id };
			inputs[i] = input;
		}

		var ends = new (int Source, int Target)[edges.Count];
		var pairs = new HashSet<(int, int)>();
		for (var i = 0; i < edges.Count; i++)
		{
			var edge = edges[i];
			if (!index.TryGetValue(edge.Start, out var source) || !index.TryGetValue(edge.End, out var target))
			{
				throw new ArgumentException($"Edge '{edge.Id}' joins '{edge.Start}' and '{edge.End}', which are not both nodes.", nameof(edges));
			}

			if (source == target || !pairs.Add((Math.Min(source, target), Math.Max(source, target))))
			{
				throw new NotSupportedException($"cytoscape draws edge '{edge.Id}' as a bezier curve or a loop, whose points the port does not compute.");
			}

			ends[i] = (source, target);
		}

		var centers = CoseLayout.Run(inputs, ends, CoseOptions.Mermaid, random, check);
		var positioned = new CosePositionedNode[nodes.Count];
		for (var i = 0; i < nodes.Count; i++)
		{
			var center = centers[i];
			positioned[i] = new CosePositionedNode(nodes[i].Id, center.X, center.Y);
		}

		var routed = new CosePositionedEdge[edges.Count];
		for (var i = 0; i < edges.Count; i++)
		{
			var (sx, sy) = centers[ends[i].Source];
			var (tx, ty) = centers[ends[i].Target];
			var (endX, endY) = StraightEnd(sx, sy, tx, ty);
			var (startX, startY) = StraightEnd(tx, ty, sx, sy);
			routed[i] = new CosePositionedEdge(
				edges[i].Id,
				edges[i].Start,
				edges[i].End,
				startX,
				startY,
				(startX + endX + startX + endX) / 4,
				(startY + endY + startY + endY) / 4,
				endX,
				endY);
		}

		return (positioned, routed);
	}

	// findEndpoints of a straight edge without arrows: the point where the line from the other end's centre meets the
	// ellipse of this end, intersectLineEllipse, moved by shortenIntersection by none. A centre inside the other node's
	// ellipse gives no point, and NaN, as cytoscape's undefined does.
	private static (double X, double Y) StraightEnd(double fromX, double fromY, double centerX, double centerY)
	{
		const double radius = DefaultNodeSize / 2;
		var dispX = (centerX - fromX) / radius;
		var dispY = (centerY - fromY) / radius;
		var len = Math.Sqrt(dispX * dispX + dispY * dispY);
		var newLength = len - 1;
		double intersectX = double.NaN;
		double intersectY = double.NaN;
		if (!(newLength < 0))
		{
			var lenProportion = newLength / len;
			intersectX = (centerX - fromX) * lenProportion + fromX;
			intersectY = (centerY - fromY) * lenProportion + fromY;
		}

		var x = intersectX - fromX;
		var y = intersectY - fromY;
		var length = Math.Sqrt(x * x + y * y);
		var lenRatio = (length - 0) / length;
		if (lenRatio < 0)
		{
			lenRatio = 0.00001;
		}

		return (fromX + lenRatio * x, fromY + lenRatio * y);
	}
}
