namespace SplashTheMusical.Diagrams.Flowchart;

/// <summary>
/// The order of the rows and the columns of a matrix. A node stands before every node it points at, unless an edge between
/// them is on a cycle, so each cell on the other side of the diagonal is an edge that closes one.
/// </summary>
/// <remarks>
/// The nodes of a subgraph stand together where that rule lets them. They always do when no two subgraphs lead to each other.
/// Subgraphs that do, through nodes that are on no cycle, are parted. What is left open follows the source.
/// </remarks>
internal sealed class FlowchartMatrixOrder
{
	private readonly List<List<string>> _paths;
	private readonly List<int>[] _next;
	private readonly Checkpoint _checkpoint;
	private readonly List<int> _order;

	private FlowchartMatrixOrder(List<List<string>> paths, List<int>[] next, Checkpoint checkpoint)
	{
		_paths = paths;
		_next = next;
		_checkpoint = checkpoint;
		_order = new List<int>(paths.Count);
	}

	/// <summary>The indices of the nodes in the order of the matrix.</summary>
	/// <param name="paths">The ids of the subgraphs that hold each node, the outermost first. The nodes are in the order of the source.</param>
	/// <param name="links">The two ends of each edge.</param>
	public static List<int> Of(List<List<string>> paths, List<(int From, int To)> links, Checkpoint checkpoint)
	{
		ArgumentNullException.ThrowIfNull(paths);
		ArgumentNullException.ThrowIfNull(links);
		var next = new List<int>[paths.Count];
		var all = new List<int>(paths.Count);
		for (var i = 0; i < next.Length; i++)
		{
			next[i] = [];
			all.Add(i);
		}

		foreach (var (from, to) in links)
		{
			if (from != to && !next[from].Contains(to))
			{
				next[from].Add(to);
			}
		}

		var order = new FlowchartMatrixOrder(paths, next, checkpoint);
		order.Place(all, 0);
		return order._order;
	}

	/// <summary>The length of the start that two paths share.</summary>
	public static int Shared(List<string> a, List<string> b)
	{
		var shared = 0;
		while (shared < a.Count && shared < b.Count && a[shared] == b[shared])
		{
			shared++;
		}

		return shared;
	}

	/// <summary>Places nodes that the same subgraphs hold down to <paramref name="depth"/>, each subgraph under it as one where it can be.</summary>
	private void Place(List<int> nodes, int depth)
	{
		_checkpoint.Check();
		var units = Units(nodes, depth);
		var links = Links(units);
		foreach (var part in Sorted(Parts(links), links, units, keepTogether: false))
		{
			if (part.Count == 1)
			{
				PlaceUnit(units[part[0]], depth);
				continue;
			}

			// The units lead to each other, but the nodes in them may not.
			var members = new List<int>();
			foreach (var unit in part)
			{
				members.AddRange(units[unit]);
			}

			members.Sort();
			PlaceApart(members, depth);
		}
	}

	private void PlaceUnit(List<int> unit, int depth)
	{
		if (_paths[unit[0]].Count > depth)
		{
			Place(unit, depth + 1);
		}
		else
		{
			_order.AddRange(unit);
		}
	}

	/// <summary>Places nodes by their own edges, and goes on with the subgraph of the last one while it can.</summary>
	private void PlaceApart(List<int> nodes, int depth)
	{
		var single = nodes.ConvertAll(static node => new List<int> { node });
		var links = Links(single);
		foreach (var part in Sorted(Parts(links), links, single, keepTogether: true))
		{
			if (part.Count == 1)
			{
				_order.Add(nodes[part[0]]);
			}
			else
			{
				PlaceCycle(part.ConvertAll(node => nodes[node]), depth);
			}
		}
	}

	/// <summary>
	/// Places nodes that all lead to each other. Each edge between them is on a cycle, so each order is right, and this one
	/// keeps the subgraphs whole and has few edges that point back: the heuristic of Eades, Lin and Smyth.
	/// </summary>
	private void PlaceCycle(List<int> nodes, int depth)
	{
		nodes.Sort();
		var units = Units(nodes, depth);
		if (units.Count == 1)
		{
			PlaceUnit(units[0], depth);
			return;
		}

		var weights = Weights(units);
		var left = new List<int>(units.Count);
		for (var i = 0; i < units.Count; i++)
		{
			left.Add(i);
		}

		var last = new List<int>();
		while (left.Count > 0)
		{
			_checkpoint.Check();
			var best = 0;
			var bestScore = double.NegativeInfinity;
			var isEnd = false;
			for (var i = 0; i < left.Count; i++)
			{
				var (given, got) = (0, 0);
				foreach (var other in left)
				{
					given += weights[left[i]][other];
					got += weights[other][left[i]];
				}

				if (given == 0 && left.Count > 1)
				{
					(best, isEnd) = (i, true);
					break;
				}

				var score = got == 0 ? double.PositiveInfinity : given - got;
				if (score > bestScore)
				{
					(best, bestScore) = (i, score);
				}
			}

			var unit = left[best];
			left.RemoveAt(best);
			if (isEnd)
			{
				last.Add(unit);
			}
			else
			{
				PlaceUnit(units[unit], depth);
			}
		}

		for (var i = last.Count - 1; i >= 0; i--)
		{
			PlaceUnit(units[last[i]], depth);
		}
	}

