// Upstream: packages/mermaid/src/rendering-util/layout-algorithms/elk/render.ts
// Upstream: packages/mermaid/src/rendering-util/layout-algorithms/elk/geometry.ts
// Upstream: packages/mermaid/src/rendering-util/layout-algorithms/elk/lineHops.ts
// Upstream: packages/mermaid/src/rendering-util/layout-algorithms/common/index.ts
using InauguralSwim;
using SplashTheMusical.Config;
using SplashTheMusical.Layout.Elk;
using SplashTheMusical.Layout.Markers;
using SplashTheMusical.Layout.Paths;
using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Diagrams.Flowchart;

internal sealed partial class FlowchartElk
{
	/// <summary><c>SUBGRAPH_PADDING</c>.</summary>
	private const double SubgraphPaddingValue = 24;

	/// <summary><c>PORTS_SURROUNDING_MARGIN</c>.</summary>
	private const double PortsSurroundingMargin = 12;

	/// <summary><c>MIN_END_MARKER_SEGMENT_LENGTH</c>.</summary>
	private const double MinEndMarkerSegmentLength = 8;

	/// <summary><c>TERMINAL_JOG_MAX</c>: the largest port-to-channel step that is straightened.</summary>
	private const double TerminalJogMax = 16;

	/// <summary><c>TERMINAL_RUN_MAX</c>: how far from the node the step may turn.</summary>
	private const double TerminalRunMax = 30;

	/// <summary><c>JOG_EPS</c>.</summary>
	private const double JogEpsilon = 0.01;

	/// <summary><c>OPPOSITE_LABEL_MIN_GAP</c>.</summary>
	private const double OppositeLabelMinGap = 4;

	/// <summary><c>TERMINAL_LABEL_FRAME_CLEARANCE</c>.</summary>
	private const double TerminalLabelFrameClearance = 2;

	/// <summary><c>EPS</c> of <c>geometry.ts</c>.</summary>
	private const double Epsilon = 1;

	/// <summary><c>PUSH_OUT</c>.</summary>
	private const double PushOut = 10;

	/// <summary><c>OUTLINE_RAY_STEPS</c>.</summary>
	private const int OutlineRaySteps = 20;

	/// <summary><c>DEPARTURE_AXIS_EPS</c>.</summary>
	private const double DepartureAxisEpsilon = 1e-6;

	/// <summary><c>JUMP_RADIUS</c> of <c>lineHops.ts</c>.</summary>
	private const double JumpRadius = 6;

	/// <summary>
	/// <c>NodeWithVertex</c>: the node mermaid.js gave ELK, with the box the output step gives it. Its x and y are the
	/// centre and its offset the top left corner in the root's space.
	/// </summary>
	internal sealed class Vertex
	{
		public required ElkGraphNode Elk { get; init; }

		public FlowNode Node => Elk.Node!;

		public bool IsGroup => Node.IsGroup;

		public string Id => Elk.Id;

		public bool HasOffset { get; set; }

		/// <summary>Whether a host's <see cref="ILayoutEngine"/> placed the routes, so a route already ends on the node's box where the engine chose.</summary>
		public bool Placed { get; set; }

		public double PosX { get; set; }

		public double PosY { get; set; }

		public double X { get; set; }

		public double Y { get; set; }

		public double Width { get; set; }

		public double Height { get; set; }

		/// <summary><c>elkOrigin</c>: where ELK put a group whose frame <c>evenGroupFrames</c> moved.</summary>
		public (double PosX, double PosY)? ElkOrigin { get; set; }
	}

	/// <summary><c>ElkLayoutState</c> with the result and the layout data's lookups.</summary>
	private sealed class Output
	{
		public Output(ElkGraph graph, ElkResult result)
		{
			Graph = graph;
			Result = result;
			foreach (var (id, node) in graph.Nodes)
			{
				var vertex = new Vertex { Elk = node };
				Vertices[id] = vertex;
			}

			foreach (var node in graph.LayoutNodes)
			{
				NodeById[node.Id] = node;
			}

			foreach (var edge in graph.LayoutEdges)
			{
				EdgeById[edge.Id] = edge;
			}
		}

		public ElkGraph Graph { get; }

		public ElkResult Result { get; }

		public Dictionary<string, Vertex> Vertices { get; } = new(StringComparer.Ordinal);

		public Dictionary<string, FlowNode> NodeById { get; } = new(StringComparer.Ordinal);

		public Dictionary<string, FlowEdge> EdgeById { get; } = new(StringComparer.Ordinal);
	}

	/// <summary>
	/// The output of mermaid.js's ELK renderer: <c>applyElkLayoutResult</c> places the nodes and routes the edges of
	/// <paramref name="result"/>, <c>orderNodesForElkPaint</c> orders the groups, <c>paintLayoutData</c> paints them with
	/// <c>skipIntersect</c>, and <c>applyElkLineJumps</c> rewrites the paths of edges that cross.
	/// </summary>
	/// <param name="graph">The graph <see cref="Input"/> built, whose layout nodes and edges the output step changes.</param>
	/// <param name="result">ELK's result.</param>
	/// <param name="painter">The paint functions shared with the dagre renderer.</param>
	public static FlowchartDrawing Draw(ElkGraph graph, ElkResult result, FlowchartDagre painter, MermaidConfig config)
	{
		ApplyLayoutResult(graph, result, config.Elk.StraightenEdges ?? true);
		var drawing = Paint(graph, painter);
		ApplyLineJumps(graph.LayoutEdges, drawing, config.Elk.LineHops);
		return drawing;
	}

	/// <summary>
	/// Draws a host engine's layout where the engine put it: the nodes' boxes and the edges' routes and labels as
	/// <paramref name="result"/> gives them, each route clipped at its ends' outlines with room for its markers, in the
	/// edge's own curve. The ELK renderer's changes to ELK's result, to frames, anchors, terminals and labels, and its
	/// line jumps are left out.
	/// </summary>
	/// <param name="rightAngles">Whether the routes run at right angles, so a smooth curve is drawn as <c>rounded</c>.</param>
	public static FlowchartDrawing DrawPlaced(ElkGraph graph, ElkResult result, FlowchartDagre painter, bool rightAngles)
	{
		var output = new Output(graph, result);
		// The dictionary's own enumerator, because its Values is an object a render would allocate.
		foreach (var vertex in output.Vertices)
		{
			vertex.Value.Placed = true;
		}

		MarkUnplaced(graph);
		ApplyNodePositions(graph.Root.Children ?? [], output, 0, 0);
		ApplyEdgeLayout(output, straightenEdges: false, placed: true, rightAngles);
		return Paint(graph, painter);
	}

	/// <summary><c>paintLayoutData</c> with <c>skipIntersect</c>.</summary>
	private static FlowchartDrawing Paint(ElkGraph graph, FlowchartDagre painter)
	{
		var drawing = new FlowchartDrawing();
		foreach (var node in OrderNodesForPaint(graph.LayoutNodes))
		{
			if (node.IsGroup)
			{
				drawing.Clusters.Add(painter.InsertCluster(node));
			}
		}

		foreach (var node in graph.LayoutNodes)
		{
			if (!node.IsGroup)
			{
				painter.AddNode(drawing, node);
			}
		}

		foreach (var edge in graph.LayoutEdges)
		{
			// mermaid.js throws on an edge the output step did not route, which ELK never leaves.
			if (edge.Points is not null)
			{
				drawing.Edges.Add(painter.SkipIntersectEdge(edge));
			}
		}

		return drawing;
	}

	/// <summary><c>applyElkLayoutResult</c>: the nodes' boxes, the group frames, then the edges' routes and labels.</summary>
	internal static void ApplyLayoutResult(ElkGraph graph, ElkResult result, bool straightenEdges)
	{
		var output = new Output(graph, result);
		var children = graph.Root.Children ?? [];
		MarkUnplaced(graph);
		ApplyNodePositions(children, output, 0, 0);
		EvenGroupFrames(children, output);
		ApplyEdgeLayout(output, straightenEdges, placed: false, rightAngles: false);
	}

	/// <summary>Every layout node is <see cref="FlowNode.Unplaced"/> until <see cref="ApplyNodePositions"/> writes it.</summary>
	private static void MarkUnplaced(ElkGraph graph)
	{
		var nodes = graph.LayoutNodes;
		for (var i = 0; i < nodes.Count; i++)
		{
			nodes[i].Unplaced = true;
		}
	}

