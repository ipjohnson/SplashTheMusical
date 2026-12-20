namespace SplashTheMusical.Layout.Dagre;

/// <summary>
/// The objects the order phase makes to sort one rank: <see cref="SortSubgraph"/>'s entries and results,
/// <see cref="ResolveConflicts"/>' merged entries, and their lists. A sweep sorts its ranks one after the other, and
/// nothing of a rank's sort is read once the next one starts, so <see cref="StartRank"/> gives them out again. They hold
/// handles, numbers and each other, and nothing of the diagram.
/// </summary>
internal sealed class OrderScratch
{
	private readonly Arena<SortSubgraph.Entry> _entries = new();
	private readonly Arena<SortSubgraph.Result> _results = new();
	private readonly Arena<ResolveConflicts.Resolved> _resolved = new();
	private readonly Arena<List<int>> _intLists = new();
	private readonly Arena<List<SortSubgraph.Entry>> _entryLists = new();
	private readonly Arena<List<ResolveConflicts.Resolved>> _resolvedLists = new();
	private SortSubgraph.Result?[] _subgraphs = [];
	private ResolveConflicts.Resolved?[] _mapped = [];

	/// <summary>The result of each cluster of the rank <see cref="SortSubgraph"/> has sorted, by the layer graph's handle.</summary>
	public SortSubgraph.Result?[] Subgraphs => _subgraphs;

	/// <summary><c>resolveConflicts</c>' <c>mappedEntries</c>, by the layer graph's handle. A call clears what it set.</summary>
	public ResolveConflicts.Resolved?[] Mapped => _mapped;

	/// <summary><c>resolveConflicts</c>' entries' layer graph handles by the layout graph's handle.</summary>
	public HandleMap BySource => field ??= new HandleMap();

	/// <summary>The positions of the south layer of <c>twoLayerCrossCount</c>, by the layout graph's handle, or -1.</summary>
	public int[] SouthPositions { get; private set; } = [];

	/// <summary>The weighted edges of <c>twoLayerCrossCount</c>, and one node's edges before they are sorted.</summary>
	public List<(int Pos, double Weight)> SouthEntries { get; } = [];

	public List<(int Pos, double Weight)> NodeEntries { get; } = [];

	/// <summary>The accumulator tree of <c>twoLayerCrossCount</c>, longer than any one call needs.</summary>
	public double[] Tree { get; private set; } = [];

	/// <summary>The last cluster <c>addSubgraphConstraints</c> saw under each parent.</summary>
	public Dictionary<int, int> PreviousChild { get; } = [];

	private (double Rank, int Index, int V)[] _keys = [];
	private int[] _counters = [];
	private bool[] _visited = [];

	/// <summary><c>initOrder</c>'s nodes with their ranks, room for <paramref name="count"/>.</summary>
	public (double Rank, int Index, int V)[] Keys(int count)
	{
		if (_keys.Length < count)
		{
			_keys = new (double, int, int)[Math.Max(count, _keys.Length * 2)];
		}

		return _keys;
	}

	/// <summary><c>initOrder</c>'s next order on each rank, room for <paramref name="count"/>, each 0.</summary>
	public int[] Counters(int count)
	{
		if (_counters.Length < count)
		{
			_counters = new int[Math.Max(count, _counters.Length * 2)];
		}
		else
		{
			Array.Clear(_counters, 0, count);
		}

		return _counters;
	}

	/// <summary><c>initOrder</c>'s visited nodes, room for <paramref name="count"/>, each false.</summary>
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

	/// <summary>The slots of the arrays, which grow with the largest graph the instance served.</summary>
	public long Size => (long)_subgraphs.Length + _mapped.Length + SouthPositions.Length + Tree.Length + _keys.Length + _counters.Length + _visited.Length;

	/// <summary>Starts the sort of a rank whose layer graph has <paramref name="handles"/> handles.</summary>
	public void StartRank(int handles)
	{
		_entries.Restart();
		_results.Restart();
		_resolved.Restart();
		_intLists.Restart();
		_entryLists.Restart();
		_resolvedLists.Restart();
		if (_subgraphs.Length < handles)
		{
			_subgraphs = new SortSubgraph.Result?[Math.Max(handles, _subgraphs.Length * 2)];
			_mapped = new ResolveConflicts.Resolved?[_subgraphs.Length];
		}
		else
		{
			Array.Clear(_subgraphs, 0, handles);
		}
	}

	/// <summary>Gives <see cref="SouthPositions"/> room for the handles, each -1.</summary>
	public int[] SouthPositionsFor(int handles)
	{
		if (SouthPositions.Length < handles)
		{
			SouthPositions = new int[Math.Max(handles, SouthPositions.Length * 2)];
			Array.Fill(SouthPositions, -1);
		}

		return SouthPositions;
	}

	/// <summary>Gives <see cref="Tree"/> room for the size, each 0.</summary>
	public double[] TreeFor(int size)
	{
		if (Tree.Length < size)
		{
			Tree = new double[Math.Max(size, Tree.Length * 2)];
		}
		else
		{
			Array.Clear(Tree, 0, size);
		}

		return Tree;
	}

	public SortSubgraph.Entry Entry(int v)
	{
		var entry = _entries.Next();
		if (entry is null)
		{
			entry = _entries.Add(new SortSubgraph.Entry());
		}

		entry.Reset(v);
		return entry;
	}

	public SortSubgraph.Result Result(List<int> vs)
	{
		var result = _results.Next();
		if (result is null)
		{
			result = _results.Add(new SortSubgraph.Result());
		}

		result.Reset(vs);
		return result;
	}

	public ResolveConflicts.Resolved Resolved(int v, int i)
	{
		var resolved = _resolved.Next();
		if (resolved is null)
		{
			resolved = _resolved.Add(new ResolveConflicts.Resolved());
		}

		resolved.Reset(IntList(), v, i);
		return resolved;
	}

	public List<int> IntList() => Empty(_intLists);

	public List<SortSubgraph.Entry> EntryList() => Empty(_entryLists);

	public List<ResolveConflicts.Resolved> ResolvedList() => Empty(_resolvedLists);


	private static List<T> Empty<T>(Arena<List<T>> lists)
	{
		var list = lists.Next();
		if (list is null)
		{
			list = lists.Add([]);
		}

		list.Clear();
		return list;
	}

	/// <summary>Objects given out in order since the last <see cref="Restart"/>, kept to be given out again.</summary>
	private sealed class Arena<T>
		where T : class
	{
		private readonly List<T> _items = [];
		private int _used;

		public T? Next() => _used < _items.Count ? _items[_used++] : null;

		public T Add(T item)
		{
			_items.Add(item);
			_used++;
			return item;
		}

		public void Restart() => _used = 0;
	}
}