	/// <summary>The nodes that one subgraph at <paramref name="depth"/> holds together, and each other node alone, by their first node.</summary>
	private List<List<int>> Units(List<int> nodes, int depth)
	{
		var units = new List<List<int>>();
		var groups = new Dictionary<string, List<int>>(StringComparer.Ordinal);
		foreach (var node in nodes)
		{
			if (_paths[node].Count <= depth)
			{
				units.Add([node]);
			}
			else if (groups.TryGetValue(_paths[node][depth], out var group))
			{
				group.Add(node);
			}
			else
			{
				group = [node];
				groups[_paths[node][depth]] = group;
				units.Add(group);
			}
		}

		return units;
	}

	/// <summary>The number of edges from each unit to each other one.</summary>
	private int[][] Weights(List<List<int>> units)
	{
		var unitOf = new Dictionary<int, int>();
		for (var i = 0; i < units.Count; i++)
		{
			foreach (var node in units[i])
			{
				unitOf[node] = i;
			}
		}

		var weights = new int[units.Count][];
		for (var i = 0; i < units.Count; i++)
		{
			weights[i] = new int[units.Count];
			foreach (var node in units[i])
			{
				foreach (var to in _next[node])
				{
					if (unitOf.TryGetValue(to, out var other) && other != i)
					{
						weights[i][other]++;
					}
				}
			}
		}

		return weights;
	}

	private bool[][] Links(List<List<int>> units)
	{
		var weights = Weights(units);
		var links = new bool[units.Count][];
		for (var i = 0; i < links.Length; i++)
		{
			links[i] = new bool[links.Length];
			for (var j = 0; j < links.Length; j++)
			{
				links[i][j] = weights[i][j] > 0;
			}
		}

		return links;
	}

	/// <summary>The largest sets of units that all lead to each other, in which a unit on no cycle is alone.</summary>
	private List<List<int>> Parts(bool[][] links)
	{
		var count = links.Length;
		var reaches = new bool[count][];
		for (var i = 0; i < count; i++)
		{
			_checkpoint.Check();
			reaches[i] = new bool[count];
			var open = new List<int> { i };
			while (open.Count > 0)
			{
				var at = open[^1];
				open.RemoveAt(open.Count - 1);
				for (var j = 0; j < count; j++)
				{
					if (links[at][j] && !reaches[i][j])
					{
						reaches[i][j] = true;
						open.Add(j);
					}
				}
			}
		}

		var parts = new List<List<int>>();
		var placed = new bool[count];
		for (var i = 0; i < count; i++)
		{
			if (placed[i])
			{
				continue;
			}

			var part = new List<int> { i };
			for (var j = i + 1; j < count; j++)
			{
				if (reaches[i][j] && reaches[j][i])
				{
					part.Add(j);
					placed[j] = true;
				}
			}

			parts.Add(part);
		}

		return parts;
	}

	/// <summary>
	/// The parts, each before those it leads to, and otherwise in the order of the source. With
	/// <paramref name="keepTogether"/> the next part is the one that shares most subgraphs with the part before.
	/// </summary>
	private List<List<int>> Sorted(List<List<int>> parts, bool[][] links, List<List<int>> units, bool keepTogether)
	{
		// How many links from parts that are not placed yet lead to each part.
		var waits = new int[parts.Count];
		for (var i = 0; i < parts.Count; i++)
		{
			waits[i] = LinksInto(parts[i], parts, links) - LinksBetween(parts[i], parts[i], links);
		}

		var sorted = new List<List<int>>(parts.Count);
		var placed = new bool[parts.Count];
		List<string>? last = null;
		while (sorted.Count < parts.Count)
		{
			_checkpoint.Check();
			var best = -1;
			var bestShared = -1;
			for (var i = 0; i < parts.Count; i++)
			{
				if (placed[i] || waits[i] > 0)
				{
					continue;
				}

				var shared = keepTogether && last is not null ? Shared(last, _paths[units[parts[i][0]][0]]) : 0;
				if (shared > bestShared)
				{
					(best, bestShared) = (i, shared);
				}
			}

			var part = parts[best];
			placed[best] = true;
			sorted.Add(part);
			last = _paths[units[part[^1]][0]];
			for (var i = 0; i < parts.Count; i++)
			{
				if (!placed[i])
				{
					waits[i] -= LinksBetween(part, parts[i], links);
				}
			}
		}

		return sorted;
	}

	private static int LinksInto(List<int> part, List<List<int>> parts, bool[][] links)
	{
		var count = 0;
		foreach (var other in parts)
		{
			count += LinksBetween(other, part, links);
		}

		return count;
	}

	private static int LinksBetween(List<int> from, List<int> to, bool[][] links)
	{
		var count = 0;
		foreach (var a in from)
		{
			foreach (var b in to)
			{
				count += links[a][b] ? 1 : 0;
			}
		}

		return count;
	}
}