	/// <summary>
	/// <c>orderNodesForElkPaint</c>: the groups first, shallowest first, then the other nodes, each in the layout data's
	/// order.
	/// </summary>
	internal static List<FlowNode> OrderNodesForPaint(IReadOnlyList<FlowNode> nodes)
	{
		var byId = new Dictionary<string, FlowNode>(StringComparer.Ordinal);
		foreach (var node in nodes)
		{
			byId[node.Id] = node;
		}

		var keyed = new List<(int Group, int Depth, int Index)>(nodes.Count);
		for (var i = 0; i < nodes.Count; i++)
		{
			var node = nodes[i];
			keyed.Add((node.IsGroup ? 0 : 1, node.IsGroup ? GroupDepth(node, byId) : 0, i));
		}

		keyed.Sort((a, b) => a.Group != b.Group ? a.Group.CompareTo(b.Group) : a.Depth != b.Depth ? a.Depth.CompareTo(b.Depth) : a.Index.CompareTo(b.Index));
		var ordered = new List<FlowNode>(keyed.Count);
		foreach (var (_, _, index) in keyed)
		{
			ordered.Add(nodes[index]);
		}

		return ordered;
	}

	/// <summary><c>getGroupDepth</c>: how many groups hold the node.</summary>
	private static int GroupDepth(FlowNode node, Dictionary<string, FlowNode> byId)
	{
		var depth = 0;
		var visited = new HashSet<string>(StringComparer.Ordinal);
		var parentId = node.ParentId;
		while (!string.IsNullOrEmpty(parentId) && visited.Add(parentId))
		{
			if (!byId.TryGetValue(parentId, out var parent) || !parent.IsGroup)
			{
				break;
			}

			depth++;
			parentId = parent.ParentId;
		}

		return depth;
	}

	/// <summary>
	/// <c>applyElkNodePositions</c>: each node's box from its parent's corner, and each layout node's centre. The box goes
	/// to the vertex and the layout node of the node's id, which are another node's when a later node has the same id,
	/// and whether the node is a group is its own.
	/// </summary>
	/// <remarks>
	/// ELK returns the nodes mermaid.js gave it, so the node of a vertex is the vertex. When an earlier node of the same
	/// id, such as a namespace around its class, already wrote the vertex, the node's own pass reads that centre and size
	/// as its result.
	/// </remarks>
	private static void ApplyNodePositions(List<ElkGraphNode> nodes, Output output, double relX, double relY)
	{
		foreach (var elk in nodes)
		{
			if (!output.Result.TryGetBox(output.Graph, elk, out var box) || !output.Vertices.TryGetValue(elk.Id, out var vertex))
			{
				continue;
			}

			if (vertex.HasOffset && ReferenceEquals(vertex.Elk, elk))
			{
				box = new ElkResultBox(vertex.X, vertex.Y, vertex.Width, vertex.Height);
			}

			var isGroup = elk.Node!.IsGroup;
			vertex.HasOffset = true;
			vertex.PosX = box.X + relX;
			vertex.PosY = box.Y + relY;
			vertex.X = vertex.PosX + (box.Width / 2);
			vertex.Y = vertex.PosY + (box.Height / 2);
			vertex.Width = box.Width;
			vertex.Height = box.Height;
			if (output.NodeById.TryGetValue(elk.Id, out var layoutNode))
			{
				layoutNode.Unplaced = false;
				layoutNode.X = vertex.X;
				layoutNode.Y = vertex.Y;
				layoutNode.Width = isGroup ? Math.Max(box.Width, LabelData(elk.Node).Width) : box.Width;
				layoutNode.Height = box.Height;
			}

			if (isGroup)
			{
				ApplyNodePositions(elk.Children ?? [], output, vertex.PosX, vertex.PosY);
			}
		}
	}

	/// <summary><c>groupTitleWidth</c>: the title's width and the padding, or 0 for a shape that paints no title.</summary>
	private static double GroupTitleWidth(FlowNode node) => PaintsTitle(node.Shape) ? LabelData(node).Width + node.Padding : 0;

	/// <summary><c>collectDescendantIds</c>.</summary>
	private static void CollectDescendantIds(ElkGraphNode node, HashSet<string> into)
	{
		foreach (var child in node.Children ?? [])
		{
			into.Add(child.Id);
			CollectDescendantIds(child, into);
		}
	}

	/// <summary>
	/// <c>internalEdgePoints</c>: every point of the edges with both ends inside the group, and the end on the group of
	/// each edge that ends on it.
	/// </summary>
	private static List<PathPoint> InternalEdgePoints(Output output, HashSet<string> descendants, string groupId)
	{
		var points = new List<PathPoint>();
		foreach (var edge in output.Graph.Edges)
		{
			var (source, target) = (edge.Source, edge.Target);
			var isInternal = descendants.Contains(source) && descendants.Contains(target);
			var atStart = source == groupId;
			var atEnd = target == groupId;
			if (!isInternal && !atStart && !atEnd)
			{
				continue;
			}

			if (!output.Result.Edges.TryGetValue(edge.Id, out var route) || route.Points.Count == 0)
			{
				continue;
			}

			var offset = CalcOffset(source, target, output);
			for (var i = 0; i < route.Points.Count; i++)
			{
				var first = i == 0;
				var last = i == route.Points.Count - 1;
				if (isInternal || (first && atStart) || (last && atEnd))
				{
					points.Add(new PathPoint(route.Points[i].X + offset.X, route.Points[i].Y + offset.Y));
				}
			}
		}

		return points;
	}

	/// <summary>
	/// <c>evenGroupFrames</c>: each group's frame is pulled in to <c>SUBGRAPH_PADDING</c> from its children and the edges
	/// inside it, on the left, the right and the bottom, deepest first. A frame never grows.
	/// </summary>
	private static void EvenGroupFrames(List<ElkGraphNode> nodes, Output output)
	{
		foreach (var elk in nodes)
		{
			if (elk.Node is not { IsGroup: true })
			{
				continue;
			}

			var children = elk.Children ?? [];
			EvenGroupFrames(children, output);
			var group = output.Vertices.GetValueOrDefault(elk.Id);
			var boxes = new List<Vertex>();
			foreach (var child in children)
			{
				if (output.Vertices.GetValueOrDefault(child.Id) is { HasOffset: true } box && Truthy(box.Width) && Truthy(box.Height))
				{
					boxes.Add(box);
				}
			}

			if (group is not { HasOffset: true } || boxes.Count == 0)
			{
				continue;
			}

			var descendants = new HashSet<string>(StringComparer.Ordinal);
			CollectDescendantIds(elk, descendants);
			var lane = InternalEdgePoints(output, descendants, elk.Id);
			var (minX, maxX, maxY) = (double.PositiveInfinity, double.NegativeInfinity, double.NegativeInfinity);
			foreach (var box in boxes)
			{
				minX = Math.Min(minX, Math.Min(box.PosX, box.PosX + box.Width));
				maxX = Math.Max(maxX, Math.Max(box.PosX, box.PosX + box.Width));
				maxY = Math.Max(maxY, Math.Max(box.PosY, box.PosY + box.Height));
			}

			foreach (var point in lane)
			{
				minX = Math.Min(minX, point.X);
				maxX = Math.Max(maxX, point.X);
				maxY = Math.Max(maxY, point.Y);
			}

			var (originX, originY) = (group.PosX, group.PosY);
			var left = Math.Max(originX, minX - SubgraphPaddingValue);
			var right = Math.Min(originX + group.Width, maxX + SubgraphPaddingValue);
			var bottom = Math.Min(originY + group.Height, maxY + SubgraphPaddingValue);
			var top = originY;
			var labelFloor = GroupTitleWidth(elk.Node);
			var x = left;
			var width = right - left;
			if (width < labelFloor)
			{
				x -= (labelFloor - width) / 2;
				width = labelFloor;
				var originRight = originX + group.Width;
				x = Math.Max(originX, Math.Min(x, originRight - width));
				width = Math.Min(width, group.Width);
			}

			var height = bottom - top;
			if (height <= 0 || width <= 0)
			{
				continue;
			}

			group.ElkOrigin ??= (originX, originY);
			group.PosX = x;
			group.Width = width;
			group.Height = height;
			group.X = x + (width / 2);
			group.Y = top + (height / 2);
			if (output.NodeById.TryGetValue(elk.Id, out var layoutNode))
			{
				layoutNode.X = group.X;
				layoutNode.Y = group.Y;
				layoutNode.Width = width;
				layoutNode.Height = height;
			}
		}
	}

	/// <summary>JavaScript's truthiness of a number: not 0 and not NaN.</summary>
	private static bool Truthy(double value) => value != 0 && !double.IsNaN(value);

	/// <summary><c>calcOffset</c>: the corner ELK put the lowest common group of the two nodes at, or 0 for the root.</summary>
	private static PathPoint CalcOffset(string source, string target, Output output)
	{
		var ancestor = CommonAncestor(source, target, output.Graph.ParentById);
		if (ancestor == RootId || !output.Vertices.TryGetValue(ancestor, out var node))
		{
			return new PathPoint(0, 0);
		}

		if (node.ElkOrigin is { } origin)
		{
			return new PathPoint(origin.PosX, origin.PosY);
		}

		return node.HasOffset ? new PathPoint(node.PosX, node.PosY) : new PathPoint(0, 0);
	}

