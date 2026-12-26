using InauguralSwim;
using SplashTheMusical.Layout.Elk;
using SplashTheMusical.Layout.Markers;
using SplashTheMusical.Parsing;
using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Diagrams.Flowchart;

internal sealed partial class FlowchartElk
{
	/// <summary>How many points of its outline a node that is not a box gives a host engine.</summary>
	private const int OutlinePoints = 24;

	/// <summary>The shape of the node that stands for a collapsed flowchart subgraph or agentflow flow.</summary>
	private const string CollapsedGroupShape = "collapsedGroup";

	/// <summary>
	/// Lays out the nodes and edges with a host's engine and draws the result: the graph <see cref="Input"/> builds for
	/// ELK layered, as a <see cref="LayoutGraph"/>, laid out by <paramref name="engine"/> and drawn by
	/// <see cref="DrawPlaced"/> with the painter's shapes, markers and labels.
	/// </summary>
	/// <exception cref="MermaidParseException">An edge's end is in a group that holds itself.</exception>
	/// <exception cref="InvalidOperationException">The engine wrote a value that is not finite.</exception>
	public FlowchartDrawing LayOutWith(
		ILayoutEngine engine,
		List<FlowNode> nodes,
		List<FlowEdge> edges,
		string direction,
		double nodeSpacing,
		double rankSpacing,
		FlowchartDagre painter,
		DiagramRenderContext context)
	{
		// The input step climbs the groups of an edge's ends as mermaid.js's ELK glue does, and does not stop on a cycle.
		if (GraphDrawing.EdgeClimbsParentCycle(nodes, edges))
		{
			throw new MermaidParseException(new MermaidDiagnostic(DiagnosticSeverity.Error, $"A group holds itself, so the layout {engine.Name} cannot lay out the diagram.", 0, 0));
		}

		var graph = Input(nodes, edges, direction, context.Config, "elk.layered");
		// The levels layout is told which nodes stand for a collapsed group, and the engine of dread.next lays out by
		// levels when there is one. No other engine reads them, so no other makes the list.
		var closed = engine is DreadLevelsEngine or PeleLayoutEngine ? new List<int>() : null;
		var (host, groups) = HostGraph(graph, direction, nodeSpacing, rankSpacing, closed);
		var (nodeCount, groupCount) = (host.Nodes.Count, host.Groups.Count);
		ResourceGuard.NodesAfterLayout(nodeCount + groupCount + 1, context.Limits);
		Call(engine, host, context, closed);
		var drawing = DrawPlaced(graph, HostResult(engine.Name, graph, host, groups, nodeCount, groupCount), painter);
		FlowchartTitleClearing.Apply(drawing);
		drawing.LabelTags = engine is PeleLayoutEngine;
		return drawing;
	}

	/// <summary>The engine's call, with the render's token cancelled at its deadline too, and the render's checks before and after it.</summary>
	private static void Call(ILayoutEngine engine, LayoutGraph graph, DiagramRenderContext context, List<int>? closed)
	{
		var checkpoint = context.Checkpoint;
		checkpoint.Check();

		// A call that reads the config's dread block, or the collapsed nodes, is a method of its own, so the call of a
		// render without them captures what it did and allocates no byte more.
		if (engine is DreadLevelsEngine)
		{
			CallLevels((DreadLevelsEngine)engine, graph, context.Config.Dread, closed, checkpoint);
		}
		else if (engine is DreadLayoutEngine && !ReferenceEquals(context.Config.Dread, Config.DreadConfig.Default))
		{
			CallDread((DreadLayoutEngine)engine, graph, context.Scratch?.Dagre, context.Config.Dread, checkpoint);
		}
		else if (engine is PeleLayoutEngine)
		{
			CallPele((PeleLayoutEngine)engine, graph, context, closed, checkpoint);
		}
		else if (engine is DreadLayoutEngine dread)
		{
			var pool = context.Scratch?.Dagre;
			CallWithDeadline(checkpoint, token => dread.LayoutWith(graph, pool, token));
		}
		else
		{
			CallWithDeadline(checkpoint, token => engine.Layout(graph, token));
		}

		checkpoint.Check();
	}

	private static void CallDread(DreadLayoutEngine engine, LayoutGraph graph, Layout.Dagre.DagreScratch? pool, Config.DreadConfig dread, Checkpoint checkpoint) =>
		CallWithDeadline(checkpoint, token => engine.LayoutWith(graph, pool, dread, token));

