namespace SplashTheMusical.Layout.Layered;

/// <summary>
/// S1 of <c>docs/layered-layout/design.md</c>: a depth-first search that reverses each edge it meets that points to a
/// node still on its stack, the back edges of Tarjan (1972), as Gansner et al. (1993), section 2.1, break cycles. The
/// search starts from the leaves no edge enters, in model order, then from the remaining leaves in model order, and
/// follows each leaf's outgoing edges in model order. An edge that enters a leaf pinned to the first layer from one
/// that is not is reversed before the search, as ELK does in
/// <c>flowchart/e2e-flowchart-visual-check-should-keep-the-true-entry-on-top-when-a-back-edge-feeds-it-79</c>.
/// </summary>
internal static class CycleBreaking
{
	/// <summary>
	/// Sets <see cref="LayeredGraphEdge.Reversed"/> on the edges of <paramref name="graph"/> whose
	/// <see cref="LayeredGraphEdge.Tail"/> and <see cref="LayeredGraphEdge.Head"/> differ, so that they form no cycle.
	/// Other edges are not reversed.
	/// </summary>
	public static void Run(LayeredGraph graph)
	{
		var edges = new (int Tail, int Head)[graph.Edges.Count];
		for (var e = 0; e < edges.Length; e++)
		{
			var edge = graph.Edges[e];
			edges[e] = Ranked(edge) ? (edge.Tail, edge.Head) : (-1, -1);
		}

		var reversed = Reverse(graph.Nodes.Count, graph.IsLeaf, edges, node => graph.Nodes[node].FirstLayer);
		for (var e = 0; e < edges.Length; e++)
		{
			graph.Edges[e].Reversed = reversed[e];
		}
	}

	/// <summary>
	/// The edges to reverse so that <paramref name="edges"/>, between the vertices <c>0</c> to <c>count - 1</c> for which
	/// <paramref name="isVertex"/> holds, form no cycle. An edge whose tail is -1 or equals its head takes no part.
	/// </summary>
	/// <param name="first">Whether a vertex is pinned to the first layer.</param>
	public static bool[] Reverse(int count, Func<int, bool> isVertex, IReadOnlyList<(int Tail, int Head)> edges, Func<int, bool> first)
	{
		var reversed = new bool[edges.Count];
		var outgoing = new List<int>?[count];
		var entered = new bool[count];
		for (var e = 0; e < edges.Count; e++)
		{
			var (tail, head) = edges[e];
			if (tail < 0 || tail == head)
			{
				continue;
			}

			if (first(head) && !first(tail))
			{
				reversed[e] = true;
				continue;
			}

			(outgoing[tail] ??= []).Add(e);
			entered[head] = true;
		}

		// 0 unvisited, 1 on the stack, 2 done.
		var state = new byte[count];
		var stack = new Stack<(int Node, int Next)>();

		void Search(int start)
		{
			state[start] = 1;
			stack.Push((start, 0));
			while (stack.Count > 0)
			{
				var (node, next) = stack.Pop();
				var list = outgoing[node];
				if (list is null || next == list.Count)
				{
					state[node] = 2;
					continue;
				}

				stack.Push((node, next + 1));
				var head = edges[list[next]].Head;
				switch (state[head])
				{
					case 0:
						state[head] = 1;
						stack.Push((head, 0));
						break;
					case 1:
						reversed[list[next]] = true;
						break;
				}
			}
		}

		for (var pass = 0; pass < 2; pass++)
		{
			for (var node = 0; node < count; node++)
			{
				if (state[node] == 0 && isVertex(node) && entered[node] == (pass == 1))
				{
					Search(node);
				}
			}
		}

		return reversed;
	}

	/// <summary>Whether the stages that layer the leaves take the edge: its tail and head are different leaves.</summary>
	public static bool Ranked(LayeredGraphEdge edge) =>
		edge.Tail != edge.Head;
}