	/// <summary>
	/// <c>applyElkEdgeLayout</c>: each edge's route from the first section, offset to the root, reversed back when the
	/// input step reversed it, from node centre to node centre, clipped at the borders, with room for its markers. Then
	/// the labels.
	/// </summary>
	/// <param name="placed">
	/// Whether the result is a host engine's, which keeps the nodes where the engine put them, the edges' own curves and
	/// the labels' positions.
	/// </param>
	/// <param name="rightAngles">Whether a placed route runs at right angles, so a smooth curve is drawn as <c>rounded</c>.</param>
	private static void ApplyEdgeLayout(Output output, bool straightenEdges, bool placed, bool rightAngles)
	{
		var edges = output.Graph.LayoutEdges;
		var terminalLabelPorts = new List<TerminalLabelPort>();
		foreach (var edge in edges)
		{
			edge.TerminalLabelCenters = null;
		}

		var aligned = new HashSet<string>(StringComparer.Ordinal);
		List<ElkGraphEdge> aligning = placed ? [] : output.Graph.Edges;
		foreach (var elkEdge in aligning)
		{
			if (!output.Result.Edges.TryGetValue(elkEdge.Id, out var route) || route.Points.Count == 0)
			{
				continue;
			}

			if (!output.Vertices.TryGetValue(elkEdge.Source, out var startNode) || !output.Vertices.TryGetValue(elkEdge.Target, out var endNode))
			{
				continue;
			}

			var offset = CalcOffset(elkEdge.Edge.Start, elkEdge.Edge.End, output);
			if (startNode.Node.Shape != "rect33")
			{
				AlignDegenerateNodeToAnchor(startNode, Add(route.Points[0], offset), output, aligned);
			}

			if (endNode.Node.Shape != "rect33")
			{
				AlignDegenerateNodeToAnchor(endNode, Add(route.Points[^1], offset), output, aligned);
			}
		}

		foreach (var elkEdge in output.Graph.Edges)
		{
			if (!output.EdgeById.TryGetValue(elkEdge.Id, out var layoutEdge))
			{
				continue;
			}

			var reversed = elkEdge.LayoutReversed;
			var (startId, endId) = reversed ? (elkEdge.Target, elkEdge.Source) : (elkEdge.Source, elkEdge.Target);
			if (!output.Vertices.TryGetValue(startId, out var startNode) || !output.Vertices.TryGetValue(endId, out var endNode))
			{
				continue;
			}

			if (!output.Result.Edges.TryGetValue(elkEdge.Id, out var route) || route.Points.Count == 0)
			{
				// elk.box and elk.rectpacking route no edge: a straight line between the node centres.
				var from = Centre(startNode);
				var to = Centre(endNode);
				startNode.X = from.X;
				startNode.Y = from.Y;
				endNode.X = to.X;
				endNode.Y = to.Y;
				var straight = SanitizeElkEdgePoints([from, to], startNode, endNode);
				layoutEdge.Points = straight;
				layoutEdge.Curve = "linear";
				layoutEdge.X = (straight[0].X + straight[^1].X) / 2;
				layoutEdge.Y = (straight[0].Y + straight[^1].Y) / 2;
				if (placed && route is { Labels: [var centre, ..] })
				{
					var at = CalcOffset(elkEdge.Edge.Start, elkEdge.Edge.End, output);
					layoutEdge.X = centre.X + at.X + (centre.Width / 2);
					layoutEdge.Y = centre.Y + at.Y + (centre.Height / 2);
				}

				layoutEdge.HasPosition = true;
				continue;
			}

			var offset = CalcOffset(elkEdge.Edge.Start, elkEdge.Edge.End, output);
			var points = new List<PathPoint>(route.Points.Count);
			foreach (var point in route.Points)
			{
				points.Add(Add(point, offset));
			}

			if (reversed)
			{
				points.Reverse();
			}

			var ports = (Start: points[0], End: points[^1]);
			startNode.X = startNode.PosX + (startNode.Width / 2);
			startNode.Y = startNode.PosY + (startNode.Height / 2);
			endNode.X = endNode.PosX + (endNode.Width / 2);
			endNode.Y = endNode.PosY + (endNode.Height / 2);
			if (startNode.Node.Shape != "rect33")
			{
				points.Insert(0, new PathPoint(startNode.X, startNode.Y));
			}

			if (endNode.Node.Shape != "rect33")
			{
				points.Add(new PathPoint(endNode.X, endNode.Y));
			}

			var clipped = SanitizeElkEdgePoints(points, startNode, endNode);
			layoutEdge.Points = EnsureStartMarkerSegmentLength(
				EnsureEndMarkerSegmentLength(clipped, BoundsFor(endNode), MarkerPathOffset(layoutEdge.ArrowTypeEnd)),
				BoundsFor(startNode),
				MarkerPathOffset(layoutEdge.ArrowTypeStart));
			// A route of two points is straight in every curve, and the rounded curve turns one shorter than its marker round.
			if (!placed || (rightAngles && layoutEdge.Points.Count > 2 && !KeepsRuns(CurveNames.Parse(layoutEdge.Curve))))
			{
				layoutEdge.Curve = "rounded";
			}

			if (route.Labels.Count > 0)
			{
				var label = route.Labels[0];
				layoutEdge.X = label.X + offset.X + (label.Width / 2);
				layoutEdge.Y = label.Y + offset.Y + (label.Height / 2);
				layoutEdge.HasPosition = true;
			}

			for (var i = 0; i < route.Labels.Count && i < elkEdge.Labels.Count; i++)
			{
				var terminal = route.Labels[i];
				if (elkEdge.Labels[i].Terminal is not { } key || (!Truthy(terminal.X) && !Truthy(terminal.Y)))
				{
					continue;
				}

				layoutEdge.TerminalLabelCenters ??= new(StringComparer.Ordinal);
				layoutEdge.TerminalLabelCenters[key] = new PathPoint(terminal.X + offset.X + (terminal.Width / 2), terminal.Y + offset.Y + (terminal.Height / 2));
			}

			if (layoutEdge.TerminalLabelCenters is not null)
			{
				terminalLabelPorts.RemoveAll(entry => ReferenceEquals(entry.Edge, layoutEdge));
				terminalLabelPorts.Add(new TerminalLabelPort(layoutEdge, ports.Start, ports.End));
			}
		}

		if (placed)
		{
			return;
		}

		if (straightenEdges)
		{
			foreach (var (edge, runs) in StraightenEdgeTerminals(edges))
			{
				if (!edge.HasPosition)
				{
					continue;
				}

				if (ProjectLabelOntoStraightenedRun(new PathPoint(edge.X, edge.Y), runs) is { } projected)
				{
					edge.X = projected.X;
					edge.Y = projected.Y;
				}
			}
		}

		foreach (var port in terminalLabelPorts)
		{
			FollowMovedEndpoints(port.Edge, port.Start, port.End);
		}

		var nodes = output.Graph.LayoutNodes;
		SlideTerminalLabelsOffFrames(edges, nodes);
		PutTerminalLabelsOnTheirSide(edges, nodes);
		SeparateOppositeEdgeLabels(edges);
	}

	/// <summary>Whether the curve draws the level and upright runs of a right-angle route straight. A smooth curve pulls them off their axis at each corner.</summary>
	private static bool KeepsRuns(Curve curve) => curve is Curve.Linear or Curve.Step or Curve.StepBefore or Curve.StepAfter;

	private static PathPoint Add(ElkPoint point, PathPoint offset) => new(point.X + offset.X, point.Y + offset.Y);

	private static PathPoint Centre(Vertex node) =>
		new((node.HasOffset ? node.PosX : node.X) + (node.Width / 2), (node.HasOffset ? node.PosY : node.Y) + (node.Height / 2));

	/// <summary>
	/// <c>alignDegenerateNodeToAnchor</c>: a node whose side is too short for ELK to spread anchors on moves along that
	/// side until its centre is on the first edge's anchor.
	/// </summary>
	private static void AlignDegenerateNodeToAnchor(Vertex node, PathPoint anchor, Output output, HashSet<string> aligned)
	{
		var width = node.Width;
		var height = node.Height;
		var top = node.PosY;
		var bottom = top + height;
		const double Tolerance = 0.5;
		var alongWidth = Math.Abs(anchor.Y - top) <= Tolerance || Math.Abs(anchor.Y - bottom) <= Tolerance;
		if ((alongWidth ? width : height) >= 2 * PortsSurroundingMargin || !aligned.Add(node.Id))
		{
			return;
		}

		var delta = alongWidth ? anchor.X - (node.PosX + (width / 2)) : anchor.Y - (node.PosY + (height / 2));
		if (Math.Abs(delta) < 0.01)
		{
			return;
		}

		if (alongWidth)
		{
			node.PosX += delta;
			node.X = node.PosX + (width / 2);
		}
		else
		{
			node.PosY += delta;
			node.Y = node.PosY + (height / 2);
		}

		if (output.NodeById.TryGetValue(node.Id, out var layoutNode))
		{
			layoutNode.X = node.PosX + (width / 2);
			layoutNode.Y = node.PosY + (height / 2);
		}
	}

