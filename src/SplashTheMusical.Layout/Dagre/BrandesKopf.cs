namespace SplashTheMusical.Layout.Dagre;

/// <summary>
/// A port of dagre's <c>position/bk.js</c>, coordinate assignment after Brandes and Köpf, "Fast and Simple Horizontal
/// Coordinate Assignment". Nodes are the handles of the graph without its clusters, so per-node state is held in
/// arrays indexed by handle. The arrays come from the layout's <see cref="PositionScratch"/>.
/// </summary>
internal static class BrandesKopf
{
	private static readonly string[] Alignments = BuildAlignments();

	private static string[] BuildAlignments() => ["ul", "ur", "dl", "dr"];

	/// <summary>
	/// The x of each node of the layering, indexed by handle. A handle outside the layering holds NaN. The array belongs
	/// to the layout's scratch, so the caller reads it before the next layout.
	/// </summary>
	public static double[] PositionX(LayoutGraph g, int[][] layering)
	{
		var size = 0;
		foreach (var layer in layering)
		{
			foreach (var v in layer)
			{
				size = Math.Max(size, v + 1);
			}
		}

		var scratch = g.Scratch.Position;
		var conflicts = scratch.Conflicts;
		conflicts.Clear();
		FindType1Conflicts(g, layering, conflicts);
		FindType2Conflicts(g, layering, conflicts);

		// dagre turns the layering for each alignment: its ranks reversed to align down, and each rank reversed to
		// align right. Turned reads the layering that way in place.
		var xss = new double[4][];
		for (var vert = 0; vert < 2; vert++)
		{
			var up = vert == 0;
			for (var horiz = 0; horiz < 2; horiz++)
			{
				g.Check.Now();
				var right = horiz == 1;
				var adjusted = new Turned(layering, reverseLayers: !up, reverseNodes: right);
				var (root, align) = VerticalAlignment(g, adjusted, conflicts, up, size, scratch);
				var xs = HorizontalCompaction(g, adjusted, root, align, right, size, scratch.Xs((vert * 2) + horiz, size), scratch.Blocks);
				if (right)
				{
					for (var v = 0; v < size; v++)
					{
						xs[v] = -xs[v];
					}
				}

				xss[(vert * 2) + horiz] = xs;
			}
		}

		g.Check.Now();
		var smallestWidth = FindSmallestWidthAlignment(g, layering, xss);
		AlignCoordinates(layering, xss, smallestWidth, size);
		g.Check.Now();
		return Balance(layering, xss, g.Label.Align, scratch.Balanced(size));
	}

	/// <summary>
	/// Marks each edge where a non-inner segment crosses an inner segment, one whose ends are both dummies. Each rank
	/// is scanned against the one before it.
	/// </summary>
	private static void FindType1Conflicts(LayoutGraph g, int[][] layering, HashSet<(int, int)> conflicts)
	{
		for (var l = 1; l < layering.Length; l++)
		{
			var prevLayer = layering[l - 1];
			var layer = layering[l];
			var k0 = 0;
			var scanPos = 0;
			var lastNode = layer.Length > 0 ? layer[^1] : -1;
			for (var i = 0; i < layer.Length; i++)
			{
				g.Check.Tick();
				var v = layer[i];
				var w = FindOtherInnerSegmentNode(g, v);
				var k1 = w >= 0 ? g.Node(w).Order : prevLayer.Length;
				if (w >= 0 || v == lastNode)
				{
					for (var j = scanPos; j <= i; j++)
					{
						g.Check.Tick();
						var scanNode = layer[j];
						foreach (var u in g.Predecessors(scanNode))
						{
							var uLabel = g.Node(u);
							var uPos = uLabel.Order;
							if ((uPos < k0 || k1 < uPos) && !(uLabel.Dummy is not null && g.Node(scanNode).Dummy is not null))
							{
								AddConflict(conflicts, u, scanNode);
							}
						}
					}

					scanPos = i + 1;
					k0 = k1;
				}
			}
		}
	}

