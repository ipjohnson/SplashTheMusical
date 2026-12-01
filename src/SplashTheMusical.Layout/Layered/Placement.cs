namespace SplashTheMusical.Layout.Layered;

/// <summary>
/// S5 of <c>docs/layered-layout/design.md</c>: the coordinates of every leaf and dummy once <see cref="Ordering"/> has
/// ordered the layers. Across the layout direction it is the balanced placement of Brandes and Köpf (2001), with the
/// block graph compaction of the dagre port's <c>BrandesKopf</c>, and with each edge's ends at the ports of S4's rule
/// rather than at the nodes' centres. Along it the layers follow each other with the spacing read from the recordings,
/// and a gap grows by a track for each run of jogging edges that cannot share one. The components of
/// <see cref="ConnectedComponents"/> share the layers, in the order <see cref="Ordering"/> gives them, and are placed in
/// one run: in <c>er/parser-erdiagram-044</c> a lone node follows another component's node of its layer by the node
/// spacing, though that component is wider in another layer.
/// </summary>
internal static class Placement
{
	/// <summary>The space between a node and a head or tail label of its edges along the layout direction.</summary>
	public const double EndLabelSpacing = 4;

	private const double Epsilon = 0.01;

	/// <summary>
	/// Sets <see cref="LayeredGraphNode.X"/> and <see cref="LayeredGraphNode.Y"/> of every node relative to its parent,
	/// and the size of the root and of each container, from the layers and dummies <see cref="Ordering"/> gave. The
	/// layout is the root's padding from the canvas's edges. A container's box is its children's grown by its padding and
	/// header, which S9 replaces.
	/// </summary>
	/// <returns>Where the layers' vertices are, which <see cref="Routing"/> routes the edges through.</returns>
	public static Geometry Run(LayeredGraph graph)
	{
		var root = graph.Nodes[LayeredGraph.Root];
		var options = root.Options!;
		var direction = options.Direction;
		var horizontal = direction is LayeredDirection.Right or LayeredDirection.Left;
		var spacing = new Spacing(options);
		var vertices = new Vertices(graph, horizontal);

		var layers = graph.Layers.Where(l => l.Count > 0).ToList();
		var across = new double[vertices.Count];
		var centre = new double[vertices.Count];
		var breadth = 0.0;
		if (layers.Count > 0)
		{
			var x = BrandesKopf.Run(layers, vertices, spacing);
			var (low, high) = Extent(layers, vertices, x);
			foreach (var layer in layers)
			{
				foreach (var v in layer)
				{
					centre[v] = x[v] - low;
					across[v] = centre[v] - (vertices.Across[v] / 2);
				}
			}

			breadth = high - low;
			vertices.Margins(centre);
		}

		var along = new double[vertices.Count];
		var gaps = new (double Start, double End)[Math.Max(0, layers.Count - 1)];
		var spans = new (double Start, double End)[layers.Count];
		var length = Along(layers, vertices, spacing, centre, along, gaps, spans);

		var padding = options.Padding ?? LayeredPadding.Default;
		var (width, height) = horizontal ? (length, breadth) : (breadth, length);
		root.Width = width + padding.Left + padding.Right;
		root.Height = height + padding.Top + padding.Bottom;
		root.X = 0;
		root.Y = 0;

		var absolute = new (double X, double Y)[graph.Nodes.Count];
		for (var node = 1; node < graph.Nodes.Count; node++)
		{
			if (!graph.IsLeaf(node))
			{
				continue;
			}

			var n = graph.Nodes[node];
			var (a, b) = (across[node], along[node]);
			absolute[node] = direction switch
			{
				LayeredDirection.Up => (padding.Left + a, padding.Top + length - b - n.Height),
				LayeredDirection.Right => (padding.Left + b, padding.Top + a),
				LayeredDirection.Left => (padding.Left + length - b - n.Width, padding.Top + a),
				_ => (padding.Left + a, padding.Top + b),
			};
		}

		SizeContainers(graph, absolute);
		for (var node = 1; node < graph.Nodes.Count; node++)
		{
			var parent = graph.Nodes[node].Parent;
			graph.Nodes[node].X = absolute[node].X - absolute[parent].X;
			graph.Nodes[node].Y = absolute[node].Y - absolute[parent].Y;
		}

		return new Geometry(vertices, layers, centre, along, gaps, spacing, direction, padding, length, spans);
	}

