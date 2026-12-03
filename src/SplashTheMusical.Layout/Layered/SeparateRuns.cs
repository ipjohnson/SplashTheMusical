namespace SplashTheMusical.Layout.Layered;

/// <summary>
/// S9 of <c>docs/layered-layout/design.md</c> for a nested graph whose edges each join two children of one node, or a
/// node to itself, so that no edge crosses a container's border. Each container is laid out as a run of its own first,
/// deepest first, with its own spacing, and then placed as one node of its parent's run, as Sander (1996) lays out a
/// compound graph's clusters bottom up. An edge that ends on a container ends on that node. Each run goes through S1 to
/// S8 as a flat graph. The root's run, and the run of an <see cref="LayeredHierarchy.IncludeChildren"/> container, keep
/// model order and lay out their components in shared layers, as on a flat graph, in the direction of the run they are
/// part of. A <see cref="LayeredHierarchy.SeparateChildren"/> container is laid out in its own direction without model
/// order, as <see cref="LayeredGraph.ModelOrder"/> says, and its components are each laid out alone and packed in rows
/// by <see cref="Hierarchy.Pack"/>, as the probe file <c>clusters.txt</c> and <c>state/docs-stateDiagram-017</c> show.
/// A container's box is its content's grown by <see cref="Hierarchy.Border"/>. An edge that runs on into an
/// <see cref="LayeredHierarchy.IncludeChildren"/> container to a node inside it meets the container across from that
/// node's centre, the node sits against the side of its layer the edge comes from, and the container keeps its own
/// <see cref="Placement.Spacing.EdgeNodeBetweenLayers"/> from the gap the edge crosses, as
/// <see cref="LayeredGraphEdge.TargetOffset"/>, <see cref="LayeredGraphNode.EnteredFromOutside"/> and
/// <see cref="LayeredGraphNode.TrackSpacing"/> say.
/// </summary>
internal static class SeparateRuns
{
	/// <summary>
	/// Whether the graph has a <see cref="LayeredHierarchy.SeparateChildren"/> container and <see cref="Fits"/> holds for
	/// it: the graphs rollout step 10 laid out and the stage measures of <c>ElkEngineEntries</c> hold to it.
	/// </summary>
	public static bool Applies(LayeredGraph graph)
	{
		var separate = false;
		for (var node = 1; node < graph.Nodes.Count && !separate; node++)
		{
			separate = graph.Nodes[node].Children.Count > 0 && graph.IsSeparate(node);
		}

		return separate && Fits(graph);
	}

	/// <summary>
	/// Whether <see cref="Ends"/> finds the run of every edge, so that no edge crosses the border of a
	/// <see cref="LayeredHierarchy.SeparateChildren"/> container or reaches a container's child from inside it.
	/// </summary>
	public static bool Fits(LayeredGraph graph) => graph.Edges.All(e => Ends(graph, e) is not null);

	/// <summary>
	/// The run that holds the edge and the children of it that stand for the edge's ends: the parent of a self loop's
	/// node, else the node whose different children hold the two ends. An end may lie inside an
	/// <see cref="LayeredHierarchy.IncludeChildren"/> container, as the note of a state lies inside its group in
	/// <c>state/e2e-state-diagram-nightly-check-default-theme</c>, and the edge then ends on that container in the run.
	/// Null when an end lies inside a <see cref="LayeredHierarchy.SeparateChildren"/> container or one end holds the other.
	/// </summary>
	public static (int Run, int Tail, int Head)? Ends(LayeredGraph graph, LayeredGraphEdge edge)
	{
		if (edge.Source == edge.Target)
		{
			return (graph.Nodes[edge.Source].Parent, edge.Source, edge.Source);
		}

		var run = graph.Nodes[edge.Source].Parent;
		while (run >= 0 && graph.ChildOf(run, edge.Target) < 0)
		{
			run = graph.Nodes[run].Parent;
		}

		if (run < 0)
		{
			return null;
		}

		var (tail, head) = (graph.ChildOf(run, edge.Source), graph.ChildOf(run, edge.Target));
		if (tail == head || !Included(graph, tail, edge.Source) || !Included(graph, head, edge.Target))
		{
			return null;
		}

		return (run, tail, head);
	}

