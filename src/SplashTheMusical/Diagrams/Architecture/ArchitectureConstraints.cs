// Upstream: packages/mermaid/src/diagrams/architecture/architectureDb.ts, architectureRenderer.ts and architectureTypes.ts
using System.Globalization;
using SplashTheMusical.Layout.Fcose;

namespace SplashTheMusical.Diagrams.Architecture;

/// <summary>
/// The constraints mermaid's architecture renderer gives fcose: <c>getDataStructures</c> of <c>architectureDb.ts</c>,
/// which places the nodes of each connected piece on a grid by their edges' sides, and <c>getAlignments</c> and
/// <c>getRelativeConstraints</c> of <c>architectureRenderer.ts</c>, which turn the grid and the <c>align</c> statements
/// into alignments and relative placements. JavaScript's <c>Map</c> keeps its keys in insertion order and keeps a
/// key's place when it is set again, and the port keeps both, because the order of the constraints changes fcose's
/// result. A node may be queued twice before it is visited, and the port keeps the repeated constraints that gives.
/// </summary>
internal static class ArchitectureConstraints
{
	private const string DefaultGroup = "default";

	/// <summary>The constraints of <paramref name="document"/>, with each relative placement <paramref name="gap"/> apart.</summary>
	public static FcoseConstraints Of(ArchitectureDocument document, double gap)
	{
		var nodes = Nodes(document);
		var (spatialMaps, groupAlignments) = DataStructures(nodes);
		var (horizontal, vertical) = Alignments(nodes, spatialMaps, groupAlignments, document.Alignments);
		var relative = new List<FcoseRelativeConstraint>();
		AddRelativeConstraints(relative, spatialMaps, document.Alignments, gap);
		return new FcoseConstraints
		{
			Horizontal = horizontal,
			Vertical = vertical,
			Relative = relative,
		};
	}

	// The db's nodes map: the services, then the junctions, each with its group and the edges that name it.
	private static OrderedDictionary<string, (string? Parent, List<ArchitectureEdge> Edges)> Nodes(ArchitectureDocument document)
	{
		var nodes = new OrderedDictionary<string, (string? Parent, List<ArchitectureEdge> Edges)>(StringComparer.Ordinal);
		foreach (var service in document.Services)
		{
			nodes[service.Id] = (service.Parent, []);
		}

		foreach (var junction in document.Junctions)
		{
			nodes[junction.Id] = (junction.Parent, []);
		}

		foreach (var edge in document.Edges)
		{
			if (nodes.TryGetValue(edge.LhsId, out var lhs) && nodes.TryGetValue(edge.RhsId, out var rhs))
			{
				lhs.Edges.Add(edge);
				rhs.Edges.Add(edge);
			}
		}

		return nodes;
	}

	// getDataStructures: each node's neighbour per direction pair, a grid position per node of each connected piece
	// from a breadth-first walk, and the alignment of each pair of groups an edge crosses between.
	private static (List<OrderedDictionary<string, (int X, int Y)>> SpatialMaps, Dictionary<(string, string), string> GroupAlignments) DataStructures(
		OrderedDictionary<string, (string? Parent, List<ArchitectureEdge> Edges)> nodes)
	{
		var groupAlignments = new Dictionary<(string, string), string>();
		var adjacency = new OrderedDictionary<string, OrderedDictionary<string, string>>(StringComparer.Ordinal);
		foreach (var (id, node) in nodes)
		{
			var directions = new OrderedDictionary<string, string>(StringComparer.Ordinal);
			foreach (var edge in node.Edges)
			{
				var lhsGroup = nodes.TryGetValue(edge.LhsId, out var l) ? l.Parent : null;
				var rhsGroup = nodes.TryGetValue(edge.RhsId, out var r) ? r.Parent : null;
				if (lhsGroup is { Length: > 0 } && rhsGroup is { Length: > 0 } && !string.Equals(lhsGroup, rhsGroup, StringComparison.Ordinal))
				{
					var alignment = Alignment(edge.LhsDir, edge.RhsDir);
					if (alignment != "bend")
					{
						groupAlignments[GroupKey(lhsGroup, rhsGroup)] = alignment;
					}
				}

				if (string.Equals(edge.LhsId, id, StringComparison.Ordinal))
				{
					if (Pair(edge.LhsDir, edge.RhsDir) is { } pair)
					{
						directions[pair] = edge.RhsId;
					}
				}
				else if (Pair(edge.RhsDir, edge.LhsDir) is { } pair)
				{
					directions[pair] = edge.LhsId;
				}
			}

			adjacency[id] = directions;
		}

		var visited = new HashSet<string>(StringComparer.Ordinal);
		var notVisited = new OrderedDictionary<string, bool>(StringComparer.Ordinal);
		foreach (var id in adjacency.Keys)
		{
			notVisited[id] = true;
		}

		var spatialMaps = new List<OrderedDictionary<string, (int X, int Y)>>();
		while (notVisited.Count > 0)
		{
			var start = notVisited.GetAt(0).Key;
			var spatialMap = new OrderedDictionary<string, (int X, int Y)>(StringComparer.Ordinal) { [start] = (0, 0) };
			var queue = new Queue<string>();
			queue.Enqueue(start);
			while (queue.Count > 0)
			{
				var id = queue.Dequeue();
				visited.Add(id);
				notVisited.Remove(id);
				var position = spatialMap[id];
				foreach (var (pair, other) in adjacency[id])
				{
					if (!visited.Contains(other))
					{
						spatialMap[other] = Shift(position, pair);
						queue.Enqueue(other);
					}
				}
			}

			spatialMaps.Add(spatialMap);
		}

		return (spatialMaps, groupAlignments);
	}