	/// <summary>The least and greatest coordinate across the layout direction that a vertex of the layers covers.</summary>
	private static (double Low, double High) Extent(List<List<int>> layers, Vertices vertices, double[] x)
	{
		var (low, high) = (double.PositiveInfinity, double.NegativeInfinity);
		foreach (var layer in layers)
		{
			foreach (var v in layer)
			{
				low = Math.Min(low, x[v] - (vertices.Across[v] / 2) - vertices.Loops[v]);
				high = Math.Max(high, x[v] + (vertices.Across[v] / 2));
			}
		}

		return (low, high);
	}

	/// <summary>
	/// Sets the start of each vertex along the layout direction, from 0, and returns the length of the layers. A layer is
	/// as long as its longest vertex. A shorter vertex sits against the side of the layer its edges leave from when it
	/// only has edges to the next layer, against the side they enter from when it only has edges from the previous one,
	/// and in the middle otherwise, as the probe files <c>layer-alignment.txt</c> and <c>port-alignment.txt</c> show. The
	/// gap between two layers is the layer spacing, or room for the tracks of the edges that jog between them, which
	/// starts and ends <see cref="Spacing.EdgeNodeBetweenLayers"/> from the layers. The gap before and after a layer
	/// grows by what its nodes' head and tail labels reach beyond it, as in <c>class/parser-classdiagram-036</c>. Each of
	/// <paramref name="gaps"/> is the stretch between two layers, past those labels, that holds the tracks, and each of
	/// <paramref name="spans"/> is a layer with those labels. A centre label's dummy is centred on its layer's span, as
	/// <see cref="Labels.Centred"/> gives.
	/// </summary>
	private static double Along(List<List<int>> layers, Vertices vertices, Spacing spacing, double[] x, double[] along, (double Start, double End)[] gaps, (double Start, double End)[] spans)
	{
		double Offset(int v, double thickness)
		{
			var up = vertices.Up[v] is { Count: > 0 } || vertices.EnteredFromOutside[v];
			var down = vertices.Down[v] is { Count: > 0 } || vertices.LeftToOutside[v];
			return (thickness - vertices.Along[v]) * (up == down ? 0.5 : down ? 1 : 0);
		}

		var start = 0.0;
		for (var i = 0; i < layers.Count; i++)
		{
			var thickness = 0.0;
			foreach (var v in layers[i])
			{
				thickness = Math.Max(thickness, vertices.Along[v]);
			}

			var (before, after) = (0.0, 0.0);
			foreach (var v in layers[i])
			{
				var offset = Offset(v, thickness);
				before = Math.Max(before, vertices.Before[v] - offset);
				after = Math.Max(after, offset + vertices.Along[v] + vertices.After[v] - thickness);
			}

			var spanStart = start;
			start += before;
			start += thickness + after;
			spans[i] = (spanStart, start);
			foreach (var v in layers[i])
			{
				along[v] = vertices.IsDummy[v] && !vertices.IsEdge[v]
					? Labels.Centred(spans[i], vertices.Along[v])
					: spanStart + before + Offset(v, thickness);
			}

			if (i + 1 < layers.Count)
			{
				var tracks = Routing.Tracks(Routing.Jogs(layers[i], vertices, x), spacing.EdgeEdge).Count;
				var edgeNode = spacing.EdgeNodeBetweenLayers;
				var first = Math.Max(edgeNode, layers[i].Max(v => vertices.Inward(v, upper: true) ? vertices.TrackSpacing[v] : 0));
				var last = Math.Max(edgeNode, layers[i + 1].Max(v => vertices.Inward(v, upper: false) ? vertices.TrackSpacing[v] : 0));
				// A cluster beside the gap keeps its own spacing from the edges that cross the gap, even when none of
				// them jogs, as the clusters of flowchart/e2e-flowchart-nightly-check-redux-color-subgraphs-03-should-render-collapsed-subgraph-containers do.
				var gap = tracks > 0 || first > edgeNode || last > edgeNode
					? Math.Max(spacing.BetweenLayers, first + last + (Math.Max(0, tracks - 1) * spacing.EdgeEdge))
					: spacing.BetweenLayers;

				// Routing centres the tracks on the gap's stretch, so the stretch is moved to put the first track the
				// first spacing from the layer.
				gaps[i] = (start + first - edgeNode, start + gap - last + edgeNode);
				start += gap;
			}
		}

		return start;
	}

