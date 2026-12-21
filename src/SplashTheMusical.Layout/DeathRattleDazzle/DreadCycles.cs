namespace SplashTheMusical.Layout.DeathRattleDazzle;

/// <summary>
/// The layered path's cycle stage: it takes the edges in declared order and turns each one whose head already reaches its
/// tail over the edges taken before it, so each cycle is broken at the edge the author declared last, and the ranks that
/// follow see a graph with no cycle.
/// </summary>
/// <remarks>
/// <para>
/// The research code of ipjohnson/SplashTheMusical#824 turns the back edges of a depth-first walk in declared order,
/// which is the cycle removal of section 2.1 of Gansner, Koutsofios, North and Vo, "A technique for drawing directed
/// graphs", IEEE Transactions on Software Engineering 19(3), 1993. That walk turns the edge that closes a cycle in the
/// order it reaches the nodes, which can be an edge the author wrote early, such as one into a logging node, and so
/// stretch the groups the cycle passes. The rule here keeps every edge the author wrote before a cycle closed, and turns
/// the one that closed it, such as a feedback edge, which is our own. Taking the edges in order and keeping each one that
/// closes no cycle is the greedy way to a large acyclic set of edges. A turned edge runs along a path that is already
/// there, so it closes no cycle either.
/// </para>
/// <para>
/// A path between two nodes of one strong component stays inside that component, so an edge between two components never
/// closes a cycle, and the search for a path follows only edges inside the component of the edge's ends. The components
/// are found with the walk of Tarjan, "Depth-first search and linear graph algorithms", SIAM Journal on Computing 1(2),
/// 1972, with a stack of the nodes on its path in place of recursion. A graph with no cycle has a component of each node
/// and searches nothing.
/// </para>
/// <para>
/// The nodes are sorted by their declared order, and the edges by theirs, with a merge that keeps two of one key in the
/// order of their index. A node or an edge the author did not declare sorts after every declared one.
/// </para>
/// <para>
/// The research code leaves a self loop out of the layered path, and has no edge that ends on a group. Both are
/// <see cref="DreadScratch.EdgeSkipped"/>, which the ranks and the order read as an edge that is not there.
/// </para>
/// <para>
/// Nodes that must share a rank are one class, the union of the same-rank pairs, and the stage takes a class as one
/// node, so a cycle through two nodes of a class is turned as any other. An edge between two nodes of one class is
/// skipped, and <see cref="DreadRoutes"/> draws it inside the rank. A class stands for its first node by key. Merging
/// the nodes of a constraint into one is a common way to keep it, and this use of it is our own. A graph with no pair has
/// a class of each node.
/// </para>
/// </remarks>
internal static class DreadCycles
{
	/// <summary>The key of a node or an edge the author did not declare, before its index is added, which sorts after every declared one.</summary>
	private const double Undeclared = 1e9;

	public static void Run(DreadInput input, DreadScratch scratch)
	{
		var n = input.NodeCount;
		var m = input.EdgeCount;
		scratch.NodeKey = DreadScratch.Doubles(scratch.NodeKey, n);
		scratch.NodeOrder = DreadScratch.Ints(scratch.NodeOrder, n);
		scratch.SortSpare = DreadScratch.Ints(scratch.SortSpare, Math.Max(n, m));
		scratch.EdgeKey = DreadScratch.Doubles(scratch.EdgeKey, m);
		scratch.EdgeOrder = DreadScratch.Ints(scratch.EdgeOrder, m);
		scratch.EdgeSkipped = DreadScratch.Bools(scratch.EdgeSkipped, m);
		scratch.EdgeTurned = DreadScratch.Bools(scratch.EdgeTurned, m);
		scratch.EdgeTail = DreadScratch.Ints(scratch.EdgeTail, m);
		scratch.EdgeHead = DreadScratch.Ints(scratch.EdgeHead, m);
		scratch.OutStart = DreadScratch.Ints(scratch.OutStart, n + 1);
		scratch.OutEdges = DreadScratch.Ints(scratch.OutEdges, m);
		scratch.VisitState = DreadScratch.Ints(scratch.VisitState, n);
		scratch.VisitNext = DreadScratch.Ints(scratch.VisitNext, n);
		scratch.VisitStack = DreadScratch.Ints(scratch.VisitStack, n);
		scratch.NodeLow = DreadScratch.Ints(scratch.NodeLow, n);
		scratch.NodeComponent = DreadScratch.Ints(scratch.NodeComponent, n);
		scratch.ComponentStack = DreadScratch.Ints(scratch.ComponentStack, n);
		scratch.ReachHead = DreadScratch.Ints(scratch.ReachHead, n);
		scratch.ReachNext = DreadScratch.Ints(scratch.ReachNext, m);
		scratch.ReachSeen = DreadScratch.Ints(scratch.ReachSeen, n);
		scratch.NodeClass = DreadScratch.Ints(scratch.NodeClass, n);
		scratch.ClassNext = DreadScratch.Ints(scratch.ClassNext, n);

		var key = scratch.NodeKey;
		var order = scratch.NodeOrder;
		for (var v = 0; v < n; v++)
		{
			key[v] = input.NodeDeclared[v] < 0 ? Undeclared + v : input.NodeDeclared[v];
			order[v] = v;
		}

		SortByKey(order, scratch.SortSpare, key, n);
		Classes(input, scratch);
		var cls = scratch.NodeClass;

		var skipped = scratch.EdgeSkipped;
		var turned = scratch.EdgeTurned;
		var outStart = scratch.OutStart;
		var outEdges = scratch.OutEdges;
		Array.Clear(outStart, 0, n + 1);
		for (var e = 0; e < m; e++)
		{
			scratch.Check.Tick();
			var from = input.EdgeSource[e];
			var to = input.EdgeTarget[e];
			turned[e] = false;
			skipped[e] = from < 0 || to < 0 || cls[from] == cls[to];
			if (!skipped[e])
			{
				outStart[cls[from] + 1]++;
			}
		}

		for (var v = 0; v < n; v++)
		{
			outStart[v + 1] += outStart[v];
		}

		var next = scratch.VisitNext;
		Array.Copy(outStart, next, n);
		for (var e = 0; e < m; e++)
		{
			scratch.Check.Tick();
			if (!skipped[e])
			{
				outEdges[next[cls[input.EdgeSource[e]]]++] = e;
			}
		}

		Components(input, scratch);
		TurnLatest(input, scratch);

		for (var e = 0; e < m; e++)
		{
			scratch.Check.Tick();
			if (skipped[e])
			{
				scratch.EdgeTail[e] = -1;
				scratch.EdgeHead[e] = -1;
			}
			else
			{
				scratch.EdgeTail[e] = turned[e] ? input.EdgeTarget[e] : input.EdgeSource[e];
				scratch.EdgeHead[e] = turned[e] ? input.EdgeSource[e] : input.EdgeTarget[e];
			}
		}
	}