	private static void CallPele(PeleLayoutEngine engine, LayoutGraph graph, DiagramRenderContext context, List<int>? closed, Checkpoint checkpoint)
	{
		var dread = context.Config.Dread;
		var pool = context.Scratch?.Dagre;

		// A render with collapse in play keeps the order of every level whatever is open: one a host gives its
		// collapsed groups, even none, and one whose source or config draws a group collapsed. The owner decided on
		// 2026-12-26 that the layout chooses this itself, so no host or author has to name another layout for it.
		var byLevels = context.CollapsedGroups is not null || closed is { Count: > 0 };
		CallWithDeadline(checkpoint, token => engine.LayoutWith(graph, pool, dread, byLevels, token));
	}

	private static void CallLevels(DreadLevelsEngine engine, LayoutGraph graph, Config.DreadConfig dread, List<int>? closed, Checkpoint checkpoint) =>
		CallWithDeadline(checkpoint, token => engine.LayoutWith(graph, dread, closed, token));

	/// <summary>
	/// Calls <paramref name="call"/> with the render's token, cancelled at the render's deadline too. A cancellation by the
	/// deadline throws the deadline's <see cref="MermaidResourceLimitException"/>.
	/// </summary>
	private static void CallWithDeadline(Checkpoint checkpoint, Action<CancellationToken> call)
	{
		using var deadline = checkpoint.DeadlineSource();
		try
		{
			call(deadline?.Token ?? checkpoint.CancellationToken);
		}
		catch (OperationCanceledException)
		{
			if (deadline is { IsCancellationRequested: true } && !checkpoint.CancellationToken.IsCancellationRequested)
			{
				checkpoint.ThrowDeadline();
			}

			throw;
		}
	}

	/// <summary>The graph as a host engine gets it, and the id of each group by its index.</summary>
	/// <param name="closed">Takes the index of each node that stands for a collapsed group, or null when the engine does not read them.</param>
	private static (LayoutGraph Graph, Dictionary<string, int> Groups) HostGraph(ElkGraph graph, string direction, double nodeSpacing, double rankSpacing, List<int>? closed)
	{
		var host = new LayoutGraph { Direction = HostDirection(direction), NodeSpacing = nodeSpacing, RankSpacing = rankSpacing };
		var nodes = new Dictionary<string, int>(StringComparer.Ordinal);
		var groups = new Dictionary<string, int>(StringComparer.Ordinal);
		AddHostChildren(graph, graph.Root, -1, host, nodes, groups, closed);

		// The diagram's nodes are in the order the author wrote them, and a flowchart gives each node's place itself. A
		// node whose id an earlier node has stays undeclared.
		for (var i = 0; i < graph.LayoutNodes.Count; i++)
		{
			var node = graph.LayoutNodes[i];
			if (!node.IsGroup && nodes.TryGetValue(node.Id, out var index) && host.Nodes[index].Declared < 0)
			{
				host.Nodes[index].Declared = node.Declared >= 0 ? node.Declared : i;
			}
		}

		foreach (var edge in graph.Edges)
		{
			// The input step reverses some edges for ELK. The host gets each edge as the diagram gives it.
			var (start, end) = edge.LayoutReversed ? (edge.Target, edge.Source) : (edge.Source, edge.Target);
			var labels = new List<LayoutLabel>(edge.Labels.Count);
			foreach (var label in edge.Labels)
			{
				labels.Add(new LayoutLabel { Placement = HostPlacement(label), Width = label.Width, Height = label.Height });
			}

			host.Edges.Add(new LayoutEdge
			{
				Id = edge.Id,
				Source = nodes.GetValueOrDefault(start, -1),
				Target = nodes.GetValueOrDefault(end, -1),
				SourceGroup = groups.GetValueOrDefault(start, -1),
				TargetGroup = groups.GetValueOrDefault(end, -1),
				MinLength = edge.Edge.MinLen,
				Invisible = edge.Edge.Stroke == FlowchartStroke.Invisible,
				Line = HostLine(edge.Edge),
				SourceMarker = MarkerLengths.Of(edge.Edge.ArrowTypeStart),
				TargetMarker = MarkerLengths.Of(edge.Edge.ArrowTypeEnd),
				Labels = labels,
				Declared = edge.Declared,
			});
		}

		return (host, groups);
	}

	/// <summary>The edge's line style, by the thickness and pattern <c>StrokeClasses</c> of the painter gives it.</summary>
	private static int HostLine(FlowEdge edge) => edge.Stroke switch
	{
		FlowchartStroke.Invisible => LayoutLine.Invisible,
		_ when edge.Pattern == "dashed" => LayoutLine.Dashed,
		_ when edge.Pattern == "dotted" || edge.Stroke == FlowchartStroke.Dotted => LayoutLine.Dotted,
		FlowchartStroke.Thick => LayoutLine.Thick,
		_ => LayoutLine.Solid,
	};