	/// <summary><c>markerPathOffset</c>: the larger of the marker's two offsets.</summary>
	private static double MarkerPathOffset(string? arrowType) =>
		Math.Max(MarkerOffsets.LineOffset(arrowType) ?? 0, MarkerOffsets.DashOffset(arrowType) ?? 0);

	// geometry.ts

	/// <summary><c>RectLike</c>: a box by its centre.</summary>
	internal readonly struct Bounds(double x, double y, double width, double height)
	{
		public double X { get; } = x;

		public double Y { get; } = y;

		public double Width { get; } = width;

		public double Height { get; } = height;
	}

	/// <summary><c>boundsFor</c>: the node's box, a group at least as wide as its title.</summary>
	private static Bounds BoundsFor(Vertex node)
	{
		var width = node.IsGroup ? Math.Max(node.Width, GroupTitleWidth(node.Node)) : node.Width;
		return new Bounds(node.PosX + (node.Width / 2), node.PosY + (node.Height / 2), width, node.Height);
	}

	/// <summary><c>onBorder</c>.</summary>
	internal static bool OnBorder(Bounds bounds, PathPoint p, double tolerance = 0.5)
	{
		var left = bounds.X - (bounds.Width / 2);
		var right = bounds.X + (bounds.Width / 2);
		var top = bounds.Y - (bounds.Height / 2);
		var bottom = bounds.Y + (bounds.Height / 2);
		var withinY = p.Y >= top - tolerance && p.Y <= bottom + tolerance;
		var withinX = p.X >= left - tolerance && p.X <= right + tolerance;
		return (Math.Abs(p.X - left) <= tolerance && withinY)
			|| (Math.Abs(p.X - right) <= tolerance && withinY)
			|| (Math.Abs(p.Y - top) <= tolerance && withinX)
			|| (Math.Abs(p.Y - bottom) <= tolerance && withinX);
	}

	/// <summary><c>intersection</c> of <c>geometry.ts</c>: where the segment from the inside point to the outside point leaves the box.</summary>
	internal static PathPoint Intersection(Bounds node, PathPoint outside, PathPoint inside)
	{
		var x = node.X;
		var y = node.Y;
		var w = node.Width / 2;
		var h = node.Height / 2;
		var q = Math.Abs(outside.Y - inside.Y);
		var r = Math.Abs(outside.X - inside.X);
		if (Math.Abs(y - outside.Y) * w > Math.Abs(x - outside.X) * h)
		{
			var qq = inside.Y < outside.Y ? outside.Y - h - y : y - h - outside.Y;
			var rr = r * qq / q;
			var resX = inside.X < outside.X ? inside.X + rr : inside.X - r + rr;
			var resY = inside.Y < outside.Y ? inside.Y + q - qq : inside.Y - q + qq;
			if (r == 0)
			{
				resX = outside.X;
			}

			if (q == 0)
			{
				resY = outside.Y;
			}

			return new PathPoint(resX, resY);
		}

		var side = inside.X < outside.X ? outside.X - w - x : x - w - outside.X;
		var dq = q * side / r;
		var sx = inside.X < outside.X ? inside.X + r - side : inside.X - r + side;
		var sy = inside.Y < outside.Y ? inside.Y + dq : inside.Y - dq;
		if (r == 0)
		{
			sx = outside.X;
		}

		if (q == 0)
		{
			sy = outside.Y;
		}

		return new PathPoint(sx, sy);
	}

	/// <summary><c>outsideNode</c>.</summary>
	internal static bool OutsideNode(Bounds node, PathPoint point) =>
		Math.Abs(point.X - node.X) >= node.Width / 2 || Math.Abs(point.Y - node.Y) >= node.Height / 2;

	/// <summary><c>ensureTrulyOutside</c>: a point on the border is pushed out along the ray from the centre.</summary>
	private static PathPoint EnsureTrulyOutside(Bounds bounds, PathPoint p)
	{
		var dx = Math.Abs(p.X - bounds.X);
		var dy = Math.Abs(p.Y - bounds.Y);
		if (Math.Abs(dx - (bounds.Width / 2)) < Epsilon || Math.Abs(dy - (bounds.Height / 2)) < Epsilon)
		{
			var dirX = p.X - bounds.X;
			var dirY = p.Y - bounds.Y;
			var length = Math.Sqrt((dirX * dirX) + (dirY * dirY));
			if (length > 0)
			{
				return new PathPoint(bounds.X + (dirX / length * (length + PushOut)), bounds.Y + (dirY / length * (length + PushOut)));
			}
		}

		return p;
	}

	/// <summary><c>makeInsidePoint</c>.</summary>
	private static PathPoint MakeInsidePoint(Bounds bounds, PathPoint outside, PathPoint center)
	{
		var vertical = Math.Abs(outside.X - bounds.X) < Epsilon;
		var horizontal = Math.Abs(outside.Y - bounds.Y) < Epsilon;
		return new PathPoint(
			vertical ? outside.X : outside.X < bounds.X ? bounds.X - (bounds.Width / 4) : bounds.X + (bounds.Width / 4),
			horizontal ? outside.Y : center.Y);
	}

	/// <summary>The node's <c>intersect</c>, which a group and a node without a shape lack.</summary>
	private static PathPoint? Intersect(Vertex node, PathPoint point)
	{
		if (node.IsGroup || node.Node.Geometry is not { } geometry)
		{
			return null;
		}

		var center = new ShapePoint(node.Node.X, node.Node.Y);
		var found = geometry.IntersectFrom(center, new ShapePoint(point.X, point.Y));

		// A shape's rule may answer with a place off the line from the centre to the point: mermaid's cylinder reads a
		// hit on its side as one on its rim when a rounding error leaves the hit just inside the side, and moves it by
		// the rim's height. A host's engine chose where the route ends, so the route then ends on the box, on that line.
		if (node.Placed && OffLine(center, point, found))
		{
			found = ShapeIntersect.RectPoint(center, geometry.Width, geometry.Height, new ShapePoint(point.X, point.Y));
		}

		return new PathPoint(found.X, found.Y);
	}

	// Whether `found` lies more than 1 from the line through `center` and `point`.
	private static bool OffLine(ShapePoint center, PathPoint point, ShapePoint found)
	{
		var dx = point.X - center.X;
		var dy = point.Y - center.Y;
		var length = Math.Sqrt((dx * dx) + (dy * dy));
		return length > 0 && Math.Abs((dx * (found.Y - center.Y)) - (dy * (found.X - center.X))) / length > 1;
	}

	/// <summary><c>tryNodeIntersect</c>: the shape's intersect, unless it lands on the wrong side or on the outside point.</summary>
	private static PathPoint? TryNodeIntersect(Vertex node, Bounds bounds, PathPoint outside)
	{
		if (Intersect(node, outside) is not { } result)
		{
			return null;
		}

		if ((outside.X < bounds.X && result.X > bounds.X) || (outside.X > bounds.X && result.X < bounds.X))
		{
			return null;
		}

		return JsMath.Hypot(outside.X - result.X, outside.Y - result.Y) <= Epsilon ? null : result;
	}

	/// <summary><c>computeNodeIntersection</c>.</summary>
	private static PathPoint ComputeNodeIntersection(Vertex node, Bounds bounds, PathPoint outside, PathPoint center)
	{
		var outside2 = EnsureTrulyOutside(bounds, outside);
		return TryNodeIntersect(node, bounds, outside2) ?? Intersection(bounds, outside2, MakeInsidePoint(bounds, outside2, center));
	}

	/// <summary><c>insideOutline</c>: the probe is no further from the centre than the outline on its ray.</summary>
	private static bool InsideOutline(Vertex node, PathPoint centre, PathPoint probe)
	{
		if (Intersect(node, probe) is not { } crossing)
		{
			return false;
		}

		var probeDistance = JsMath.Hypot(probe.X - centre.X, probe.Y - centre.Y);
		var outlineDistance = JsMath.Hypot(crossing.X - centre.X, crossing.Y - centre.Y);
		return probeDistance <= outlineDistance + 1e-9;
	}