	/// <summary>
	/// Gives each class its strong component in <see cref="DreadScratch.NodeComponent"/>, as the class that closed it, with
	/// the walk of Tarjan over <see cref="DreadScratch.OutEdges"/>. A node that stands for no class is left out.
	/// </summary>
	private static void Components(DreadInput input, DreadScratch scratch)
	{
		var n = input.NodeCount;
		var cls = scratch.NodeClass;
		var outStart = scratch.OutStart;
		var outEdges = scratch.OutEdges;
		var reached = scratch.VisitState;
		var next = scratch.VisitNext;
		var path = scratch.VisitStack;
		var low = scratch.NodeLow;
		var component = scratch.NodeComponent;
		var open = scratch.ComponentStack;
		Array.Fill(reached, -1, 0, n);
		Array.Fill(component, -1, 0, n);
		Array.Copy(outStart, next, n);
		var count = 0;
		var opened = 0;
		for (var i = 0; i < n; i++)
		{
			var root = cls[scratch.NodeOrder[i]];
			if (reached[root] >= 0)
			{
				continue;
			}

			var depth = 0;
			reached[root] = count;
			low[root] = count++;
			open[opened++] = root;
			path[depth++] = root;
			while (depth > 0)
			{
				scratch.Check.Tick();
				var v = path[depth - 1];
				if (next[v] < outStart[v + 1])
				{
					var w = cls[input.EdgeTarget[outEdges[next[v]++]]];
					if (reached[w] < 0)
					{
						reached[w] = count;
						low[w] = count++;
						open[opened++] = w;
						path[depth++] = w;
					}
					else if (component[w] < 0)
					{
						low[v] = Math.Min(low[v], reached[w]);
					}

					continue;
				}

				depth--;
				if (low[v] == reached[v])
				{
					while (true)
					{
						scratch.Check.Tick();
						var u = open[--opened];
						component[u] = v;
						if (u == v)
						{
							break;
						}
					}
				}

				if (depth > 0)
				{
					var parent = path[depth - 1];
					low[parent] = Math.Min(low[parent], low[v]);
				}
			}
		}
	}