	/// <summary>
	/// Gives each node with children the box of its children grown by its padding, and by its header and
	/// <see cref="EdgeFreePlacement.HeaderSpacing"/> above them, in the root's coordinates.
	/// </summary>
	private static void SizeContainers(LayeredGraph graph, (double X, double Y)[] absolute)
	{
		for (var node = graph.Nodes.Count - 1; node > 0; node--)
		{
			var container = graph.Nodes[node];
			if (container.Children.Count == 0)
			{
				continue;
			}

			var (left, top, right, bottom) = (double.PositiveInfinity, double.PositiveInfinity, double.NegativeInfinity, double.NegativeInfinity);
			foreach (var child in container.Children)
			{
				var c = graph.Nodes[child];
				left = Math.Min(left, absolute[child].X);
				top = Math.Min(top, absolute[child].Y);
				right = Math.Max(right, absolute[child].X + c.Width);
				bottom = Math.Max(bottom, absolute[child].Y + c.Height);
			}

			var options = container.Options!;
			var padding = options.Padding ?? LayeredPadding.Default;
			var header = options.Header is { Height: > 0 } label ? label.Height + EdgeFreePlacement.HeaderSpacing : 0;
			absolute[node] = (left - padding.Left, top - padding.Top - header);
			container.Width = right - left + padding.Left + padding.Right;
			container.Height = bottom - top + padding.Top + header + padding.Bottom;
		}
	}

	/// <summary>The spacings of the root graph, from its base value where the graph gives none.</summary>
	internal sealed class Spacing(LayeredGraphOptions options)
	{
		/// <summary>Between two nodes of a layer, a centre label's dummy counted as a node.</summary>
		public double NodeNode { get; } = options.NodeNode ?? options.SpacingBase;

		/// <summary>Between a node and an edge's dummy in a layer.</summary>
		public double EdgeNode { get; } = options.SpacingBase / 2;

		/// <summary>Between two edges' dummies in a layer, and between two tracks of jogs.</summary>
		public double EdgeEdge { get; } = options.EdgeEdge ?? options.SpacingBase / 2;

		/// <summary>Between two layers when no edge jogs between them.</summary>
		public double BetweenLayers { get; } = options.SpacingBase;

		/// <summary>Between a layer and the first or last track of the jogs after it.</summary>
		public double EdgeNodeBetweenLayers { get; } = options.EdgeNodeBetweenLayers ?? options.SpacingBase / 2;
	}

	/// <summary>
	/// Where placement put the vertices of the layers, in coordinates across and along the layout direction from the
	/// root's padding, with the layers following each other along it from 0.
	/// </summary>
	/// <param name="Layers">The layers that hold a vertex.</param>
	/// <param name="Centre">The centre of each vertex across the layout direction.</param>
	/// <param name="Along">The start of each vertex along the layout direction.</param>
	/// <param name="Gaps">The stretch between each layer and the next that holds the tracks of the edges that jog there.</param>
	/// <param name="Length">The length of the layers along the layout direction.</param>
	/// <param name="Spans">
	/// The stretch each layer of <paramref name="Layers"/> takes along the layout direction, with the head and tail labels
	/// of its nodes.
	/// </param>
	internal sealed record Geometry(
		Vertices Vertices,
		List<List<int>> Layers,
		double[] Centre,
		double[] Along,
		(double Start, double End)[] Gaps,
		Spacing Spacing,
		LayeredDirection Direction,
		LayeredPadding Padding,
		double Length,
		(double Start, double End)[] Spans)
	{
		/// <summary>The point at <paramref name="across"/> and <paramref name="along"/> in the root's coordinates.</summary>
		public LayeredPoint Point(double across, double along) => Direction switch
		{
			LayeredDirection.Up => new(Padding.Left + across, Padding.Top + Length - along),
			LayeredDirection.Right => new(Padding.Left + along, Padding.Top + across),
			LayeredDirection.Left => new(Padding.Left + Length - along, Padding.Top + across),
			_ => new(Padding.Left + across, Padding.Top + along),
		};
	}

