namespace SplashTheMusical.Layout.DeathRattleDazzle;

/// <summary>
/// The test for DeathRattleDazzle's tree path: whether every component of a graph is a rooted tree, and if it is, each
/// node's parent, the edge to it, its children and the roots. A component is rooted when every node has at most one
/// incoming edge, so the edges run from the root outward, or every node has at most one outgoing edge, so they run
/// inward to the root.
/// </summary>
/// <remarks>
/// <para>
/// It is the research code's <c>Forest.cs</c> of ipjohnson/SplashTheMusical#824. The test is our own, and no paper is
/// behind it. The components are found with a disjoint-set forest, which is textbook and is not from a paper the
/// research cites. The research code's citations are from memory or from a search summary, and should be checked before
/// they are relied on.
/// </para>
/// <para>
/// The research code keeps lists, a dictionary and a set. Here each is a flat array, which a <see cref="DreadScratch"/>
/// keeps from one layout to the next. The kinds come in the research code's order of tests: groups first, then the
/// first edge in the graph's order that is a self loop or repeats a pair, then a cycle, then a component that runs
/// neither way. A component that runs both ways, as a path does, runs outward. A same-rank pair, an edge of a least
/// length over one rank and a label at an edge's head or tail come after the groups, because the tree path keeps none
/// of them, and those tests are our own.
/// </para>
/// </remarks>
internal sealed class DreadForest
{
	private int[] _set = [];
	private int[] _indegree = [];
	private int[] _outdegree = [];
	private bool[] _outwardOk = [];
	private bool[] _inwardOk = [];
	private int[] _bucketStart = [];
	private int[] _bucket = [];
	private int[] _seen = [];
	private bool[] _repeats = [];

	/// <summary>The nodes of the graph last classified.</summary>
	public int NodeCount { get; private set; }

	/// <summary>The tree parent of each node, or -1 for a root. In an inward tree the parent is the edge's target.</summary>
	public int[] Parent { get; private set; } = [];

	/// <summary>The edge that joins each node to its parent, or -1.</summary>
	public int[] ParentEdge { get; private set; } = [];

	/// <summary>
	/// The first of each node's children in <see cref="Children"/>, and the end of the last at index
	/// <see cref="NodeCount"/>, so node <c>v</c>'s children are from <c>ChildStart[v]</c> to <c>ChildStart[v + 1]</c>.
	/// </summary>
	public int[] ChildStart { get; private set; } = [];

	/// <summary>The children of every node, each node's in the order of the edges to them.</summary>
	public int[] Children { get; private set; } = [];

	/// <summary>The roots, in the order of their indexes.</summary>
	public int[] Roots { get; private set; } = [];

	public int RootCount { get; private set; }

	/// <summary>Whether each node's component runs inward, so it is drawn with its root last.</summary>
	public bool[] Inward { get; private set; } = [];

	/// <summary>The ints and bools the arrays hold room for.</summary>
	public long Size =>
		(long)_set.Length + _indegree.Length + _outdegree.Length + _outwardOk.Length + _inwardOk.Length
		+ _bucketStart.Length + _bucket.Length + _seen.Length + _repeats.Length
		+ Parent.Length + ParentEdge.Length + ChildStart.Length + Children.Length + Roots.Length + Inward.Length;

