namespace SplashTheMusical.Animations;

/// <summary>A module whose diagrams have a natural order, which the presets of an animation block expand along.</summary>
internal interface IAnimationOrder
{
	/// <summary>
	/// The natural order of the elements of <paramref name="scope"/>, the scope of <paramref name="document"/>.
	/// <paramref name="from"/> is the source id of a node the order starts from, or <c>null</c> for the diagram's roots.
	/// </summary>
	AnimationOrder NaturalOrder(MermaidDocument document, AnimationScope scope, string? from);

	/// <summary>
	/// The preset <c>auto</c> plays on <paramref name="document"/>: <c>walk</c>, <c>build</c>, <c>point</c> or
	/// <c>flow</c>. When that preset has nothing to play on the diagram, <c>auto</c> plays <c>build</c>.
	/// </summary>
	string Auto(MermaidDocument document, AnimationScope scope);

	/// <summary>What the preset <c>point</c> rings on <paramref name="document"/>, or <c>null</c> when the type has nothing to pick.</summary>
	PointPick? Point(MermaidDocument document, AnimationScope scope) => null;

	/// <summary>
	/// The source ids of the nodes of the route the preset <c>flow</c> runs along, each linked to the next, or <c>null</c>
	/// for every link of the diagram.
	/// </summary>
	IReadOnlyList<string>? FlowPath(MermaidDocument document, AnimationScope scope) => null;
}

/// <summary>What the preset <c>point</c> rings: the highlight <c>lowest</c> or <c>biggest</c>, or each element of <see cref="Lit"/>.</summary>
/// <param name="Kind">Which of the three the pick is.</param>
/// <param name="Lit">
/// For <see cref="PointPickKind.Lit"/>, the elements a <c>node</c> highlight rings, a node or a group, and a
/// <c>path</c> highlight lights, a link, such as a mindmap's root or a sankey diagram's biggest flows.
/// </param>
internal sealed record PointPick(PointPickKind Kind, IReadOnlyList<ScopeElement> Lit)
{
	/// <summary>The highlight <c>lowest</c> as <c>fail</c>.</summary>
	public static readonly PointPick Lowest = new(PointPickKind.Lowest, []);

	/// <summary>The highlight <c>biggest</c>.</summary>
	public static readonly PointPick Biggest = new(PointPickKind.Biggest, []);

	/// <summary>A highlight of each of <paramref name="lit"/>, or <c>null</c> when it is empty.</summary>
	public static PointPick? Of(IReadOnlyList<ScopeElement> lit) => lit.Count > 0 ? new(PointPickKind.Lit, lit) : null;
}

/// <summary>Which highlight a <see cref="PointPick"/> is.</summary>
internal enum PointPickKind
{
	Lowest,
	Biggest,
	Lit,
}

/// <summary>The natural order, the auto, the point and the flow route of one document, as its module's <see cref="IAnimationOrder"/> gives them.</summary>
internal sealed class DiagramOrder(IAnimationOrder module, MermaidDocument document, AnimationScope scope)
{
	public AnimationOrder Natural(string? from) => module.NaturalOrder(document, scope, from);

	public string Auto() => module.Auto(document, scope);

	public PointPick? Point() => module.Point(document, scope);

	public IReadOnlyList<string>? FlowPath() => module.FlowPath(document, scope);
}

/// <summary>
/// The natural order of a diagram's elements: the positions <c>build</c> takes one step each and <c>tour</c> takes its
/// parts from, and the edges in the order the source declares them, which <c>walk</c> takes. Elements no position holds
/// are visible from the start.
/// </summary>
internal sealed record AnimationOrder(IReadOnlyList<IReadOnlyList<ScopeElement>> Positions, IReadOnlyList<ScopeElement> Edges)
{
	/// <summary>The id of the group each node or group is a member of, by the member's id, which <c>walk</c> shows with its first member.</summary>
	public IReadOnlyDictionary<string, string> Groups { get; init; } = new Dictionary<string, string>(StringComparer.Ordinal);

	/// <summary>The order of a chart: each element its own position, in document order, as a chart's entries come in source order.</summary>
	public static AnimationOrder Entries(AnimationScope scope)
	{
		var positions = new List<IReadOnlyList<ScopeElement>>(scope.Elements.Count);
		foreach (var element in scope.Elements)
		{
			positions.Add([element]);
		}

		return new(positions, []);
	}

