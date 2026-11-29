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
		var outgoing = new List<int>?[graph.Nodes.Count];
		var entered = new bool[graph.Nodes.Count];
		for (var e = 0; e < graph.Edges.Count; e++)
		{
			var edge = graph.Edges[e];
			edge.Reversed = false;
			if (!Ranked(edge))
			{
				continue;
			}

			if (graph.Nodes[edge.Head].FirstLayer && !graph.Nodes[edge.Tail].FirstLayer)
			{
				edge.Reversed = true;
				continue;
			}

			(outgoing[edge.Tail] ??= []).Add(e);
			entered[edge.Head] = true;
		}

		// 0 unvisited, 1 on the stack, 2 done.
		var state = new byte[graph.Nodes.Count];
		var stack = new Stack<(int Node, int Next)>();

		void Search(int start)
		{
			state[start] = 1;
			stack.Push((start, 0));
			while (stack.Count > 0)
			{
				var (node, next) = stack.Pop();
				var edges = outgoing[node];
				if (edges is null || next == edges.Count)
				{
					state[node] = 2;
					continue;
				}

				stack.Push((node, next + 1));
				var edge = graph.Edges[edges[next]];
				switch (state[edge.Head])
				{
					case 0:
						state[edge.Head] = 1;
						stack.Push((edge.Head, 0));
						break;
					case 1:
						edge.Reversed = true;
						break;
				}
			}
		}

		for (var pass = 0; pass < 2; pass++)
		{
			for (var node = 0; node < graph.Nodes.Count; node++)
			{
				if (state[node] == 0 && graph.IsLeaf(node) && entered[node] == (pass == 1))
				{
					Search(node);
				}
			}
		}
	}

	/// <summary>Whether the stages that layer the leaves take the edge: its tail and head are different leaves.</summary>
	public static bool Ranked(LayeredGraphEdge edge) =>
		edge.Tail != edge.Head;
}
