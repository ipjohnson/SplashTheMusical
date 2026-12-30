namespace SplashTheMusical.Layout.Swimlane;

/// <summary>
/// mermaid 12.3.0's swimlane layout, <c>src/rendering-util/layout-algorithms/swimlanes</c>, on the layout data of
/// <c>runSwimlaneLayoutCore</c>: the default lane and the edge label nodes are added and every node is measured.
/// <see cref="Place"/> runs the Sugiyama phases of <c>pipeline.ts</c>, <c>writeBackToLayoutData</c> of
/// <c>helpers.ts</c> and the direction transform that starts <c>postProcessSwimlaneLayout</c>, which gives every node,
/// group and lane its final box. <see cref="Run"/> also routes the edges before that transform, and after it runs the
/// cleanup passes of the routes, moves the edge labels onto them, and runs <see cref="SwimlaneTitleBands.Apply"/>, which
/// grows the lanes off the routed edges.
/// </summary>
internal static class SwimlaneLayout
{
	private const double TopLaneTitleBandHeight = 21;
	private const double MinTopLaneHorizontalPadding = 20;
	private const double MinHeaderMargin = 36;

	/// <summary>
	/// Places the layout's nodes. False when mermaid's post-processing would stop after the direction transform, so
	/// the title band passes do not run.
	/// </summary>
	public static bool Place(SwimlaneGraph layout, SwimlaneOptions options)
	{
		PlaceTopToBottom(layout, options);
		return Transform(layout, options);
	}

	/// <summary>
	/// <c>runSwimlaneLayoutCore</c>: places the nodes, routes the edges top to bottom with <see cref="SwimlaneRouter"/>,
	/// which drops the layout-only edges from the layout, and runs <see cref="PostProcess"/>.
	/// </summary>
	public static void Run(SwimlaneGraph layout, SwimlaneOptions options)
	{
		PlaceTopToBottom(layout, options);
		foreach (var edge in layout.Edges)
		{
			edge.Points = null;
		}

		SwimlaneRouter.RouteEdgesOrthogonal(layout, options.Direction);
		PostProcess(layout, options);
	}

	/// <summary>
	/// <c>postProcessSwimlaneLayout</c>: the direction transform, and unless it stops the post-processing, the cleanup
	/// passes of the routes in mermaid's order, the label anchoring and the title band passes.
	/// </summary>
	private static void PostProcess(SwimlaneGraph layout, SwimlaneOptions options)
	{
		if (!Transform(layout, options))
		{
			return;
		}

		var nodes = layout.Nodes;
		var edges = layout.Edges;
		foreach (var edge in edges)
		{
			if (!edge.IsLayoutOnly && edge.Points is { Count: >= 2 } points)
			{
				edge.Points = SwimlaneGeometry.SimplifyPolyline(SwimlaneGeometry.OrthogonalizePolyline(points));
			}
		}

		SwimlaneDetourSimplification.SimplifyDetouredEdges(edges, nodes);
		SwimlaneSiblingSharedFaceRouting.StraightenCollinearSiblingDetours(edges, nodes);
		SwimlanePortSwap.PortSwapToLShape(edges, nodes);

		var nodeByIdMap = new SwimlaneNodeMap(nodes);
		SwimlaneLabelAnchoring.AnchorLabelsToPolyline(edges, nodeByIdMap);
		SwimlaneEndpointClip.ClipEdgeEndpointsToNodeBoundaries(edges, nodeByIdMap);
		SwimlaneTerminalStub.CollapseShortTerminalStub(edges, nodeByIdMap);
		SwimlaneSharedTrackNudging.NudgeSharedInteriorSubpaths(edges, nodeByIdMap);
		SwimlaneMaterializedGeometry.SeparateSharedRenderedTerminalLanes(edges, nodeByIdMap);
		SwimlaneMaterializedGeometry.CollapseRedundantRectangularDoglegs(edges, nodeByIdMap);
		SwimlaneMaterializedGeometry.LiftObstacleHuggingSameSideRails(edges, nodeByIdMap);
		SwimlaneMaterializedGeometry.SwapDestinationTerminalTailsToReduceCrossings(edges, nodeByIdMap);
		FinalizeRenderedEdges(edges, nodeByIdMap);
		SwimlaneSharedTrackNudging.NudgeSharedInteriorSubpaths(edges, nodeByIdMap);
		FinalizeRenderedEdges(edges, nodeByIdMap);
		SwimlaneTitleBands.Apply(layout, options.Direction);
	}