	/// <summary>
	/// The order of a tree, a mindmap or a tree view: its root, or the node <paramref name="from"/> names, then each level
	/// below it, a node with the edge into it, and its edges in the order the scope gives them.
	/// </summary>
	public static AnimationOrder Tree(AnimationScope scope, string? from)
	{
		var edges = OfKind(scope, AnimationElementKind.Edge);
		if (TreeRoot(scope, from) is not { } root)
		{
			return new AnimationOrder([], edges);
		}

		return new AnimationOrder([[root], .. scope.Levels(root)], edges);
	}

	/// <summary>What <c>point</c> rings on a tree: its root.</summary>
	public static PointPick? TreePoint(AnimationScope scope) =>
		TreeRoot(scope, null) is { SourceId: not null } root ? PointPick.Of([root]) : null;

	/// <summary>The node <paramref name="from"/> names, or else the first node no branch leads to.</summary>
	private static ScopeElement? TreeRoot(AnimationScope scope, string? from)
	{
		if (from is not null && scope.Find(from) is { Element.Kind: AnimationElementKind.Node } named)
		{
			return named;
		}

		var children = new HashSet<string>(StringComparer.Ordinal);
		foreach (var branches in scope.Branches.Values)
		{
			foreach (var branch in branches)
			{
				children.Add(branch.Child.Element.Id);
			}
		}

		foreach (var element in scope.Elements)
		{
			if (element.Element.Kind == AnimationElementKind.Node && !children.Contains(element.Element.Id))
			{
				return element;
			}
		}

		return null;
	}

	private static List<ScopeElement> OfKind(AnimationScope scope, AnimationElementKind kind)
	{
		var elements = new List<ScopeElement>();
		foreach (var element in scope.Elements)
		{
			if (element.Element.Kind == kind)
			{
				elements.Add(element);
			}
		}

		return elements;
	}

	/// <summary>
	/// The order of a graph: breadth first from the roots, a root being a node no edge enters, in declaration order, or
	/// from <paramref name="from"/>. Nodes a pass does not reach start a pass of their own from the first of them in
	/// declaration order, after the positions of the passes before it. An edge comes in the position after its source,
	/// and a group with its first child.
	/// </summary>
	/// <param name="children">The ids of each group's members, nodes and groups.</param>
	/// <param name="implied">Links the passes follow that are no element, such as a composite state's to its start state.</param>
	public static AnimationOrder Graph(AnimationScope scope, IReadOnlyDictionary<string, IReadOnlyList<string>> children, string? from, IReadOnlyList<ScopeElement>? implied = null)
	{
		var nodes = OfKind(scope, AnimationElementKind.Node);
		var groups = OfKind(scope, AnimationElementKind.Group);
		var edges = OfKind(scope, AnimationElementKind.Edge);
		var (vertices, known, outgoing, entered) = Adjacency(nodes, [.. edges, .. implied ?? []]);

		var level = new Dictionary<string, int>(StringComparer.Ordinal);
		var visits = new Dictionary<string, int>(StringComparer.Ordinal);
		var last = -1;
		var starts = from is not null && known.Contains(from)
			? [from]
			: Roots(vertices, entered);
		Pass(starts, 0);
		foreach (var vertex in vertices)
		{
			if (!level.ContainsKey(vertex))
			{
				Pass([vertex], last + 1);
			}
		}

		var groupPositions = new Dictionary<string, int>(StringComparer.Ordinal);
		var positions = new List<List<ScopeElement>>();
		var visited = new List<(ScopeElement Node, int Visit, int Index)>(nodes.Count);
		for (var i = 0; i < nodes.Count; i++)
		{
			visited.Add((nodes[i], visits[Key(nodes[i])], i));
		}

		visited.Sort((a, b) => a.Visit != b.Visit ? a.Visit.CompareTo(b.Visit) : a.Index.CompareTo(b.Index));
		foreach (var (node, _, _) in visited)
		{
			At(level[Key(node)]).Add(node);
		}

		foreach (var group in groups)
		{
			At(GroupPosition(Key(group), 0)).Add(group);
		}

		foreach (var edge in edges)
		{
			At(edge.From is not null && level.TryGetValue(edge.From, out var source) ? source + 1 : 0).Add(edge);
		}

		var memberOf = new Dictionary<string, string>(StringComparer.Ordinal);
		foreach (var group in groups)
		{
			if (children.TryGetValue(Key(group), out var members))
			{
				foreach (var member in members)
				{
					if (member != Key(group))
					{
						memberOf.TryAdd(member, Key(group));
					}
				}
			}
		}

		return new AnimationOrder(positions, edges) { Groups = memberOf };

		void Pass(List<string> roots, int first)
		{
			var queue = new Queue<string>();
			foreach (var root in roots)
			{
				if (level.TryAdd(root, first))
				{
					visits[root] = visits.Count;
					queue.Enqueue(root);
				}
			}

			while (queue.Count > 0)
			{
				var vertex = queue.Dequeue();
				last = Math.Max(last, level[vertex]);
				if (!outgoing.TryGetValue(vertex, out var targets))
				{
					continue;
				}

				foreach (var target in targets)
				{
					if (level.TryAdd(target, level[vertex] + 1))
					{
						visits[target] = visits.Count;
						queue.Enqueue(target);
					}
				}
			}
		}

		int GroupPosition(string id, int depth)
		{
			if (groupPositions.TryGetValue(id, out var cached))
			{
				return cached;
			}

			var position = level.TryGetValue(id, out var own) ? own : int.MaxValue;
			if (depth < 64 && children.TryGetValue(id, out var members))
			{
				foreach (var member in members)
				{
					var child = level.TryGetValue(member, out var memberLevel)
						? memberLevel
						: children.ContainsKey(member) ? GroupPosition(member, depth + 1) : int.MaxValue;
					position = Math.Min(position, child);
				}
			}

			position = position == int.MaxValue ? 0 : position;
			groupPositions[id] = position;
			return position;
		}

		List<ScopeElement> At(int position)
		{
			while (positions.Count <= position)
			{
				positions.Add([]);
			}

			return positions[position];
		}
	}