	/// <summary>
	/// <c>outlineAttachPoint</c>: where the outline meets the ray into the node from the port along the edge's
	/// departure axis, found by bisection, or null for a diagonal departure or a node without a shape.
	/// </summary>
	private static PathPoint? OutlineAttachPoint(Vertex node, Bounds bounds, PathPoint port, PathPoint next)
	{
		if (node.IsGroup || node.Node.Geometry is null)
		{
			return null;
		}

		var dx = next.X - port.X;
		var dy = next.Y - port.Y;
		if ((dx == 0 && dy == 0) || (Math.Abs(dx) > DepartureAxisEpsilon && Math.Abs(dy) > DepartureAxisEpsilon))
		{
			return null;
		}

		var centre = new PathPoint(bounds.X, bounds.Y);
		var horizontal = Math.Abs(dx) > Math.Abs(dy);
		PathPoint Along(double t) => horizontal ? new PathPoint(t, port.Y) : new PathPoint(port.X, t);
		var inner = horizontal ? centre.X : centre.Y;
		var outer = horizontal ? port.X : port.Y;
		if (!InsideOutline(node, centre, Along(inner)))
		{
			return null;
		}

		if (InsideOutline(node, centre, Along(outer)))
		{
			return port;
		}

		for (var step = 0; step < OutlineRaySteps; step++)
		{
			var mid = (inner + outer) / 2;
			if (InsideOutline(node, centre, Along(mid)))
			{
				inner = mid;
			}
			else
			{
				outer = mid;
			}
		}

		return Along(inner);
	}

	/// <summary><c>replaceEndpoint</c>: the end becomes the value, or is dropped when it already is.</summary>
	private static void ReplaceEndpoint(List<PathPoint> points, bool start, PathPoint? value, double tolerance = 0.1)
	{
		if (value is not { } v || points.Count == 0)
		{
			return;
		}

		var index = start ? 0 : points.Count - 1;
		if (Math.Abs(points[index].X - v.X) < tolerance && Math.Abs(points[index].Y - v.Y) < tolerance)
		{
			points.RemoveAt(index);
		}
		else
		{
			points[index] = v;
		}
	}

	// render.ts: clipping

	/// <summary>
	/// <c>sanitizeElkEdgePoints</c>: the route clipped at both nodes' outlines. An end ELK put on a group's frame stays,
	/// an end inside a group's frame is clipped where the route leaves it, and a node's end goes through <c>cutter2</c>.
	/// </summary>
	private static List<PathPoint> SanitizeElkEdgePoints(List<PathPoint> points, Vertex startNode, Vertex endNode)
	{
		List<PathPoint> previous = [.. points];
		List<PathPoint> clipped;
		var startBounds = BoundsFor(startNode);
		var endBounds = BoundsFor(endNode);
		var (startCandidate, startCenter) = CandidateBorderPoint(previous, startNode, start: true);
		var (endCandidate, endCenter) = CandidateBorderPoint(previous, endNode, start: false);
		var skipStart = startNode.IsGroup && OnBorder(startBounds, startCandidate);
		var skipEnd = endNode.IsGroup && OnBorder(endBounds, endCandidate);
		if (skipStart && startCenter && previous.Count > 0)
		{
			previous.RemoveAt(0);
		}

		if (skipEnd && endCenter && previous.Count > 0)
		{
			previous.RemoveAt(previous.Count - 1);
		}

		if (startNode.IsGroup && !skipStart)
		{
			skipStart = ClipGroupEndpoint(previous, startBounds, start: true);
		}

		if (endNode.IsGroup && !skipEnd)
		{
			skipEnd = ClipGroupEndpoint(previous, endBounds, start: false);
		}

		if (skipStart || skipEnd)
		{
			if (!skipStart)
			{
				ApplyStartIntersectionIfNeeded(previous, startNode, startBounds);
			}

			if (!skipEnd)
			{
				ApplyEndIntersectionIfNeeded(previous, endNode, endBounds);
			}

			clipped = previous;
		}
		else
		{
			clipped = Cutter2(startNode, endNode, previous);
		}

		if (clipped.Count < 2 || clipped.Exists(p => !double.IsFinite(p.X) || !double.IsFinite(p.Y)))
		{
			var cleaned = new List<PathPoint>();
			foreach (var p in previous)
			{
				if (double.IsFinite(p.X) && double.IsFinite(p.Y))
				{
					cleaned.Add(p);
				}
			}

			clipped = cleaned.Count >= 2 ? cleaned : previous;
		}

		return DedupeConsecutivePoints(clipped);
	}

	/// <summary><c>dedupeConsecutivePoints</c>.</summary>
	private static List<PathPoint> DedupeConsecutivePoints(List<PathPoint> points)
	{
		var result = new List<PathPoint>(points.Count);
		for (var i = 0; i < points.Count; i++)
		{
			if (i == 0 || Math.Abs(points[i].X - points[i - 1].X) > 1e-6 || Math.Abs(points[i].Y - points[i - 1].Y) > 1e-6)
			{
				result.Add(points[i]);
			}
		}

		return result;
	}

	/// <summary><c>getCandidateBorderPoint</c>: the end, or the point after it when the end is the node's centre.</summary>
	private static (PathPoint Candidate, bool CenterApprox) CandidateBorderPoint(List<PathPoint> points, Vertex node, bool start)
	{
		if (points.Count == 0)
		{
			return (new PathPoint(node.X, node.Y), true);
		}

		var end = start ? points[0] : points[^1];
		var centerApprox = Math.Abs(end.X - node.X) < 1e-6 && Math.Abs(end.Y - node.Y) < 1e-6;
		var candidate = centerApprox && points.Count > 1 ? (start ? points[1] : points[^2]) : end;
		return (candidate, centerApprox);
	}

	/// <summary>
	/// <c>clipGroupEndpoint</c>: the points inside the group's frame at the end are replaced by where the route crosses
	/// the frame. False when the end is outside or the whole route is inside.
	/// </summary>
	private static bool ClipGroupEndpoint(List<PathPoint> points, Bounds bounds, bool start)
	{
		var step = start ? 1 : -1;
		var index = start ? 0 : points.Count - 1;
		var terminal = index;
		while (index >= 0 && index < points.Count && !OutsideNode(bounds, points[index]))
		{
			index += step;
		}

		if (index == terminal || index < 0 || index >= points.Count)
		{
			return false;
		}

		var outside = points[index];
		var inside = points[index - step];
		var dx = outside.X - inside.X;
		var dy = outside.Y - inside.Y;
		var tx = dx == 0 ? double.PositiveInfinity : (bounds.X + (Math.Sign(dx) * bounds.Width / 2) - inside.X) / dx;
		var ty = dy == 0 ? double.PositiveInfinity : (bounds.Y + (Math.Sign(dy) * bounds.Height / 2) - inside.Y) / dy;
		var t = Math.Min(tx, ty);
		var crossing = new PathPoint(inside.X + (t * dx), inside.Y + (t * dy));
		if (start)
		{
			points.RemoveRange(0, index);
			points.Insert(0, crossing);
		}
		else
		{
			points.RemoveRange(index + 1, points.Count - index - 1);
			points.Add(crossing);
		}

		return true;
	}

	/// <summary><c>applyStartIntersectionIfNeeded</c>.</summary>
	private static void ApplyStartIntersectionIfNeeded(List<PathPoint> points, Vertex node, Bounds bounds)
	{
		var index = points.FindIndex(point => OutsideNode(bounds, point));
		if (index != -1)
		{
			ReplaceEndpoint(points, start: true, ComputeNodeIntersection(node, bounds, points[index], points[0]));
		}
	}

	/// <summary><c>applyEndIntersectionIfNeeded</c>.</summary>
	private static void ApplyEndIntersectionIfNeeded(List<PathPoint> points, Vertex node, Bounds bounds)
	{
		var index = points.FindLastIndex(point => OutsideNode(bounds, point));
		if (index != -1)
		{
			ReplaceEndpoint(points, start: false, ComputeNodeIntersection(node, bounds, points[index], points[^1]));
		}
	}

	/// <summary><c>attachAlongDepartureAxis</c>.</summary>
	private static PathPoint? AttachAlongDepartureAxis(Vertex node, Bounds bounds, List<PathPoint> points, int portIndex, int step)
	{
		if (node.IsGroup || portIndex < 0 || portIndex >= points.Count || portIndex + step < 0 || portIndex + step >= points.Count)
		{
			return null;
		}

		return OutlineAttachPoint(node, bounds, points[portIndex], points[portIndex + step]);
	}

	/// <summary>
	/// <c>cutter2</c>: each end replaced by where the route meets the node's outline, along the edge's departure axis
	/// where it can, and a last point closer than 2 to the one before dropped.
	/// </summary>
	private static List<PathPoint> Cutter2(Vertex startNode, Vertex endNode, List<PathPoint> original)
	{
		var startBounds = BoundsFor(startNode);
		var endBounds = BoundsFor(endNode);
		if (original.Count == 0)
		{
			return [];
		}

		var points = new List<PathPoint>(original);
		var startCenter = points[0];
		var endCenter = points[^1];
		var firstOutside = points.FindIndex(point => OutsideNode(startBounds, point));
		if (firstOutside != -1)
		{
			var intersection = AttachAlongDepartureAxis(startNode, startBounds, points, firstOutside, 1)
				?? ComputeNodeIntersection(startNode, startBounds, points[firstOutside], startCenter);
			ReplaceEndpoint(points, start: true, intersection);
		}

		var outsideIndex = points.FindLastIndex(point => OutsideNode(endBounds, point));
		if (outsideIndex == -1 && points.Count > 1)
		{
			outsideIndex = points.Count - 2;
		}

		if (outsideIndex != -1)
		{
			var intersection = AttachAlongDepartureAxis(endNode, endBounds, points, outsideIndex, -1)
				?? ComputeNodeIntersection(endNode, endBounds, points[outsideIndex], endCenter);
			ReplaceEndpoint(points, start: false, intersection);
		}

		if (points.Count > 1)
		{
			var (last, before) = (points[^1], points[^2]);
			if (Math.Sqrt(JsMath.Pow(last.X - before.X, 2) + JsMath.Pow(last.Y - before.Y, 2)) < 2)
			{
				points.RemoveAt(points.Count - 1);
			}
		}

		return points;
	}