	// getAlignments: the nodes of each grid row and column, kept apart per group unless an edge aligns the groups.
	private static (List<IReadOnlyList<string>> Horizontal, List<IReadOnlyList<string>> Vertical) Alignments(
		OrderedDictionary<string, (string? Parent, List<ArchitectureEdge> Edges)> nodes,
		List<OrderedDictionary<string, (int X, int Y)>> spatialMaps,
		Dictionary<(string, string), string> groupAlignments,
		List<ArchitectureAlignment> hints)
	{
		var horizontalRaw = new List<IReadOnlyList<string>>();
		var verticalRaw = new List<IReadOnlyList<string>>();
		foreach (var spatialMap in spatialMaps)
		{
			var horizontalAlignments = new OrderedDictionary<int, OrderedDictionary<string, List<string>>>();
			var verticalAlignments = new OrderedDictionary<int, OrderedDictionary<string, List<string>>>();
			foreach (var (id, (x, y)) in spatialMap)
			{
				var group = nodes.TryGetValue(id, out var node) && node.Parent is { } parent ? parent : DefaultGroup;
				foreach (var alignment in (ReadOnlySpan<OrderedDictionary<string, List<string>>>)[GetOrAdd(horizontalAlignments, y), GetOrAdd(verticalAlignments, x)])
				{
					if (!alignment.TryGetValue(group, out var list))
					{
						list = [];
						alignment[group] = list;
					}

					list.Add(id);
				}
			}

			AddAligned(horizontalRaw, Flatten(horizontalAlignments, "horizontal", groupAlignments));
			AddAligned(verticalRaw, Flatten(verticalAlignments, "vertical", groupAlignments));
		}

		var declared = new HashSet<string>(StringComparer.Ordinal);
		foreach (var hint in hints)
		{
			declared.UnionWith(hint.Members);
		}

		var horizontal = Undeclared(horizontalRaw, declared);
		var vertical = Undeclared(verticalRaw, declared);
		foreach (var hint in hints)
		{
			if (hint.Members.Count < 2)
			{
				continue;
			}

			(hint.Direction == ArchitectureAlignmentDirection.Row ? horizontal : vertical).Add([.. hint.Members]);
		}

		return (horizontal, vertical);
	}

	private static OrderedDictionary<string, List<string>> GetOrAdd(OrderedDictionary<int, OrderedDictionary<string, List<string>>> map, int key)
	{
		if (!map.TryGetValue(key, out var value))
		{
			value = new OrderedDictionary<string, List<string>>(StringComparer.Ordinal);
			map[key] = value;
		}

		return value;
	}

	private static void AddAligned(List<IReadOnlyList<string>> raw, IEnumerable<List<string>> flattened)
	{
		foreach (var ids in flattened)
		{
			if (ids.Count > 1)
			{
				raw.Add(ids);
			}
		}
	}

	// The alignments that hold no node an align statement names.
	private static List<IReadOnlyList<string>> Undeclared(List<IReadOnlyList<string>> raw, HashSet<string> declared)
	{
		var kept = new List<IReadOnlyList<string>>();
		foreach (var ids in raw)
		{
			var any = false;
			foreach (var id in ids)
			{
				if (declared.Contains(id))
				{
					any = true;
					break;
				}
			}

			if (!any)
			{
				kept.Add(ids);
			}
		}

		return kept;
	}

	// flattenAlignments: one list per row or column, or one per group where two groups are not aligned that way.
	private static IEnumerable<List<string>> Flatten(OrderedDictionary<int, OrderedDictionary<string, List<string>>> alignmentMap, string direction, Dictionary<(string, string), string> groupAlignments)
	{
		var flattened = new OrderedDictionary<string, List<string>>(StringComparer.Ordinal);
		foreach (var (numeric, alignments) in alignmentMap)
		{
			var dir = numeric.ToString(CultureInfo.InvariantCulture);
			var count = 0;
			if (alignments.Count == 1)
			{
				flattened[dir] = alignments.GetAt(0).Value;
				continue;
			}

			for (var i = 0; i < alignments.Count - 1; i++)
			{
				for (var j = i + 1; j < alignments.Count; j++)
				{
					var a = alignments.GetAt(i);
					var b = alignments.GetAt(j);
					var aGroup = a.Key;
					var aIds = a.Value;
					var bGroup = b.Key;
					var bIds = b.Value;
					if ((groupAlignments.TryGetValue(GroupKey(aGroup, bGroup), out var alignment) && alignment == direction)
						|| aGroup == DefaultGroup
						|| bGroup == DefaultGroup)
					{
						flattened[dir] = [.. flattened.TryGetValue(dir, out var before) ? before : [], .. aIds, .. bIds];
					}
					else
					{
						flattened[dir + "-" + count++.ToString(CultureInfo.InvariantCulture)] = aIds;
						flattened[dir + "-" + count++.ToString(CultureInfo.InvariantCulture)] = bIds;
					}
				}
			}
		}

		return new List<List<string>>(flattened.Values);
	}

