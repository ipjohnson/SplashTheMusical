namespace SplashTheMusical.Layout.Dagre;

/// <summary>
/// A port of dagre's <c>rank/feasible-tree.js</c>. Builds a spanning tree of tight edges, edges whose length is their
/// minlen, and shifts the ranks of the graph's nodes to make it.
/// </summary>
internal static class FeasibleTree
{
	public static SpanningTree Find(LayoutGraph g)
	{
		var t = g.Scratch.SpanningTree(g);
		var start = g.FirstNode();
		var size = g.NodeCount;
		Add(t, g, start);

		while (TightTree(t, g) < size)
		{
			var edge = FindMinSlackEdge(t, g);
			var delta = t.Contains(g.EdgeV(edge)) ? Rank.Slack(g, edge) : -Rank.Slack(g, edge);

			// The tree never loses a node, so its handles are 0 to its count, and each node's shift is its own.
			for (var v = 0; v < t.Count; v++)
			{
				g.Check.Tick();
				g.Node(t.G(v)).Rank += delta;
			}
		}

		return t;
	}

	/// <summary>
	/// Grows the tree by tight edges from each of its nodes in the tree's order and returns its size. A node with no
	/// edge out of the tree can add nothing, so its search is skipped. dagre searches from every node of the tree on
	/// every call.
	/// </summary>
	private static int TightTree(SpanningTree t, LayoutGraph g)
	{
		void Dfs(int v)
		{
			if (t.Open[v] == 0)
			{
				return;
			}

			foreach (var e in g.NodeEdges(v))
			{
				g.Check.Tick();
				var edgeV = g.EdgeV(e);
				var w = v == edgeV ? g.EdgeW(e) : edgeV;
				var slack = Rank.Slack(g, e);
				if (!t.Contains(w) && (slack == 0 || double.IsNaN(slack)))
				{
					Add(t, g, w);
					t.AddEdge(t.Of(v), t.Of(w));
					Dfs(w);
				}
			}
		}

		// dagre lists the tree's nodes before the search adds to them.
		var nodes = t.Nodes();
		foreach (var v in nodes)
		{
			g.Check.Tick();
			Dfs(t.G(v));
		}

		return t.Count;
	}

	/// <summary>Adds the node to the tree, and keeps <see cref="SpanningTree.Open"/>, each tree node's count of edges out of the tree.</summary>
	private static void Add(SpanningTree t, LayoutGraph g, int v)
	{
		t.Add(v);
		var open = t.Open;
		foreach (var e in g.NodeEdges(v))
		{
			var edgeV = g.EdgeV(e);
			var w = v == edgeV ? g.EdgeW(e) : edgeV;
			if (w == v)
			{
				continue;
			}

			if (t.Contains(w))
			{
				open[w]--;
			}
			else
			{
				open[v]++;
			}
		}
	}

	/// <summary>lodash's <c>_.minBy</c> of the slack of the edges with one end in the tree: the first smallest.</summary>
	private static int FindMinSlackEdge(SpanningTree t, LayoutGraph g)
	{
		var best = -1;
		var bestSlack = double.NaN;
		foreach (var e in g.WalkEdges())
		{
			g.Check.Tick();
			if (t.Contains(g.EdgeV(e)) != t.Contains(g.EdgeW(e)))
			{
				var slack = Rank.Slack(g, e);
				if (!double.IsNaN(slack) && (best < 0 || slack < bestSlack))
				{
					best = e;
					bestSlack = slack;
				}
			}
		}

		return best >= 0 ? best : throw new InvalidOperationException("dagre cannot rank a graph that is not connected.");
	}
}

/// <summary>
/// The undirected tree that <see cref="FeasibleTree"/> builds and <see cref="NetworkSimplex"/> changes. Its nodes have
/// the names of the graph's nodes, so graphlib's key order and its orientation of undirected edges carry over. The
/// values dagre keeps in the tree's labels are arrays by the tree's handles, which a <see cref="DagreScratch"/> keeps
/// from one layout to the next.
/// </summary>
internal sealed class SpanningTree
{
	// The values by the tree's handle, in parts of one array: the graph's node, low, lim, parent, the order of a
	// traversal, whether it has visited the node, and the nodes by lim, which has one more.
	private const int Parts = 7;

	private LayoutGraph? _g;

	// The tree's handle and the count of edges out of the tree of each graph node, in two parts of one array.
	private int[] _byGraph = [];
	private int _graphHandles;
	private int[] _values = [];
	private int _size;
	private double[] _cutValues = [];
	private int[] _nodes = [];
	private int _count;

	/// <summary>The tree's graph, whose labels are all <see cref="TreeLabel.Instance"/>.</summary>
	public Graph<TreeLabel, TreeLabel> Graph { get; private set; } = null!;

