namespace SplashTheMusical.Layout.Dagre;

/// <summary>
/// A port of dagre's <c>rank/network-simplex.js</c>, after Gansner et al., "A Technique for Drawing Directed Graphs".
/// It starts from the longest path ranking, makes a feasible tight tree, and exchanges a tree edge with a negative cut
/// value for a non-tree edge until no cut value is negative. <see cref="ExchangeEdges"/> updates only the part of the
/// tree an exchange changes, where dagre recomputes the whole tree, and gives the same values.
/// </summary>
internal static class NetworkSimplex
{
	public static void Run(LayoutGraph input)
	{
		var g = Util.Simplify(input);
		Rank.LongestPath(g);
		var t = FeasibleTree.Find(g);
		InitLowLimValues(t);
		InitCutValues(t, g);

		int e;
		while ((e = LeaveEdge(t)) >= 0)
		{
			g.Check.Tick();
			var f = EnterEdge(t, g, e);
			ExchangeEdges(t, g, e, f);
		}
	}

	public static void InitCutValues(SpanningTree t, LayoutGraph g)
	{
		var tree = t.Graph;
		var count = Postorder(t);
		var vs = t.Order;
		for (var i = 0; i < count - 1; i++)
		{
			g.Check.Tick();
			var child = vs[i];
			var parent = t.Parent[child];
			t.SetCutValue(tree.FindEdge(child, parent), CalcCutValue(t, g, child));
		}
	}

	/// <summary>The cut value of the tree edge between the child and its parent.</summary>
	public static double CalcCutValue(SpanningTree t, LayoutGraph g, int child)
	{
		var tree = t.Graph;
		var parent = t.Parent[child];
		var gChild = t.G(child);
		var gParent = t.G(parent);

		// True if the child is the tail of the edge in the directed graph.
		var childIsTail = true;
		var graphEdge = g.FindEdge(gChild, gParent);
		if (graphEdge < 0)
		{
			childIsTail = false;
			graphEdge = g.FindEdge(gParent, gChild);
		}

		var cutValue = g.Edge(graphEdge).Weight;
		foreach (var e in g.NodeEdges(gChild))
		{
			g.Check.Tick();
			var isOutEdge = g.EdgeV(e) == gChild;
			var other = isOutEdge ? g.EdgeW(e) : g.EdgeV(e);
			if (other != gParent)
			{
				var pointsToHead = isOutEdge == childIsTail;
				var otherWeight = g.Edge(e).Weight;
				cutValue += pointsToHead ? otherWeight : -otherWeight;

				var treeEdge = tree.FindEdge(child, t.Of(other));
				if (treeEdge >= 0)
				{
					var otherCutValue = t.CutValue(treeEdge);
					cutValue += pointsToHead ? -otherCutValue : otherCutValue;
				}
			}
		}

		return cutValue;
	}

	/// <summary>Numbers the tree in postorder from its first node, which is the root.</summary>
	public static void InitLowLimValues(SpanningTree t) => Number(t, t.Graph.FirstNode(), -1, 1);

	/// <summary>
	/// dagre's <c>dfs</c> in <c>initLowLimValues</c>, from the node down, with lims from <paramref name="nextLim"/>. In a
	/// tree the only neighbor dagre's search has visited is the parent.
	/// </summary>
	/// <returns>The next lim.</returns>
	private static int Number(SpanningTree t, int v, int parent, int nextLim)
	{
		var tree = t.Graph;
		var low = nextLim;
		tree.Check.Tick();
		foreach (var w in tree.Neighbors(v))
		{
			if (w != parent)
			{
				nextLim = Number(t, w, v, nextLim);
			}
		}

		t.Low[v] = low;
		t.Lim[v] = nextLim;
		t.Parent[v] = parent;
		t.ByLim[nextLim] = v;
		return nextLim + 1;
	}

	/// <summary>The first tree edge, in the tree's edge order, with a negative cut value, or -1.</summary>
	public static int LeaveEdge(SpanningTree t)
	{
		var tree = t.Graph;
		foreach (var e in tree.WalkEdges())
		{
			tree.Check.Tick();
			if (t.CutValue(e) < 0)
			{
				return e;
			}
		}

		return -1;
	}

