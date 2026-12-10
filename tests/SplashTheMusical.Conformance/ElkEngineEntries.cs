using SplashTheMusical.Layout.Layered;

namespace SplashTheMusical.Conformance;

/// <summary>
/// The stages of the layered engine in <c>src/SplashTheMusical.ReindeerRenderingKernel/Layered</c> as entries of
/// the stage files of <c>mise run stages</c>, scored by the measures of <see cref="ElkStageComparer"/> as the spikes are. Each
/// rollout step of <c>docs/layered-layout/design.md</c> adds its stage here.
/// </summary>
internal static class ElkEngineEntries
{
	/// <summary>
	/// The whole engine on the calls with an edge and a container laid out on its own, as rollout step 10 holds it. A
	/// call with a container that asks for an algorithm other than <c>elk.layered</c> is left out, as the design's scope
	/// leaves out <c>elk.box</c> and <c>elk.rectpacking</c>. A call the engine refuses fails.
	/// </summary>
	public static readonly ElkStageEntry Separate = new(ElkStageComparer.WholeEngine, "engine: graphs with a separate container", c =>
	{
		var options = c.Record.Input.Options.Where(o => o.OwnerKind == "node" && !o.IsProperty).ToList();
		if (c.Record.Input.Edges.Count == 0
			|| !options.Any(o => o.Key == "elk.hierarchyHandling" && o.Value == "SEPARATE_CHILDREN")
			|| options.Any(o => o.Key == "elk.algorithm" && o.Value != "elk.layered"))
		{
			return null;
		}

		try
		{
			return ElkStageComparer.Whole(c, Layout(c));
		}
		catch (LayeredException)
		{
			return false;
		}
	});

	/// <summary>
	/// The whole engine on every call, with no stage held still, as rollout step 11 holds it. A call with a container
	/// that asks for an algorithm other than <c>elk.layered</c> is left out. A call the engine refuses fails.
	/// </summary>
	public static readonly ElkStageEntry Assembled = new(ElkStageComparer.WholeEngine, "engine: every graph", c => Laid(c, _ => true));

	/// <summary>The whole engine on the nested calls with an edge where each edge stays in one run, as <see cref="SeparateRuns.Fits"/> says.</summary>
	public static readonly ElkStageEntry InOneRun = new(ElkStageComparer.WholeEngine, "engine: nested graphs, each edge in one run", c =>
		Laid(c, graph => graph.Edges.Count > 0 && Hierarchy.IsNested(graph) && SeparateRuns.Fits(graph)));

	/// <summary>The whole engine on the nested calls with an edge that crosses a container's border.</summary>
	public static readonly ElkStageEntry AcrossBorders = new(ElkStageComparer.WholeEngine, "engine: nested graphs, an edge across a border", c =>
		Laid(c, graph => graph.Edges.Count > 0 && Hierarchy.IsNested(graph) && !SeparateRuns.Fits(graph)));

	/// <summary>Whether a node of the call asks for an algorithm other than <c>elk.layered</c>, which the design's scope leaves out.</summary>
	private static bool OtherAlgorithm(ElkStageCase c) =>
		c.Record.Input.Options.Any(o => o.OwnerKind == "node" && !o.IsProperty && o.Key == "elk.algorithm" && o.Value != "elk.layered");

	private static bool? Laid(ElkStageCase c, Func<LayeredGraph, bool> applies)
	{
		if (OtherAlgorithm(c))
		{
			return null;
		}

		try
		{
			return applies(LayeredGraph.Build(ElkLayeredInput.From(c.Record.Input))) ? ElkStageComparer.Whole(c, Layout(c)) : null;
		}
		catch (LayeredException)
		{
			return false;
		}
	}

	public static readonly ElkStageEntry[] Entries =
	[
		new("S1", "engine: depth first, sources first", c => ElkStageComparer.CycleBreaking(c, Reversed(c))),
		new("S2", "engine: network simplex, a centre label takes a layer, balanced", c => ElkStageComparer.Layering(c, Layers(c))),
		new("S3", "engine: barycenter sweeps down and up, model order ties", c => ElkStageComparer.Ordering(c, Order(c))),
		new("S4", "engine: ends spread on a side in the order of their other ends", c => ElkStageComparer.Ports(c, PortEnds(c))),
		new("S5", "engine: balanced Brandes–Köpf on ports, a track per jog", c => c.Graph.Leaves.Count == 0 || OtherAlgorithm(c) ? null : ElkStageComparer.Placement(c, Placed(c))),
		new("S6", "engine: orthogonal, a track per overlapping jog", c => ElkStageComparer.Routing(c, Routes(c))),
		new("S7", "engine: before the node, nested in model order", c => ElkStageComparer.SelfLoops(c, Loops(c))),
		new("S8", "engine: centre label on its dummy, end labels at the ports", c => c.CentreLabels.Count == 0 ? null : ElkStageComparer.Labels(c, LabelBoxes(c))),
		new("S9", "engine: children's box grown by padding, header and minimum size, or the run's box", c => ElkStageComparer.Clusters(c, ClusterBoxes(c))),
		new("S0", "engine: least source first", c => ElkStageComparer.Components(c, Components(c))),
		new(ElkStageComparer.WholeEngine, "engine: graphs without edges", c => c.Record.Input.Edges.Count > 0 ? null : ElkStageComparer.Whole(c, Layout(c))),
		Separate,
		InOneRun,
		AcrossBorders,
		Assembled,
	];