	private static void AddHostChildren(ElkGraph graph, ElkGraphNode parent, int group, LayoutGraph host, Dictionary<string, int> nodes, Dictionary<string, int> groups, List<int>? closed)
	{
		var firstRank = -1;
		foreach (var child in parent.Children ?? [])
		{
			var node = child.Node!;
			if (node.IsGroup)
			{
				var (labelWidth, labelHeight) = PaintsTitle(node.Shape) ? LabelData(node) : (0, 0);
				var index = host.Groups.Count;
				host.Groups.Add(new LayoutGroup
				{
					Id = graph.EngineId(child),
					Group = group,
					LabelWidth = labelWidth,
					LabelHeight = labelHeight,
					Padding = SubgraphPaddingValue,
					Direction = string.IsNullOrEmpty(node.Dir) ? null : HostDirection(node.Dir),
				});
				if (!nodes.ContainsKey(child.Id))
				{
					groups.TryAdd(child.Id, index);
				}

				if (group >= 0)
				{
					host.Groups[group].Groups.Add(index);
				}

				AddHostChildren(graph, child, index, host, nodes, groups, closed);
			}
			else
			{
				var index = host.Nodes.Count;
				host.Nodes.Add(new LayoutNode { Id = graph.EngineId(child), Width = child.Width ?? 0, Height = child.Height ?? 0, Group = group, Outline = Outline(node) });
				if (closed is not null && node.Shape == CollapsedGroupShape)
				{
					closed.Add(index);
				}

				if (!groups.ContainsKey(child.Id))
				{
					nodes.TryAdd(child.Id, index);
				}

				if (group >= 0)
				{
					host.Groups[group].Nodes.Add(index);
				}

				if (Option(child.LayoutOptions, "elk.layered.layering.layerConstraint") == "FIRST")
				{
					if (firstRank >= 0)
					{
						host.SameRank.Add(new LayoutNodePair(firstRank, index));
					}

					firstRank = index;
				}
			}
		}
	}

	/// <summary>The node's outline around its centre, where the shape's intersect meets rays from the centre, or null for a box.</summary>
	private static LayoutPoint[]? Outline(FlowNode node)
	{
		if (node.Geometry is not { } geometry || ReferenceEquals(geometry.Intersect, ShapeIntersect.Rect))
		{
			return null;
		}

		var reach = geometry.Width + geometry.Height + 1;
		var points = new LayoutPoint[OutlinePoints];
		for (var i = 0; i < points.Length; i++)
		{
			var angle = 2 * Math.PI * i / points.Length;
			var point = geometry.IntersectFrom(new ShapePoint(0, 0), new ShapePoint(reach * JsMath.Cos(angle), reach * JsMath.Sin(angle)));
			if (!double.IsFinite(point.X) || !double.IsFinite(point.Y))
			{
				return null;
			}

			points[i] = new LayoutPoint(point.X, point.Y);
		}

		return points;
	}

	private static LayoutDirection HostDirection(string direction) => direction switch
	{
		"BT" => LayoutDirection.BottomToTop,
		"LR" => LayoutDirection.LeftToRight,
		"RL" => LayoutDirection.RightToLeft,
		_ => LayoutDirection.TopToBottom,
	};

	private static LayoutLabelPlacement HostPlacement(ElkGraphLabel label)
	{
		foreach (var option in label.LayoutOptions)
		{
			if (option.Key == "edgeLabels.placement")
			{
				return option.Value switch
				{
					"HEAD" => LayoutLabelPlacement.Head,
					"TAIL" => LayoutLabelPlacement.Tail,
					_ => LayoutLabelPlacement.Center,
				};
			}
		}

		return LayoutLabelPlacement.Center;
	}