	/// <summary>
	/// Finds whether <paramref name="input"/>, which <see cref="DreadInput.Validate"/> takes, is a rooted forest. When it
	/// is, the members hold its trees. Otherwise they hold nothing that means anything.
	/// </summary>
	public DreadForestKind Classify(DreadInput input)
	{
		var n = input.NodeCount;
		var m = input.EdgeCount;
		NodeCount = n;
		RootCount = 0;
		if (input.GroupCount > 0)
		{
			return DreadForestKind.HasGroups;
		}

		if (input.SameRankCount > 0)
		{
			return DreadForestKind.SameRank;
		}

		for (var e = 0; e < m; e++)
		{
			if (input.EdgeMinLength[e] > 1)
			{
				return DreadForestKind.LeastLength;
			}
		}

		for (var e = 0; e < m; e++)
		{
			if (input.LabelShown[e * DreadInput.LabelSlots + DreadInput.HeadLabel] || input.LabelShown[e * DreadInput.LabelSlots + DreadInput.TailLabel])
			{
				return DreadForestKind.EndLabels;
			}
		}

		Room(n, m);
		FindRepeats(input);
		for (var i = 0; i < n; i++)
		{
			_set[i] = i;
			_indegree[i] = 0;
			_outdegree[i] = 0;
		}

		var cycle = false;
		for (var e = 0; e < m; e++)
		{
			var from = input.EdgeSource[e];
			var to = input.EdgeTarget[e];
			if (from == to)
			{
				return DreadForestKind.SelfLoop;
			}

			if (_repeats[e])
			{
				return DreadForestKind.ParallelEdges;
			}

			var a = Find(from);
			var b = Find(to);
			if (a == b)
			{
				cycle = true;
			}
			else
			{
				_set[a] = b;
			}

			_outdegree[from]++;
			_indegree[to]++;
		}

		if (cycle)
		{
			return DreadForestKind.Cycle;
		}

		for (var i = 0; i < n; i++)
		{
			_outwardOk[i] = true;
			_inwardOk[i] = true;
		}

		for (var i = 0; i < n; i++)
		{
			var c = Find(i);
			_outwardOk[c] = _outwardOk[c] && _indegree[i] <= 1;
			_inwardOk[c] = _inwardOk[c] && _outdegree[i] <= 1;
		}

		for (var i = 0; i < n; i++)
		{
			Parent[i] = -1;
			ParentEdge[i] = -1;
			ChildStart[i] = 0;
			var c = Find(i);
			if (!_outwardOk[c] && !_inwardOk[c])
			{
				return DreadForestKind.Mixed;
			}

			Inward[i] = !_outwardOk[c];
		}

		ChildStart[n] = 0;
		for (var e = 0; e < m; e++)
		{
			var from = input.EdgeSource[e];
			var to = input.EdgeTarget[e];
			var parent = Inward[from] ? to : from;
			var child = Inward[from] ? from : to;
			Parent[child] = parent;
			ParentEdge[child] = e;
			ChildStart[parent + 1]++;
		}

		for (var i = 0; i < n; i++)
		{
			ChildStart[i + 1] += ChildStart[i];
		}

		// Each node's next free place, kept in the seen marks, which the repeat test is done with.
		for (var i = 0; i < n; i++)
		{
			_seen[i] = ChildStart[i];
		}

		for (var e = 0; e < m; e++)
		{
			var from = input.EdgeSource[e];
			var to = input.EdgeTarget[e];
			var parent = Inward[from] ? to : from;
			var child = Inward[from] ? from : to;
			Children[_seen[parent]] = child;
			_seen[parent]++;
		}

		for (var i = 0; i < n; i++)
		{
			if (Parent[i] < 0)
			{
				Roots[RootCount] = i;
				RootCount++;
			}
		}

		return DreadForestKind.Rooted;
	}

	private int Find(int x)
	{
		while (_set[x] != x)
		{
			_set[x] = _set[_set[x]];
			x = _set[x];
		}

		return x;
	}

	/// <summary>
	/// Marks each edge whose pair of ends, in either direction, an earlier edge has. The research code adds each pair to a
	/// set as it goes. Here the edges are bucketed by their lower end in the graph's order, and a mark per higher end
	/// finds a pair seen before in the bucket.
	/// </summary>
	private void FindRepeats(DreadInput input)
	{
		var n = input.NodeCount;
		var m = input.EdgeCount;
		for (var i = 0; i <= n; i++)
		{
			_bucketStart[i] = 0;
		}

		for (var e = 0; e < m; e++)
		{
			_bucketStart[Math.Min(input.EdgeSource[e], input.EdgeTarget[e]) + 1]++;
		}

		for (var i = 0; i < n; i++)
		{
			_bucketStart[i + 1] += _bucketStart[i];
			_seen[i] = _bucketStart[i];
		}

		for (var e = 0; e < m; e++)
		{
			var low = Math.Min(input.EdgeSource[e], input.EdgeTarget[e]);
			_bucket[_seen[low]] = e;
			_seen[low]++;
		}

		for (var i = 0; i < n; i++)
		{
			_seen[i] = -1;
		}

		for (var low = 0; low < n; low++)
		{
			for (var k = _bucketStart[low]; k < _bucketStart[low + 1]; k++)
			{
				var e = _bucket[k];
				var high = Math.Max(input.EdgeSource[e], input.EdgeTarget[e]);
				_repeats[e] = _seen[high] == low;
				_seen[high] = low;
			}
		}
	}

	private void Room(int nodes, int edges)
	{
		if (_set.Length < nodes)
		{
			_set = new int[nodes];
			_indegree = new int[nodes];
			_outdegree = new int[nodes];
			_outwardOk = new bool[nodes];
			_inwardOk = new bool[nodes];
			_seen = new int[nodes];
			Parent = new int[nodes];
			ParentEdge = new int[nodes];
			Roots = new int[nodes];
			Inward = new bool[nodes];
		}

		if (_bucketStart.Length < nodes + 1)
		{
			_bucketStart = new int[nodes + 1];
			ChildStart = new int[nodes + 1];
		}

		if (_bucket.Length < edges)
		{
			_bucket = new int[edges];
			_repeats = new bool[edges];
		}

		if (Children.Length < nodes)
		{
			Children = new int[nodes];
		}
	}
}