	/// <summary>Whether every container from <paramref name="end"/> up to <paramref name="child"/>, without <paramref name="end"/>, includes its children.</summary>
	private static bool Included(LayeredGraph graph, int child, int end)
	{
		for (var node = graph.Nodes[end].Parent; end != child; end = node, node = graph.Nodes[node].Parent)
		{
			if (graph.IsSeparate(node))
			{
				return false;
			}
		}

		return true;
	}

	/// <summary>
	/// Lays out every run, deepest first, and sets the box of every node relative to its parent and the route of every
	/// edge in the coordinates of the run it is in. A route that ends on a container for an end inside it goes on to that
	/// end along its last segment.
	/// </summary>
	/// <exception cref="LayeredException">An edge is one <see cref="Ends"/> finds no run for.</exception>
	public static void Run(LayeredGraph graph)
	{
		var edgesOf = new List<(LayeredGraphEdge Edge, int Tail, int Head)>?[graph.Nodes.Count];
		foreach (var edge in graph.Edges)
		{
			var (run, tail, head) = Ends(graph, edge) ?? throw new LayeredException($"The edge '{edge.Id}' crosses the border of a container laid out on its own.");
			(edgesOf[run] ??= []).Add((edge, tail, head));
			for (var n = edge.Target; n != head; n = graph.Nodes[n].Parent)
			{
				graph.Nodes[n].EnteredFromOutside = true;
			}

			for (var n = edge.Source; n != tail; n = graph.Nodes[n].Parent)
			{
				graph.Nodes[n].LeftToOutside = true;
			}
		}

		for (var node = graph.Nodes.Count - 1; node >= 0; node--)
		{
			if (graph.Nodes[node].Children.Count > 0)
			{
				LayOut(graph, node, edgesOf[node] ?? []);
			}
		}

		for (var run = 0; run < graph.Nodes.Count; run++)
		{
			foreach (var (edge, tail, head) in edgesOf[run] ?? [])
			{
				if (edge.Route is not { Points.Count: >= 2 } route || (tail == edge.Source && head == edge.Target))
				{
					continue;
				}

				var points = route.Points.ToList();
				if (head != edge.Target)
				{
					points.Add(Inside(graph, run, edge.Target, points[^2], points[^1]));
				}

				if (tail != edge.Source)
				{
					points.Insert(0, Inside(graph, run, edge.Source, points[1], points[0]));
				}

				edge.Route = route with { Points = points };
			}
		}
	}

	/// <summary>
	/// Where a route that reaches <paramref name="end"/> from <paramref name="before"/> meets the border of the node
	/// <paramref name="node"/> inside its run's child: on along the segment to the node's side that faces it.
	/// </summary>
	private static LayeredPoint Inside(LayeredGraph graph, int run, int node, LayeredPoint before, LayeredPoint end)
	{
		var (x, y) = (0.0, 0.0);
		for (var n = node; n != run; n = graph.Nodes[n].Parent)
		{
			(x, y) = (x + graph.Nodes[n].X, y + graph.Nodes[n].Y);
		}

		var box = graph.Nodes[node];
		return Math.Abs(before.X - end.X) < Math.Abs(before.Y - end.Y)
			? new LayeredPoint(end.X, end.Y > before.Y ? y : y + box.Height)
			: new LayeredPoint(end.X > before.X ? x : x + box.Width, end.Y);
	}

