namespace SplashTheMusical.Layout.Swimlane;

/// <summary>
/// <c>buildLaneModel</c> of mermaid's <c>lanes.ts</c>: a lane is a group without a parent, and a node's lane is the
/// nearest lane among its ancestors. mermaid 12.3.0's diagrams set no lane roles, so there are no pools.
/// </summary>
internal sealed class SwimlaneLanes
{
	private readonly Dictionary<string, SwimlaneNode> _byId = new(StringComparer.Ordinal);
	private readonly HashSet<string> _lanes = new(StringComparer.Ordinal);
	private readonly Dictionary<string, string?> _laneOf = new(StringComparer.Ordinal);

	public SwimlaneLanes(IEnumerable<SwimlaneNode> nodes)
	{
		foreach (var node in nodes)
		{
			_byId[node.Id] = node;
			if (node.IsGroup && string.IsNullOrEmpty(node.ParentId))
			{
				_lanes.Add(node.Id);
			}
		}
	}

	public bool IsLane(string id) => _lanes.Contains(id);

	public string? LaneIdOf(string id)
	{
		if (_laneOf.TryGetValue(id, out var cached))
		{
			return cached;
		}

		string? lane = null;
		var seen = new HashSet<string>(StringComparer.Ordinal) { id };
		var node = _byId.GetValueOrDefault(id);
		var current = node?.ParentId;
		while (!string.IsNullOrEmpty(current) && !seen.Contains(current))
		{
			if (_lanes.Contains(current))
			{
				lane = current;
				break;
			}

			seen.Add(current);
			node = _byId.GetValueOrDefault(current);
			current = node?.ParentId;
		}

		_laneOf[id] = lane;
		return lane;
	}

	/// <summary>
	/// <c>createTopLaneResolver</c>: each node of the graph's lane, from the lanes of the layout's nodes. An id that is
	/// not a node of the graph has none.
	/// </summary>
	public static Func<string, string?> Resolver(PhaseGraph g)
	{
		var model = new SwimlaneLanes(g.Layout.Nodes);
		var map = new Dictionary<string, string?>(StringComparer.Ordinal);
		foreach (var id in g.Nodes)
		{
			map[id] = model.LaneIdOf(id);
		}

		return id => map.GetValueOrDefault(id);
	}

	/// <summary><c>buildTopLaneOrder</c>: the lanes in the layout's order, reversed.</summary>
	public static List<string> SourceOrder(PhaseGraph g)
	{
		var model = new SwimlaneLanes(g.Layout.Nodes);
		var seen = new HashSet<string>(StringComparer.Ordinal);
		var lanes = new List<string>();
		foreach (var node in g.Layout.Nodes)
		{
			if (model.IsLane(node.Id) && seen.Add(node.Id))
			{
				lanes.Add(node.Id);
			}
		}

		lanes.Reverse();
		return lanes;
	}

	/// <summary><c>resolveTopLaneOrder</c>: the preferred lanes that exist, then the others in source order.</summary>
	public static List<string> Order(PhaseGraph g, List<string>? preferred)
	{
		var source = SourceOrder(g);
		if (preferred is null || preferred.Count == 0)
		{
			return source;
		}

		var known = new HashSet<string>(source, StringComparer.Ordinal);
		var seen = new HashSet<string>(StringComparer.Ordinal);
		var resolved = new List<string>();
		foreach (var lane in preferred)
		{
			if (known.Contains(lane) && seen.Add(lane))
			{
				resolved.Add(lane);
			}
		}

		foreach (var lane in source)
		{
			if (!seen.Contains(lane))
			{
				resolved.Add(lane);
			}
		}

		return resolved;
	}
}

/// <summary>An edge of the graph the phases lay out, with the layout edge it came from.</summary>
internal sealed class PhaseEdge(string id, string src, string dst, SwimlaneEdge @ref)
{
	public string Id { get; } = id;

	public string Src { get; } = src;

	public string Dst { get; } = dst;

	public SwimlaneEdge Ref { get; } = @ref;
}

/// <summary>
/// The <c>Graph</c> of mermaid's <c>helpers.ts</c>: node ids, edges, and the nodes by id. <see cref="Nodes"/> is in the
/// order of <see cref="NodeById"/>'s keys after <see cref="Normalize"/>, as a JavaScript <c>Map</c> keeps them.
/// </summary>
internal sealed class PhaseGraph
{
	public required List<string> Nodes { get; init; }

	public required List<PhaseEdge> Edges { get; init; }

	public required SwimlaneGraph Layout { get; init; }

	public required Dictionary<string, SwimlaneNode> NodeById { get; init; }

	/// <summary>The keys of <see cref="NodeById"/> in insertion order.</summary>
	public required List<string> NodeOrder { get; init; }

	/// <summary><c>normalizeGraph</c>: the edges between known nodes, once per id and ends, and the nodes in key order.</summary>
	public static PhaseGraph Normalize(PhaseGraph g)
	{
		var seen = new HashSet<string>(StringComparer.Ordinal);
		var edges = new List<PhaseEdge>();
		foreach (var e in g.Edges)
		{
			if (!g.NodeById.ContainsKey(e.Src) || !g.NodeById.ContainsKey(e.Dst))
			{
				continue;
			}

			if (seen.Add($"{e.Id}:{e.Src}->{e.Dst}"))
			{
				edges.Add(e);
			}
		}

		return new PhaseGraph
		{
			Nodes = [.. g.NodeOrder],
			Edges = edges,
			Layout = g.Layout,
			NodeById = new Dictionary<string, SwimlaneNode>(g.NodeById, StringComparer.Ordinal),
			NodeOrder = [.. g.NodeOrder],
		};
	}

	public bool IsGroup(string id) => NodeById.TryGetValue(id, out var node) && node.IsGroup;

	public List<PhaseEdge> Incoming(string v)
	{
		var incoming = new List<PhaseEdge>();
		foreach (var e in Edges)
		{
			if (e.Dst == v)
			{
				incoming.Add(e);
			}
		}

		return incoming;
	}
}