	/// <summary>
	/// The engine's layout as an <see cref="ElkResult"/>, which <see cref="DrawPlaced"/> reads: each box from its
	/// parent's corner, and each route and its labels from the corner of its ends' lowest common group, as ELK gives them.
	/// </summary>
	/// <param name="nodeCount">The number of nodes the host graph was built with.</param>
	/// <param name="groupCount">The number of groups the host graph was built with.</param>
	private static ElkResult HostResult(string name, ElkGraph graph, LayoutGraph host, Dictionary<string, int> groups, int nodeCount, int groupCount)
	{
		if (host.Nodes.Count != nodeCount || host.Groups.Count != groupCount || host.Edges.Count != graph.Edges.Count)
		{
			throw new InvalidOperationException($"The layout engine {name} added or removed nodes, groups or edges of the graph.");
		}

		Finite(name, host.Width, host.Height, "the graph's size");
		var corners = new ElkPoint[host.Groups.Count];
		for (var i = 0; i < corners.Length; i++)
		{
			var group = host.Groups[i];
			Finite(name, group.X, group.Y, "the group " + group.Id);
			Finite(name, group.Width, group.Height, "the group " + group.Id);
			corners[i] = new ElkPoint(group.X - (group.Width / 2), group.Y - (group.Height / 2));
		}

		var boxes = new Dictionary<string, ElkResultBox>(StringComparer.Ordinal) { [RootId] = new ElkResultBox(0, 0, host.Width, host.Height) };
		for (var i = 0; i < corners.Length; i++)
		{
			var group = host.Groups[i];
			var parent = group.Group >= 0 ? corners[group.Group] : default;
			boxes[group.Id] = new ElkResultBox(corners[i].X - parent.X, corners[i].Y - parent.Y, group.Width, group.Height);
		}

		foreach (var node in host.Nodes)
		{
			Finite(name, node.X, node.Y, "the node " + node.Id);
			var parent = node.Group >= 0 ? corners[node.Group] : default;
			boxes[node.Id] = new ElkResultBox(node.X - (node.Width / 2) - parent.X, node.Y - (node.Height / 2) - parent.Y, node.Width, node.Height);
		}

		var routes = new Dictionary<string, ElkResultRoute>(StringComparer.Ordinal);
		for (var i = 0; i < graph.Edges.Count; i++)
		{
			var elk = graph.Edges[i];
			var edge = host.Edges[i];
			var container = CommonAncestor(elk.Edge.Start, elk.Edge.End, graph.ParentById);
			var origin = groups.TryGetValue(container, out var index) ? corners[index] : default;
			foreach (var point in edge.Points)
			{
				Finite(name, point.X, point.Y, "the edge " + edge.Id);
			}

			// The output step runs a route from its source's centre to its target's centre and clips it at their
			// borders, so the points the route has inside its ends are left out.
			var first = 0;
			var last = edge.Points.Count - 1;
			var source = EndBox(host, edge.Source, edge.SourceGroup);
			var target = EndBox(host, edge.Target, edge.TargetGroup);
			while (first <= last && Inside(source, edge.Points[first]))
			{
				first++;
			}

			while (last >= first && Inside(target, edge.Points[last]))
			{
				last--;
			}

			var points = new ElkPoint[last - first + 1];
			for (var j = 0; j < points.Length; j++)
			{
				var point = edge.Points[first + j];
				points[j] = new ElkPoint(point.X - origin.X, point.Y - origin.Y);
			}

			// The output step reverses the route of an edge the input step reversed.
			if (elk.LayoutReversed)
			{
				Array.Reverse(points);
			}

			var labels = new ElkResultBox[edge.Labels.Count];
			for (var j = 0; j < labels.Length; j++)
			{
				var label = edge.Labels[j];
				Finite(name, label.X, label.Y, "a label of the edge " + edge.Id);
				labels[j] = new ElkResultBox(label.X - (label.Width / 2) - origin.X, label.Y - (label.Height / 2) - origin.Y, label.Width, label.Height);
			}

			routes[elk.Id] = new ElkResultRoute(container, points, labels);
		}

		return new ElkResult(boxes, routes);
	}

	/// <summary>The box of an edge's end by its centre: the node's, or the group's.</summary>
	private static (double X, double Y, double Width, double Height) EndBox(LayoutGraph host, int node, int group)
	{
		if (node >= 0 && node < host.Nodes.Count)
		{
			var end = host.Nodes[node];
			return (end.X, end.Y, end.Width, end.Height);
		}

		if (group >= 0 && group < host.Groups.Count)
		{
			var end = host.Groups[group];
			return (end.X, end.Y, end.Width, end.Height);
		}

		return (0, 0, 0, 0);
	}

	/// <summary>Whether the point is inside the box, more than half a unit from its border.</summary>
	private static bool Inside((double X, double Y, double Width, double Height) box, LayoutPoint point) =>
		Math.Abs(point.X - box.X) < (box.Width / 2) - 0.5 && Math.Abs(point.Y - box.Y) < (box.Height / 2) - 0.5;

	private static void Finite(string name, double x, double y, string what)
	{
		if (!double.IsFinite(x) || !double.IsFinite(y))
		{
			throw new InvalidOperationException($"The layout engine {name} gave {what} a value that is not finite.");
		}
	}
}
