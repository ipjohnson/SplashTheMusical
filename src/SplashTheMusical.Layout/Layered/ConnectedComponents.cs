namespace SplashTheMusical.Layout.Layered;

/// <summary>
/// S0 of <c>docs/layered-layout/design.md</c>: the children of a graph laid out on its own, grouped into the connected
/// components of the edges between them, in the order the components follow each other across the layout direction.
/// </summary>
internal static class ConnectedComponents
{
	/// <summary>
	/// The children of <paramref name="container"/> by component, each in model order. A component's place is the
	/// least model index of its leaves that no edge enters, or of all its leaves when every one has an incoming edge.
	/// An edge connects the children that hold its ends. A self loop enters no leaf.
	/// </summary>
	public static List<List<int>> Run(LayeredGraph graph, int container)
	{
		var children = graph.Nodes[container].Children;
		var slot = new Dictionary<int, int>(children.Count);
		for (var i = 0; i < children.Count; i++)
		{
			slot[children[i]] = i;
		}

		var parent = new int[children.Count];
		for (var i = 0; i < parent.Length; i++)
		{
			parent[i] = i;
		}

		int Find(int i)
		{
			while (parent[i] != i)
			{
				parent[i] = parent[parent[i]];
				i = parent[i];
			}

			return i;
		}

		var entered = new HashSet<int>();
		foreach (var edge in graph.Edges)
		{
			if (edge.Source != edge.Target)
			{
				entered.Add(edge.Target);
			}

			var a = graph.ChildOf(container, edge.Source);
			var b = graph.ChildOf(container, edge.Target);
			if (a >= 0 && b >= 0)
			{
				var (ra, rb) = (Find(slot[a]), Find(slot[b]));
				if (ra != rb)
				{
					parent[Math.Max(ra, rb)] = Math.Min(ra, rb);
				}
			}
		}

		var members = new Dictionary<int, List<int>>();
		var places = new Dictionary<int, (int Source, int Any)>();
		for (var i = 0; i < children.Count; i++)
		{
			var root = Find(i);
			if (!members.TryGetValue(root, out var list))
			{
				members[root] = list = [];
				places[root] = (int.MaxValue, int.MaxValue);
			}

			list.Add(children[i]);
			var (source, any) = places[root];
			foreach (var leaf in Leaves(graph, children[i]))
			{
				any = Math.Min(any, leaf);
				if (!entered.Contains(leaf))
				{
					source = Math.Min(source, leaf);
				}
			}

			places[root] = (source, any);
		}

		return [.. members
			.OrderBy(p => places[p.Key].Source != int.MaxValue ? places[p.Key].Source : places[p.Key].Any)
			.ThenBy(p => p.Value[0])
			.Select(p => p.Value)];
	}

	/// <summary>The leaves at or below <paramref name="node"/>, in model order.</summary>
	private static IEnumerable<int> Leaves(LayeredGraph graph, int node)
	{
		var stack = new Stack<int>();
		stack.Push(node);
		while (stack.Count > 0)
		{
			var current = stack.Pop();
			var children = graph.Nodes[current].Children;
			if (children.Count == 0)
			{
				yield return current;
			}

			for (var i = children.Count - 1; i >= 0; i--)
			{
				stack.Push(children[i]);
			}
		}
	}
}
