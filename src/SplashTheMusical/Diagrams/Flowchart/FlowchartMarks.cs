using SplashTheMusical.Layout.Paths;
using SplashTheMusical.Rendering;
using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Diagrams.Flowchart;

/// <summary>
/// Where a numbered mark stands on a node, a row of a node, a group and an edge of a <see cref="FlowchartDrawing"/>, and
/// what it keeps off, for the types that are drawn from one.
/// </summary>
internal static class FlowchartMarks
{
	// How far an arrowhead or another sign at the end of an edge reaches.
	private const double SignReach = 12;

	// How far apart the points along an outline are, the most of them, and those of a circle.
	private const double OutlineStep = 4;
	private const int MostOutlinePoints = 400;
	private const int CirclePoints = 72;

	/// <summary>The place of a mark at the node, or <c>null</c> when the drawing has none with the id.</summary>
	public static MarkPlace? OfNode(FlowchartDrawing drawing, string id) => Node(drawing, id, 0, 0) is var (_, box) ? MarkPlace.Around(box) : null;

	/// <summary>
	/// The place of a mark at the node, which stands on the node's outline where that is no box, as a circle's is not. It
	/// is <c>null</c> when the drawing has no node with the id.
	/// </summary>
	public static MarkPlace? OnOutline(FlowchartDrawing drawing, string id)
	{
		if (Node(drawing, id, 0, 0) is not var (node, box))
		{
			return null;
		}

		// The box is the node's in the drawing, and the outline is drawn from the node's own middle.
		var geometry = node.Geometry!;
		return Outline(geometry.Elements, box.MinX - geometry.Bounds.MinX, box.MinY - geometry.Bounds.MinY) is { } outline
			? MarkPlace.OnOutline(box, outline)
			: MarkPlace.Around(box);
	}

	/// <summary>
	/// The place of a mark at a row of the node, half over its right edge or its left one, or beside the node where a text
	/// comes close to the edge.
	/// </summary>
	/// <param name="group">The index of the row's group in <see cref="FlowchartNodeDrawing.LabelGroups"/>.</param>
	/// <param name="row">The index of the row in the group.</param>
	public static MarkPlace? OfRow(FlowchartDrawing drawing, string id, int group, int row)
	{
		if (Node(drawing, id, 0, 0) is not var (node, box) || node.LabelGroups is not { } groups || group >= groups.Count || row >= groups[group].Labels.Count)
		{
			return null;
		}

		// The box is the node's in the drawing, and the rows are placed from the node's own middle.
		var (label, y) = groups[group].Labels[row];
		var top = box.MinY - node.Geometry!.Bounds.MinY + groups[group].Y + y + label.Y;
		var middle = top + (label.Height / 2);
		const double Outside = (NumberedMark.Height / 2) + 2;
		return new MarkPlace(
			box,
			[
				new MarkSpot(box.MaxX, middle, MarkAlign.First),
				new MarkSpot(box.MinX, middle, MarkAlign.Last),
				new MarkSpot(box.MaxX + Outside, middle, MarkAlign.First),
				new MarkSpot(box.MinX - Outside, middle, MarkAlign.Last),
			]);
	}

	/// <summary>How many rows the group of the node has.</summary>
	public static int RowsOf(FlowchartDrawing drawing, string id, int group) =>
		Node(drawing, id, 0, 0) is var (node, _) && node.LabelGroups is { } groups && group < groups.Count ? groups[group].Labels.Count : 0;

	/// <summary>The place of a mark at the frame of the group, or <c>null</c>.</summary>
	public static MarkPlace? OfGroup(FlowchartDrawing drawing, string id) => Group(drawing, id, 0, 0) is { } box ? MarkPlace.AroundArea(box) : null;

	/// <summary>The place of a mark beside the label of the edge, or on the middle of its line, or <c>null</c>.</summary>
	public static MarkPlace? OfEdge(FlowchartDrawing drawing, string id) => Edge(drawing, id, 0, 0);

	/// <summary>Adds the texts, the nodes and the ends of the edges of the drawing.</summary>
	public static void Surround(FlowchartDrawing drawing, MarkSurroundings around) => Surround(drawing, around, 0, 0);