	/// <summary>The number of nodes in the tree. A tree node's handle is below it.</summary>
	public int Count => _count;

	/// <summary><see cref="FeasibleTree"/>'s count of each graph node's edges out of the tree, by the graph's handle.</summary>
	public Span<int> Open => _byGraph.AsSpan(_graphHandles, _graphHandles);

	/// <summary><c>initLowLimValues</c>'s low of each tree node.</summary>
	public Span<int> Low => _values.AsSpan(_size, _size);

	public Span<int> Lim => _values.AsSpan(2 * _size, _size);

	/// <summary>The parent of each tree node, or -1 for the root.</summary>
	public Span<int> Parent => _values.AsSpan(3 * _size, _size);

	/// <summary>The nodes of a traversal of the tree, which <see cref="NetworkSimplex"/> fills.</summary>
	public Span<int> Order => _values.AsSpan(4 * _size, _size);

	/// <summary>Whether a traversal of the tree has visited each node, 1 or 0, which <see cref="NetworkSimplex"/> fills.</summary>
	public Span<int> Visited => _values.AsSpan(5 * _size, _size);

	/// <summary>The tree's nodes by their lim, which <see cref="NetworkSimplex.InitLowLimValues"/> sets.</summary>
	public Span<int> ByLim => _values.AsSpan(6 * _size, _size + 1);

	/// <summary>The size of the arrays, which a <see cref="DagreScratch"/> limits.</summary>
	public int Capacity => Graph.Capacity + _byGraph.Length + _values.Length + _cutValues.Length + _nodes.Length;

	/// <summary>Empties the tree for the graph, with the tree graph it is given.</summary>
	public void Reset(LayoutGraph g, Graph<TreeLabel, TreeLabel> tree)
	{
		_g = g;
		Graph = tree;
		_count = 0;
		_graphHandles = g.NodeHandleCount;
		if (_byGraph.Length < 2 * _graphHandles)
		{
			_byGraph = new int[2 * _graphHandles];
		}

		Array.Fill(_byGraph, -1, 0, _graphHandles);
		Array.Clear(_byGraph, _graphHandles, _graphHandles);
		_size = g.NodeCount;
		if (_values.Length < (Parts * _size) + 1)
		{
			_values = new int[(Parts * _size) + 1];
		}

		// A tree has one edge fewer than its nodes, and each exchange adds one more handle.
		if (_cutValues.Length < _size)
		{
			_cutValues = new double[_size];
		}
	}

	/// <summary>Lets go of the graph, keeping the arrays.</summary>
	public void Release() => _g = null;

	public bool Contains(int gv) => _byGraph[gv] >= 0;

	/// <summary>The tree's handle of the graph's node.</summary>
	public int Of(int gv) => _byGraph[gv];

	/// <summary>The graph's node of the tree's node.</summary>
	public int G(int v) => _values[v];

	public void Add(int gv)
	{
		if (_byGraph[gv] >= 0)
		{
			throw new ArgumentException($"Node '{_g!.Name(gv)}' is in the tree.", nameof(gv));
		}

		var v = Graph.AddNode(_g!.Name(gv), _g.ArrayIndex(gv), TreeLabel.Instance);
		_byGraph[gv] = v;
		_values[v] = gv;
		Low[v] = 0;
		Lim[v] = 0;
		Parent[v] = -1;
		_count++;
	}

	/// <summary>Adds the tree edge between the two tree nodes, whose cut value is NaN until it is set, as dagre's is undefined.</summary>
	public void AddEdge(int v, int w)
	{
		var e = Graph.SetEdge(v, w, TreeLabel.Instance);
		if (e >= _cutValues.Length)
		{
			Array.Resize(ref _cutValues, Math.Max(e + 1, _cutValues.Length * 2));
		}

		_cutValues[e] = double.NaN;
	}

	public double CutValue(int e) => _cutValues[e];

	public void SetCutValue(int e, double value) => _cutValues[e] = value;

	/// <summary>The tree's nodes in its order, in an array of the tree that the next call fills again.</summary>
	public ReadOnlySpan<int> Nodes()
	{
		if (_nodes.Length < _count)
		{
			_nodes = new int[Math.Max(_count, _nodes.Length * 2)];
		}

		var nodes = _nodes.AsSpan(0, Graph.NodeCount);
		Graph.CopyNodesTo(nodes);
		return nodes;
	}
}

/// <summary>The label of every node and edge of a <see cref="SpanningTree"/>'s graph, which keeps its values in arrays.</summary>
internal sealed class TreeLabel
{
	public static readonly TreeLabel Instance = new();

	private TreeLabel()
	{
	}
}