	private static void LayOut(LayeredGraph graph, int container, List<(LayeredGraphEdge Edge, int Tail, int Head)> edges)
	{
		var node = graph.Nodes[container];
		var options = node.Options!;
		var children = node.Children;
		var packed = container != LayeredGraph.Root && graph.IsSeparate(container);
		List<List<int>> groups = packed ? ConnectedComponents.Run(graph, container)
			: container != LayeredGraph.Root && edges.Count == 0 ? [ByOutsideEnds(graph, container)]
			: [children];
		var direction = graph.DirectionOf(container);
		var horizontal = direction is LayeredDirection.Right or LayeredDirection.Left;
		var flatOptions = container == LayeredGraph.Root
			? options
			: options with { Direction = direction, Padding = new LayeredPadding(0, 0, 0, 0), MinimumSize = null, Header = null };
		var parts = new List<(LayeredGraph Graph, List<int> Nodes, List<(LayeredGraphEdge Edge, int Tail, int Head)> Edges)>(groups.Count);
		var sizes = new List<(double Across, double Along)>(groups.Count);
		foreach (var group in groups)
		{
			var members = group.ToHashSet();
			var own = edges.Where(e => members.Contains(e.Tail)).ToList();

			// EdgeFreePlacement spaces a root's children by the base value, and ELK spaces those of a container in its
			// parent's run by the node spacing, as in flowchart/e2e-flowchart-visual-check-3258-should-render-subgraphs-with-large-nodespacing-and-rankspacing.
			var partOptions = own.Count == 0 && !packed && container != LayeredGraph.Root
				? flatOptions with { SpacingBase = options.NodeNode ?? options.SpacingBase }
				: flatOptions;
			var input = new LayeredInput(
				new LayeredNode(node.Id, 0, 0, [.. group.Select(c => Leaf(graph.Nodes[c]))], partOptions),
				[.. own.Select(e => new LayeredEdge(e.Edge.Id, graph.Nodes[e.Tail].Id, graph.Nodes[e.Head].Id, e.Edge.Labels))]);
			var part = LayeredGraph.Build(input, graph.Scratch);
			part.Buffers.Check = graph.Buffers.Check;
			for (var i = 0; i < group.Count; i++)
			{
				part.Nodes[i + 1].EnteredFromOutside = graph.Nodes[group[i]].EnteredFromOutside;
				part.Nodes[i + 1].LeftToOutside = graph.Nodes[group[i]].LeftToOutside;
				var child = graph.Nodes[group[i]];
				part.Nodes[i + 1].TrackSpacing = child.Children.Count > 0 && !graph.IsSeparate(group[i]) ? new Placement.Spacing(child.Options!).EdgeNodeBetweenLayers : 0;
			}

			for (var i = 0; i < own.Count; i++)
			{
				var (edge, tail, head) = own[i];
				part.Edges[i].SourceOffset = tail == edge.Source ? null : Offset(graph, tail, edge.Source, horizontal);
				part.Edges[i].TargetOffset = head == edge.Target ? null : Offset(graph, head, edge.Target, horizontal);
			}

			if (part.Edges.Count == 0)
			{
				EdgeFreePlacement.Run(part);
			}
			else
			{
				Flat(part);
			}

			var root = part.Nodes[LayeredGraph.Root];
			parts.Add((part, group, own));
			sizes.Add(horizontal ? (root.Height, root.Width) : (root.Width, root.Height));
		}

		double originX = 0, originY = 0;
		(double Across, double Along)[] offsets = [(0, 0)];
		if (container != LayeredGraph.Root)
		{
			var (places, across, along) = Hierarchy.Pack(sizes, options.SpacingBase);
			offsets = places;
			var box = Hierarchy.Border(options, direction, across, along);
			(node.Width, node.Height, originX, originY) = box;
			for (var g = 0; g < parts.Count; g++)
			{
				var (a, b) = offsets[g];
				var (partAcross, partAlong) = sizes[g];
				offsets[g] = direction switch
				{
					LayeredDirection.Up => (originX + a, originY + along - b - partAlong),
					LayeredDirection.Right => (originX + b, originY + a),
					LayeredDirection.Left => (originX + along - b - partAlong, originY + a),
					_ => (originX + a, originY + b),
				};
			}
		}
		else
		{
			var root = parts[0].Graph.Nodes[LayeredGraph.Root];
			(node.Width, node.Height) = (root.Width, root.Height);
		}

		for (var g = 0; g < parts.Count; g++)
		{
			var (part, members, own) = parts[g];
			var (dx, dy) = offsets[g];
			for (var i = 0; i < members.Count; i++)
			{
				var placed = part.Nodes[i + 1];
				(graph.Nodes[members[i]].X, graph.Nodes[members[i]].Y) = (placed.X + dx, placed.Y + dy);
			}

			for (var i = 0; i < own.Count; i++)
			{
				if (part.Edges[i].Route is { } route)
				{
					own[i].Edge.Route = dx == 0 && dy == 0 ? route : route with
					{
						Points = [.. route.Points.Select(p => new LayeredPoint(p.X + dx, p.Y + dy))],
						Labels = [.. route.Labels.Select(l => l is { Width: 0, Height: 0, X: 0, Y: 0 } ? l : l with { X = l.X + dx, Y = l.Y + dy })],
					};
				}
			}
		}
	}

