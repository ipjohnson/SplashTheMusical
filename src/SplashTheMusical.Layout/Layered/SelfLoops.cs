namespace SplashTheMusical.Layout.Layered;

/// <summary>
/// S7 of <c>docs/layered-layout/design.md</c>: the route of every self loop once <see cref="Placement"/> has placed the
/// vertices and sized the containers. A loop leaves and enters its node on the side that comes before it across the
/// layout direction, as an edge between two ports of one side does in Schulze, Spönemann and von Hanxleden (2014). It
/// runs out from the side, along it and back, with 2 bends. The loops of one node nest in model order, the first
/// innermost, each <see cref="Distance"/> beyond the one before and its labels, which is the room
/// <see cref="Placement.Vertices.Loops"/> keeps for the loops of a leaf.
/// </summary>
internal static class SelfLoops
{
	/// <summary>What the rule takes from the side's length before it spreads the loops' ends over it.</summary>
	public const double Inset = 24;

	/// <summary>
	/// Sets <see cref="LayeredGraphEdge.Route"/> of every self loop of a node other than the root, in the root's
	/// coordinates, with the box of each of its labels. The 2k ends of a node's k loops are spread
	/// (s − <see cref="Inset"/>) / (2k + 1) apart on the side of length s, the first loop's two in the middle and the
	/// last loop's outermost, and each loop starts at the end with the lesser coordinate. The sized labels of a loop sit
	/// outside it, each ending <see cref="Placement.EndLabelSpacing"/> from it, one after another along the side in the
	/// order of the edge's labels and centred on the node, as the four labelled loops of
	/// <c>state/mermaider-compat-state-multiple-self-loops</c> and the centre, tail and head labels of
	/// <c>class/mermaider-i86-self-relation</c> are. The probe file <c>self-loop.txt</c>,
	/// <c>flowchart/e2e-flowchart-visual-check-should-render-self-loops-in-non-tb-directions</c> and
	/// <c>flowchart/e2e-flowchart-visual-check-should-render-self-loops</c>, whose containers <c>D</c> and <c>C1</c> have
	/// loops, show the ends. A leaf's box is where <paramref name="geometry"/> put it, and a container's is its box in
	/// <see cref="LayeredGraph.Nodes"/>.
	/// </summary>
	public static void Run(LayeredGraph graph, Placement.Geometry geometry)
	{
		var any = false;
		for (var e = 0; e < graph.Edges.Count; e++)
		{
			any |= IsLoop(graph.Edges[e]) && graph.Edges[e].Source != LayeredGraph.Root;
		}

		if (!any)
		{
			return;
		}

		var loops = new Dictionary<int, List<LayeredGraphEdge>>();
		foreach (var edge in graph.Edges)
		{
			if (IsLoop(edge) && edge.Source != LayeredGraph.Root)
			{
				(loops.TryGetValue(edge.Source, out var list) ? list : loops[edge.Source] = []).Add(edge);
			}
		}

		var horizontal = geometry.Direction is LayeredDirection.Right or LayeredDirection.Left;
		var root = graph.Nodes[LayeredGraph.Root].Id;
		foreach (var (node, edges) in loops)
		{
			var (left, top, width, height) = Box(graph, geometry, node);
			var (side, sideStart, length) = horizontal ? (top, left, width) : (left, top, height);
			var gap = (length - Inset) / ((2 * edges.Count) + 1);
			var middle = sideStart + (length / 2);
			var distance = Distance(graph, node);
			var reach = side;
			for (var i = 0; i < edges.Count; i++)
			{
				var edge = edges[i];
				var first = sideStart + (Inset / 2) + ((edges.Count - i) * gap);
				var last = sideStart + (Inset / 2) + ((edges.Count + i + 1) * gap);
				var line = reach - distance;
				LayeredPoint Point(double across, double along) => horizontal ? new(along, across) : new(across, along);
				var points = new List<LayeredPoint> { Point(side, first), Point(line, first), Point(line, last), Point(side, last) };
				reach = line;
				var boxes = new List<LayeredBox>(edge.Labels.Length);
				var stack = edge.Labels.Where(Labels.Sized).Sum(l => horizontal ? l.Width : l.Height);
				var cursor = middle - (stack / 2);
				var near = reach - Placement.EndLabelSpacing;
				foreach (var label in edge.Labels)
				{
					if (!Labels.Sized(label))
					{
						boxes.Add(default);
						continue;
					}

					var (across, along) = horizontal ? (label.Height, label.Width) : (label.Width, label.Height);
					var box = new LayeredBox(near - across, cursor, across, along);
					boxes.Add(horizontal ? new LayeredBox(box.Y, box.X, box.Height, box.Width) : box);
					cursor += along;
					reach = Math.Min(reach, near - across);
				}

				edge.Route = new LayeredRoute(root, points, boxes);
			}
		}
	}

	/// <summary>Whether the edge is a self loop: its source and its target are one node.</summary>
	public static bool IsLoop(LayeredGraphEdge edge) => edge.Source == edge.Target;

	/// <summary>
	/// How far a loop runs out from the one inside it, or from its node: the space between a node and an edge,
	/// <see cref="Placement.Spacing.EdgeNode"/>, of the graph that holds the node. That is 20 at the root's base value of
	/// 40, and 12 in a container whose base value is 24, as the loops of <c>D1</c> and <c>D</c> in
	/// <c>flowchart/e2e-flowchart-visual-check-should-render-self-loops</c> show.
	/// </summary>
	public static double Distance(LayeredGraph graph, int node) => new Placement.Spacing(graph.Nodes[graph.Nodes[node].Parent].Options!).EdgeNode;

	/// <summary>The node's box in the root's coordinates.</summary>
	private static (double Left, double Top, double Width, double Height) Box(LayeredGraph graph, Placement.Geometry geometry, int node)
	{
		if (graph.IsLeaf(node))
		{
			var vertices = geometry.Vertices;
			var a = geometry.Point(geometry.Centre[node] - (vertices.Across[node] / 2), geometry.Along[node]);
			var b = geometry.Point(geometry.Centre[node] + (vertices.Across[node] / 2), geometry.Along[node] + vertices.Along[node]);
			return (Math.Min(a.X, b.X), Math.Min(a.Y, b.Y), Math.Abs(b.X - a.X), Math.Abs(b.Y - a.Y));
		}

		var (x, y) = (0.0, 0.0);
		for (var n = node; n >= 0; n = graph.Nodes[n].Parent)
		{
			x += graph.Nodes[n].X;
			y += graph.Nodes[n].Y;
		}

		return (x, y, graph.Nodes[node].Width, graph.Nodes[node].Height);
	}
}