	/// <summary>The edges <see cref="CycleBreaking"/> reverses.</summary>
	private static HashSet<string> Reversed(ElkStageCase c)
	{
		var graph = LayeredGraph.Build(ElkLayeredInput.From(c.Record.Input));
		CycleBreaking.Run(graph);
		return [.. graph.Edges.Where(e => e.Reversed).Select(e => e.Id)];
	}

	/// <summary>
	/// The leaves of each layer <see cref="Layering"/> gives, with ELK's orientation of each edge whose ends ELK put in
	/// different layers, the measure's <see cref="ElkStageCase.Oriented"/>. The other edges are left out.
	/// </summary>
	private static List<IReadOnlyList<string>> Layers(ElkStageCase c)
	{
		if (c.Layers.Count < 2)
		{
			return [];
		}

		if (c.Graph.Clusters.Count > 0)
		{
			return [.. NestedLayers(c)];
		}

		var earlier = c.Oriented.ToDictionary(e => e.Id, e => e.V, StringComparer.Ordinal);
		var input = ElkLayeredInput.From(c.Record.Input);
		input = input with { Edges = [.. input.Edges.Where(e => earlier.ContainsKey(e.Id))] };
		var graph = LayeredGraph.Build(input);
		foreach (var edge in graph.Edges)
		{
			edge.Reversed = graph.Nodes[edge.Tail].Id != earlier[edge.Id];
		}

		Layering.Run(graph);
		return [.. Enumerable.Range(0, graph.Nodes.Count)
			.Where(graph.IsLeaf)
			.GroupBy(i => graph.Nodes[i].Layer)
			.OrderBy(g => g.Key)
			.Select(g => (IReadOnlyList<string>)[.. g.Select(i => graph.Nodes[i].Id)])];
	}

	/// <summary>
	/// ELK's layers in the order <see cref="Ordering"/> gives them, with ELK's layer of each leaf and ELK's orientation
	/// of each edge whose ends ELK put in different layers. The other edges are left out.
	/// </summary>
	private static List<IReadOnlyList<string>> Order(ElkStageCase c)
	{
		if (!c.Layers.Any(l => l.Count > 1))
		{
			return [];
		}

		if (c.Graph.Clusters.Count > 0)
		{
			return NestedOrder(c);
		}

		var earlier = c.Oriented.ToDictionary(e => e.Id, e => e.V, StringComparer.Ordinal);
		var input = ElkLayeredInput.From(c.Record.Input);
		input = input with { Edges = [.. input.Edges.Where(e => earlier.ContainsKey(e.Id))] };
		var graph = LayeredGraph.Build(input);
		foreach (var edge in graph.Edges)
		{
			edge.Reversed = graph.Nodes[edge.Tail].Id != earlier[edge.Id];
		}

		for (var i = 0; i < graph.Nodes.Count; i++)
		{
			if (graph.IsLeaf(i))
			{
				graph.Nodes[i].Layer = c.LayerOf.TryGetValue(graph.Nodes[i].Id, out var layer) ? layer : 0;
			}
		}

		Ordering.Run(graph);
		return [.. graph.Layers.Select(l => (IReadOnlyList<string>)[.. l.Where(v => !graph.IsDummy(v)).Select(v => graph.Nodes[v].Id)])];
	}

	/// <summary>
	/// The boxes <see cref="Placement"/> gives with ELK's layers and order. Each leaf takes ELK's layer and each edge
	/// whose ends ELK put in different layers ELK's orientation. <see cref="Ordering"/> gives the long edges their
	/// dummies, and each layer is then put in ELK's order: a leaf by the centre of ELK's box across the layout direction,
	/// a dummy by where ELK's route crosses the middle of the layer. An edge between leaves of one layer and a self loop
	/// are kept, because they join components. Any other edge, such as one that ends on a container, is left out.
	/// <see cref="Routing"/> and <see cref="SelfLoops"/> then route the edges on the placed boxes, and <see cref="Labels"/>
	/// places their labels. A nested graph goes through <see cref="SeparateRuns"/> with each run's layers and order held
	/// by <see cref="HoldRun"/>, or through <see cref="EdgeFreePlacement"/> when it has no edge, and a nested graph
	/// <see cref="SeparateRuns.Fits"/> refuses is laid out by the whole engine.
	/// </summary>
	internal static CandidateLayout Placed(ElkStageCase c)
	{
		if (c.Graph.Clusters.Count > 0)
		{
			var nested = LayeredGraph.Build(EdgeFreeRunsInElkOrder(c, ElkLayeredInput.From(c.Record.Input)));
			if (nested.Edges.Count == 0)
			{
				EdgeFreePlacement.Run(nested);
			}
			else if (SeparateRuns.Fits(nested))
			{
				SeparateRuns.Run(nested, run => HoldRun(c, run));
			}
			else
			{
				return Layout(c);
			}

			return ElkLayeredInput.Candidate(c.Record.Input, nested.ToLayout());
		}

		var graph = Held(c);
		var geometry = Placement.Run(graph);
		Routing.Run(graph, geometry);
		SelfLoops.Run(graph, geometry);
		Labels.Run(graph, geometry);
		return ElkLayeredInput.Candidate(c.Record.Input, graph.ToLayout());
	}

