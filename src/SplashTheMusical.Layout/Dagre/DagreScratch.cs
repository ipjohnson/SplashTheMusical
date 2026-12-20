namespace SplashTheMusical.Layout.Dagre;

/// <summary>
/// The buffers the dagre port and the layered engine use again from one layout to the next: the graphs a layout makes,
/// the names of its dummy nodes and the engine's own buffers in <see cref="Engine"/>. A caller that lays out
/// many graphs passes one instance to each layout. The graphs of a layout, the result among them, stay valid until the
/// next layout starts with the same instance or <see cref="Release"/> is called.
/// </summary>
/// <remarks>
/// One instance serves one layout at a time on one thread. A layout gives the same result with a new instance as with
/// one used before. <see cref="Unpooled"/> makes an instance that keeps nothing, for a layout that has no caller's
/// instance.
/// </remarks>
internal sealed class DagreScratch
{
	private const int MatricesKept = 4;

	private readonly bool _pooled;
	private readonly UniqueIds? _ids;
	private readonly List<LayoutGraph> _layoutGraphs = [];
	private readonly List<LayerGraph> _layerGraphs = [];
	private readonly List<SpanningTree> _trees = [];
	private readonly List<int[][]> _matrices = [];
	private ConstraintGraph? _constraints;
	private IEngineScratch? _engine;
	private int _layoutGraphsUsed;
	private int _layerGraphsUsed;
	private int _treesUsed;
	private int[] _rankLengths = [];
	private bool[] _visited = [];
	private HandleMap? _handles;

	public DagreScratch()
		: this(pooled: true)
	{
	}

	private DagreScratch(bool pooled)
	{
		_pooled = pooled;
		if (pooled)
		{
			_ids = new UniqueIds(keep: true);
		}
	}

	/// <summary>An instance that keeps nothing: each graph it gives is new.</summary>
	public static DagreScratch Unpooled() => new(pooled: false);

	/// <summary><see cref="Util.BuildLayerMatrix"/>'s length of each rank, room for <paramref name="count"/>, each 0.</summary>
	public int[] RankLengths(int count)
	{
		if (_rankLengths.Length < count)
		{
			_rankLengths = new int[Math.Max(count, _rankLengths.Length * 2)];
		}
		else
		{
			Array.Clear(_rankLengths, 0, count);
		}

		return _rankLengths;
	}

	/// <summary>
	/// An empty map of the handles below <paramref name="count"/>, for one graph made from another at a time, such as
	/// <see cref="Util.Simplify"/>'s.
	/// </summary>
	public HandleMap Handles(int count) => (_handles ??= new HandleMap()).Start(count);

	/// <summary>A flag per node handle, room for <paramref name="count"/>, each false, for one search at a time.</summary>
	public bool[] Visited(int count)
	{
		if (_visited.Length < count)
		{
			_visited = new bool[Math.Max(count, _visited.Length * 2)];
		}
		else
		{
			Array.Clear(_visited, 0, count);
		}

		return _visited;
	}

	/// <summary>A layer matrix no caller reads any more, for <see cref="Util.BuildLayerMatrix"/> to fill again, or <c>null</c>.</summary>
	public int[][]? TakeMatrix()
	{
		if (_matrices.Count == 0)
		{
			return null;
		}

		var matrix = _matrices[^1];
		_matrices.RemoveAt(_matrices.Count - 1);
		return matrix;
	}

	/// <summary>Keeps a layer matrix that its phase no longer reads, for <see cref="TakeMatrix"/>.</summary>
	public void GiveMatrix(int[][]? matrix)
	{
		if (matrix is not null && _matrices.Count < MatricesKept)
		{
			_matrices.Add(matrix);
		}
	}

	/// <summary>The objects of the order phase, which every instance reuses from one rank to the next.</summary>
	public OrderScratch Order { get; private set; } = new();

	/// <summary>The arrays and block graph of the position phase, which every instance reuses from one alignment to the next.</summary>
	public PositionScratch Position { get; private set; } = new();

	/// <summary>
	/// The buffers of the layout engine that keeps its own here, made by <paramref name="create"/> when a layout first
	/// asks, or null for an instance that keeps nothing. The caller casts the result to its buffer type. One engine type
	/// fills the slot, and another engine's cast gives null, so that engine lays out with new buffers.
	/// </summary>
	public IEngineScratch? Engine(Func<IEngineScratch> create)
		=> _pooled ? (_engine ??= create()) : null;

	/// <summary>
	/// What the instance holds: the node and edge slots of its graphs and the names it keeps. A caller that keeps the
	/// instance between layouts can <see cref="Clear"/> it above a size.
	/// </summary>
	public long Size
	{
		get
		{
			long size = _ids?.Kept ?? 0;
			foreach (var g in _layoutGraphs)
			{
				size += g.Capacity;
			}

			foreach (var g in _layerGraphs)
			{
				size += g.Capacity;
			}

			foreach (var t in _trees)
			{
				size += t.Capacity;
			}

			foreach (var matrix in _matrices)
			{
				foreach (var row in matrix)
				{
					size += row?.Length ?? 0;
				}
			}

			return size + _visited.Length + (_handles?.Capacity ?? 0) + (_constraints?.Capacity ?? 0) + Order.Size + Position.Size + (_engine?.Size ?? 0);
		}
	}

