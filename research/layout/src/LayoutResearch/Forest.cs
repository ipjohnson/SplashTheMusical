namespace LayoutResearch;

/// <summary>
/// The test for the tree path, which is ours. A diagram whose every component is a rooted tree: either every node has
/// at most one incoming edge, so the edges run from the root outward, or every node has at most one outgoing edge, so
/// they run inward to the root.
/// </summary>
sealed class Forest
{
	/// <summary>The tree parent of each node, or -1 for a root. In an inward tree the parent is the edge's target.</summary>
	public required int[] Parent;

	/// <summary>The edge that joins each node to its parent, or -1.</summary>
	public required int[] ParentEdge;

	public required List<int>[] Children;

	public required List<int> Roots;

	/// <summary>Whether the node's component runs inward, so it is drawn with its root last.</summary>
	public required bool[] Inward;

	public enum Kind
	{
		Rooted,
		HasGroups,
		ForeignEnds,
		SelfLoop,
		ParallelEdges,
		Cycle,
		Mixed,
	}

	public static Kind Classify(Diagram d, out Forest? forest)
	{
		forest = null;
		if (d.Groups > 0)
		{
			return Kind.HasGroups;
		}

		if (d.ForeignEnds)
		{
			return Kind.ForeignEnds;
		}

		var n = d.Nodes.Count;
		var set = new int[n];
		for (var i = 0; i < n; i++)
		{
			set[i] = i;
		}

		int Find(int x)
		{
			while (set[x] != x)
			{
				set[x] = set[set[x]];
				x = set[x];
			}

			return x;
		}

		var pairs = new HashSet<(int, int)>();
		var indeg = new int[n];
		var outdeg = new int[n];
		var cycle = false;
		foreach (var e in d.Edges)
		{
			if (e.From == e.To)
			{
				return Kind.SelfLoop;
			}

			if (!pairs.Add((Math.Min(e.From, e.To), Math.Max(e.From, e.To))))
			{
				return Kind.ParallelEdges;
			}

			var a = Find(e.From);
			var b = Find(e.To);
			if (a == b)
			{
				cycle = true;
			}
			else
			{
				set[a] = b;
			}

			outdeg[e.From]++;
			indeg[e.To]++;
		}

		if (cycle)
		{
			return Kind.Cycle;
		}

		var outwardOk = new Dictionary<int, bool>();
		var inwardOk = new Dictionary<int, bool>();
		for (var i = 0; i < n; i++)
		{
			var c = Find(i);
			outwardOk[c] = outwardOk.GetValueOrDefault(c, true) && indeg[i] <= 1;
			inwardOk[c] = inwardOk.GetValueOrDefault(c, true) && outdeg[i] <= 1;
		}

		var parent = new int[n];
		var parentEdge = new int[n];
		var children = new List<int>[n];
		var inward = new bool[n];
		var roots = new List<int>();
		for (var i = 0; i < n; i++)
		{
			parent[i] = -1;
			parentEdge[i] = -1;
			children[i] = [];
			var c = Find(i);
			if (!outwardOk[c] && !inwardOk[c])
			{
				return Kind.Mixed;
			}

			inward[i] = !outwardOk[c];
		}

		for (var k = 0; k < d.Edges.Count; k++)
		{
			var e = d.Edges[k];
			var (p, child) = inward[e.From] ? (e.To, e.From) : (e.From, e.To);
			parent[child] = p;
			parentEdge[child] = k;
			children[p].Add(child);
		}

		for (var i = 0; i < n; i++)
		{
			if (parent[i] < 0)
			{
				roots.Add(i);
			}
		}

		forest = new Forest { Parent = parent, ParentEdge = parentEdge, Children = children, Roots = roots, Inward = inward };
		return Kind.Rooted;
	}
}