	/// <summary>A piece of an edge between two vertices of neighbouring layers, with its ends' ports.</summary>
	/// <param name="UpperOffset">Where the piece leaves <paramref name="Upper"/>, from its centre across the layout direction.</param>
	internal sealed record Link(int Upper, int Lower, int Edge)
	{
		public double UpperOffset { get; set; }

		public double LowerOffset { get; set; }
	}

	/// <summary>The leaves and dummies of the graph's layers with their sizes and the links between them.</summary>
	internal sealed class Vertices
	{
		public Vertices(LayeredGraph graph, bool horizontal)
		{
			var nodes = graph.Nodes.Count;
			_horizontal = horizontal;
			ModelOrder = graph.ModelOrder;
			PortInset = Ports.Inset(graph.Nodes[LayeredGraph.Root].Options!);
			Count = nodes + graph.Dummies.Count;
			Across = new double[Count];
			Along = new double[Count];
			Before = new double[Count];
			After = new double[Count];
			Loops = new double[Count];
			_overhang = new double[Count];
			IsDummy = new bool[Count];
			IsEdge = new bool[Count];
			Up = new List<int>?[Count];
			Down = new List<int>?[Count];
			Position = new int[Count];
			Edges = graph.Edges;
			EnteredFromOutside = new bool[Count];
			LeftToOutside = new bool[Count];
			TrackSpacing = new double[Count];
			for (var node = 0; node < nodes; node++)
			{
				var n = graph.Nodes[node];
				(Across[node], Along[node]) = horizontal ? (n.Height, n.Width) : (n.Width, n.Height);
				(EnteredFromOutside[node], LeftToOutside[node], TrackSpacing[node]) = (n.EnteredFromOutside, n.LeftToOutside, n.TrackSpacing);
			}

			for (var d = 0; d < graph.Dummies.Count; d++)
			{
				IsDummy[nodes + d] = true;
				IsEdge[nodes + d] = true;
			}

			for (var e = 0; e < graph.Edges.Count; e++)
			{
				var edge = graph.Edges[e];
				if (SelfLoops.IsLoop(edge) && graph.IsLeaf(edge.Source))
				{
					var label = edge.Labels.Where(Labels.Sized).Select(l => horizontal ? l.Height : l.Width).DefaultIfEmpty(-EndLabelSpacing).Max();
					Loops[edge.Source] += SelfLoops.Distance(graph, edge.Source) + label + EndLabelSpacing;
					var stack = edge.Labels.Where(Labels.Sized).Sum(l => horizontal ? l.Width : l.Height);
					_overhang[edge.Source] = Math.Max(_overhang[edge.Source], (stack - Along[edge.Source]) / 2);
					continue;
				}

				if (edge.Dummies.Count == 0 && (!CycleBreaking.Ranked(edge) || graph.Nodes[edge.From].Layer == graph.Nodes[edge.To].Layer))
				{
					continue;
				}

				if (LabelDummy(edge) is { } labelled)
				{
					var label = edge.Labels.First(l => l.Placement == LabelPlacement.Center);
					IsEdge[labelled] = false;
					(Across[labelled], Along[labelled]) = horizontal ? (label.Height, label.Width) : (label.Width, label.Height);
				}

				var first = Links.Count;
				var previous = edge.From;
				foreach (var next in edge.Dummies.Append(edge.To))
				{
					var link = Links.Count;
					Links.Add(new Link(previous, next, e));
					(Down[previous] ??= []).Add(link);
					(Up[next] ??= []).Add(link);
					previous = next;
				}

				foreach (var label in edge.Labels)
				{
					if (label.Placement == LabelPlacement.Center || (horizontal ? label.Width : label.Height) <= 0)
					{
						continue;
					}

					var end = label.Placement == LabelPlacement.Head ? edge.Head : edge.Tail;
					var upper = end == edge.From;
					_endLabels.Add((end, upper, upper ? first : Links.Count - 1, label));
				}
			}

			Margins(null);

			foreach (var layer in graph.Layers)
			{
				for (var i = 0; i < layer.Count; i++)
				{
					Position[layer[i]] = i;
				}
			}

			Ports.Run(this);
		}