	/// <summary>
	/// The route ends <see cref="Ports"/> gives on the leaves of <see cref="ElkStageCase.PortEdges"/>, with ELK's layers
	/// and order as <see cref="Placed"/> holds them and ELK's node boxes: an end is the centre of ELK's box across the
	/// layout direction and the port's offset from it.
	/// </summary>
	private static Dictionary<string, (double Start, double End)> PortEnds(ElkStageCase c)
	{
		var graph = Held(c);
		var vertices = new Placement.Vertices(graph, c.Horizontal);
		var starts = new Dictionary<string, double>(StringComparer.Ordinal);
		var ends = new Dictionary<string, double>(StringComparer.Ordinal);
		double Centre(int node)
		{
			var box = c.Elk.Boxes[graph.Nodes[node].Id];
			return c.Across((box.X + (box.Width / 2), box.Y + (box.Height / 2)));
		}

		foreach (var link in vertices.Links)
		{
			var edge = graph.Edges[link.Edge];
			if (!graph.IsDummy(link.Upper))
			{
				(edge.Reversed ? ends : starts)[edge.Id] = Centre(link.Upper) + link.UpperOffset;
			}

			if (!graph.IsDummy(link.Lower))
			{
				(edge.Reversed ? starts : ends)[edge.Id] = Centre(link.Lower) + link.LowerOffset;
			}
		}

		return starts.Where(p => ends.ContainsKey(p.Key)).ToDictionary(p => p.Key, p => (p.Value, ends[p.Key]), StringComparer.Ordinal);
	}

	/// <summary>
	/// What <see cref="Routing"/> is given with the stages before it held still: ELK's layers and order as
	/// <see cref="Placed"/> holds them, ELK's node boxes and route ends, and each dummy where ELK's route crosses the
	/// middle of its layer. Along the layout direction a vertex starts where ELK's box does, a dummy in the middle of its
	/// layer, and a gap runs from the end of a layer's boxes to the start of the next one's. A layer's span runs over its
	/// boxes, ELK's head and tail labels of its leaves, and ELK's box of each cluster whose leaves all lie in it. A graph
	/// laid out up or left is mirrored along the layout direction, which keeps every bend.
	/// </summary>
	private static (LayeredGraph Graph, Placement.Geometry Geometry) HeldGeometry(ElkStageCase c)
	{
		var graph = Held(c);
		var vertices = new Placement.Vertices(graph, c.Horizontal);
		var (_, middles) = LabelledLayers(c);
		var sign = c.Graph.Direction is "UP" or "LEFT" ? -1 : 1;
		var centre = new double[vertices.Count];
		var along = new double[vertices.Count];
		var layers = graph.Layers.Where(l => l.Count > 0).ToList();
		foreach (var layer in graph.Layers)
		{
			foreach (var v in layer)
			{
				if (!graph.IsDummy(v))
				{
					var box = c.Elk.Boxes[graph.Nodes[v].Id];
					centre[v] = c.Across((box.X + (box.Width / 2), box.Y + (box.Height / 2)));
					along[v] = sign > 0 ? c.Along((box.X, box.Y)) : -c.Along((box.X + box.Width, box.Y + box.Height));
					continue;
				}

				var dummy = graph.Dummies[v - graph.Nodes.Count];
				var middle = sign * middles[dummy.Layer];
				along[v] = middle - (vertices.Along[v] / 2);
				centre[v] = c.Elk.Edges.TryGetValue(dummy.Edge.Id, out var points) && Crossing(c, points, middles[dummy.Layer]) is { } across ? across : double.NaN;
			}
		}

		foreach (var link in vertices.Links)
		{
			var edge = graph.Edges[link.Edge];
			if (!c.Elk.Edges.TryGetValue(edge.Id, out var points) || points.Count < 2)
			{
				continue;
			}

			var (source, target) = (c.Across(points[0]), c.Across(points[^1]));
			if (!graph.IsDummy(link.Upper))
			{
				link.UpperOffset = (edge.Reversed ? target : source) - centre[link.Upper];
			}

			if (!graph.IsDummy(link.Lower))
			{
				link.LowerOffset = (edge.Reversed ? source : target) - centre[link.Lower];
			}
		}

		var gaps = new (double Start, double End)[Math.Max(0, layers.Count - 1)];
		for (var i = 0; i + 1 < layers.Count; i++)
		{
			gaps[i] = (layers[i].Max(v => along[v] + vertices.Along[v]), layers[i + 1].Min(v => along[v]));
		}

		var endLabels = c.EndLabels.ToLookup(l => l.Node, l => l.Box, StringComparer.Ordinal);
		var spans = new (double Start, double End)[layers.Count];
		for (var i = 0; i < layers.Count; i++)
		{
			var (start, end) = (layers[i].Min(v => along[v]), layers[i].Max(v => along[v] + vertices.Along[v]));
			foreach (var v in layers[i].Where(v => !graph.IsDummy(v)))
			{
				foreach (var box in endLabels[graph.Nodes[v].Id])
				{
					var (a, b) = (c.Along((box.X, box.Y)), c.Along((box.X + box.Width, box.Y + box.Height)));
					(a, b) = sign > 0 ? (a, b) : (-b, -a);
					(start, end) = (Math.Min(start, a), Math.Max(end, b));
				}
			}

			spans[i] = (start, end);
		}

		var leafLayer = layers.SelectMany((l, i) => l.Where(v => !graph.IsDummy(v)).Select(v => (Id: graph.Nodes[v].Id, Layer: i))).ToDictionary(p => p.Id, p => p.Layer, StringComparer.Ordinal);
		foreach (var cluster in c.Graph.Clusters)
		{
			var inside = Descendants(c, cluster).Where(leafLayer.ContainsKey).Select(id => leafLayer[id]).Distinct().ToList();
			if (inside.Count != 1 || !c.Elk.Boxes.TryGetValue(cluster, out var box))
			{
				continue;
			}

			var (a, b) = (c.Along((box.X, box.Y)), c.Along((box.X + box.Width, box.Y + box.Height)));
			(a, b) = sign > 0 ? (a, b) : (-b, -a);
			spans[inside[0]] = (Math.Min(spans[inside[0]].Start, a), Math.Max(spans[inside[0]].End, b));
		}

		var options = graph.Nodes[LayeredGraph.Root].Options!;
		var geometry = new Placement.Geometry(
			vertices,
			layers,
			centre,
			along,
			gaps,
			new Placement.Spacing(options),
			c.Horizontal ? LayeredDirection.Right : LayeredDirection.Down,
			new LayeredPadding(0, 0, 0, 0),
			0,
			spans);
		return (graph, geometry);
	}