	/// <summary><c>finalizeRenderedEdges</c> of <c>postProcessSwimlaneLayout</c>.</summary>
	private static void FinalizeRenderedEdges(List<SwimlaneEdge> edges, SwimlaneNodeMap nodeByIdMap)
	{
		SwimlaneMaterializedGeometry.ResolveRenderedOrthogonalCrossings(edges, nodeByIdMap);
		SwimlaneMaterializedGeometry.SeparateSharedRenderedTerminalLanes(edges, nodeByIdMap);
		SwimlaneMaterializedGeometry.ReassignCrossingExternalRailChannels(edges, nodeByIdMap);
		SwimlaneMaterializedGeometry.ShortcutRedundantOrthogonalJogs(edges, nodeByIdMap);
		SwimlaneLabelAnchoring.AnchorLabelsToPolyline(edges, nodeByIdMap);
		SwimlaneEndpointClip.PrepareEdgeEndpointsForRenderer(edges, nodeByIdMap);
		SwimlaneMaterializedGeometry.LiftObstacleHuggingSameSideRails(edges, nodeByIdMap);
		SwimlaneLabelAnchoring.AnchorLabelsToPolyline(edges, nodeByIdMap);
		SwimlaneEndpointClip.PrepareEdgeEndpointsForRenderer(edges, nodeByIdMap);
	}

	private static void PlaceTopToBottom(SwimlaneGraph layout, SwimlaneOptions options)
	{
		var g = GraphView(layout);
		var g0 = PhaseGraph.Normalize(g);
		var laneOrder = options.AutomaticLaneOrdering ? SwimlaneOrdering.OptimizeTopLaneOrder(g0) : null;
		var acyclic = SwimlaneLayering.RemoveCycles(g0);
		var (layering, rankOf) = options.IgnoreCrossLaneEdges
			? SwimlaneLayering.LaneAwareCompact(acyclic, options.Direction)
			: SwimlaneLayering.Gravity(acyclic, options.OptimizeRanksByCrossings);
		var (properLayers, withDummies) = SwimlaneLayering.MakeProper(layering, rankOf, acyclic);
		var ordered = SwimlaneOrdering.OrderLayers(properLayers, withDummies, laneOrder);
		var (x, y) = SwimlaneCoordinates.Assign(ordered, withDummies, options, laneOrder);
		WriteBack(g, ordered, x, y, options);
	}

	/// <summary>The direction transform. False when mermaid's post-processing stops after it.</summary>
	private static bool Transform(SwimlaneGraph layout, SwimlaneOptions options)
	{
		var hasContent = SwimlaneDirections.HasContent(layout.Nodes);
		return options.Direction switch
		{
			"LR" or "RL" => !hasContent || SwimlaneDirections.ApplyLeftToRight(layout, options.Direction),
			"BT" => !hasContent || SwimlaneDirections.ApplyBottomToTop(layout),
			_ => true,
		};
	}

	/// <summary>
	/// <c>toGraphView</c>: the nodes other than edge labels, and the edges other than the layout-only ones and the
	/// self loops. A labelled edge takes part as itself, so a label never changes a node's rank.
	/// </summary>
	private static PhaseGraph GraphView(SwimlaneGraph layout)
	{
		var nodeById = new Dictionary<string, SwimlaneNode>(StringComparer.Ordinal);
		var order = new List<string>();
		foreach (var node in layout.Nodes)
		{
			if (node.IsEdgeLabel)
			{
				continue;
			}

			if (!nodeById.ContainsKey(node.Id))
			{
				order.Add(node.Id);
			}

			nodeById[node.Id] = node;
		}

		var edges = new List<PhaseEdge>();
		foreach (var e in layout.Edges)
		{
			if (string.IsNullOrEmpty(e.Start) || string.IsNullOrEmpty(e.End) || e.IsLayoutOnly || e.Start == e.End)
			{
				continue;
			}

			edges.Add(new PhaseEdge(e.Id, e.Start, e.End, e));
		}

		var nodes = new List<string>(layout.Nodes.Count);
		for (var i = layout.Nodes.Count - 1; i >= 0; i--)
		{
			if (!layout.Nodes[i].IsEdgeLabel && layout.Nodes[i].IsGroup)
			{
				nodes.Add(layout.Nodes[i].Id);
			}
		}

		foreach (var n in layout.Nodes)
		{
			if (!n.IsEdgeLabel && !n.IsGroup)
			{
				nodes.Add(n.Id);
			}
		}

		return new PhaseGraph
		{
			Nodes = nodes,
			Edges = edges,
			Layout = layout,
			NodeById = nodeById,
			NodeOrder = order,
		};
	}

	private static double TopLaneHorizontalPadding(SwimlaneNode lane) =>
		Math.Max(lane.Padding ?? MinTopLaneHorizontalPadding, MinTopLaneHorizontalPadding);

	private readonly struct Bounds(double minX, double maxX, double minY, double maxY)
	{
		public double MinX { get; } = minX;

		public double MaxX { get; } = maxX;

		public double MinY { get; } = minY;

		public double MaxY { get; } = maxY;
	}