	/// <summary>
	/// Marks each inner segment that crosses a cluster's border. dagre runs the last scan of a rank inside the loop over
	/// its nodes, and starts it from an undefined north border, which NaN stands for here.
	/// </summary>
	private static void FindType2Conflicts(LayoutGraph g, int[][] layering, HashSet<(int, int)> conflicts)
	{
		for (var l = 1; l < layering.Length; l++)
		{
			var north = layering[l - 1];
			var south = layering[l];
			var prevNorthPos = -1.0;
			var nextNorthPos = double.NaN;
			var southPos = 0;
			for (var southLookahead = 0; southLookahead < south.Length; southLookahead++)
			{
				g.Check.Tick();
				var v = south[southLookahead];
				if (g.Node(v).Dummy == "border")
				{
					var predecessors = g.Predecessors(v);
					if (predecessors.Length > 0)
					{
						nextNorthPos = g.Node(predecessors[0]).Order;
						Scan(g, south, southPos, southLookahead, prevNorthPos, nextNorthPos, conflicts);
						southPos = southLookahead;
						prevNorthPos = nextNorthPos;
					}
				}

				Scan(g, south, southPos, south.Length, nextNorthPos, north.Length, conflicts);
			}
		}
	}

	private static void Scan(LayoutGraph g, int[] south, int southPos, int southEnd, double prevNorthBorder, double nextNorthBorder, HashSet<(int, int)> conflicts)
	{
		for (var i = southPos; i < southEnd; i++)
		{
			g.Check.Tick();
			var v = south[i];
			if (g.Node(v).Dummy is null)
			{
				continue;
			}

			foreach (var u in g.Predecessors(v))
			{
				var uNode = g.Node(u);
				if (uNode.Dummy is not null && (uNode.Order < prevNorthBorder || uNode.Order > nextNorthBorder))
				{
					AddConflict(conflicts, u, v);
				}
			}
		}
	}

	/// <summary>The first predecessor of a dummy that is a dummy too, or -1.</summary>
	private static int FindOtherInnerSegmentNode(LayoutGraph g, int v)
	{
		if (g.Node(v).Dummy is null)
		{
			return -1;
		}

		foreach (var u in g.Predecessors(v))
		{
			if (g.Node(u).Dummy is not null)
			{
				return u;
			}
		}

		return -1;
	}

	private static void AddConflict(HashSet<(int, int)> conflicts, int v, int w) =>
		conflicts.Add(v < w ? (v, w) : (w, v));

	private static bool HasConflict(HashSet<(int, int)> conflicts, int v, int w) =>
		conflicts.Contains(v < w ? (v, w) : (w, v));

	/// <summary>
	/// Aligns each node with a median neighbour into a block, unless the edge to it is a conflict or an earlier node of
	/// the rank aligned with a neighbour after it. Positions are the layering's, which the caller has turned for the
	/// alignment.
	/// </summary>
	private static (int[] Root, int[] Align) VerticalAlignment(LayoutGraph g, Turned layering, HashSet<(int, int)> conflicts, bool up, int size, PositionScratch scratch)
	{
		var (root, align, pos) = scratch.Alignment(size);
		for (var l = 0; l < layering.Count; l++)
		{
			for (var order = 0; order < layering.Length(l); order++)
			{
				var v = layering[l, order];
				root[v] = v;
				align[v] = v;
				pos[v] = order;
			}
		}

		var ws = scratch.Neighbors;
		for (var l = 0; l < layering.Count; l++)
		{
			var prevIdx = -1;
			for (var order = 0; order < layering.Length(l); order++)
			{
				var v = layering[l, order];
				g.Check.Tick();
				var neighbors = up ? g.Predecessors(v) : g.Successors(v);
				if (neighbors.Length == 0)
				{
					continue;
				}

				// lodash's sortBy on the position, which is stable.
				ws.Clear();
				foreach (var w in neighbors)
				{
					var j = ws.Count;
					ws.Add(w);
					for (; j > 0 && pos[ws[j - 1]] > pos[w]; j--)
					{
						ws[j] = ws[j - 1];
					}

					ws[j] = w;
				}

				var mp = (ws.Count - 1) / 2.0;
				for (int i = (int)Math.Floor(mp), il = (int)Math.Ceiling(mp); i <= il; ++i)
				{
					var w = ws[i];
					if (align[v] == v && prevIdx < pos[w] && !HasConflict(conflicts, v, w))
					{
						align[w] = v;
						align[v] = root[v] = root[w];
						prevIdx = pos[w];
					}
				}
			}
		}

		return (root, align);
	}