		/// <summary>The graph's <see cref="LayeredGraph.ModelOrder"/>.</summary>
		public bool ModelOrder { get; }

		/// <summary>The graph's edges, which <see cref="Link.Edge"/> indexes.</summary>
		public IReadOnlyList<LayeredGraphEdge> Edges { get; }

		/// <summary>Each node's <see cref="LayeredGraphNode.EnteredFromOutside"/>.</summary>
		public bool[] EnteredFromOutside { get; }

		/// <summary>Each node's <see cref="LayeredGraphNode.LeftToOutside"/>.</summary>
		public bool[] LeftToOutside { get; }

		/// <summary>Each node's <see cref="LayeredGraphNode.TrackSpacing"/>, and 0 for a dummy.</summary>
		public double[] TrackSpacing { get; }

		/// <summary>
		/// Whether an edge on the side of the vertex after its layer, when <paramref name="upper"/>, or before it, runs on
		/// inside the vertex to a fixed end, as <see cref="LayeredGraphEdge.SourceOffset"/> and
		/// <see cref="LayeredGraphEdge.TargetOffset"/> give it. An edge that ends on a cluster's border does not, as the
		/// edge from <c>Active</c> to <c>SomethingElse</c> in <c>state/e2e-state-diagram-nightly-check-default-theme</c>.
		/// </summary>
		public bool Inward(int v, bool upper)
		{
			foreach (var l in (upper ? Down[v] : Up[v]) ?? [])
			{
				var edge = Edges[Links[l].Edge];
				var (from, to) = edge.Reversed ? (edge.TargetOffset, edge.SourceOffset) : (edge.SourceOffset, edge.TargetOffset);
				if ((upper ? from : to) is not null)
				{
					return true;
				}
			}

			return false;
		}

		/// <summary>The <see cref="Ports.Inset"/> of the graph's root.</summary>
		public double PortInset { get; }

		private readonly List<(int Node, bool Upper, int Link, LayeredLabel Label)> _endLabels = [];

		private readonly bool _horizontal;

		/// <summary>
		/// How far the labels of each leaf's self loops reach past it on both sides along the layout direction: half of
		/// what the longest stack of one loop's labels is longer than the node. In layout 3 of the probe file
		/// <c>labels.txt</c> the stack is 66 long beside a node 60 long, and the node's layer grows by 3 on each side.
		/// </summary>
		private readonly double[] _overhang;

		public int Count { get; }

		/// <summary>
		/// Sets <see cref="Before"/> and <see cref="After"/> from the head and tail labels of each side of each node, as
		/// <see cref="Labels.Stack"/> places them across from their ends: with <paramref name="centre"/>, the centre of
		/// each vertex across the layout direction, or as if no two of them overlapped when it is null.
		/// </summary>
		public void Margins(double[]? centre)
		{
			var horizontal = _horizontal;
			Array.Clear(Before);
			Array.Clear(After);
			foreach (var side in _endLabels.GroupBy(l => (l.Node, l.Upper)))
			{
				var labels = side.ToList();
				var items = labels.Select(l =>
				{
					var link = Links[l.Link];
					var start = centre is null ? 0 : centre[l.Node] + (l.Upper ? link.UpperOffset : link.LowerOffset) + Labels.EndAcross;
					return (Start: start, Size: horizontal ? l.Label.Height : l.Label.Width, Length: horizontal ? l.Label.Width : l.Label.Height);
				}).ToList();
				var offsets = centre is null ? [.. items.Select(_ => EndLabelSpacing)] : Labels.Stack(items);
				var margin = 0.0;
				for (var i = 0; i < items.Count; i++)
				{
					margin = Math.Max(margin, offsets[i] + items[i].Length);
				}

				if (side.Key.Upper)
				{
					After[side.Key.Node] = Math.Max(After[side.Key.Node], margin);
				}
				else
				{
					Before[side.Key.Node] = Math.Max(Before[side.Key.Node], margin);
				}
			}

			for (var v = 0; v < _overhang.Length; v++)
			{
				Before[v] = Math.Max(Before[v], _overhang[v]);
				After[v] = Math.Max(After[v], _overhang[v]);
			}
		}