	/// <summary>
	/// <c>writeBackToLayoutData</c>: each node's layer, order and position, each group sized to its children deepest
	/// first, and the lanes made one height and widened so that each lane's border lies midway between its
	/// neighbours' contents.
	/// </summary>
	private static void WriteBack(PhaseGraph g, List<List<string>> layers, Dictionary<string, double> coordsX, Dictionary<string, double> coordsY,
		SwimlaneOptions options)
	{
		var layout = g.Layout;
		for (var layerIndex = 0; layerIndex < layers.Count; layerIndex++)
		{
			var orderIndex = 0;
			foreach (var id in layers[layerIndex])
			{
				if (g.NodeById.TryGetValue(id, out var node))
				{
					node.Layer = layerIndex;
					node.Order = orderIndex;
					node.X = coordsX.TryGetValue(id, out var nx) ? nx : orderIndex * options.NodeGap;
					node.Y = coordsY.TryGetValue(id, out var ny) ? ny : layerIndex * options.LayerGap;
				}

				orderIndex++;
			}
		}

		var allNodes = layout.Nodes;
		foreach (var label in allNodes)
		{
			if (label.IsEdgeLabel && coordsX.TryGetValue(label.Id, out var lx) && coordsY.TryGetValue(label.Id, out var ly))
			{
				label.X = lx;
				label.Y = ly;
			}
		}

		var groupBounds = new Dictionary<string, Bounds>(StringComparer.Ordinal);
		var lanes = new SwimlaneLanes(allNodes);
		var topLevelGroups = new List<SwimlaneNode>();
		foreach (var group in GroupsDeepestFirst(allNodes))
		{
			if (lanes.IsLane(group.Id))
			{
				topLevelGroups.Add(group);
			}

			var minX = double.PositiveInfinity;
			var maxX = double.NegativeInfinity;
			var minY = double.PositiveInfinity;
			var maxY = double.NegativeInfinity;
			foreach (var child in allNodes)
			{
				if (child.ParentId != group.Id)
				{
					continue;
				}

				double? cx = child.X ?? (coordsX.TryGetValue(child.Id, out var vx) ? vx : null);
				double? cy = child.Y ?? (coordsY.TryGetValue(child.Id, out var vy) ? vy : null);
				if (cx is not { } px || cy is not { } py)
				{
					continue;
				}

				var cw = child.Width ?? 0;
				var ch = child.Height ?? 0;
				if (!child.IsEdgeLabel)
				{
					minX = SwimlaneDirections.JsMin(minX, px - (cw / 2));
					maxX = SwimlaneDirections.JsMax(maxX, px + (cw / 2));
				}

				minY = SwimlaneDirections.JsMin(minY, py - (ch / 2));
				maxY = SwimlaneDirections.JsMax(maxY, py + (ch / 2));
			}

			if (double.IsPositiveInfinity(minX) || double.IsPositiveInfinity(minY))
			{
				group.X ??= 0;
				group.Y ??= 0;
				group.Width ??= 0;
				group.Height ??= 0;
				continue;
			}

			var pad = group.Padding ?? 20;
			var horizontalPad = string.IsNullOrEmpty(group.ParentId) ? 2 * TopLaneHorizontalPadding(group) : pad;
			group.X = (minX + maxX) / 2;
			group.Y = (minY + maxY) / 2;
			group.Width = Math.Max(0, maxX - minX) + horizontalPad;
			group.Height = Math.Max(0, maxY - minY) + pad;
			groupBounds[group.Id] = new Bounds(minX, maxX, minY, maxY);
		}

		if (topLevelGroups.Count == 0 || groupBounds.Count == 0)
		{
			return;
		}

		var globalMinY = double.PositiveInfinity;
		var globalMaxY = double.NegativeInfinity;
		var maxPad = 0.0;
		foreach (var lane in topLevelGroups)
		{
			var pad = lane.Padding ?? 20;
			if (pad > maxPad)
			{
				maxPad = pad;
			}

			if (groupBounds.TryGetValue(lane.Id, out var b))
			{
				globalMinY = SwimlaneDirections.JsMin(globalMinY, b.MinY);
				globalMaxY = SwimlaneDirections.JsMax(globalMaxY, b.MaxY);
			}
		}

		if (double.IsPositiveInfinity(globalMinY) || double.IsNegativeInfinity(globalMaxY))
		{
			return;
		}

		var laneHeight = Math.Max(0, globalMaxY - globalMinY) + (2 * Math.Max(maxPad, MinHeaderMargin));
		var centerY = (globalMinY + globalMaxY) / 2;
		foreach (var lane in topLevelGroups)
		{
			lane.Y = centerY;
			lane.Height = laneHeight;
			lane.ContentTop = globalMinY;
		}

		var sortedLanes = new List<SwimlaneNode>(topLevelGroups);
		Dagre.JsSort.Sort(sortedLanes, (a, b) => (a.X ?? 0) - (b.X ?? 0));
		var laneIds = new List<string>();
		var centers = new List<double>();
		var baseWidths = new List<double>();
		foreach (var lane in sortedLanes)
		{
			if (groupBounds.TryGetValue(lane.Id, out var b))
			{
				laneIds.Add(lane.Id);
				centers.Add((b.MinX + b.MaxX) / 2);
				baseWidths.Add(Math.Max(0, b.MaxX - b.MinX) + (2 * TopLaneHorizontalPadding(lane)));
			}
		}

		var count = laneIds.Count;
		if (count == 0)
		{
			return;
		}

		var laneWidths = new Dictionary<string, double>(StringComparer.Ordinal);
		if (count == 1)
		{
			laneWidths[laneIds[0]] = baseWidths[0];
		}
		else
		{
			// A lane's width u[i] sets where its border with the next lane falls: u[i + 1] = 2 d[i] - u[i] keeps every
			// border midway between the two centres, offset by one free value x, which is chosen in the feasible range.
			var u = new double[count];
			for (var i = 0; i < count - 1; i++)
			{
				u[i + 1] = (2 * (centers[i + 1] - centers[i])) - u[i];
			}

			var lowerBound = 0.0;
			var upperBound = double.PositiveInfinity;
			for (var i = 0; i < count; i++)
			{
				if (i % 2 == 0)
				{
					lowerBound = SwimlaneDirections.JsMax(lowerBound, baseWidths[i] - u[i]);
				}
				else
				{
					upperBound = SwimlaneDirections.JsMin(upperBound, u[i] - baseWidths[i]);
				}
			}

			var free = lowerBound <= upperBound ? (lowerBound + upperBound) / 2 : lowerBound;
			for (var i = 0; i < count; i++)
			{
				var w = u[i] + (i % 2 == 0 ? free : -free);
				laneWidths[laneIds[i]] = SwimlaneDirections.JsMax(baseWidths[i], w);
			}
		}

		foreach (var lane in topLevelGroups)
		{
			if (laneWidths.TryGetValue(lane.Id, out var w))
			{
				lane.Width = w;
			}

			AssignTopLaneTitleRect(lane);
		}
	}