	/// <summary>The leaves inside <paramref name="cluster"/>, at any depth.</summary>
	private static IEnumerable<string> Descendants(ElkStageCase c, string cluster) =>
		c.Graph.Children[cluster].SelectMany(child => c.Graph.Children[child].Count > 0 ? Descendants(c, child) : [child]);

	/// <summary>The routes <see cref="Routing"/> gives on the geometry of <see cref="HeldGeometry"/>.</summary>
	private static Dictionary<string, IReadOnlyList<(double X, double Y)>> Routes(ElkStageCase c)
	{
		var (graph, geometry) = HeldGeometry(c);
		Routing.Run(graph, geometry);
		return graph.Edges
			.Where(e => e.Route is not null)
			.ToDictionary(e => e.Id, e => (IReadOnlyList<(double X, double Y)>)[.. e.Route!.Points.Select(p => (p.X, p.Y))], StringComparer.Ordinal);
	}

	/// <summary>
	/// The self loops <see cref="SelfLoops"/> routes on the geometry of <see cref="HeldGeometry"/>, which holds ELK's
	/// boxes of the leaves, with ELK's box of each container.
	/// </summary>
	private static Dictionary<string, IReadOnlyList<(double X, double Y)>> Loops(ElkStageCase c)
	{
		if (!c.Graph.Edges.Any(e => e.IsSelfLoop))
		{
			return [];
		}

		var (graph, geometry) = HeldGeometry(c);
		var absolute = new (double X, double Y)[graph.Nodes.Count];
		for (var i = 1; i < graph.Nodes.Count; i++)
		{
			var node = graph.Nodes[i];
			if (node.Children.Count == 0 || !c.Elk.Boxes.TryGetValue(node.Id, out var box))
			{
				continue;
			}

			var (x, y) = Mirror(c, (box.X, box.Y));
			var (x2, y2) = Mirror(c, (box.X + box.Width, box.Y + box.Height));
			absolute[i] = (Math.Min(x, x2), Math.Min(y, y2));
			(node.X, node.Y, node.Width, node.Height) = (absolute[i].X - absolute[node.Parent].X, absolute[i].Y - absolute[node.Parent].Y, box.Width, box.Height);
		}

		SelfLoops.Run(graph, geometry);
		return graph.Edges
			.Where(e => e.Route is not null && SelfLoops.IsLoop(e))
			.ToDictionary(e => e.Id, e => (IReadOnlyList<(double X, double Y)>)[.. e.Route!.Points.Select(p => Mirror(c, (p.X, p.Y)))], StringComparer.Ordinal);
	}

	/// <summary>
	/// The box <see cref="Labels"/> gives each centre label on the geometry of <see cref="HeldGeometry"/>, with ELK's
	/// route of each edge.
	/// </summary>
	private static Dictionary<string, LayoutBox> LabelBoxes(ElkStageCase c)
	{
		var (graph, geometry) = HeldGeometry(c);
		var root = graph.Nodes[LayeredGraph.Root].Id;
		foreach (var edge in graph.Edges)
		{
			if (c.Elk.Edges.TryGetValue(edge.Id, out var points) && points.Count >= 2)
			{
				edge.Route = new LayeredRoute(root, [.. points.Select(p => Mirror(c, p)).Select(p => new LayeredPoint(p.X, p.Y))], []);
			}
		}

		Labels.Run(graph, geometry);
		var boxes = new Dictionary<string, LayoutBox>(StringComparer.Ordinal);
		foreach (var edge in graph.Edges)
		{
			if (edge.Route is { Labels.Count: > 0 } route && edge.Labels.ToList().FindIndex(l => l.Placement == LabelPlacement.Center) is var i and >= 0)
			{
				var box = route.Labels[i];
				var (x, y) = Mirror(c, (box.X, box.Y));
				var (x2, y2) = Mirror(c, (box.X + box.Width, box.Y + box.Height));
				boxes[edge.Id] = new LayoutBox(Math.Min(x, x2), Math.Min(y, y2), box.Width, box.Height);
			}
		}

		return boxes;
	}

	/// <summary>
	/// A point of <see cref="HeldGeometry"/>'s coordinates in the root's, or the other way round: the geometry mirrors a
	/// graph laid out up or left along the layout direction.
	/// </summary>
	private static (double X, double Y) Mirror(ElkStageCase c, (double X, double Y) point) => c.Graph.Direction switch
	{
		"UP" => (point.X, -point.Y),
		"LEFT" => (-point.X, point.Y),
		_ => point,
	};