		/// <summary>Each vertex's size across the layout direction.</summary>
		public double[] Across { get; }

		/// <summary>Each vertex's size along the layout direction.</summary>
		public double[] Along { get; }

		/// <summary>
		/// The room each node's head and tail labels take along the layout direction on the side of its layer its
		/// edges come from.
		/// </summary>
		public double[] Before { get; }

		/// <summary>The room each node's head and tail labels take on the side of its layer its edges leave from.</summary>
		public double[] After { get; }

		/// <summary>
		/// The room each node's self loops take across the layout direction on the side of the node that comes first:
		/// <see cref="SelfLoops.Distance"/> for each loop, and its widest label's size and <see cref="EndLabelSpacing"/>
		/// when it has a sized label, as in <c>er/parser-erdiagram-004</c>.
		/// </summary>
		public double[] Loops { get; }

		/// <summary>Whether the vertex is a dummy, of an edge or of its centre label.</summary>
		public bool[] IsDummy { get; }

		/// <summary>Whether the vertex is the dummy of an edge, not of a label.</summary>
		public bool[] IsEdge { get; }

		public List<Link> Links { get; } = [];

		/// <summary>The links that enter each vertex from the layer before.</summary>
		public List<int>?[] Up { get; }

		/// <summary>The links that leave each vertex to the layer after.</summary>
		public List<int>?[] Down { get; }

		/// <summary>Each vertex's place in its layer.</summary>
		public int[] Position { get; }

		/// <summary>
		/// The dummy that carries the edge's sized centre label: the middle one of its dummies, the earlier of the two
		/// middle ones when they are even, counted from <see cref="LayeredGraphEdge.From"/>. ELK puts the label there on
		/// all 102 edges of the flat recordings with two dummies or more, reversed or not.
		/// </summary>
		public static int? LabelDummy(LayeredGraphEdge edge) =>
			edge.Dummies.Count > 0 && edge.Labels.Any(l => l.Placement == LabelPlacement.Center && Labels.Sized(l))
				? edge.Dummies[(edge.Dummies.Count - 1) / 2]
				: null;

		/// <summary>
		/// The space between two neighbours of a layer. Two dummies, of edges or labels, are as far apart as two edges,
		/// as the centre labels of <c>er/e2e-er-diagram-visual-check-er-diagram-with-all-relationship-types-neo-look-neo-theme</c>
		/// are. A label's dummy and a node are as far apart as two nodes, as in the probe file <c>label-layer.txt</c>.
		/// </summary>
		public double Space(int a, int b, Spacing spacing) =>
			IsDummy[a] && IsDummy[b] ? spacing.EdgeEdge : IsEdge[a] || IsEdge[b] ? spacing.EdgeNode : spacing.NodeNode;
	}