	/// <summary>
	/// dagre's compaction, which differs from Brandes and Köpf's. It builds a graph of the blocks, gives each block the
	/// smallest x its predecessors allow, then moves it to the largest x its successors allow, unless it is a cluster's
	/// border on the side the alignment leans to.
	/// </summary>
	/// <param name="xs">The result, each NaN.</param>
	private static double[] HorizontalCompaction(LayoutGraph g, Turned layering, int[] root, int[] align, bool reverseSep, int size, double[] xs, BlockGraph blocks)
	{
		blocks.Start(size);
		var label = g.Label;
		for (var l = 0; l < layering.Count; l++)
		{
			var u = -1;
			for (var order = 0; order < layering.Length(l); order++)
			{
				var v = layering[l, order];
				g.Check.Tick();
				var vRoot = root[v];
				blocks.SetNode(vRoot);
				if (u >= 0)
				{
					blocks.SetEdgeMax(root[u], vRoot, Sep(g, label.NodeSep, label.EdgeSep, reverseSep, v, u));
				}

				u = v;
			}
		}

		blocks.Iterate(forward: false, xs, g, borderType: null);
		blocks.Iterate(forward: true, xs, g, reverseSep ? "borderLeft" : "borderRight");

		for (var l = 0; l < layering.Count; l++)
		{
			for (var order = 0; order < layering.Length(l); order++)
			{
				var v = align[layering[l, order]];
				xs[v] = xs[root[v]];
			}
		}

		return xs;
	}

	/// <summary>The alignment whose nodes span the least width. The first wins a tie, as lodash's <c>_.minBy</c> keeps it.</summary>
	private static int FindSmallestWidthAlignment(LayoutGraph g, int[][] layering, double[][] xss)
	{
		var best = -1;
		var bestWidth = double.NaN;
		for (var a = 0; a < xss.Length; a++)
		{
			var max = double.NegativeInfinity;
			var min = double.PositiveInfinity;
			foreach (var layer in layering)
			{
				foreach (var v in layer)
				{
					g.Check.Tick();
					var halfWidth = g.Node(v).Width / 2;
					max = Math.Max(xss[a][v] + halfWidth, max);
					min = Math.Min(xss[a][v] - halfWidth, min);
				}
			}

			var width = max - min;
			if (!double.IsNaN(width) && (best < 0 || width < bestWidth))
			{
				best = a;
				bestWidth = width;
			}
		}

		return best;
	}

	/// <summary>
	/// Shifts the left alignments so their smallest x is the narrowest alignment's, and the right alignments so their
	/// largest x is its.
	/// </summary>
	private static void AlignCoordinates(int[][] layering, double[][] xss, int alignTo, int size)
	{
		var (alignToMin, alignToMax) = alignTo >= 0 ? Extremes(layering, xss[alignTo]) : (double.NaN, double.NaN);
		for (var a = 0; a < xss.Length; a++)
		{
			if (a == alignTo)
			{
				continue;
			}

			var (min, max) = Extremes(layering, xss[a]);
			var delta = a % 2 == 0 ? alignToMin - min : alignToMax - max;
			if (delta != 0 && !double.IsNaN(delta))
			{
				var xs = xss[a];
				for (var v = 0; v < size; v++)
				{
					xs[v] += delta;
				}
			}
		}
	}