	/// <summary>
	/// Takes the edges that are not skipped in declared order, and turns each one whose head already reaches its tail over
	/// the edges taken before it inside their strong component.
	/// </summary>
	private static void TurnLatest(DreadInput input, DreadScratch scratch)
	{
		var n = input.NodeCount;
		var m = input.EdgeCount;
		var cls = scratch.NodeClass;
		var component = scratch.NodeComponent;
		var turned = scratch.EdgeTurned;
		var head = scratch.ReachHead;
		var after = scratch.ReachNext;
		var seen = scratch.ReachSeen;
		var queue = scratch.VisitStack;
		var edgeKey = scratch.EdgeKey;
		var edges = scratch.EdgeOrder;
		for (var e = 0; e < m; e++)
		{
			edgeKey[e] = input.EdgeDeclared[e] < 0 ? Undeclared + e : input.EdgeDeclared[e];
			edges[e] = e;
		}

		SortByKey(edges, scratch.SortSpare, edgeKey, m);
		Array.Fill(head, -1, 0, n);
		Array.Clear(seen, 0, n);
		var search = 0;
		for (var i = 0; i < m; i++)
		{
			scratch.Check.Tick();
			var e = edges[i];
			if (scratch.EdgeSkipped[e])
			{
				continue;
			}

			var from = cls[input.EdgeSource[e]];
			var to = cls[input.EdgeTarget[e]];
			var inside = component[from];
			if (component[to] != inside)
			{
				continue;
			}

			search++;
			var count = 0;
			queue[count++] = to;
			seen[to] = search;
			var reaches = false;
			for (var at = 0; at < count && !reaches; at++)
			{
				for (var x = head[queue[at]]; x >= 0; x = after[x])
				{
					scratch.Check.Tick();
					var w = turned[x] ? cls[input.EdgeSource[x]] : cls[input.EdgeTarget[x]];
					if (w == from)
					{
						reaches = true;
						break;
					}

					if (seen[w] != search && component[w] == inside)
					{
						seen[w] = search;
						queue[count++] = w;
					}
				}
			}

			turned[e] = reaches;
			var tail = reaches ? to : from;
			after[e] = head[tail];
			head[tail] = e;
		}
	}

	/// <summary>
	/// Gives each node its class in <see cref="DreadScratch.NodeClass"/> and the run of each class in
	/// <see cref="DreadScratch.ClassNext"/>, in the order of <see cref="DreadScratch.NodeOrder"/>. The classes are found
	/// with a disjoint-set forest, which is textbook. While they are, <see cref="DreadScratch.VisitState"/> holds each
	/// root's first node and <see cref="DreadScratch.VisitStack"/> each class's last node so far, both of which the walk
	/// fills again.
	/// </summary>
	private static void Classes(DreadInput input, DreadScratch scratch)
	{
		var n = input.NodeCount;
		var cls = scratch.NodeClass;
		var classNext = scratch.ClassNext;
		for (var v = 0; v < n; v++)
		{
			cls[v] = v;
			classNext[v] = -1;
		}

		if (input.SameRankCount == 0)
		{
			return;
		}

		for (var p = 0; p < input.SameRankCount; p++)
		{
			scratch.Check.Tick();
			var a = Find(scratch, input.SameRankFirst[p]);
			var b = Find(scratch, input.SameRankSecond[p]);
			if (a != b)
			{
				cls[b] = a;
			}
		}

		var first = scratch.VisitState;
		var last = scratch.VisitStack;
		Array.Fill(first, -1, 0, n);
		for (var i = 0; i < n; i++)
		{
			scratch.Check.Tick();
			var v = scratch.NodeOrder[i];
			var root = Find(scratch, v);
			if (first[root] < 0)
			{
				first[root] = v;
			}
			else
			{
				classNext[last[root]] = v;
			}

			last[root] = v;
		}

		// Each node's root is found before any class is renamed, and then each node takes its root's first node.
		for (var v = 0; v < n; v++)
		{
			scratch.Check.Tick();
			last[v] = Find(scratch, v);
		}

		for (var v = 0; v < n; v++)
		{
			cls[v] = first[last[v]];
		}
	}

	/// <summary>The root of <paramref name="v"/>'s set, with the path halved on the way.</summary>
	private static int Find(DreadScratch scratch, int v)
	{
		var parent = scratch.NodeClass;
		while (parent[v] != v)
		{
			scratch.Check.Tick();
			parent[v] = parent[parent[v]];
			v = parent[v];
		}

		return v;
	}

	/// <summary>
	/// Sorts the first <paramref name="count"/> nodes of <paramref name="order"/> by <paramref name="key"/>, and by index
	/// where two keys are equal, with a merge of runs that double in length. <paramref name="spare"/> holds as many.
	/// </summary>
	private static void SortByKey(int[] order, int[] spare, double[] key, int count)
	{
		var from = order;
		var to = spare;
		var inSpare = false;
		for (var width = 1; width < count; width *= 2)
		{
			for (var low = 0; low < count; low += 2 * width)
			{
				var middle = Math.Min(low + width, count);
				var high = Math.Min(low + 2 * width, count);
				var a = low;
				var b = middle;
				var at = low;
				while (a < middle && b < high)
				{
					to[at++] = Before(from[b], from[a], key) ? from[b++] : from[a++];
				}

				while (a < middle)
				{
					to[at++] = from[a++];
				}

				while (b < high)
				{
					to[at++] = from[b++];
				}
			}

			var swap = from;
			from = to;
			to = swap;
			inSpare = !inSpare;
		}

		if (inSpare)
		{
			Array.Copy(from, order, count);
		}
	}

	private static bool Before(int a, int b, double[] key) => key[a] < key[b] || (key[a] == key[b] && a < b);
}