	/// <summary>
	/// <c>ensureStartMarkerSegmentLength</c>: a first segment too short for the start marker, whose far end is on the
	/// node's border, is removed.
	/// </summary>
	internal static List<PathPoint> EnsureStartMarkerSegmentLength(List<PathPoint> points, Bounds startBounds, double markerOffset)
	{
		if (markerOffset <= 0 || points.Count < 3)
		{
			return points;
		}

		var (start, exit) = (points[0], points[1]);
		var length = JsMath.Hypot(exit.X - start.X, exit.Y - start.Y);
		if (length >= Math.Max(MinEndMarkerSegmentLength, markerOffset * 2) || !OnBorder(startBounds, exit, 1))
		{
			return points;
		}

		var trimmed = new List<PathPoint>(points.Count - 1) { start };
		for (var i = 2; i < points.Count; i++)
		{
			trimmed.Add(points[i]);
		}

		return trimmed;
	}

	/// <summary><c>ensureEndMarkerSegmentLength</c>: the same at the end, for the end marker.</summary>
	internal static List<PathPoint> EnsureEndMarkerSegmentLength(List<PathPoint> points, Bounds endBounds, double markerOffset)
	{
		if (markerOffset <= 0 || points.Count < 3)
		{
			return points;
		}

		var (end, entry) = (points[^1], points[^2]);
		var length = JsMath.Hypot(end.X - entry.X, end.Y - entry.Y);
		if (length >= Math.Max(MinEndMarkerSegmentLength, markerOffset * 2) || !OnBorder(endBounds, entry, 1))
		{
			return points;
		}

		var trimmed = new List<PathPoint>(points.Count - 1);
		for (var i = 0; i < points.Count - 2; i++)
		{
			trimmed.Add(points[i]);
		}

		trimmed.Add(end);
		return trimmed;
	}

	// render.ts: straightening

	/// <summary><c>StraightenedRun</c>: a run of a route before and after it moved.</summary>
	internal readonly struct StraightenedRun(PathPoint oldA, PathPoint oldB, PathPoint newA, PathPoint newB)
	{
		public PathPoint OldA { get; } = oldA;

		public PathPoint OldB { get; } = oldB;

		public PathPoint NewA { get; } = newA;

		public PathPoint NewB { get; } = newB;
	}

	/// <summary><c>axisOf</c>: <c>h</c>, <c>v</c>, or <c>\0</c> for a diagonal segment.</summary>
	private static char AxisOf(PathPoint a, PathPoint b)
	{
		var dx = Math.Abs(b.X - a.X);
		var dy = Math.Abs(b.Y - a.Y);
		return dx > JogEpsilon && dy <= JogEpsilon ? 'h' : dy > JogEpsilon && dx <= JogEpsilon ? 'v' : '\0';
	}

	/// <summary><c>straightenTerminalJogsWithRuns</c>: the step at the front, then the one at the back.</summary>
	internal static (List<PathPoint> Points, List<StraightenedRun> Runs) StraightenTerminalJogs(List<PathPoint> points)
	{
		var runs = new List<StraightenedRun>();
		var current = points;
		if (StraightenFront(current) is { } front)
		{
			current = front.Points;
			runs.Add(front.Run);
		}

		var reversed = new List<PathPoint>(current);
		reversed.Reverse();
		if (StraightenFront(reversed) is { } back)
		{
			back.Points.Reverse();
			current = back.Points;
			runs.Add(back.Run);
		}

		return (current, runs);
	}

	/// <summary>
	/// <c>straightenFront</c>: a step of up to 16 within 30 of the node at the front of the route is removed by moving
	/// the run after it onto the port's row, unless the run reaches the far end.
	/// </summary>
	private static (List<PathPoint> Points, StraightenedRun Run)? StraightenFront(List<PathPoint> points)
	{
		if (points.Count < 5)
		{
			return null;
		}

		var (p0, p1, p2, p3) = (points[0], points[1], points[2], points[3]);
		var axis = AxisOf(p0, p1);
		if (axis == '\0' || AxisOf(p2, p3) != axis || AxisOf(p1, p2) != (axis == 'h' ? 'v' : 'h'))
		{
			return null;
		}

		if (JsMath.Hypot(p1.X - p0.X, p1.Y - p0.Y) > TerminalRunMax)
		{
			return null;
		}

		var jog = axis == 'h' ? Math.Abs(p2.Y - p1.Y) : Math.Abs(p2.X - p1.X);
		if (jog < JogEpsilon || jog > TerminalJogMax)
		{
			return null;
		}

		var forward = axis == 'h' ? JsSign(p1.X - p0.X) == JsSign(p3.X - p2.X) : JsSign(p1.Y - p0.Y) == JsSign(p3.Y - p2.Y);
		if (!forward)
		{
			return null;
		}

		var last = 3;
		while (last + 1 < points.Count && AxisOf(points[last], points[last + 1]) == axis)
		{
			last++;
		}

		if (last == points.Count - 1)
		{
			return null;
		}

		var moved = new List<PathPoint>(points);
		for (var i = 2; i <= last; i++)
		{
			moved[i] = axis == 'h' ? new PathPoint(points[i].X, p0.Y) : new PathPoint(p0.X, points[i].Y);
		}

		var run = new StraightenedRun(points[2], points[last], moved[2], moved[last]);
		moved.RemoveRange(1, 2);
		return (moved, run);
	}

	/// <summary><c>Math.sign</c>, which keeps NaN and the sign of zero apart from other values.</summary>
	private static double JsSign(double value) => double.IsNaN(value) ? double.NaN : value > 0 ? 1 : value < 0 ? -1 : 0;

	/// <summary><c>segmentsCrossStrict</c>.</summary>
	private static bool SegmentsCrossStrict(PathPoint a1, PathPoint a2, PathPoint b1, PathPoint b2)
	{
		static double Side(PathPoint o, PathPoint p, PathPoint q) => ((p.X - o.X) * (q.Y - o.Y)) - ((p.Y - o.Y) * (q.X - o.X));
		var d1 = Side(b1, b2, a1);
		var d2 = Side(b1, b2, a2);
		var d3 = Side(a1, a2, b1);
		var d4 = Side(a1, a2, b2);
		return ((d1 > 0 && d2 < 0) || (d1 < 0 && d2 > 0)) && ((d3 > 0 && d4 < 0) || (d3 < 0 && d4 > 0));
	}

	/// <summary><c>crossingCount</c>.</summary>
	private static int CrossingCount(List<PathPoint> a, List<PathPoint> b)
	{
		var count = 0;
		for (var i = 0; i < a.Count - 1; i++)
		{
			for (var j = 0; j < b.Count - 1; j++)
			{
				if (SegmentsCrossStrict(a[i], a[i + 1], b[j], b[j + 1]))
				{
					count++;
				}
			}
		}

		return count;
	}

	private static double ParamOnSegment(PathPoint p, PathPoint a, PathPoint b)
	{
		var abx = b.X - a.X;
		var aby = b.Y - a.Y;
		var lengthSquared = (abx * abx) + (aby * aby);
		return lengthSquared == 0 ? 0 : Math.Max(0, Math.Min(1, (((p.X - a.X) * abx) + ((p.Y - a.Y) * aby)) / lengthSquared));
	}

	private static PathPoint PointAtParam(PathPoint a, PathPoint b, double t) => new(a.X + (t * (b.X - a.X)), a.Y + (t * (b.Y - a.Y)));

	/// <summary>
	/// <c>projectLabelOntoStraightenedRun</c>: the label's point on the nearest moved run, read off the run's new place.
	/// </summary>
	internal static PathPoint? ProjectLabelOntoStraightenedRun(PathPoint label, IReadOnlyList<StraightenedRun> runs)
	{
		PathPoint? best = null;
		var bestDistance = 0.0;
		foreach (var run in runs)
		{
			var t = ParamOnSegment(label, run.OldA, run.OldB);
			var old = PointAtParam(run.OldA, run.OldB, t);
			var dx = old.X - label.X;
			var dy = old.Y - label.Y;
			var distance = (dx * dx) + (dy * dy);
			if (best is null || distance < bestDistance)
			{
				bestDistance = distance;
				best = PointAtParam(run.NewA, run.NewB, t);
			}
		}

		return best;
	}

