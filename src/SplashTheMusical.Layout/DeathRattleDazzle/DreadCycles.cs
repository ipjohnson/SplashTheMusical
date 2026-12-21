namespace SplashTheMusical.Layout.DeathRattleDazzle;

/// <summary>
/// The layered path's cycle stage: a depth-first walk in declared order turns each edge that closes a cycle, so the
/// ranks that follow see a graph with no cycle.
/// </summary>
/// <remarks>
/// <para>
/// It is the part of <c>LayeredLayout.Layout</c> in the research code of ipjohnson/SplashTheMusical#824 that follows the
/// outermost groups. Turning the back edges of a depth-first search, with the edges searched in the order of the
/// graph's input, is the cycle removal of section 2.1 of Gansner, Koutsofios, North and Vo, "A technique for drawing
/// directed graphs", IEEE Transactions on Software Engineering 19(3), 1993. The research code walks in declared order
/// because 85% of real edges already run from an earlier-declared node to a later one.
/// </para>
/// <para>
/// The research code walks with recursion. This walk keeps a stack of the nodes on its path and the next edge of each,
/// which follows the edges in the same order and so turns the same ones, with no depth limit of the call stack.
/// </para>
/// <para>
/// The research code sorts the nodes by key with <c>List.Sort</c>, which is not stable. Here two nodes of one key are in
/// the order of their index. The order is the same wherever no two keys are equal, which holds for the research code's
/// data, whose declared order is an offset in the source.
/// </para>
/// <para>
/// The research code leaves a self loop out of the layered path, and has no edge that ends on a group. Both are
/// <see cref="DreadScratch.EdgeSkipped"/>, which the ranks and the order read as an edge that is not there.
/// </para>
/// <para>
/// Nodes that must share a rank are one class, the union of the same-rank pairs, and the walk takes a class as one
/// node, so a cycle through two nodes of a class is turned as any other. An edge between two nodes of one class is
/// skipped, and <see cref="DreadRoutes"/> draws it inside the rank. A class stands for its first node by key. Merging
/// the nodes of a constraint into one is a common way to keep it, and this use of it is our own. A graph with no pair has
/// a class of each node and is walked as before.
/// </para>
/// </remarks>
internal static class DreadCycles
{
	/// <summary>The key of a node the author did not declare, before its index is added, which sorts after every declared one.</summary>
	private const double Undeclared = 1e9;

	public static void Run(DreadInput input, DreadScratch scratch)
	{
		var n = input.NodeCount;
		var m = input.EdgeCount;
		scratch.NodeKey = DreadScratch.Doubles(scratch.NodeKey, n);
		scratch.NodeOrder = DreadScratch.Ints(scratch.NodeOrder, n);
		scratch.SortSpare = DreadScratch.Ints(scratch.SortSpare, n);
		scratch.EdgeSkipped = DreadScratch.Bools(scratch.EdgeSkipped, m);
		scratch.EdgeTurned = DreadScratch.Bools(scratch.EdgeTurned, m);
		scratch.EdgeTail = DreadScratch.Ints(scratch.EdgeTail, m);
		scratch.EdgeHead = DreadScratch.Ints(scratch.EdgeHead, m);
		scratch.OutStart = DreadScratch.Ints(scratch.OutStart, n + 1);
		scratch.OutEdges = DreadScratch.Ints(scratch.OutEdges, m);
		scratch.VisitState = DreadScratch.Ints(scratch.VisitState, n);
		scratch.VisitNext = DreadScratch.Ints(scratch.VisitNext, n);
		scratch.VisitStack = DreadScratch.Ints(scratch.VisitStack, n);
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

		var state = scratch.VisitState;
		var stack = scratch.VisitStack;
		Array.Clear(state, 0, n);
		Array.Copy(outStart, next, n);
		for (var i = 0; i < n; i++)
		{
			var root = cls[order[i]];
			if (state[root] != 0)
			{
				continue;
			}

			var depth = 0;
			stack[depth++] = root;
			state[root] = 1;
			while (depth > 0)
			{
				scratch.Check.Tick();
				var v = stack[depth - 1];
				if (next[v] == outStart[v + 1])
				{
					state[v] = 2;
					depth--;
					continue;
				}

				var e = outEdges[next[v]++];
				var w = cls[input.EdgeTarget[e]];
				if (state[w] == 1)
				{
					turned[e] = true;
				}
				else if (state[w] == 0)
				{
					state[w] = 1;
					stack[depth++] = w;
				}
			}
		}

		if (input.TurnLatest)
		{
			TurnLatest(input, scratch);
		}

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
	/// Spike: takes the edges in declared order and turns each one whose head already reaches its tail, so each cycle is
	/// broken at the edge written last.
	/// </summary>
	private static void TurnLatest(DreadInput input, DreadScratch scratch)
	{
		var n = input.NodeCount;
		var cls = scratch.NodeClass;
		var next = new List<int>[n];
		for (var v = 0; v < n; v++)
		{
			next[v] = [];
		}

		var seen = new bool[n];
		var queue = new int[n];
		for (var e = 0; e < input.EdgeCount; e++)
		{
			scratch.EdgeTurned[e] = false;
			if (scratch.EdgeSkipped[e])
			{
				continue;
			}

			var from = cls[input.EdgeSource[e]];
			var to = cls[input.EdgeTarget[e]];
			Array.Clear(seen);
			var count = 0;
			queue[count++] = to;
			seen[to] = true;
			var reaches = false;
			for (var i = 0; i < count && !reaches; i++)
			{
				foreach (var w in next[queue[i]])
				{
					if (w == from)
					{
						reaches = true;
						break;
					}

					if (!seen[w])
					{
						seen[w] = true;
						queue[count++] = w;
					}
				}
			}

			scratch.EdgeTurned[e] = reaches;
			if (reaches)
			{
				next[to].Add(from);
			}
			else
			{
				next[from].Add(to);
			}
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