	/// <summary>The graph of <see cref="Placed"/> with ELK's layers and order, before placement.</summary>
	private static LayeredGraph Held(ElkStageCase c)
	{
		var earlier = c.Oriented.ToDictionary(e => e.Id, e => e.V, StringComparer.Ordinal);
		var flat = c.Edges.Where(e => c.LayerOf[e.Source] == c.LayerOf[e.Target]).Select(e => e.Id)
			.Concat(c.Graph.Edges.Where(e => e.Source == e.Target).Select(e => e.Id))
			.ToHashSet(StringComparer.Ordinal);
		var input = ElkLayeredInput.From(c.Record.Input);
		input = input with { Edges = [.. input.Edges.Where(e => earlier.ContainsKey(e.Id) || flat.Contains(e.Id))] };
		var graph = LayeredGraph.Build(input);
		foreach (var edge in graph.Edges)
		{
			edge.Reversed = earlier.TryGetValue(edge.Id, out var v) && graph.Nodes[edge.Tail].Id != v;
		}

		var (layerOf, middles) = LabelledLayers(c);
		for (var i = 0; i < graph.Nodes.Count; i++)
		{
			if (graph.IsLeaf(i))
			{
				graph.Nodes[i].Layer = layerOf.TryGetValue(graph.Nodes[i].Id, out var layer) ? layer : 0;
			}
		}

		Ordering.Run(graph);
		double Key(int vertex)
		{
			if (!graph.IsDummy(vertex))
			{
				var box = c.Elk.Boxes[graph.Nodes[vertex].Id];
				return c.Across((box.X + (box.Width / 2), box.Y + (box.Height / 2)));
			}

			var dummy = graph.Dummies[vertex - graph.Nodes.Count];
			if (LaidLabel(c, dummy.Edge.Id) is { } label && Placement.Vertices.LabelDummy(dummy.Edge) == vertex)
			{
				return c.Across((label.X + (label.Width / 2), label.Y + (label.Height / 2)));
			}

			return c.Elk.Edges.TryGetValue(dummy.Edge.Id, out var points) && Crossing(c, points, middles[dummy.Layer]) is { } across
				? across
				: double.NaN;
		}

		foreach (var layer in graph.Layers)
		{
			var keys = layer.Select((v, i) => (Vertex: v, Key: Key(v), Index: i)).ToList();
			var known = keys.Where(k => !double.IsNaN(k.Key)).OrderBy(k => k.Key).ThenBy(k => k.Index).ToList();
			var slots = keys.Where(k => !double.IsNaN(k.Key)).Select(k => k.Index).ToList();
			for (var i = 0; i < slots.Count; i++)
			{
				layer[slots[i]] = known[i].Vertex;
			}
		}

		return graph;
	}

	/// <summary>
	/// The input with the children of each node whose run has no edge in ELK's order across the run's direction, which
	/// <see cref="EdgeFreePlacement"/> keeps, as <see cref="HoldRun"/> gives a run with edges ELK's order.
	/// </summary>
	private static LayeredInput EdgeFreeRunsInElkOrder(ElkStageCase c, LayeredInput input)
	{
		var graph = LayeredGraph.Build(input);
		var withEdges = new HashSet<string>(StringComparer.Ordinal);
		foreach (var edge in graph.Edges)
		{
			if (SeparateRuns.Ends(graph, edge) is { } ends)
			{
				withEdges.Add(graph.Nodes[ends.Run].Id);
			}
		}

		LayeredNode Ordered(LayeredNode node)
		{
			if (node.Children.Count == 0)
			{
				return node;
			}

			var children = node.Children.Select(Ordered).ToList();
			if (!withEdges.Contains(node.Id) && !graph.IsSeparate(graph.IndexOf(node.Id)) && children.All(n => c.Elk.Boxes.ContainsKey(n.Id)))
			{
				var horizontal = graph.DirectionOf(graph.IndexOf(node.Id)) is LayeredDirection.Right or LayeredDirection.Left;
				children = [.. children.OrderBy(n =>
				{
					var box = c.Elk.Boxes[n.Id];
					return horizontal ? box.Y + (box.Height / 2) : box.X + (box.Width / 2);
				})];
			}

			return node with { Children = children };
		}

		return input with { Root = Ordered(input.Root) };
	}