	/// <summary><c>Box</c>: corners.</summary>
	private readonly struct Box(double x1, double y1, double x2, double y2)
	{
		public double X1 { get; } = x1;

		public double Y1 { get; } = y1;

		public double X2 { get; } = x2;

		public double Y2 { get; } = y2;
	}

	/// <summary>A side of a frame, from <c>A</c> to <c>B</c>.</summary>
	private readonly struct FrameSegment(PathPoint a, PathPoint b)
	{
		public PathPoint A { get; } = a;

		public PathPoint B { get; } = b;
	}

	/// <summary>The ports of a terminal label's edge.</summary>
	private readonly struct TerminalLabelPort(FlowEdge edge, PathPoint start, PathPoint end)
	{
		public FlowEdge Edge { get; } = edge;

		public PathPoint Start { get; } = start;

		public PathPoint End { get; } = end;
	}

	/// <summary><c>segmentHitsBox</c>, by Liang and Barsky's clipping.</summary>
	private static bool SegmentHitsBox(PathPoint a, PathPoint b, Box box)
	{
		var t0 = 0.0;
		var t1 = 1.0;
		var dx = b.X - a.X;
		var dy = b.Y - a.Y;
		ReadOnlySpan<(double P, double Q)> sides = [(-dx, a.X - box.X1), (dx, box.X2 - a.X), (-dy, a.Y - box.Y1), (dy, box.Y2 - a.Y)];
		foreach (var side in sides)
		{
			var p = side.P;
			var q = side.Q;
			if (p == 0)
			{
				if (q < 0)
				{
					return false;
				}
			}
			else if (p < 0)
			{
				t0 = JsMax(t0, q / p);
			}
			else
			{
				t1 = JsMin(t1, q / p);
			}
		}

		return t0 < t1;
	}

	private static double JsMax(double a, double b) => double.IsNaN(a) || double.IsNaN(b) ? double.NaN : Math.Max(a, b);

	private static double JsMin(double a, double b) => double.IsNaN(a) || double.IsNaN(b) ? double.NaN : Math.Min(a, b);

	private static Box LabelBox(PathPoint centre, double width, double height) =>
		new(centre.X - (width / 2), centre.Y - (height / 2), centre.X + (width / 2), centre.Y + (height / 2));

	/// <summary>
	/// <c>straightenEdgeTerminals</c>: each edge's terminal steps straightened, unless that adds a crossing with another
	/// edge or a label over an edge. Returns the moved runs of each edge that changed.
	/// </summary>
	internal static List<(FlowEdge Edge, List<StraightenedRun> Runs)> StraightenEdgeTerminals(IReadOnlyList<FlowEdge> edges)
	{
		var routes = new List<List<PathPoint>>(edges.Count);
		var centres = new List<PathPoint?>(edges.Count);
		var labels = new List<Box?>(edges.Count);
		foreach (var edge in edges)
		{
			routes.Add(edge.Points ?? []);
			var centre = !edge.HasPosition || edge.Label.Length == 0 || !Truthy(edge.Width) || !Truthy(edge.Height)
				? (PathPoint?)null
				: new PathPoint(edge.X, edge.Y);
			centres.Add(centre);
			labels.Add(centre is { } c ? LabelBox(c, edge.Width, edge.Height) : null);
		}

		static bool Covers(List<PathPoint> route, Box? box)
		{
			if (box is not { } b)
			{
				return false;
			}

			for (var i = 0; i < route.Count - 1; i++)
			{
				if (SegmentHitsBox(route[i], route[i + 1], b))
				{
					return true;
				}
			}

			return false;
		}

		var changed = new List<(FlowEdge, List<StraightenedRun>)>();
		for (var index = 0; index < edges.Count; index++)
		{
			var original = routes[index];
			if (original.Count < 5)
			{
				continue;
			}

			var (candidate, runs) = StraightenTerminalJogs(original);
			if (ReferenceEquals(candidate, original))
			{
				continue;
			}

			var label = labels[index];
			var candidateLabel = label;
			var candidateCentre = centres[index];
			if (centres[index] is { } centre && ProjectLabelOntoStraightenedRun(centre, runs) is { } moved)
			{
				candidateLabel = LabelBox(moved, edges[index].Width, edges[index].Height);
				candidateCentre = moved;
			}

			var (before, after, coveredBefore, coveredAfter) = (0, 0, 0, 0);
			for (var other = 0; other < routes.Count; other++)
			{
				var route = routes[other];
				if (other == index || route.Count < 2)
				{
					continue;
				}

				before += CrossingCount(original, route);
				after += CrossingCount(candidate, route);
				coveredBefore += (Covers(route, label) ? 1 : 0) + (Covers(original, labels[other]) ? 1 : 0);
				coveredAfter += (Covers(route, candidateLabel) ? 1 : 0) + (Covers(candidate, labels[other]) ? 1 : 0);
			}

			if (after > before || coveredAfter > coveredBefore)
			{
				continue;
			}

			edges[index].Points = candidate;
			routes[index] = candidate;
			labels[index] = candidateLabel;
			centres[index] = candidateCentre;
			changed.Add((edges[index], runs));
		}

		return changed;
	}

	// render.ts: labels

	/// <summary>
	/// <c>separateOppositeEdgeLabels</c>: the labels of the two edges between one pair of nodes, at about one height,
	/// are pushed apart until 4 lies between them.
	/// </summary>
	internal static void SeparateOppositeEdgeLabels(IReadOnlyList<FlowEdge> edges)
	{
		var byPair = new OrderedDictionary<string, List<FlowEdge>>(StringComparer.Ordinal);
		foreach (var edge in edges)
		{
			if (!edge.HasPosition || edge.Label.Length == 0 || !Truthy(edge.Width))
			{
				continue;
			}

			var ends = string.CompareOrdinal(edge.Start, edge.End) <= 0 ? (edge.Start, edge.End) : (edge.End, edge.Start);
			var key = ends.Item1 + "\0" + ends.Item2;
			if (!byPair.TryGetValue(key, out var bucket))
			{
				byPair[key] = bucket = [];
			}

			bucket.Add(edge);
		}

		foreach (var bucket in byPair.Values)
		{
			if (bucket.Count != 2)
			{
				continue;
			}

			var (a, b) = (bucket[0], bucket[1]);
			if (Math.Abs(a.Y - b.Y) > Math.Max(a.Height, b.Height))
			{
				continue;
			}

			var required = (a.Width / 2) + (b.Width / 2) + OppositeLabelMinGap;
			var current = b.X - a.X;
			var deficit = required - Math.Abs(current);
			if (!(deficit > 0))
			{
				continue;
			}

			var sign = JsSign(current) is var s && s != 0 && !double.IsNaN(s) ? s : 1;
			a.X -= sign * deficit / 2;
			b.X += sign * deficit / 2;
		}
	}

	/// <summary>A placed terminal label: its edge, key, centre and size, and the end segment it sits by.</summary>
	private readonly struct PlacedLabel(FlowEdge edge, string key, PathPoint center, double width, double height, bool atStart, int segment,
		PathPoint from, PathPoint to, double length)
	{
		public FlowEdge Edge { get; } = edge;

		public string Key { get; } = key;

		public PathPoint Center { get; } = center;

		public double Width { get; } = width;

		public double Height { get; } = height;

		public bool AtStart { get; } = atStart;

		public int Segment { get; } = segment;

		public PathPoint From { get; } = from;

		public PathPoint To { get; } = to;

		public double Length { get; } = length;
	}

	/// <summary><c>placedTerminalLabels</c>.</summary>
	private static List<PlacedLabel> PlacedTerminalLabels(IReadOnlyList<FlowEdge> edges)
	{
		var placed = new List<PlacedLabel>();
		foreach (var edge in edges)
		{
			var points = edge.Points;
			if (points is null || points.Count < 2 || edge.TerminalLabelCenters is not { } centers)
			{
				continue;
			}

			foreach (var (key, center) in centers)
			{
				if (TerminalSize(edge, key) is not { } size)
				{
					continue;
				}

				var atStart = key.StartsWith("start", StringComparison.Ordinal);
				var segment = atStart ? 0 : points.Count - 2;
				var (from, to) = (points[segment], points[segment + 1]);
				var length = JsMath.Hypot(to.X - from.X, to.Y - from.Y);
				if (length == 0)
				{
					continue;
				}

				placed.Add(new PlacedLabel(edge, key, center, size.Width, size.Height, atStart, segment, from, to, length));
			}
		}

		return placed;
	}

	private static (double Width, double Height)? TerminalSize(FlowEdge edge, string key)
	{
		foreach (var label in edge.TerminalLabelSizes)
		{
			if (label.Key == key)
			{
				return (label.Width, label.Height);
			}
		}

		return null;
	}