	/// <summary>
	/// The four alignments of Brandes and Köpf (2001): the type 1 conflicts of their algorithm 1, the vertical alignment
	/// of their algorithm 2, and their balanced combination, the four aligned to the narrowest and each vertex at the
	/// average of its two median coordinates. The compaction is the dagre port's: a longest path through the block graph,
	/// then each block moved towards its successors as far as they allow. A block aligns the ports of the links that join
	/// it, not the centres of its vertices, as in layout 2 of the probe file <c>port-alignment.txt</c>, where <c>b</c>
	/// sits over <c>e</c>'s second end rather than its centre.
	/// </summary>
	internal static class BrandesKopf
	{
		/// <summary>The centre of each vertex of <paramref name="layers"/> across the layout direction.</summary>
		public static double[] Run(List<List<int>> layers, Vertices vertices, Spacing spacing)
		{
			var position = new int[vertices.Count];
			foreach (var layer in layers)
			{
				for (var i = 0; i < layer.Count; i++)
				{
					position[layer[i]] = i;
				}
			}

			var conflicts = Conflicts(layers, vertices, position);
			var results = new double[4][];
			var index = 0;
			foreach (var down in (bool[])[true, false])
			{
				foreach (var leftward in (bool[])[true, false])
				{
					results[index++] = Align(layers, vertices, spacing, position, conflicts, down, leftward);
				}
			}

			var widths = results.Select(r => Extent(layers, vertices, r)).ToArray();
			var smallest = 0;
			for (var i = 1; i < 4; i++)
			{
				if (widths[i].High - widths[i].Low < widths[smallest].High - widths[smallest].Low)
				{
					smallest = i;
				}
			}

			for (var i = 0; i < 4; i++)
			{
				var shift = i % 2 == 0 ? widths[smallest].Low - widths[i].Low : widths[smallest].High - widths[i].High;
				foreach (var layer in layers)
				{
					foreach (var v in layer)
					{
						results[i][v] += shift;
					}
				}
			}

			var x = new double[vertices.Count];
			var four = new double[4];
			foreach (var layer in layers)
			{
				foreach (var v in layer)
				{
					for (var i = 0; i < 4; i++)
					{
						four[i] = results[i][v];
					}

					Array.Sort(four);
					x[v] = (four[1] + four[2]) / 2;
				}
			}

			return x;
		}

		/// <summary>
		/// The links that cross an inner segment, a link between two dummies, and are not one: the type 1 conflicts of
		/// algorithm 1 of Brandes and Köpf.
		/// </summary>
		private static HashSet<int> Conflicts(List<List<int>> layers, Vertices vertices, int[] position)
		{
			var marked = new HashSet<int>();
			bool Inner(int link) => vertices.IsDummy[vertices.Links[link].Upper] && vertices.IsDummy[vertices.Links[link].Lower];
			for (var i = 0; i + 1 < layers.Count; i++)
			{
				var (upper, lower) = (layers[i], layers[i + 1]);
				var k0 = 0;
				var scan = 0;
				for (var l1 = 0; l1 < lower.Count; l1++)
				{
					var inner = vertices.Up[lower[l1]]?.FirstOrDefault(Inner, -1) ?? -1;
					if (l1 != lower.Count - 1 && inner < 0)
					{
						continue;
					}

					var k1 = inner >= 0 ? position[vertices.Links[inner].Upper] : upper.Count - 1;
					for (; scan <= l1; scan++)
					{
						foreach (var link in vertices.Up[lower[scan]] ?? [])
						{
							var k = position[vertices.Links[link].Upper];
							if ((k < k0 || k > k1) && !Inner(link))
							{
								marked.Add(link);
							}
						}
					}

					k0 = k1;
				}
			}

			return marked;
		}