	/// <summary>Adds the lines of the edges that <see cref="Surround(FlowchartDrawing, MarkSurroundings)"/> leaves out, for marks that stand where edges start.</summary>
	public static void SurroundLines(FlowchartDrawing drawing, MarkSurroundings around)
	{
		foreach (var edge in drawing.Edges)
		{
			if (edge.Invisible || PathSampler.Read(edge.PathData) is not { } line || line.PointAtLength(0) is not { } start)
			{
				continue;
			}

			var from = start;
			var pieces = Math.Clamp((int)Math.Ceiling(line.TotalLength / OutlineStep), 1, MostOutlinePoints);
			for (var i = 1; i <= pieces; i++)
			{
				if (line.PointAtLength(line.TotalLength * i / pieces) is { } to)
				{
					around.AddLine(from.X, from.Y, to.X, to.Y);
					from = to;
				}
			}
		}
	}

	/// <summary>Points along the first circle, polygon or path of the shape, moved by the offset, or <c>null</c> for another shape.</summary>
	private static List<ShapePoint>? Outline(IReadOnlyList<ShapeElement> elements, double dx, double dy)
	{
		if (elements.Count == 0)
		{
			return null;
		}

		var element = elements[0];
		var (x, y) = element.Translate is { } translate ? (dx + translate.X, dy + translate.Y) : (dx, dy);
		var points = new List<ShapePoint>();
		switch (element.Kind)
		{
			case ShapeElementKind.Circle:
				foreach (var point in ShapePaths.CirclePoints(0, 0, element.Rx, CirclePoints, 0, 360, negate: false))
				{
					points.Add(new ShapePoint(x + element.X + point.X, y + element.Y + point.Y));
				}

				return points;
			case ShapeElementKind.Polygon when element.Points is { Count: > 2 } corners:
				for (var i = 0; i < corners.Count; i++)
				{
					var (from, to) = (corners[i], corners[(i + 1) % corners.Count]);
					var length = Math.Sqrt(((to.X - from.X) * (to.X - from.X)) + ((to.Y - from.Y) * (to.Y - from.Y)));
					var steps = Math.Clamp((int)Math.Ceiling(length / OutlineStep), 1, MostOutlinePoints);
					for (var j = 0; j < steps; j++)
					{
						points.Add(new ShapePoint(x + from.X + ((to.X - from.X) * j / steps), y + from.Y + ((to.Y - from.Y) * j / steps)));
					}
				}

				return points;
			case ShapeElementKind.Path when element.PathData is { } data && PathSampler.Read(data) is { } line && line.TotalLength > 0:
				var count = Math.Clamp((int)Math.Ceiling(line.TotalLength / OutlineStep), 1, MostOutlinePoints);
				for (var i = 0; i < count; i++)
				{
					if (line.PointAtLength(line.TotalLength * i / count) is { } point)
					{
						points.Add(new ShapePoint(x + point.X, y + point.Y));
					}
				}

				return points;
			default:
				return null;
		}
	}

	private static (FlowchartNodeDrawing Node, ShapeBounds Box)? Node(FlowchartDrawing drawing, string id, double dx, double dy)
	{
		foreach (var node in drawing.Nodes)
		{
			if (node.Subgraph is { } subgraph)
			{
				if (Node(subgraph, id, dx + node.X, dy + node.Y) is { } found)
				{
					return found;
				}
			}
			else if (!node.IsDummy && node.Geometry is { } geometry && node.Id == id)
			{
				return (node, geometry.Bounds.Offset(new ShapePoint(node.X + dx, node.Y + dy)));
			}
		}

		return null;
	}

	private static ShapeBounds? Group(FlowchartDrawing drawing, string id, double dx, double dy)
	{
		foreach (var cluster in drawing.Clusters)
		{
			if (cluster.Id == id)
			{
				return new ShapeBounds(cluster.X + dx, cluster.Y + dy, cluster.X + cluster.Width + dx, cluster.Y + cluster.Height + dy);
			}
		}

		foreach (var node in drawing.Nodes)
		{
			if (node.Subgraph is { } subgraph && Group(subgraph, id, dx + node.X, dy + node.Y) is { } found)
			{
				return found;
			}

			// A group without members is drawn as a node.
			if (node is { IsGroup: true, Geometry: { } geometry } && node.Id == id)
			{
				return geometry.Bounds.Offset(new ShapePoint(node.X + dx, node.Y + dy));
			}
		}

		return null;
	}