	// getRelativeConstraints: the align statements' neighbours, then each grid neighbour of a breadth-first walk of each
	// piece's grid from its origin, except a pair an align statement places.
	private static void AddRelativeConstraints(
		List<FcoseRelativeConstraint> constraints,
		List<OrderedDictionary<string, (int X, int Y)>> spatialMaps,
		List<ArchitectureAlignment> hints,
		double gap)
	{
		var declaredPairs = new HashSet<(string, string)>();
		foreach (var hint in hints)
		{
			for (var i = 0; i < hint.Members.Count - 1; i++)
			{
				var (a, b) = (hint.Members[i], hint.Members[i + 1]);
				declaredPairs.Add((a, b));
				declaredPairs.Add((b, a));
				constraints.Add(new FcoseRelativeConstraint(hint.Direction == ArchitectureAlignmentDirection.Row, a, b, gap));
			}
		}

		ReadOnlySpan<(char Dir, int Dx, int Dy)> directions = [('L', -1, 0), ('R', 1, 0), ('T', 0, 1), ('B', 0, -1)];
		foreach (var spatialMap in spatialMaps)
		{
			var inverse = new Dictionary<(int, int), string>();
			foreach (var (id, position) in spatialMap)
			{
				inverse[position] = id;
			}

			var queue = new Queue<(int X, int Y)>();
			queue.Enqueue((0, 0));
			var visited = new HashSet<(int, int)>();
			while (queue.Count > 0)
			{
				var current = queue.Dequeue();
				visited.Add(current);
				if (!inverse.TryGetValue(current, out var currentId))
				{
					continue;
				}

				foreach (var direction in directions)
				{
					var dir = direction.Dir;
					var next = (current.X + direction.Dx, current.Y + direction.Dy);
					if (!inverse.TryGetValue(next, out var nextId) || visited.Contains(next))
					{
						continue;
					}

					queue.Enqueue(next);
					if (declaredPairs.Contains((currentId, nextId)))
					{
						continue;
					}

					constraints.Add(dir switch
					{
						'L' => new FcoseRelativeConstraint(true, nextId, currentId, gap),
						'R' => new FcoseRelativeConstraint(true, currentId, nextId, gap),
						'T' => new FcoseRelativeConstraint(false, nextId, currentId, gap),
						_ => new FcoseRelativeConstraint(false, currentId, nextId, gap),
					});
				}
			}
		}
	}

	/// <summary><c>architectureGroupAlignmentKey</c>: the two group ids in JavaScript's sort order.</summary>
	private static (string, string) GroupKey(string a, string b) => string.CompareOrdinal(a, b) <= 0 ? (a, b) : (b, a);

	/// <summary><c>getArchitectureDirectionAlignment</c>.</summary>
	private static string Alignment(ArchitectureDirection a, ArchitectureDirection b) =>
		IsX(a) != IsX(b) ? "bend"
		: IsX(a) ? "horizontal"
		: "vertical";

	/// <summary><c>getArchitectureDirectionPair</c>: the two sides as letters, or <c>null</c> for two equal sides.</summary>
	private static string? Pair(ArchitectureDirection source, ArchitectureDirection target) =>
		source == target ? null : string.Concat(Letter(source), Letter(target));

	/// <summary><c>shiftPositionByArchitectureDirectionPair</c>: the grid position of the node across the pair.</summary>
	private static (int X, int Y) Shift((int X, int Y) position, string pair)
	{
		var (x, y) = position;
		var (lhs, rhs) = (pair[0], pair[1]);
		if (lhs is 'L' or 'R')
		{
			return rhs is 'T' or 'B'
				? (x + (lhs == 'L' ? -1 : 1), y + (rhs == 'T' ? 1 : -1))
				: (x + (lhs == 'L' ? -1 : 1), y);
		}

		return rhs is 'L' or 'R'
			? (x + (rhs == 'L' ? 1 : -1), y + (lhs == 'T' ? 1 : -1))
			: (x, y + (lhs == 'T' ? 1 : -1));
	}

	public static bool IsX(ArchitectureDirection direction) => direction is ArchitectureDirection.Left or ArchitectureDirection.Right;

	public static char Letter(ArchitectureDirection direction) =>
		direction switch
		{
			ArchitectureDirection.Left => 'L',
			ArchitectureDirection.Right => 'R',
			ArchitectureDirection.Top => 'T',
			_ => 'B',
		};
}