		/// <summary>
		/// One alignment: <paramref name="down"/> aligns each vertex with a median neighbour in the layer before it, else
		/// in the layer after it, and <paramref name="leftward"/> takes the layers from their first vertex, else from
		/// their last. Returns the centre of each vertex.
		/// </summary>
		private static double[] Align(List<List<int>> layers, Vertices vertices, Spacing spacing, int[] position, HashSet<int> conflicts, bool down, bool leftward)
		{
			var sign = leftward ? 1 : -1;
			var count = vertices.Count;
			var root = new int[count];
			var align = new int[count];
			var offset = new double[count];
			var place = new int[count];
			foreach (var layer in layers)
			{
				for (var i = 0; i < layer.Count; i++)
				{
					var v = layer[i];
					(root[v], align[v], offset[v]) = (v, v, 0);
					place[v] = leftward ? i : layer.Count - 1 - i;
				}
			}

			for (var step = 0; step < layers.Count; step++)
			{
				var layer = layers[down ? step : layers.Count - 1 - step];
				var r = -1;
				for (var j = 0; j < layer.Count; j++)
				{
					var v = layer[leftward ? j : layer.Count - 1 - j];
					var links = down ? vertices.Up[v] : vertices.Down[v];
					if (links is not { Count: > 0 })
					{
						continue;
					}

					int Other(int link) => down ? vertices.Links[link].Upper : vertices.Links[link].Lower;
					double OtherOffset(int link) => down ? vertices.Links[link].UpperOffset : vertices.Links[link].LowerOffset;
					double OwnOffset(int link) => down ? vertices.Links[link].LowerOffset : vertices.Links[link].UpperOffset;
					var sorted = links.OrderBy(l => place[Other(l)]).ThenBy(l => sign * OtherOffset(l)).ToList();
					var middle = (sorted.Count - 1) / 2.0;
					for (var m = (int)Math.Floor(middle); m <= (int)Math.Ceiling(middle); m++)
					{
						var link = sorted[m];
						var u = Other(link);
						if (align[v] == v && r < place[u] && !conflicts.Contains(link))
						{
							align[u] = v;
							root[v] = root[u];
							align[v] = root[v];
							offset[v] = offset[u] + (sign * OtherOffset(link)) - (sign * OwnOffset(link));
							r = place[u];
						}
					}
				}
			}

			// The block graph: an edge from the block of each vertex to the block of the next one in its layer, as far
			// apart as their sizes, their space and their offsets in their blocks ask.
			var successors = new Dictionary<int, Dictionary<int, double>>();
			var predecessors = new Dictionary<int, int>();
			foreach (var layer in layers)
			{
				for (var j = 1; j < layer.Count; j++)
				{
					var (a, b) = leftward ? (layer[j - 1], layer[j]) : (layer[layer.Count - j], layer[layer.Count - 1 - j]);
					var loops = leftward ? vertices.Loops[b] : vertices.Loops[a];
					var weight = offset[a] + ((vertices.Across[a] + vertices.Across[b]) / 2) + vertices.Space(a, b, spacing) + loops - offset[b];
					var edges = successors.TryGetValue(root[a], out var e) ? e : successors[root[a]] = [];
					if (!edges.TryGetValue(root[b], out var w))
					{
						predecessors[root[b]] = predecessors.GetValueOrDefault(root[b]) + 1;
						edges[root[b]] = weight;
					}
					else if (weight > w)
					{
						edges[root[b]] = weight;
					}
				}
			}

			var blocks = new List<int>();
			foreach (var layer in layers)
			{
				foreach (var v in layer)
				{
					if (root[v] == v)
					{
						blocks.Add(v);
					}
				}
			}

			var incoming = new Dictionary<int, List<(int Block, double Weight)>>();
			foreach (var (from, edges) in successors)
			{
				foreach (var (to, weight) in edges)
				{
					(incoming.TryGetValue(to, out var list) ? list : incoming[to] = []).Add((from, weight));
				}
			}

			var order = new List<int>();
			var queue = new Queue<int>(blocks.Where(b => !predecessors.ContainsKey(b)));
			var remaining = new Dictionary<int, int>(predecessors);
			while (queue.Count > 0)
			{
				var block = queue.Dequeue();
				order.Add(block);
				if (successors.TryGetValue(block, out var edges))
				{
					foreach (var to in edges.Keys)
					{
						if (--remaining[to] == 0)
						{
							queue.Enqueue(to);
						}
					}
				}
			}

			var xs = new Dictionary<int, double>();
			foreach (var block in order)
			{
				var x = 0.0;
				if (incoming.TryGetValue(block, out var list))
				{
					x = double.NegativeInfinity;
					foreach (var (from, weight) in list)
					{
						x = Math.Max(x, xs[from] + weight);
					}
				}

				xs[block] = x;
			}

			for (var i = order.Count - 1; i >= 0; i--)
			{
				var block = order[i];
				if (!successors.TryGetValue(block, out var edges))
				{
					continue;
				}

				var least = double.PositiveInfinity;
				foreach (var (to, weight) in edges)
				{
					least = Math.Min(least, xs[to] - weight);
				}

				if (least > xs[block])
				{
					xs[block] = least;
				}
			}

			var result = new double[count];
			foreach (var layer in layers)
			{
				foreach (var v in layer)
				{
					result[v] = sign * (xs[root[v]] + offset[v]);
				}
			}

			return result;
		}
	}
}