	/// <summary>
	/// ELK's layers and order in a run <see cref="SeparateRuns"/> lays out, in the place of S1 to S3, as <see cref="Held"/>
	/// gives them to a flat graph. The run's children and the sized centre labels of its edges take ELK's layers, read
	/// from their boxes along the run's direction, each edge between two of its layers ELK's orientation, and each layer
	/// ELK's order across the direction, a dummy by where ELK's route crosses the middle of its layer. The ports of a
	/// container's run take the layers <see cref="SeparateRuns.PortLayers"/> gives them and line up with their neighbours.
	/// </summary>
	private static void HoldRun(ElkStageCase c, LayeredGraph run)
	{
		var direction = run.Nodes[LayeredGraph.Root].Options!.Direction;
		var horizontal = direction is LayeredDirection.Right or LayeredDirection.Left;
		double Along((double X, double Y) p) => direction switch
		{
			LayeredDirection.Up => -p.Y,
			LayeredDirection.Left => -p.X,
			LayeredDirection.Right => p.X,
			_ => p.Y,
		};
		double Across((double X, double Y) p) => horizontal ? p.Y : p.X;
		(double Start, double End) Extent(LayoutBox box)
		{
			var (a, b) = (Along((box.X, box.Y)), Along((box.X + box.Width, box.Y + box.Height)));
			return (Math.Min(a, b), Math.Max(a, b));
		}

		double Centre(LayoutBox box) => Across((box.X + (box.Width / 2), box.Y + (box.Height / 2)));

		var items = Enumerable.Range(1, run.Nodes.Count - 1)
			.Where(i => c.Elk.Boxes.ContainsKey(run.Nodes[i].Id))
			.Select(i => (Node: i, Extent: Extent(c.Elk.Boxes[run.Nodes[i].Id])))
			.Concat(run.Edges.Where(e => e.Labels.Any(Labels.TakesALayer)).Select(e => LaidLabel(c, e.Id)).OfType<LayoutBox>().Select(b => (Node: -1, Extent: Extent(b))))
			.OrderBy(i => i.Extent.Start)
			.ThenBy(i => i.Extent.End)
			.ToList();
		var middles = new List<double>();
		var (layerStart, layerEnd) = (double.NegativeInfinity, double.NegativeInfinity);
		foreach (var (node, (start, end)) in items)
		{
			if (middles.Count == 0 || (start >= layerEnd - 0.01 && Math.Abs(start - layerStart) > 0.01))
			{
				if (middles.Count > 0)
				{
					middles[^1] = (layerStart + layerEnd) / 2;
				}

				middles.Add(0);
				(layerStart, layerEnd) = (start, end);
			}

			layerEnd = Math.Max(layerEnd, end);
			if (node >= 0)
			{
				run.Nodes[node].Layer = middles.Count - 1;
			}
		}

		if (middles.Count > 0)
		{
			middles[^1] = (layerStart + layerEnd) / 2;
		}

		// The ports of a container's run have no box of ELK's. They take the layers before and after ELK's, so ELK's layer
		// of a vertex is its layer less the shift.
		SeparateRuns.PortLayers(run);
		var shift = run.Nodes.Any(n => n.Port == LayeredPort.In) ? 1 : 0;
		foreach (var edge in run.Edges)
		{
			edge.Reversed = run.Nodes[edge.Head].Layer < run.Nodes[edge.Tail].Layer;
		}

		double? AcrossAt(IReadOnlyList<(double X, double Y)> points, double along)
		{
			for (var i = 1; i < points.Count; i++)
			{
				var (a, b) = (Along(points[i - 1]), Along(points[i]));
				if ((a - along) * (b - along) <= 0 && a != b)
				{
					var t = (along - a) / (b - a);
					return Across(points[i - 1]) + (t * (Across(points[i]) - Across(points[i - 1])));
				}
			}

			return null;
		}

		Ordering.Run(run);
		double Key(int vertex)
		{
			if (!run.IsDummy(vertex) && run.Nodes[vertex].Port is var port and not LayeredPort.None)
			{
				// A port goes where ELK's route crosses the container's border, or lines up with its neighbour in the next
				// layer when the route does not cross it. A port no edge of the run joins keeps its place.
				if (run.Edges.FirstOrDefault(e => e.From == vertex || e.To == vertex) is not { } edge)
				{
					return double.NaN;
				}

				if (c.Elk.Boxes.TryGetValue(run.Nodes[LayeredGraph.Root].Id, out var container)
					&& c.Elk.Edges.TryGetValue(edge.Id, out var route)
					&& AcrossAt(route, port == LayeredPort.In ? Extent(container).Start : Extent(container).End) is { } border)
				{
					return border;
				}

				return Key(edge.Dummies.Count == 0 ? (edge.From == vertex ? edge.To : edge.From) : edge.From == vertex ? edge.Dummies[0] : edge.Dummies[^1]);
			}

			if (!run.IsDummy(vertex))
			{
				return c.Elk.Boxes.TryGetValue(run.Nodes[vertex].Id, out var box) ? Centre(box) : double.NaN;
			}

			var dummy = run.Dummies[vertex - run.Nodes.Count];
			if (dummy.Edge.Labels.Any(Labels.TakesALayer) && LaidLabel(c, dummy.Edge.Id) is { } label && Placement.Vertices.LabelDummy(dummy.Edge) == vertex)
			{
				return Centre(label);
			}

			var elkLayer = dummy.Layer - shift;
			return elkLayer >= 0 && elkLayer < middles.Count && c.Elk.Edges.TryGetValue(dummy.Edge.Id, out var points) && AcrossAt(points, middles[elkLayer]) is { } across
				? across
				: double.NaN;
		}

		foreach (var layer in run.Layers)
		{
			var keys = layer.Select((v, i) => (Vertex: v, Key: Key(v), Index: i)).ToList();
			var known = keys.Where(k => !double.IsNaN(k.Key)).OrderBy(k => k.Key).ThenBy(k => k.Index).ToList();
			var slots = keys.Where(k => !double.IsNaN(k.Key)).Select(k => k.Index).ToList();
			for (var i = 0; i < slots.Count; i++)
			{
				layer[slots[i]] = known[i].Vertex;
			}
		}
	}

	/// <summary>ELK's box of the edge's centre label when the label takes a layer: a sized one, or one whose text is white space.</summary>
	private static LayoutBox? LaidLabel(ElkStageCase c, string edge) =>
		c.CentreLabels.TryGetValue(edge, out var box) || c.BlankCentreLabels.TryGetValue(edge, out box) ? box : null;

