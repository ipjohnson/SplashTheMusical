using SplashTheMusical.Config;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Layout.Paths;
using SplashTheMusical.Layout.Swimlane;
using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Diagrams.Swimlane;

/// <summary>
/// mermaid.js's <c>swimlane</c> layout of a flowchart's layout data, <c>layout-algorithms/swimlanes/index.ts</c>:
/// <c>prepareLayoutForSwimlanes</c> and <c>createEdgeLabelNodes</c>, the measuring, <see cref="SwimlaneLayout.Run"/>,
/// and the common layout renderer's paint, which draws each lane with <c>clusters/swimlane.js</c> and docks each edge on
/// its nodes, and its <c>afterPaint</c>, <c>applySwimlaneLineJumps</c>.
/// </summary>
internal static class SwimlaneDrawing
{
	/// <summary>The id of the lane that holds the nodes outside every lane, <c>DEFAULT_SWIMLANE_ID</c>.</summary>
	public const string DefaultLaneId = "__swimlane_default__";

	private const double DefaultLanePadding = 20;
	private const double JumpRadius = 6;

	/// <summary>Lays out and paints the nodes and edges, which must hold no self loop.</summary>
	/// <param name="dropped">The document's <see cref="FlowchartDocument.DroppedSubgraphMembers"/>.</param>
	public static FlowchartDrawing Draw(List<FlowNode> nodes, List<FlowEdge> edges, IReadOnlyList<FlowchartDroppedMember> dropped, string direction, MermaidConfig config, FlowchartMeasure measure, FlowchartDagre painter, Checkpoint checkpoint)
	{
		DropLanesEmptiedBySharedNodes(nodes, edges, dropped);
		var lanes = new HashSet<string>(StringComparer.Ordinal);
		foreach (var node in nodes)
		{
			if (node.IsGroup && string.IsNullOrEmpty(node.ParentId))
			{
				lanes.Add(node.Id);
			}
		}

		var loose = new List<FlowNode>();
		foreach (var node in nodes)
		{
			if (!node.IsGroup && string.IsNullOrEmpty(node.ParentId))
			{
				loose.Add(node);
			}
		}

		if (loose.Count > 0)
		{
			if (!nodes.Exists(n => n.Id == DefaultLaneId))
			{
				var colorIndex = -1;
				foreach (var node in nodes)
				{
					colorIndex = Math.Max(colorIndex, node.ColorIndex ?? -1);
				}

				nodes.Add(new FlowNode
				{
					Id = DefaultLaneId,
					DomId = DefaultLaneId,
					IsGroup = true,
					Shape = "swimlane",
					Padding = DefaultLanePadding,
					ColorIndex = colorIndex + 1,
				});
				lanes.Add(DefaultLaneId);
			}

			foreach (var node in loose)
			{
				node.ParentId = DefaultLaneId;
			}
		}

		foreach (var node in nodes)
		{
			checkpoint.Check();
			if (!node.IsGroup)
			{
				measure.Node(node, direction);
			}
		}

		var byId = new Dictionary<string, FlowNode>(StringComparer.Ordinal);
		foreach (var node in nodes)
		{
			byId[node.Id] = node;
		}

		var graph = new SwimlaneGraph();
		foreach (var node in nodes)
		{
			graph.Nodes.Add(new SwimlaneNode
			{
				Id = node.Id,
				ParentId = string.IsNullOrEmpty(node.ParentId) ? null : node.ParentId,
				IsGroup = node.IsGroup,
				Shape = node.Shape,
				Width = node.IsGroup ? null : node.Width,
				Height = node.IsGroup ? null : node.Height,
				Padding = node.Padding,
			});
		}

		var labelled = new List<(FlowEdge Edge, string LabelId)>();
		var layoutOnly = new List<SwimlaneEdge>();
		var routedEdges = new List<SwimlaneEdge>();
		foreach (var edge in edges)
		{
			checkpoint.Check();
			measure.Edge(edge);
			string? labelId = null;
			if (edge.Label.Length > 0 && byId.TryGetValue(edge.Start, out var source) && byId.TryGetValue(edge.End, out var target))
			{
				labelId = $"edge-label-{edge.Start}-{edge.End}-{edge.Id}";
				graph.Nodes.Add(new SwimlaneNode
				{
					Id = labelId,
					ParentId = source.ParentId != target.ParentId ? target.ParentId : source.ParentId,
					IsEdgeLabel = true,
					Width = edge.Width,
					Height = edge.Height,
				});
				labelled.Add((edge, labelId));
				layoutOnly.Add(new SwimlaneEdge { Id = edge.Id + "-to-label", Start = edge.Start, End = labelId, IsLayoutOnly = true });
				layoutOnly.Add(new SwimlaneEdge { Id = edge.Id + "-from-label", Start = labelId, End = edge.End, IsLayoutOnly = true });
			}

			var layoutEdge = new SwimlaneEdge { Id = edge.Id, Start = edge.Start, End = edge.End, LabelNodeId = labelId };
			graph.Edges.Add(layoutEdge);
			routedEdges.Add(layoutEdge);
		}

		graph.Edges.AddRange(layoutOnly);
		checkpoint.Check();
		SwimlaneLayout.Run(graph, Options(config, direction));
		checkpoint.Check();

		var placed = new Dictionary<string, SwimlaneNode>(StringComparer.Ordinal);
		foreach (var node in graph.Nodes)
		{
			placed.Add(node.Id, node);
		}

		foreach (var node in nodes)
		{
			var laid = placed[node.Id];
			node.X = laid.X ?? 0;
			node.Y = laid.Y ?? 0;
			if (node.IsGroup)
			{
				node.Width = laid.Width ?? 0;
				node.Height = laid.Height ?? 0;
			}
		}

		var drawing = new FlowchartDrawing();
		foreach (var node in nodes)
		{
			checkpoint.Check();
			if (node.IsGroup)
			{
				drawing.Clusters.Add(lanes.Contains(node.Id) ? painter.Roughen(Lane(node, placed[node.Id], direction, measure, painter), node) : painter.InsertCluster(node));
			}
			else
			{
				drawing.Nodes.Add(painter.NodeDrawing(node));
			}
		}

		var labels = new Dictionary<FlowEdge, SwimlaneNode>();
		foreach (var (labelledEdge, labelId) in labelled)
		{
			labels.Add(labelledEdge, placed[labelId]);
		}

		var jumpEdges = new List<(FlowchartEdgeDrawing Path, LineJumps.Edge Geometry)>();
		for (var i = 0; i < edges.Count; i++)
		{
			checkpoint.Check();
			var edge = edges[i];
			var routed = routedEdges[i];
			var pathPoints = new List<PathPoint>();
			if (routed.Points is { } points)
			{
				foreach (var point in points)
				{
					pathPoints.Add(new PathPoint(point.X, point.Y));
				}
			}

			edge.Points = pathPoints;
			if (edge.Curve is null or "basis")
			{
				edge.Curve = "rounded";
			}

			if (labels.TryGetValue(edge, out var label))
			{
				edge.X = label.X ?? 0;
				edge.Y = label.Y ?? 0;
			}

			var path = painter.SwimlaneEdge(edge, byId.GetValueOrDefault(edge.Start), byId.GetValueOrDefault(edge.End), out var docked);
			drawing.Edges.Add(path);
			if (edge.Points.Count >= 2)
			{
				jumpEdges.Add((path, new LineJumps.Edge(edge.Id, docked, edge.Curve, edge.ArrowTypeStart, edge.ArrowTypeEnd)));
			}
		}

		ApplyLineJumps(jumpEdges, config.Swimlane.LineHops);
		return drawing;
	}