	/// <summary>Whether every graph the instance keeps is empty, as <see cref="Release"/> leaves them.</summary>
	public bool HoldsNoGraph =>
		_layoutGraphs.TrueForAll(static g => g.NodeHandleCount == 0 && g.EdgeCount == 0)
		&& _layerGraphs.TrueForAll(static g => g.NodeHandleCount == 0 && g.EdgeCount == 0)
		&& _trees.TrueForAll(static t => t.Graph.NodeHandleCount == 0 && t.Graph.EdgeCount == 0)
		&& (_constraints is null || _constraints.NodeHandleCount == 0)
		&& (_engine is null || _engine.HoldsNoGraph);

	/// <summary>Starts a layout: the graphs of the layout before are given out again, and the ids count from 0.</summary>
	public void Start()
	{
		_layoutGraphsUsed = 0;
		_layerGraphsUsed = 0;
		_treesUsed = 0;
		_ids?.Restart();
	}

	/// <summary>The ids of the layout. An instance that keeps nothing gives new ones.</summary>
	public UniqueIds Ids() => _ids ?? new UniqueIds();

	/// <summary>An empty layout graph, as <see cref="LayoutGraph"/>'s constructor makes it, that shares this instance.</summary>
	public LayoutGraph LayoutGraph(GraphLabel label, UniqueIds ids, bool multigraph, bool compound, LayoutCheck check)
	{
		LayoutGraph g;
		if (_pooled && _layoutGraphsUsed < _layoutGraphs.Count)
		{
			g = _layoutGraphs[_layoutGraphsUsed];
		}
		else
		{
			g = new LayoutGraph(label, ids, multigraph, compound);
			if (_pooled)
			{
				_layoutGraphs.Add(g);
			}
		}

		_layoutGraphsUsed++;
		g.Reset(label, ids, multigraph, compound, this, check);
		return g;
	}

	/// <summary>An empty layer graph with the root's name.</summary>
	/// <param name="capacity">The node and edge slots a new graph starts with.</param>
	public LayerGraph LayerGraph(string rootName, int capacity, LayoutCheck check)
	{
		LayerGraph g;
		if (_pooled && _layerGraphsUsed < _layerGraphs.Count)
		{
			g = _layerGraphs[_layerGraphsUsed];
			g.Reset(rootName);
		}
		else
		{
			g = new LayerGraph(rootName, capacity);
			if (_pooled)
			{
				_layerGraphs.Add(g);
			}
		}

		_layerGraphsUsed++;
		g.Check = check;
		return g;
	}

	/// <summary>An empty <see cref="SpanningTree"/> of the graph.</summary>
	public SpanningTree SpanningTree(LayoutGraph g)
	{
		SpanningTree t;
		Graph<TreeLabel, TreeLabel> tree;
		if (_pooled && _treesUsed < _trees.Count)
		{
			t = _trees[_treesUsed];
			tree = t.Graph;
			tree.Reset(directed: false, multigraph: false, compound: false);
		}
		else
		{
			t = new SpanningTree();
			tree = new Graph<TreeLabel, TreeLabel>(directed: false);
			if (_pooled)
			{
				_trees.Add(t);
			}
		}

		_treesUsed++;
		tree.Check = g.Check;
		t.Reset(g, tree);
		return t;
	}

	/// <summary>An empty constraint graph for one sweep of the order phase. A sweep ends before the next one starts.</summary>
	/// <param name="count">The layout graph's node handle count.</param>
	public ConstraintGraph Constraints(int count)
	{
		if (!_pooled)
		{
			return new ConstraintGraph().Start(count);
		}

		_constraints ??= new ConstraintGraph();
		return _constraints.Start(count);
	}

	/// <summary>Empties the graphs and keeps their buffers, so that the instance holds nothing of the layouts it served.</summary>
	public void Release()
	{
		foreach (var g in _layoutGraphs)
		{
			g.Reset(directed: true, multigraph: false, compound: false);
		}

		foreach (var g in _layerGraphs)
		{
			g.Reset(directed: true, multigraph: false, compound: true);
		}

		foreach (var t in _trees)
		{
			t.Graph.Reset(directed: false, multigraph: false, compound: false);
			t.Release();
		}

		_constraints?.Reset(directed: true, multigraph: false, compound: false);
		_engine?.Release();
		Start();
	}

	/// <summary>Lets go of every graph and name, so that the instance is as small as a new one.</summary>
	public void Clear()
	{
		_layoutGraphs.Clear();
		_layerGraphs.Clear();
		_trees.Clear();
		_constraints = null;
		_ids?.Clear();
		Order = new OrderScratch();
		Position = new PositionScratch();
		_engine = null;
		_matrices.Clear();
		_visited = [];
		_handles = null;
		Start();
	}
}