	/// <summary>The graph edge with the least slack that crosses the cut the tree edge makes. The first wins a tie.</summary>
	public static int EnterEdge(SpanningTree t, LayoutGraph g, int edge)
	{
		var tree = t.Graph;
		var v = tree.EdgeV(edge);
		var w = tree.EdgeW(edge);

		// v is the tail and w the head from here on, so flip the tree's orientation when the graph's differs.
		if (!g.HasEdge(t.G(v), t.G(w)))
		{
			(v, w) = (w, v);
		}

		var tail = v;
		var flip = false;

		// When the root is in the tail of the edge, flip the test for the head and tail candidates.
		if (t.Lim[v] > t.Lim[w])
		{
			tail = w;
			flip = true;
		}

		var low = t.Low[tail];
		var lim = t.Lim[tail];
		var best = -1;
		var bestSlack = double.NaN;
		foreach (var candidate in g.WalkEdges())
		{
			g.Check.Tick();
			if (flip == IsDescendant(t, t.Of(g.EdgeV(candidate)), low, lim)
				&& flip != IsDescendant(t, t.Of(g.EdgeW(candidate)), low, lim))
			{
				var slack = Rank.Slack(g, candidate);
				if (!double.IsNaN(slack) && (best < 0 || slack < bestSlack))
				{
					best = candidate;
					bestSlack = slack;
				}
			}
		}

		return best >= 0 ? best : throw new InvalidOperationException("dagre found no edge to enter the tree.");
	}

	/// <summary>
	/// Swaps the tree edge <paramref name="e"/> for the graph edge <paramref name="f"/>. dagre then recomputes the low,
	/// lim and cut values of the whole tree and every rank, which makes an exchange cost a pass over the tree. This gives
	/// the same values with Gansner et al.'s update, which only visits what the exchange changes:
	/// <list type="bullet">
	/// <item>The ranks of the subtree <paramref name="e"/> cuts off shift by the slack of <paramref name="f"/>, which makes
	/// it tight. dagre's preorder walk from the root gives the same ranks, as every tree edge is tight.</item>
	/// <item>Only the subtree under the lowest common ancestor of <paramref name="f"/>'s ends changes shape, so only its
	/// nodes get new low, lim and parent values. They keep the same range of lims.</item>
	/// <item>A cut value depends only on which nodes the tree edge splits apart, so only the edges of the cycle
	/// <paramref name="f"/> closes change. They are the paths from each end of <paramref name="e"/> up to the ancestor,
	/// and each is recomputed after its children.</item>
	/// </list>
	/// </summary>
	public static void ExchangeEdges(SpanningTree t, LayoutGraph g, int e, int f)
	{
		var tree = t.Graph;
		var child = tree.EdgeV(e);
		var parent = tree.EdgeW(e);
		if (t.Parent[child] != parent)
		{
			(child, parent) = (parent, child);
		}

		var tail = t.Of(g.EdgeV(f));
		var head = t.Of(g.EdgeW(f));
		var slack = Rank.Slack(g, f);
		var delta = IsDescendant(t, tail, t.Low[child], t.Lim[child]) ? slack : -slack;
		for (var lim = t.Low[child]; lim <= t.Lim[child]; lim++)
		{
			g.Check.Tick();
			g.Node(t.G(t.ByLim[lim])).Rank += delta;
		}

		var ancestor = tail;
		while (!IsDescendant(t, head, t.Low[ancestor], t.Lim[ancestor]))
		{
			g.Check.Tick();
			ancestor = t.Parent[ancestor];
		}

		tree.RemoveEdge(e);
		t.AddEdge(tail, head);

		Number(t, ancestor, t.Parent[ancestor], t.Low[ancestor]);

		foreach (var start in (ReadOnlySpan<int>)[child, parent])
		{
			for (var v = start; v != ancestor; v = t.Parent[v])
			{
				g.Check.Tick();
				t.SetCutValue(tree.FindEdge(v, t.Parent[v]), CalcCutValue(t, g, v));
			}
		}
	}

	/// <summary>Whether the node's lim is in the low and lim of a subtree's root.</summary>
	private static bool IsDescendant(SpanningTree t, int v, int rootLow, int rootLim)
	{
		var lim = t.Lim[v];
		return rootLow <= lim && lim <= rootLim;
	}

	/// <summary>
	/// graphlib's <c>alg.postorder</c> of the tree from each of its nodes in order, which follows neighbors, into
	/// <see cref="SpanningTree.Order"/>.
	/// </summary>
	/// <returns>The number of nodes visited.</returns>
	private static int Postorder(SpanningTree t)
	{
		var tree = t.Graph;
		var visited = t.Visited;
		var order = t.Order;
		Array.Clear(visited, 0, t.Count);
		var count = 0;

		void Dfs(int v)
		{
			if (visited[v])
			{
				return;
			}

			visited[v] = true;
			tree.Check.Tick();
			foreach (var w in tree.Neighbors(v))
			{
				Dfs(w);
			}

			order[count++] = v;
		}

		foreach (var v in t.Nodes())
		{
			Dfs(v);
		}

		return count;
	}
}