	/// <summary>
	/// ELK's layers of the leaves and the sized centre labels together, read from their boxes as
	/// <see cref="ElkLayoutComparer.Layers"/> reads the leaves', so that a label ELK gave a layer of its own has one. Returns
	/// each leaf's layer and the middle of each layer along the layout direction.
	/// </summary>
	private static (Dictionary<string, int> LayerOf, List<double> Middles) LabelledLayers(ElkStageCase c)
	{
		var items = c.Graph.Leaves
			.Where(c.Elk.Boxes.ContainsKey)
			.Select(id => (Id: (string?)id, Box: c.Elk.Boxes[id]))
			.Concat(c.CentreLabels.Values.Concat(c.BlankCentreLabels.Values).Select(b => (Id: (string?)null, Box: b)))
			.Select(i => (i.Id, Start: c.Along(Start(i.Box)), End: c.Along(End(i.Box))))
			.Select(i => c.Graph.Direction is "UP" or "LEFT" ? (i.Id, Start: -i.End, End: -i.Start) : i)
			.OrderBy(i => i.Start)
			.ThenBy(i => i.End)
			.ToList();
		var layerOf = new Dictionary<string, int>(StringComparer.Ordinal);
		var middles = new List<double>();
		var (layerStart, layerEnd) = (double.NegativeInfinity, double.NegativeInfinity);
		foreach (var (id, start, end) in items)
		{
			if (middles.Count == 0 || (start >= layerEnd - 0.01 && Math.Abs(start - layerStart) > 0.01))
			{
				if (middles.Count > 0)
				{
					middles[^1] = (layerStart + layerEnd) / 2;
				}

				middles.Add(0);
				(layerStart, layerEnd) = (start, end);
			}

			layerEnd = Math.Max(layerEnd, end);
			if (id is not null)
			{
				layerOf[id] = middles.Count - 1;
			}
		}

		if (middles.Count > 0)
		{
			middles[^1] = (layerStart + layerEnd) / 2;
		}

		var sign = c.Graph.Direction is "UP" or "LEFT" ? -1 : 1;
		return (layerOf, [.. middles.Select(m => sign * m)]);
	}

	private static (double X, double Y) Start(LayoutBox box) => (box.X, box.Y);

	private static (double X, double Y) End(LayoutBox box) => (box.X + box.Width, box.Y + box.Height);

	/// <summary>Where the route first crosses <paramref name="along"/> along the layout direction, across it.</summary>
	private static double? Crossing(ElkStageCase c, IReadOnlyList<(double X, double Y)> points, double along)
	{
		for (var i = 1; i < points.Count; i++)
		{
			var (a, b) = (c.Along(points[i - 1]), c.Along(points[i]));
			if ((a - along) * (b - along) <= 0 && a != b)
			{
				var t = (along - a) / (b - a);
				return c.Across(points[i - 1]) + (t * (c.Across(points[i]) - c.Across(points[i - 1])));
			}
		}

		return null;
	}

	/// <summary>
	/// The leaves of each layer of a nested graph, read from the boxes <see cref="Hierarchy.Sketch"/> gives after
	/// <see cref="Hierarchy.Layer"/> and <see cref="Hierarchy.Order"/>, as <see cref="ElkLayoutComparer.Layers"/> reads
	/// ELK's. Each edge between two children of a run takes ELK's orientation, read from their boxes along the run's
	/// direction, and an edge whose two children ELK's boxes put side by side there is left out.
	/// </summary>
	internal static IReadOnlyList<IReadOnlyList<string>> NestedLayers(ElkStageCase c)
	{
		var input = ElkLayeredInput.From(c.Record.Input);
		var graph = LayeredGraph.Build(input);
		var runs = Hierarchy.Runs(graph);
		var beside = new HashSet<string>(StringComparer.Ordinal);
		foreach (var run in runs)
		{
			foreach (var edge in run.Edges.Where(e => e.Kind == Hierarchy.Kind.Between))
			{
				if (Along(c, graph, run, edge.Tail) is not { } tail || Along(c, graph, run, edge.Head) is not { } head)
				{
					continue;
				}

				if (head.End <= tail.Start + 0.01)
				{
					edge.Reversed = true;
				}
				else if (tail.End > head.Start + 0.01)
				{
					beside.Add(graph.Edges[edge.Edge].Id);
				}
			}
		}

		if (beside.Count > 0)
		{
			var ids = new HashSet<(string, string)>();
			foreach (var run in runs)
			{
				foreach (var edge in run.Edges.Where(e => e.Reversed))
				{
					ids.Add((graph.Nodes[run.Container].Id, input.Edges[edge.Edge].Id));
				}
			}

			graph = LayeredGraph.Build(input with { Edges = [.. input.Edges.Where(e => !beside.Contains(e.Id))] });
			runs = Hierarchy.Runs(graph);
			foreach (var run in runs)
			{
				foreach (var edge in run.Edges)
				{
					edge.Reversed = ids.Contains((graph.Nodes[run.Container].Id, graph.Edges[edge.Edge].Id));
				}
			}
		}

		Hierarchy.Layer(graph, runs);
		Hierarchy.Order(graph, runs);
		Hierarchy.Sketch(graph, runs);
		return ElkLayoutComparer.Layers(c.Graph, ElkLayeredInput.Candidate(c.Record.Input, graph.ToLayout()));
	}