	private static List<SwimlaneNode> GroupsDeepestFirst(List<SwimlaneNode> allNodes)
	{
		var byId = new Dictionary<string, SwimlaneNode>(StringComparer.Ordinal);
		foreach (var node in allNodes)
		{
			byId[node.Id] = node;
		}

		int Depth(SwimlaneNode node)
		{
			var depth = 0;
			var parentId = node.ParentId;
			var seen = new HashSet<string>(StringComparer.Ordinal) { node.Id };
			while (parentId is not null && !seen.Contains(parentId))
			{
				seen.Add(parentId);
				depth++;
				var parent = byId.GetValueOrDefault(parentId);
				parentId = parent?.ParentId;
			}

			return depth;
		}

		var groups = new List<(SwimlaneNode Node, int Depth)>();
		foreach (var n in allNodes)
		{
			if (n.IsGroup)
			{
				groups.Add((n, Depth(n)));
			}
		}

		Dagre.JsSort.Sort(groups, (a, b) => b.Depth - a.Depth);
		var deepestFirst = new List<SwimlaneNode>(groups.Count);
		foreach (var entry in groups)
		{
			deepestFirst.Add(entry.Node);
		}

		return deepestFirst;
	}

	/// <summary><c>assignTopLaneTitleRect</c>: the band at the top of a lane that holds its title.</summary>
	private static void AssignTopLaneTitleRect(SwimlaneNode lane)
	{
		var laneX = lane.X;
		var laneY = lane.Y;
		var laneWidth = lane.Width;
		var laneHeight = lane.Height;
		var laneContentTop = lane.ContentTop;
		if (laneX is not { } x || laneY is not { } y || laneWidth is not { } width || laneHeight is not { } height
			|| laneContentTop is not { } contentTop
			|| !double.IsFinite(x) || !double.IsFinite(y) || !double.IsFinite(width) || !double.IsFinite(height)
			|| !double.IsFinite(contentTop) || width <= 0 || height <= 0)
		{
			lane.TitleRect = null;
			return;
		}

		var top = y - (height / 2);
		var headerBottom = Math.Min(contentTop, y + (height / 2));
		var bottom = top + Math.Min(TopLaneTitleBandHeight, Math.Max(0, headerBottom - top));
		lane.TitleRect = bottom <= top ? null : new SwimlaneRect(x - (width / 2), x + (width / 2), top, bottom);
	}
}