	/// <summary>
	/// <c>applySwimlaneLineJumps</c>: arcs, or gaps when <c>swimlane.lineHops</c> is <c>gap</c>, where edges cross, on the
	/// points each path was drawn from. The first path of an id carries them, as mermaid finds paths by <c>data-id</c>.
	/// </summary>
	private static void ApplyLineJumps(List<(FlowchartEdgeDrawing Path, LineJumps.Edge Geometry)> edges, MermaidValue? lineHops)
	{
		if (lineHops is { Kind: MermaidValueKind.Boolean, Boolean: false })
		{
			return;
		}

		var gap = lineHops is { Kind: MermaidValueKind.String, String: "gap" };
		var paths = new Dictionary<string, FlowchartEdgeDrawing>(StringComparer.Ordinal);
		var firstPoints = new Dictionary<string, List<PathPoint>>(StringComparer.Ordinal);
		foreach (var (path, geometry) in edges)
		{
			paths.TryAdd(path.Id, path);
			firstPoints.TryAdd(geometry.Id, geometry.Points);
		}

		var geometries = new List<LineJumps.Edge>(edges.Count);
		foreach (var (_, geometry) in edges)
		{
			geometries.Add(new LineJumps.Edge(geometry.Id, firstPoints[geometry.Id], geometry.Curve, geometry.ArrowTypeStart, geometry.ArrowTypeEnd));
		}

		foreach (var (id, data) in LineJumps.Apply(geometries, JumpRadius, gap))
		{
			var path = paths[id];
			path.PathData = data;
			path.PathBounds = data.Length > 0 ? PathBounds.Measure(data) : ShapeBounds.None;
		}
	}