	/// <summary>
	/// ELK's layers in the order <see cref="Hierarchy.Order"/> gives a nested graph, read across the layout direction
	/// from the boxes of <see cref="Hierarchy.Sketch"/>. Each run is given ELK's layers of its children, read from their
	/// boxes along the run's direction as <see cref="ElkLayoutComparer.Layers"/> reads leaves, and each edge between
	/// two children their orientation.
	/// </summary>
	internal static List<IReadOnlyList<string>> NestedOrder(ElkStageCase c)
	{
		var graph = LayeredGraph.Build(ElkLayeredInput.From(c.Record.Input));
		var runs = Hierarchy.Runs(graph);
		foreach (var run in runs)
		{
			var extents = Enumerable.Range(0, run.Children.Count)
				.Select(v => (Vertex: v, Along: Along(c, graph, run, v)))
				.Where(p => p.Along is not null)
				.OrderBy(p => p.Along!.Value.Start)
				.ThenBy(p => p.Along!.Value.End)
				.ToList();
			var layer = new int[run.Vertices];
			var (count, start, end) = (0, double.NegativeInfinity, double.NegativeInfinity);
			foreach (var (vertex, along) in extents)
			{
				var (s, e) = along!.Value;
				if (count == 0 || (s >= end - 0.01 && Math.Abs(s - start) > 0.01))
				{
					count++;
					(start, end) = (s, e);
				}

				end = Math.Max(end, e);
				layer[vertex] = count - 1;
			}

			foreach (var edge in run.Edges)
			{
				if (edge.Kind == Hierarchy.Kind.Between)
				{
					edge.Reversed = layer[edge.Head] < layer[edge.Tail];
				}
			}

			foreach (var port in run.Ports)
			{
				layer[port.Kind == Hierarchy.Kind.In ? port.Tail : port.Head] = port.Kind == Hierarchy.Kind.In ? -1 : count;
			}

			for (var v = 0; v < run.Children.Count; v++)
			{
				graph.Nodes[run.Children[v]].Layer = layer[v];
			}

			run.Layer = layer;
			run.Height = count;
		}

		Hierarchy.Order(graph, runs);
		Hierarchy.Sketch(graph, runs);
		var layout = ElkLayeredInput.Candidate(c.Record.Input, graph.ToLayout());
		return [.. c.Layers.Select(l => (IReadOnlyList<string>)[.. l.OrderBy(id => c.Across((layout.Boxes[id].X + (layout.Boxes[id].Width / 2), layout.Boxes[id].Y + (layout.Boxes[id].Height / 2))))])];
	}

	/// <summary>ELK's extent of a run's child along the run's direction, from 0 in the run's direction, or null when ELK gave it no box.</summary>
	private static (double Start, double End)? Along(ElkStageCase c, LayeredGraph graph, Hierarchy.Run run, int vertex)
	{
		if (vertex >= run.Children.Count || !c.Elk.Boxes.TryGetValue(graph.Nodes[run.Children[vertex]].Id, out var box))
		{
			return null;
		}

		return run.Direction switch
		{
			LayeredDirection.Up => (-(box.Y + box.Height), -box.Y),
			LayeredDirection.Right => (box.X, box.X + box.Width),
			LayeredDirection.Left => (-(box.X + box.Width), -box.X),
			_ => (box.Y, box.Y + box.Height),
		};
	}

	/// <summary>
	/// Each cluster's box by <see cref="Hierarchy.Border"/>, from ELK's boxes of its children. In a graph with edges that
	/// <see cref="SeparateRuns"/> lays out, the box is the engine's, which also holds the routes and labels of the
	/// cluster's run, moved so that its children start where ELK's do.
	/// </summary>
	private static Dictionary<string, LayoutBox> ClusterBoxes(ElkStageCase c)
	{
		var boxes = new Dictionary<string, LayoutBox>(StringComparer.Ordinal);
		if (c.Graph.Clusters.Count == 0)
		{
			return boxes;
		}

		var graph = LayeredGraph.Build(ElkLayeredInput.From(c.Record.Input));
		CandidateLayout? engine = null;
		if (c.Record.Input.Edges.Count > 0 && SeparateRuns.Applies(graph))
		{
			engine = Layout(c);
		}

		foreach (var cluster in c.Graph.Clusters)
		{
			var children = c.Graph.Children[cluster].Where(c.Elk.Boxes.ContainsKey).Select(id => c.Elk.Boxes[id]).ToList();
			if (children.Count == 0)
			{
				continue;
			}

			if (engine is not null && engine.Boxes.TryGetValue(cluster, out var own))
			{
				var placed = c.Graph.Children[cluster].Select(id => engine.Boxes[id]).ToList();
				var (dx, dy) = (children.Min(b => b.X) - placed.Min(b => b.X), children.Min(b => b.Y) - placed.Min(b => b.Y));
				boxes[cluster] = new LayoutBox(own.X + dx, own.Y + dy, own.Width, own.Height);
				continue;
			}

			var node = graph.IndexOf(cluster);
			var direction = graph.DirectionOf(node);
			var (x0, y0) = (children.Min(b => b.X), children.Min(b => b.Y));
			var (x1, y1) = (children.Max(b => b.X + b.Width), children.Max(b => b.Y + b.Height));
			var horizontal = direction is LayeredDirection.Right or LayeredDirection.Left;
			var (across, along) = horizontal ? (y1 - y0, x1 - x0) : (x1 - x0, y1 - y0);
			var border = Hierarchy.Border(graph.Nodes[node].Options!, direction, across, along);
			boxes[cluster] = new LayoutBox(x0 - border.X, y0 - border.Y, border.Width, border.Height);
		}

		return boxes;
	}

	/// <summary>The root's components in the order <see cref="ConnectedComponents"/> gives them, as ids of the root's children.</summary>
	private static List<IReadOnlyList<string>> Components(ElkStageCase c)
	{
		if (c.Components is null)
		{
			return [];
		}

		var graph = LayeredGraph.Build(ElkLayeredInput.From(c.Record.Input));
		return [.. ConnectedComponents.Run(graph, LayeredGraph.Root).Select(k => (IReadOnlyList<string>)[.. k.Select(i => graph.Nodes[i].Id)])];
	}

	private static CandidateLayout Layout(ElkStageCase c) =>
		ElkLayeredInput.Candidate(c.Record.Input, LayeredEngine.Run(ElkLayeredInput.From(c.Record.Input)));
}