	/// <summary>The graph's align alignment, or the mean of the two middle values of the four alignments.</summary>
	/// <param name="result">The result, each NaN.</param>
	private static double[] Balance(int[][] layering, double[][] xss, string? align, double[] result)
	{
		var chosen = -1;
		if (align is not null)
		{
			chosen = Array.IndexOf(Alignments, align.ToLowerInvariant());
			if (chosen < 0)
			{
				throw new InvalidOperationException($"dagre has no alignment '{align}'.");
			}
		}

		Span<double> values = stackalloc double[4];
		foreach (var layer in layering)
		{
			foreach (var v in layer)
			{
				if (chosen >= 0)
				{
					result[v] = xss[chosen][v];
					continue;
				}

				for (var a = 0; a < 4; a++)
				{
					values[a] = xss[a][v];
				}

				values.Sort();
				result[v] = (values[1] + values[2]) / 2;
			}
		}

		return result;
	}

	/// <summary>lodash's <c>_.min</c> and <c>_.max</c> of the layering's x values, which skip NaN.</summary>
	private static (double Min, double Max) Extremes(int[][] layering, double[] xs)
	{
		var min = double.NaN;
		var max = double.NaN;
		foreach (var layer in layering)
		{
			foreach (var v in layer)
			{
				var x = xs[v];
				if (double.IsNaN(x))
				{
					continue;
				}

				if (double.IsNaN(min) || x < min)
				{
					min = x;
				}

				if (double.IsNaN(max) || x > max)
				{
					max = x;
				}
			}
		}

		return (min, max);
	}

	/// <summary>
	/// The least distance between the centres of v and the node w before it in the rank: half of each width, half of
	/// each one's separation, and the offset of an edge label that sits to one side of its dummy.
	/// </summary>
	private static double Sep(LayoutGraph g, double nodeSep, double edgeSep, bool reverseSep, int v, int w)
	{
		var vLabel = g.Node(v);
		var wLabel = g.Node(w);
		var sum = vLabel.Width / 2;
		var delta = 0.0;
		switch (vLabel.LabelPos?.ToLowerInvariant())
		{
			case "l":
				delta = -vLabel.Width / 2;
				break;
			case "r":
				delta = vLabel.Width / 2;
				break;
		}

		if (delta != 0 && !double.IsNaN(delta))
		{
			sum += reverseSep ? delta : -delta;
		}

		delta = 0;
		sum += (vLabel.Dummy is not null ? edgeSep : nodeSep) / 2;
		sum += (wLabel.Dummy is not null ? edgeSep : nodeSep) / 2;
		sum += wLabel.Width / 2;
		switch (wLabel.LabelPos?.ToLowerInvariant())
		{
			case "l":
				delta = wLabel.Width / 2;
				break;
			case "r":
				delta = -wLabel.Width / 2;
				break;
		}

		if (delta != 0 && !double.IsNaN(delta))
		{
			sum += reverseSep ? delta : -delta;
		}

		return sum;
	}

	/// <summary>The layering as dagre turns it for an alignment, read in place.</summary>
	private readonly struct Turned(int[][] layering, bool reverseLayers, bool reverseNodes)
	{
		public int Count => layering.Length;

		public int Length(int layer) => Row(layer).Length;

		public int this[int layer, int order]
		{
			get
			{
				var row = Row(layer);
				return row[reverseNodes ? row.Length - 1 - order : order];
			}
		}

		private int[] Row(int layer) => layering[reverseLayers ? layering.Length - 1 - layer : layer];
	}

	/// <summary>
	/// The block graph of <c>buildBlockGraph</c>: a simple directed graph over block roots whose edge weight is the
	/// largest separation between the two blocks on any rank. <see cref="Start"/> empties it for the next alignment and
	/// keeps its buffers.
	/// </summary>
	internal sealed class BlockGraph
	{
		private readonly List<int> _nodes = [];
		private readonly Dictionary<(int, int), int> _edgeIndex = [];
		private readonly List<(int From, int To, double Weight)> _edges = [];
		private readonly List<int> _stack = [];
		private bool[] _present = [];
		private bool[] _visited = [];
		private List<int>?[] _in = [];
		private List<int>?[] _out = [];
		private int _size;
		private int _mostEdges;

