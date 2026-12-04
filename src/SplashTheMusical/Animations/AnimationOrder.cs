namespace SplashTheMusical.Animations;

/// <summary>A module whose diagrams have a natural order, which the presets of an animation block expand along.</summary>
internal interface IAnimationOrder
{
	/// <summary>
	/// The natural order of the elements of <paramref name="scope"/>, the scope of <paramref name="document"/>.
	/// <paramref name="from"/> is the source id of a node the order starts from, or <c>null</c> for the diagram's roots.
	/// </summary>
	AnimationOrder NaturalOrder(MermaidDocument document, AnimationScope scope, string? from);
}

/// <summary>
/// The natural order of a diagram's elements: the positions <c>build</c> and <c>pulse</c> take one step each, and the
/// edges in the order the source declares them, which <c>trace</c> takes. Elements no position holds are visible from
/// the start.
/// </summary>
internal sealed record AnimationOrder(IReadOnlyList<IReadOnlyList<ScopeElement>> Positions, IReadOnlyList<ScopeElement> Edges)
{
	/// <summary>
	/// The order of a graph: breadth first from the roots, a root being a node no edge enters, in declaration order, or
	/// from <paramref name="from"/>. Nodes a pass does not reach start a pass of their own from the first of them in
	/// declaration order, after the positions of the passes before it. An edge comes in the position after its source,
	/// and a group with its first child.
	/// </summary>
	/// <param name="children">The ids of each group's members, nodes and groups.</param>
	public static AnimationOrder Graph(AnimationScope scope, IReadOnlyDictionary<string, IReadOnlyList<string>> children, string? from)
	{
		var nodes = scope.Elements.Where(e => e.Element.Kind == AnimationElementKind.Node).ToList();
		var groups = scope.Elements.Where(e => e.Element.Kind == AnimationElementKind.Group).ToList();
		var edges = scope.Elements.Where(e => e.Element.Kind == AnimationElementKind.Edge).ToList();

		var vertices = new List<string>();
		var known = new HashSet<string>(StringComparer.Ordinal);
		foreach (var node in nodes)
		{
			if (known.Add(node.Element.Id))
			{
				vertices.Add(node.Element.Id);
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

		var level = new Dictionary<string, int>(StringComparer.Ordinal);
		var visits = new Dictionary<string, int>(StringComparer.Ordinal);
		var last = -1;
		var starts = from is not null && known.Contains(from)
			? [from]
			: vertices.Where(v => !entered.Contains(v)).ToList();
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
		foreach (var node in nodes.OrderBy(n => visits[n.Element.Id]))
		{
			At(level[node.Element.Id]).Add(node);
		}

		foreach (var group in groups)
		{
			At(GroupPosition(group.Element.Id, 0)).Add(group);
		}

		foreach (var edge in edges)
		{
			At(edge.From is not null && level.TryGetValue(edge.From, out var source) ? source + 1 : 0).Add(edge);
		}

		return new AnimationOrder(positions, edges);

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

	/// <summary>The order of a sequence diagram: each message is a position, in source order, and the participants none.</summary>
	public static AnimationOrder Messages(AnimationScope scope)
	{
		var messages = scope.Elements.Where(e => e.Element.Kind == AnimationElementKind.Message).ToList();
		return new AnimationOrder([.. messages.Select(m => (IReadOnlyList<ScopeElement>)[m])], messages);
	}
}