	/// <summary>
	/// <c>dropLanesEmptiedBySharedNodes</c>: a lane that lists a node another lane keeps is removed when it holds no node
	/// and no edge starts or ends at it. The lanes are <c>buildLaneModel</c>'s without pools, the groups with no parent,
	/// since the parser keeps no <c>laneRole</c>.
	/// </summary>
	private static void DropLanesEmptiedBySharedNodes(List<FlowNode> nodes, List<FlowEdge> edges, IReadOnlyList<FlowchartDroppedMember> dropped)
	{
		if (dropped.Count == 0)
		{
			return;
		}

		var byId = new Dictionary<string, FlowNode>(StringComparer.Ordinal);
		var lanes = new HashSet<string>(StringComparer.Ordinal);
		foreach (var node in nodes)
		{
			byId[node.Id] = node;
			if (node.IsGroup && string.IsNullOrEmpty(node.ParentId))
			{
				lanes.Add(node.Id);
			}
		}

		var emptied = new List<string>();
		foreach (var member in dropped)
		{
			var keptByLane = lanes.Contains(member.KeptBy) ? member.KeptBy : LaneIdOf(member.KeptBy, byId, lanes);
			if (!string.IsNullOrEmpty(keptByLane) && keptByLane != member.DroppedFrom && lanes.Contains(member.DroppedFrom) && !emptied.Contains(member.DroppedFrom))
			{
				emptied.Add(member.DroppedFrom);
			}
		}

		foreach (var laneId in emptied)
		{
			var index = nodes.FindIndex(n => n.Id == laneId);
			if (index >= 0 && !nodes.Exists(n => n.ParentId == laneId) && !edges.Exists(e => e.Start == laneId || e.End == laneId))
			{
				nodes.RemoveAt(index);
			}
		}
	}

	/// <summary><c>buildLaneModel</c>'s <c>laneIdOf</c>: the first lane among the parents of <paramref name="id"/>, or <c>null</c>.</summary>
	private static string? LaneIdOf(string id, Dictionary<string, FlowNode> byId, HashSet<string> lanes)
	{
		var seen = new HashSet<string>(StringComparer.Ordinal) { id };
		var node = byId.GetValueOrDefault(id);
		var current = node?.ParentId;
		while (!string.IsNullOrEmpty(current) && seen.Add(current))
		{
			if (lanes.Contains(current))
			{
				return current;
			}

			node = byId.GetValueOrDefault(current);
			current = node?.ParentId;
		}

		return null;
	}

	/// <summary><c>runSwimlaneLayoutCore</c>'s options.</summary>
	private static SwimlaneOptions Options(MermaidConfig config, string direction) => new()
	{
		NodeGap = config.Flowchart.NodeSpacing ?? 40,
		LayerGap = config.Flowchart.RankSpacing ?? 100,
		IgnoreCrossLaneEdges = config.Swimlane.IgnoreCrossLaneEdges ?? true,
		OptimizeRanksByCrossings = config.Swimlane.OptimizeRanksByCrossings ?? true,
		AutomaticLaneOrdering = config.Swimlane.AutomaticLaneOrdering ?? false,
		Direction = direction,
	};

	/// <summary>
	/// <c>clusters/swimlane.js</c>: a lane at least as wide as its title and padding, with its title band on top, or on
	/// the left in a left to right layout, and its body after it.
	/// </summary>
	private static FlowchartClusterDrawing Lane(FlowNode node, SwimlaneNode laid, string direction, FlowchartMeasure measure, FlowchartDagre painter)
	{
		var label = measure.ClusterLabel(node);
		var padding = node.Padding;
		var width = node.Width <= label.Width + padding ? label.Width + padding : node.Width;
		var height = node.Height;
		var top = node.Y - (height / 2);
		var bottom = node.Y + (height / 2);
		var left = node.X - (width / 2);
		var (nodeStyles, labelStyles) = FlowchartStyles.NodeStyles(node.CssCompiledStyles, node.CssStyles);
		SwimlaneBand title;
		SwimlaneBand body;
		double labelX;
		double labelY;
		var turned = direction == "LR";
		if (turned)
		{
			var titleWidth = label.Height + 8;
			title = new SwimlaneBand(left, top, titleWidth, height);
			body = new SwimlaneBand(left + titleWidth, top, Math.Max(0, width - titleWidth), height);
			labelX = left + (titleWidth / 2);
			labelY = node.Y;
		}
		else
		{
			var contentTop = laid.ContentTop ?? (top + (height / 3));
			var titleHeight = Math.Min(label.Height, Math.Max(0, contentTop - top));
			title = new SwimlaneBand(left, top, width, titleHeight);
			body = new SwimlaneBand(left, top + titleHeight, width, Math.Max(0, bottom - (top + titleHeight)));
			labelX = node.X - (label.Width / 2);
			labelY = top + ((titleHeight - label.Height) / 2);
		}

		return new FlowchartClusterDrawing
		{
			Id = node.Id,
			DomId = node.DomId.Length > 0 ? node.DomId : node.Id,
			Shape = "swimlane",
			Classes = ("cluster swimlane " + node.Classes).TrimEnd(),
			X = left,
			Y = top,
			Width = width,
			Height = height,
			Label = label,
			NodeStyles = nodeStyles,
			LabelStyles = labelStyles,
			ColorId = painter.ColorId(node),
			LaneTitle = title,
			LaneBody = body,
			LabelTurned = turned,
			LabelX = labelX,
			LabelY = labelY,
		};
	}
}