	/// <summary>
	/// Where an edge to <paramref name="end"/>, inside the <see cref="LayeredHierarchy.IncludeChildren"/> container
	/// <paramref name="container"/>, meets the container in its parent's run: across from the end's centre, as the edge
	/// runs straight on into the container in ELK's layouts of <c>flowchart/e2e-conf-and-directives-pr-check-no-config-use-default</c>.
	/// The offset is from the container's centre across the layout direction.
	/// </summary>
	private static double Offset(LayeredGraph graph, int container, int end, bool horizontal)
	{
		var (x, y) = (0.0, 0.0);
		for (var n = end; n != container; n = graph.Nodes[n].Parent)
		{
			(x, y) = (x + graph.Nodes[n].X, y + graph.Nodes[n].Y);
		}

		var (box, outer) = (graph.Nodes[end], graph.Nodes[container]);
		return horizontal ? y + (box.Height / 2) - (outer.Height / 2) : x + (box.Width / 2) - (outer.Width / 2);
	}

	/// <summary>
	/// The children of an <see cref="LayeredHierarchy.IncludeChildren"/> container without edges of its own, in the
	/// order ELK's sweeps give them with the parent's layers. Only the edges that enter the container count, or the edges
	/// that leave it when none enters, as a sweep reads one neighbouring layer. The children without such an edge go
	/// first, then the others by the barycenter of their edges' ends outside, each end at its rank in model order among
	/// the container's outside ends, and ties in model order. In <c>usecase/parser-usecase-011</c> and
	/// <c>usecase/parser-usecase-012</c> the lone <c>Logout</c> comes before <c>Login</c>, in
	/// <c>usecase/parser-usecase-019</c> <c>Login</c>, linked to <c>User</c> and <c>Admin</c>, comes after
	/// <c>Logout</c> and <c>Register</c>, linked to <c>User</c> alone, and in
	/// <c>flowchart/e2e-flowchart-visual-check-3-a-link-with-correct-arrowhead-to-a-subgraph</c> the lone <c>P2.5</c>
	/// comes before <c>P2</c> and <c>P3</c>.
	/// </summary>
	private static List<int> ByOutsideEnds(LayeredGraph graph, int container)
	{
		var children = graph.Nodes[container].Children;
		var (into, outOf) = (new List<(int Child, int Outside)>(), new List<(int Child, int Outside)>());
		foreach (var edge in graph.Edges)
		{
			var (source, target) = (graph.ChildOf(container, edge.Source), graph.ChildOf(container, edge.Target));
			if (source >= 0 && target < 0)
			{
				outOf.Add((source, edge.Target));
			}
			else if (target >= 0 && source < 0)
			{
				into.Add((target, edge.Source));
			}
		}

		var ends = into.Count > 0 ? into : outOf;
		if (ends.Count == 0)
		{
			return children;
		}

		var ranks = ends.Select(e => e.Outside).Distinct().Order().ToList();
		return
		[
			.. children
				.Select((child, index) =>
				{
					var own = ends.Where(e => e.Child == child).ToList();
					return (Child: child, Index: index, Key: own.Count == 0 ? -1 : own.Average(e => ranks.IndexOf(e.Outside)));
				})
				.OrderBy(c => c.Key)
				.ThenBy(c => c.Index)
				.Select(c => c.Child),
		];
	}

	/// <summary>The child as a leaf of its parent's run: a container with the size its own run gave it.</summary>
	private static LayeredNode Leaf(LayeredGraphNode node) => new(node.Id, node.Width, node.Height, [], null, node.FirstLayer);

	/// <summary>S1 to S8 on a flat graph.</summary>
	public static void Flat(LayeredGraph graph)
	{
		CycleBreaking.Run(graph);
		Layering.Run(graph);
		Ordering.Run(graph);
		var geometry = Placement.Run(graph);
		Routing.Run(graph, geometry);
		SelfLoops.Run(graph, geometry);
		Labels.Run(graph, geometry);
	}
}