	/// <summary>
	/// The source ids of the nodes of the longest path of a graph, which <c>flow</c> runs along on a Wardley map. The
	/// path starts at a root, a node no edge enters, or at the first node no pass from the roots reaches, as
	/// <see cref="Graph"/> starts its passes. A depth-first pass from each start leaves out
	/// each edge back to a node the pass is still in, so the path visits each node once. Of the longest paths, the one
	/// with the earliest start and then the earliest declared edges is taken. A start no edge leaves is a path of one node.
	/// </summary>
	public static IReadOnlyList<string> LongestPath(AnimationScope scope)
	{
		var (vertices, _, outgoing, entered) = Adjacency(OfKind(scope, AnimationElementKind.Node), OfKind(scope, AnimationElementKind.Edge));
		if (vertices.Count == 0)
		{
			return [];
		}

		var done = new Dictionary<string, bool>(StringComparer.Ordinal);
		var length = new Dictionary<string, int>(StringComparer.Ordinal);
		var next = new Dictionary<string, string?>(StringComparer.Ordinal);
		var starts = new List<string>();
		foreach (var root in Roots(vertices, entered))
		{
			Search(root);
		}

		foreach (var vertex in vertices)
		{
			Search(vertex);
		}

		var start = starts[0];
		foreach (var candidate in starts)
		{
			if (length[candidate] > length[start])
			{
				start = candidate;
			}
		}

		var path = new List<string> { start };
		while (next[path[^1]] is { } step)
		{
			path.Add(step);
		}

		return path;

		void Search(string root)
		{
			if (!done.TryAdd(root, false))
			{
				return;
			}

			starts.Add(root);
			var stack = new Stack<(string Vertex, int Edge)>();
			stack.Push((root, 0));
			while (stack.TryPop(out var top))
			{
				var targets = outgoing.GetValueOrDefault(top.Vertex);
				if (targets is not null && top.Edge < targets.Count)
				{
					stack.Push((top.Vertex, top.Edge + 1));
					var target = targets[top.Edge];
					if (done.TryAdd(target, false))
					{
						stack.Push((target, 0));
					}

					continue;
				}

				// A target not done yet is a node the pass is still in, so its edge is left out.
				var best = 1;
				string? bestNext = null;
				foreach (var target in targets ?? [])
				{
					if (done[target] && length[target] + 1 > best)
					{
						best = length[target] + 1;
						bestNext = target;
					}
				}

				done[top.Vertex] = true;
				length[top.Vertex] = best;
				next[top.Vertex] = bestNext;
			}
		}
	}

	/// <summary>
	/// The id an edge's ends and a group's members name a node by: its source id, which an ER diagram's entity draws under
	/// another id.
	/// </summary>
	internal static string Key(ScopeElement node) => node.SourceId ?? node.Element.Id;

	/// <summary>The vertices no edge enters, in order.</summary>
	private static List<string> Roots(List<string> vertices, HashSet<string> entered)
	{
		var roots = new List<string>();
		foreach (var vertex in vertices)
		{
			if (!entered.Contains(vertex))
			{
				roots.Add(vertex);
			}
		}

		return roots;
	}