	/// <summary><c>terminalLabelObstacles</c>: what a terminal label must not touch.</summary>
	private sealed class Obstacles
	{
		private readonly IReadOnlyList<FlowEdge> _edges;
		private readonly List<Box> _nodeBoxes = [];
		private readonly List<FrameSegment> _frameSegments = [];
		private readonly List<Box> _centreLabelBoxes = [];

		public Obstacles(IReadOnlyList<FlowEdge> edges, IReadOnlyList<FlowNode> nodes)
		{
			_edges = edges;
			foreach (var node in nodes)
			{
				var box = LabelBox(new PathPoint(node.X, node.Y), node.Width, node.Height);
				if (!node.IsGroup)
				{
					_nodeBoxes.Add(box);
					continue;
				}

				var (topLeft, topRight) = (new PathPoint(box.X1, box.Y1), new PathPoint(box.X2, box.Y1));
				var (bottomRight, bottomLeft) = (new PathPoint(box.X2, box.Y2), new PathPoint(box.X1, box.Y2));
				_frameSegments.Add(new FrameSegment(topLeft, topRight));
				_frameSegments.Add(new FrameSegment(topRight, bottomRight));
				_frameSegments.Add(new FrameSegment(bottomRight, bottomLeft));
				_frameSegments.Add(new FrameSegment(bottomLeft, topLeft));
			}

			foreach (var edge in edges)
			{
				if (edge.Label.Length > 0 && Truthy(edge.Width) && Truthy(edge.Height) && edge.HasPosition)
				{
					_centreLabelBoxes.Add(LabelBox(new PathPoint(edge.X, edge.Y), edge.Width, edge.Height));
				}
			}
		}

		private static bool Overlap(Box a, Box b) => a.X1 < b.X2 && b.X1 < a.X2 && a.Y1 < b.Y2 && b.Y1 < a.Y2;

		public bool HitsFrame(Box box, double clearance = 0)
		{
			var padded = new Box(box.X1 - clearance, box.Y1 - clearance, box.X2 + clearance, box.Y2 + clearance);
			return _frameSegments.Exists(segment => SegmentHitsBox(segment.A, segment.B, padded));
		}

		public bool Blocked(Box box, FlowEdge edge, string key, int segment, double clearance = 0)
		{
			if (_nodeBoxes.Exists(node => Overlap(box, node)) || _centreLabelBoxes.Exists(label => Overlap(box, label)) || HitsFrame(box, clearance))
			{
				return true;
			}

			foreach (var other in _edges)
			{
				var points = other.Points ?? [];
				for (var i = 0; i < points.Count - 1; i++)
				{
					if (!(ReferenceEquals(other, edge) && i == segment) && SegmentHitsBox(points[i], points[i + 1], box))
					{
						return true;
					}
				}
			}

			foreach (var other in _edges)
			{
				foreach (var (otherKey, otherCenter) in other.TerminalLabelCenters ?? [])
				{
					if (!(ReferenceEquals(other, edge) && otherKey == key) && TerminalSize(other, otherKey) is { } size
						&& Overlap(box, LabelBox(otherCenter, size.Width, size.Height)))
					{
						return true;
					}
				}
			}

			return false;
		}
	}

	/// <summary>
	/// <c>slideTerminalLabelsOffFrames</c>: a terminal label across a group's frame slides along its end segment, by the
	/// shortest distance, until it clears every frame by 2 and touches nothing.
	/// </summary>
	internal static void SlideTerminalLabelsOffFrames(IReadOnlyList<FlowEdge> edges, IReadOnlyList<FlowNode> nodes)
	{
		var obstacles = new Obstacles(edges, nodes);
		foreach (var label in PlacedTerminalLabels(edges))
		{
			var width = label.Width;
			var height = label.Height;
			if (!obstacles.HitsFrame(LabelBox(label.Center, width, height)))
			{
				continue;
			}

			var (far, end) = label.AtStart ? (label.To, label.From) : (label.From, label.To);
			var dirX = (end.X - far.X) / label.Length;
			var dirY = (end.Y - far.Y) / label.Length;
			var halfExtent = ((Math.Abs(dirX) * width) + (Math.Abs(dirY) * height)) / 2;
			double Along(PathPoint c) => ((c.X - end.X) * dirX) + ((c.Y - end.Y) * dirY);
			bool OnSegment(PathPoint c) => Along(c) + halfExtent <= 0 && Along(c) - halfExtent >= -label.Length;
			for (var step = 1; step <= label.Length; step++)
			{
				PathPoint? found = null;
				foreach (var shift in (int[])[step, -step])
				{
					var moved = new PathPoint(label.Center.X + (shift * dirX), label.Center.Y + (shift * dirY));
					if (OnSegment(moved) && !obstacles.Blocked(LabelBox(moved, width, height), label.Edge, label.Key, label.Segment, TerminalLabelFrameClearance))
					{
						found = moved;
						break;
					}
				}

				if (found is { } spot)
				{
					label.Edge.TerminalLabelCenters![label.Key] = spot;
					break;
				}
			}
		}
	}

	/// <summary>
	/// <c>putTerminalLabelsOnTheirSide</c>: a <c>…Right</c> label left of the direction of travel, or a <c>…Left</c> one
	/// right of it, is mirrored across its end segment onto free space.
	/// </summary>
	internal static void PutTerminalLabelsOnTheirSide(IReadOnlyList<FlowEdge> edges, IReadOnlyList<FlowNode> nodes)
	{
		var obstacles = new Obstacles(edges, nodes);
		foreach (var label in PlacedTerminalLabels(edges))
		{
			var normalX = -(label.To.Y - label.From.Y) / label.Length;
			var normalY = (label.To.X - label.From.X) / label.Length;
			var offset = ((label.Center.X - label.From.X) * normalX) + ((label.Center.Y - label.From.Y) * normalY);
			if (offset == 0 || offset > 0 == label.Key.EndsWith("Right", StringComparison.Ordinal))
			{
				continue;
			}

			var mirrored = new PathPoint(label.Center.X - (2 * offset * normalX), label.Center.Y - (2 * offset * normalY));
			if (!obstacles.Blocked(LabelBox(mirrored, label.Width, label.Height), label.Edge, label.Key, label.Segment))
			{
				label.Edge.TerminalLabelCenters![label.Key] = mirrored;
			}
		}
	}

	/// <summary><c>followMovedEndpoints</c>: each terminal label moves with its end of the route since ELK placed it.</summary>
	internal static void FollowMovedEndpoints(FlowEdge edge, PathPoint start, PathPoint end)
	{
		if (edge.Points is not { Count: > 0 } points || edge.TerminalLabelCenters is not { } centers)
		{
			return;
		}

		var movedStart = new PathPoint(points[0].X - start.X, points[0].Y - start.Y);
		var movedEnd = new PathPoint(points[^1].X - end.X, points[^1].Y - end.Y);
		foreach (var key in new List<string>(centers.Keys))
		{
			var delta = key.StartsWith("start", StringComparison.Ordinal) ? movedStart : movedEnd;
			var center = centers[key];
			centers[key] = new PathPoint(center.X + delta.X, center.Y + delta.Y);
		}
	}

	// lineHops.ts

	/// <summary>
	/// <c>applyElkLineJumps</c>: unless <c>elk.lineHops</c> is false, the paths of the edges that cross get hops of radius
	/// 6, arcs, or gaps when it is <c>gap</c>.
	/// </summary>
	private static void ApplyLineJumps(IReadOnlyList<FlowEdge> edges, FlowchartDrawing drawing, MermaidValue? lineHops)
	{
		if (lineHops is { Kind: MermaidValueKind.Boolean, Boolean: false })
		{
			return;
		}

		var gap = lineHops is { Kind: MermaidValueKind.String, String: "gap" };
		var drawn = new Dictionary<string, FlowchartEdgeDrawing>(StringComparer.Ordinal);
		foreach (var edge in drawing.Edges)
		{
			drawn.TryAdd(edge.Id, edge);
		}

		// The points come from the first path of each id, as data-points does.
		var firstPoints = new Dictionary<string, List<PathPoint>>(StringComparer.Ordinal);
		foreach (var edge in edges)
		{
			if (edge.Points is { Count: >= 2 } points)
			{
				firstPoints.TryAdd(edge.Id, points);
			}
		}

		var geometries = new List<LineJumps.Edge>();
		foreach (var edge in edges)
		{
			if (edge.Points is { Count: >= 2 } && drawn.ContainsKey(edge.Id))
			{
				geometries.Add(new LineJumps.Edge(edge.Id, firstPoints[edge.Id], edge.Curve, edge.ArrowTypeStart, edge.ArrowTypeEnd));
			}
		}

		foreach (var (id, data) in LineJumps.Apply(geometries, JumpRadius, gap))
		{
			var path = drawn[id];
			path.PathData = data;
			path.PathBounds = data.Length > 0 ? PathBounds.Measure(data) : ShapeBounds.None;
		}
	}
}