	private static MarkPlace? Edge(FlowchartDrawing drawing, string id, double dx, double dy)
	{
		foreach (var edge in drawing.Edges)
		{
			if (edge.Id != id || edge.Invisible)
			{
				continue;
			}

			if (edge.Label is { HasText: true } label)
			{
				return MarkPlace.Beside(Centred(label, edge.LabelX + dx, edge.LabelY + dy));
			}

			if (PathSampler.Read(edge.PathData) is { } line && line.PointAtLength(line.TotalLength / 2) is { } middle)
			{
				return MarkPlace.On(middle.X + dx, middle.Y + dy);
			}
		}

		foreach (var node in drawing.Nodes)
		{
			if (node.Subgraph is { } subgraph && Edge(subgraph, id, dx + node.X, dy + node.Y) is { } found)
			{
				return found;
			}
		}

		return null;
	}

	private static void Surround(FlowchartDrawing drawing, MarkSurroundings around, double dx, double dy)
	{
		foreach (var cluster in drawing.Clusters)
		{
			if (!cluster.Label.HasText)
			{
				continue;
			}

			var (width, height) = (cluster.Label.Width, cluster.Label.Height);
			var (x, y) = (cluster.LabelX + dx, cluster.LabelY + dy);
			around.Texts.Add(cluster.LabelTurned
				? new ShapeBounds(x + ((width - height) / 2), y + ((height - width) / 2), x + ((width + height) / 2), y + ((height + width) / 2))
				: new ShapeBounds(x, y, x + width, y + height));
		}

		foreach (var edge in drawing.Edges)
		{
			if (edge.Invisible)
			{
				continue;
			}

			if (edge.Label is { HasText: true } label)
			{
				around.Texts.Add(Centred(label, edge.LabelX + dx, edge.LabelY + dy));
			}

			foreach (var terminal in edge.Terminals)
			{
				if (terminal.Label.HasText)
				{
					around.Texts.Add(Centred(terminal.Label, terminal.X + dx, terminal.Y + dy));
				}
			}

			if (edge.Badge is { } badge)
			{
				const double R = FlowchartStepBadges.Radius;
				around.Texts.Add(new ShapeBounds(badge.X + dx - R, badge.Y + dy - R, badge.X + dx + R, badge.Y + dy + R));
			}

			if (edge.DataPoints.Count > 0)
			{
				AddSign(around, edge.MarkerStart, edge.DataPoints[0], dx, dy);
				AddSign(around, edge.MarkerEnd, edge.DataPoints[^1], dx, dy);
			}
		}

		foreach (var node in drawing.Nodes)
		{
			if (node.Subgraph is { } subgraph)
			{
				Surround(subgraph, around, dx + node.X, dy + node.Y);
			}
			else if (node is { IsDummy: false, Geometry: { } geometry })
			{
				var (x, y) = (node.X + dx, node.Y + dy);
				around.Shapes.Add((node.Id, geometry.Bounds.Offset(new ShapePoint(x, y))));
				AddLabels(around, node, geometry, x, y);
			}
		}
	}

	private static void AddLabels(MarkSurroundings around, FlowchartNodeDrawing node, ShapeGeometry geometry, double x, double y)
	{
		if (node.LabelGroups is { } groups)
		{
			foreach (var group in groups)
			{
				foreach (var (box, top) in group.Labels)
				{
					Add(box, group.X, group.Y + top + box.Y);
				}
			}
		}
		else if (node.Labels is { } labels)
		{
			foreach (var (box, left, top) in labels)
			{
				Add(box, left, top);
			}
		}
		else if (node.Label is { } label)
		{
			Add(label, geometry.LabelTranslate.X + label.X, geometry.LabelTranslate.Y + label.Y);
		}

		void Add(FlowchartLabelBox box, double left, double top)
		{
			if (box.HasText)
			{
				around.Texts.Add(new ShapeBounds(x + left, y + top, x + left + box.Width, y + top + box.Height));
			}
		}
	}

	private static void AddSign(MarkSurroundings around, string? marker, PathPoint at, double dx, double dy)
	{
		if (marker is not null)
		{
			around.Shapes.Add((null, new ShapeBounds(at.X + dx - SignReach, at.Y + dy - SignReach, at.X + dx + SignReach, at.Y + dy + SignReach)));
		}
	}

	private static ShapeBounds Centred(FlowchartLabelBox label, double x, double y) =>
		new(x - (label.Width / 2), y - (label.Height / 2), x + (label.Width / 2), y + (label.Height / 2));
}