	/// <summary>
	/// The vertices of a graph, its nodes and then the ends of its edges no node declares, in declaration order, and the
	/// targets of each vertex's edges in declaration order.
	/// </summary>
	private static (List<string> Vertices, HashSet<string> Known, Dictionary<string, List<string>> Outgoing, HashSet<string> Entered) Adjacency(
		IEnumerable<ScopeElement> nodes,
		IEnumerable<ScopeElement> edges)
	{
		var vertices = new List<string>();
		var known = new HashSet<string>(StringComparer.Ordinal);
		foreach (var node in nodes)
		{
			if (known.Add(Key(node)))
			{
				vertices.Add(Key(node));
			}
		}

		var outgoing = new Dictionary<string, List<string>>(StringComparer.Ordinal);
		var entered = new HashSet<string>(StringComparer.Ordinal);
		foreach (var edge in edges)
		{
			foreach (var end in (ReadOnlySpan<string?>)[edge.From, edge.To])
			{
				if (end is not null && known.Add(end))
				{
					vertices.Add(end);
				}
			}

			if (edge.From is null || edge.To is null)
			{
				continue;
			}

			if (!outgoing.TryGetValue(edge.From, out var targets))
			{
				outgoing[edge.From] = targets = [];
			}

			targets.Add(edge.To);
			entered.Add(edge.To);
		}

		return (vertices, known, outgoing, entered);
	}

	/// <summary>
	/// The order of a diagram whose nodes land one after another, such as a git graph's commits: each node is a position,
	/// in the order it lands, with the links into it and the groups it is the first member of. From
	/// <paramref name="from"/>, the nodes before it are no position and are visible from the start, as are the groups
	/// without a member. The edges come in the order of the nodes they enter.
	/// </summary>
	public static AnimationOrder Landing(AnimationScope scope, string? from)
	{
		var nodes = OfKind(scope, AnimationElementKind.Node);
		var index = new Dictionary<string, int>(StringComparer.Ordinal);
		for (var i = 0; i < nodes.Count; i++)
		{
			index.TryAdd(Key(nodes[i]), i);
		}

		var start = from is not null && index.TryGetValue(from, out var named) ? named : 0;
		var positions = new List<List<ScopeElement>>();
		for (var i = start; i < nodes.Count; i++)
		{
			positions.Add([nodes[i]]);
		}

		var entering = new List<(ScopeElement Edge, int At, int Order)>();
		foreach (var edge in OfKind(scope, AnimationElementKind.Edge))
		{
			entering.Add((edge, edge.To is not null && index.TryGetValue(edge.To, out var to) ? to : -1, entering.Count));
		}

		entering.Sort((a, b) => a.At != b.At ? a.At.CompareTo(b.At) : a.Order.CompareTo(b.Order));
		var edges = new List<ScopeElement>(entering.Count);
		foreach (var (edge, _, _) in entering)
		{
			edges.Add(edge);
		}

		foreach (var edge in edges)
		{
			if (edge.To is not null && index.TryGetValue(edge.To, out var to) && to >= start)
			{
				positions[to - start].Add(edge);
			}
		}

		foreach (var group in OfKind(scope, AnimationElementKind.Group))
		{
			if (scope.Children.TryGetValue(Key(group), out var members) && members.Count > 0
				&& index.TryGetValue(members[0], out var first) && first >= start)
			{
				positions[first - start].Add(group);
			}
		}

		return new AnimationOrder([.. positions], edges);
	}

	/// <summary>
	/// The order of a sequence diagram: each message is a position, in source order, with the notes and activations that
	/// come with it, and the participants none. A note or an activation before every message comes with the first.
	/// </summary>
	public static AnimationOrder Messages(AnimationScope scope)
	{
		var messages = OfKind(scope, AnimationElementKind.Message);
		var positions = new List<List<ScopeElement>>(messages.Count);
		var index = new Dictionary<string, int>(StringComparer.Ordinal);
		for (var i = 0; i < messages.Count; i++)
		{
			positions.Add([messages[i]]);
			index[messages[i].Element.Id] = i;
		}

		if (positions.Count > 0)
		{
			foreach (var element in scope.Elements)
			{
				if (element.Element.Kind is AnimationElementKind.Note or AnimationElementKind.Activation)
				{
					positions[element.With is { } message && index.TryGetValue(message, out var at) ? at : 0].Add(element);
				}
			}
		}

		return new AnimationOrder([.. positions], messages);
	}
}