		/// <summary>
		/// The slots of the arrays. The edges count as the most the graph has held, because InauguralSwim refuses a
		/// read of <see cref="List{T}.Capacity"/>.
		/// </summary>
		public long Size => _present.Length + _visited.Length + _in.Length + _out.Length + _mostEdges;

		/// <summary>Empties the graph for blocks of handles below <paramref name="size"/>.</summary>
		public void Start(int size)
		{
			foreach (var v in _nodes)
			{
				_present[v] = false;
				_in[v]?.Clear();
				_out[v]?.Clear();
			}

			_nodes.Clear();
			_edgeIndex.Clear();
			_edges.Clear();
			if (_present.Length < size)
			{
				var length = Math.Max(size, _present.Length * 2);
				_present = new bool[length];
				_visited = new bool[length];
				Array.Resize(ref _in, length);
				Array.Resize(ref _out, length);
			}

			_size = size;
		}

		public void SetNode(int v)
		{
			if (!_present[v])
			{
				_present[v] = true;
				_nodes.Add(v);
			}
		}

		/// <summary>Sets the edge's weight to the larger of the separation and its present weight, or 0 for a new edge.</summary>
		public void SetEdgeMax(int from, int to, double separation)
		{
			SetNode(from);
			SetNode(to);
			if (_edgeIndex.TryGetValue((from, to), out var e))
			{
				_edges[e] = (from, to, Math.Max(separation, _edges[e].Weight));
				return;
			}

			_edgeIndex.Add((from, to), _edges.Count);
			(_in[to] ??= []).Add(_edges.Count);
			(_out[from] ??= []).Add(_edges.Count);
			_edges.Add((from, to, Math.Max(separation, 0)));
			_mostEdges = Math.Max(_mostEdges, _edges.Count);
		}

		/// <summary>
		/// dagre's <c>iterate</c>: a depth-first walk that sets a block after the blocks it depends on, its predecessors
		/// for the first pass and its successors for the second. A block is set again each time it is popped after its
		/// first visit, which leaves its value as it was. The first pass gives each block the smallest x its predecessors
		/// allow, and the second moves a block that is not a border of <paramref name="borderType"/> to the largest x its
		/// successors allow.
		/// </summary>
		public void Iterate(bool forward, double[] xs, LayoutGraph g, string? borderType)
		{
			_stack.Clear();
			_stack.AddRange(_nodes);
			Array.Clear(_visited, 0, _size);
			while (_stack.Count > 0)
			{
				var elem = _stack[^1];
				_stack.RemoveAt(_stack.Count - 1);
				if (_visited[elem])
				{
					if (forward)
					{
						Push(elem, xs, g, borderType);
					}
					else
					{
						Pull(elem, xs, g);
					}

					continue;
				}

				_visited[elem] = true;
				_stack.Add(elem);
				if ((forward ? _out[elem] : _in[elem]) is { } edges)
				{
					foreach (var e in edges)
					{
						_stack.Add(forward ? _edges[e].To : _edges[e].From);
					}
				}
			}
		}

		private void Pull(int elem, double[] xs, LayoutGraph g)
		{
			g.Check.Tick();
			var acc = 0.0;
			if (_in[elem] is { } edges)
			{
				foreach (var e in edges)
				{
					var (from, _, weight) = _edges[e];
					acc = Math.Max(acc, xs[from] + weight);
				}
			}

			xs[elem] = acc;
		}

		private void Push(int elem, double[] xs, LayoutGraph g, string? borderType)
		{
			g.Check.Tick();
			var min = double.PositiveInfinity;
			if (_out[elem] is { } edges)
			{
				foreach (var e in edges)
				{
					var (_, to, weight) = _edges[e];
					min = Math.Min(min, xs[to] - weight);
				}
			}

			if (min != double.PositiveInfinity && g.Node(elem).BorderType != borderType)
			{
				xs[elem] = Math.Max(xs[elem], min);
			}
		}
	}
}
