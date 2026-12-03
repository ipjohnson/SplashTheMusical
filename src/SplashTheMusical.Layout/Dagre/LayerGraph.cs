namespace SplashTheMusical.Layout.Dagre;

/// <summary>
/// A port of dagre's <c>order/build-layer-graph.js</c>: the graph that sorts one rank. It holds the rank's nodes under
/// their clusters, with the rank's top-level nodes under <see cref="RootName"/>, and the edges to the rank before it
/// (<c>inEdges</c>) or after it (<c>outEdges</c>) with their weights summed. Names are the layout graph's, and
/// <see cref="Source"/> gives each node's handle in the layout graph.
/// </summary>
internal sealed class LayerGraph : Graph<LayerNode, LayerEdge>
{
	private int[] _sources = [];

	internal LayerGraph(string rootName, int capacity)
		: base(directed: true, multigraph: false, compound: true, capacity)
	{
		RootName = rootName;
	}

	/// <summary>graphlib's <c>graph().root</c>. The node is only added when a node of the rank is.</summary>
	public string RootName { get; private set; }

	/// <summary>The root node, or -1 when the rank has no node.</summary>
	public int RootNode { get; private set; } = -1;

	/// <summary>Empties the graph for another use of <see cref="DagreScratch"/>, with another root.</summary>
	public void Reset(string rootName)
	{
		Reset(directed: true, multigraph: false, compound: true);
		RootName = rootName;
		RootNode = -1;
	}

	/// <summary>The node's handle in the layout graph, or -1 for the root.</summary>
	public int Source(int v) => _sources[v];

	/// <summary>The layout graph's node handle count when the graph was built, above every <see cref="Source"/>.</summary>
	public int SourceHandleCount { get; private set; }

	/// <summary>
	/// The nodes <see cref="Build"/> takes for each rank from 0 to <paramref name="maxRank"/>, in the layout graph's
	/// order: a node on the rank, or a cluster that spans it. dagre filters every node of the graph for each rank,
	/// which makes the order phase quadratic in the number of nodes.
	/// </summary>
	public static List<int>[] NodesByRank(LayoutGraph g, int maxRank)
	{
		var result = new List<int>[maxRank + 1];
		for (var r = 0; r <= maxRank; r++)
		{
			result[r] = [];
		}

		foreach (var v in g.Nodes())
		{
			g.Check.Tick();
			var node = g.Node(v);
			var low = Math.Max(0, Math.Ceiling(node.MinRank));
			var high = Math.Min(maxRank, Math.Floor(node.MaxRank));
			for (var r = low; r <= high; r++)
			{
				result[(int)r].Add(v);
			}

			var rank = node.Rank;
			if (rank >= 0 && rank <= maxRank && rank == Math.Floor(rank) && !(rank >= low && rank <= high))
			{
				result[(int)rank].Add(v);
			}
		}

		return result;
	}

	/// <param name="nodes">The rank's entry of <see cref="NodesByRank"/>.</param>
	public static LayerGraph Build(LayoutGraph g, List<int> nodes, double rank, bool inEdges)
	{
		string rootName;
		do
		{
			rootName = g.Ids.Next("_root");
		}
		while (g.HasNode(rootName));

		// The rank's nodes, about as many neighbors on the next rank, and the root.
		var result = g.Scratch.LayerGraph(rootName, (2 * nodes.Count) + 1, g.Check);
		var handles = g.Scratch.Handles(g.NodeHandleCount);
		result.SourceHandleCount = g.NodeHandleCount;
		foreach (var v in nodes)
		{
			g.Check.Tick();
			var node = g.Node(v);
			var lv = result.Ensure(g, handles, v);
			var parent = g.Parent(v);
			result.SetParent(lv, parent == Root ? result.EnsureRoot() : result.Ensure(g, handles, parent));

			// This assumes we have only short edges, as dagre does.
			foreach (var e in inEdges ? g.WalkInEdges(v) : g.WalkOutEdges(v))
			{
				g.Check.Tick();
				var u = g.EdgeV(e) == v ? g.EdgeW(e) : g.EdgeV(e);
				var lu = result.Ensure(g, handles, u);
				var existing = result.FindEdge(lu, lv);
				var weight = existing >= 0 ? result.Edge(existing).Weight : 0;
				result.SetEdge(lu, lv, new LayerEdge(g.Edge(e).Weight + weight));
			}

			if (!double.IsNaN(node.MinRank))
			{
				var index = (int)(rank - node.MinRank);
				result.SetLabel(lv, new LayerNode(null)
				{
					HasBorders = true,
					BorderLeft = node.BorderLeft![index],
					BorderRight = node.BorderRight![index],
				});
			}
		}

		// dagre finds a cluster's border nodes on the rank by name when it sorts the rank, by which time the layer graph
		// holds every node it will hold.
		for (var lv = 0; lv < result.NodeHandleCount; lv++)
		{
			if (result.NodeOrDefault(lv) is { HasBorders: true } label)
			{
				label.BorderLeft = handles[label.BorderLeft];
				label.BorderRight = handles[label.BorderRight];
			}
		}

		return result;
	}

	/// <summary>graphlib's <c>setNode(v)</c> with the default label, which is the layout graph's label of the node.</summary>
	private int Ensure(LayoutGraph g, HandleMap handles, int source)
	{
		var v = handles[source];
		if (v >= 0)
		{
			return v;
		}

		v = AddNode(g.Name(source), g.ArrayIndex(source), new LayerNode(g.Node(source)));
		handles[source] = v;
		SetSource(v, source);
		return v;
	}

	private int EnsureRoot()
	{
		if (RootNode < 0)
		{
			RootNode = AddNode(RootName, JsKeys.ArrayIndex(RootName), new LayerNode(null));
			SetSource(RootNode, -1);
		}

		return RootNode;
	}

	private void SetSource(int v, int source)
	{
		if (v >= _sources.Length)
		{
			Array.Resize(ref _sources, Math.Max(v + 1, _sources.Length * 2));
		}

		_sources[v] = source;
	}
}

/// <summary>
/// The label of a node of a <see cref="LayerGraph"/>. dagre shares the layout graph's label, so the order a sweep
/// gives a node is the layout graph's. A cluster of the rank gets its own label with its border nodes on the rank.
/// </summary>
internal sealed class LayerNode(LayoutNode? shared)
{
	/// <summary>The layout graph's label, or null for the root and a cluster.</summary>
	public LayoutNode? Shared { get; } = shared;

	/// <summary>Whether the node is a cluster with border nodes on the rank.</summary>
	public bool HasBorders { get; init; }

	/// <summary>The layer graph's handle of the cluster's left border node, or -1.</summary>
	public int BorderLeft { get; set; } = -1;

	public int BorderRight { get; set; } = -1;
}

internal sealed class LayerEdge(double weight)
{
	public double Weight { get; } = weight;
}
