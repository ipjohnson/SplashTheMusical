using System.Globalization;
using SplashTheMusical.Diagrams;
using Sg = global::Sugiyama;

namespace SplashTheMusical.Layout.Sugiyama;

/// <summary>
/// Writes <c>Sugiyama</c>'s result into the <see cref="LayoutGraph"/>: each box by its centre, each route, and each label's
/// centre. <c>Sugiyama</c> places an edge's centre label. A head or tail label goes beside the end of its route.
/// </summary>
internal static class SugiyamaResult
{
	/// <summary>The space between a head or tail label and its edge's end, and between it and its edge.</summary>
	public const double EndLabelGap = 4;

	public static void Apply(LayoutGraph graph, Sg.LayoutResult result)
	{
		graph.Width = result.Width;
		graph.Height = result.Height;
		foreach (var node in result.Nodes)
		{
			if (Index(node.Id, SugiyamaInput.NodePrefix, graph.Nodes.Count) is { } index)
			{
				graph.Nodes[index].X = node.X + (node.Width / 2);
				graph.Nodes[index].Y = node.Y + (node.Height / 2);
			}
		}

		var groups = new Stack<Sg.LayoutGroupResult>(result.Groups);
		while (groups.TryPop(out var group))
		{
			if (Index(group.Id, SugiyamaInput.GroupPrefix, graph.Groups.Count) is { } index)
			{
				var target = graph.Groups[index];
				target.X = group.X + (group.Width / 2);
				target.Y = group.Y + (group.Height / 2);
				target.Width = group.Width;
				target.Height = group.Height;
			}

			foreach (var child in group.Children)
			{
				groups.Push(child);
			}
		}

		foreach (var edge in graph.Edges)
		{
			edge.Points.Clear();
		}

		var centres = new LayoutPoint?[graph.Edges.Count];
		foreach (var edge in result.Edges)
		{
			if (edge.OriginalIndex < 0 || edge.OriginalIndex >= graph.Edges.Count)
			{
				continue;
			}

			var points = graph.Edges[edge.OriginalIndex].Points;
			points.Clear();
			foreach (var point in edge.Points)
			{
				points.Add(new LayoutPoint(point.X, point.Y));
			}

			if (edge.LabelPosition is { } label)
			{
				centres[edge.OriginalIndex] = new LayoutPoint(label.X, label.Y);
			}
		}

		for (var i = 0; i < graph.Edges.Count; i++)
		{
			PlaceLabels(graph, graph.Edges[i], centres[i]);
		}
	}

	private static void PlaceLabels(LayoutGraph graph, LayoutEdge edge, LayoutPoint? centre)
	{
		if (edge.Labels.Count == 0)
		{
			return;
		}

		// An edge Sugiyama gave no route runs straight between its ends' centres.
		var points = edge.Points.Count >= 2 ? edge.Points : [EndCentre(graph, edge.Source, edge.SourceGroup), EndCentre(graph, edge.Target, edge.TargetGroup)];
		foreach (var label in edge.Labels)
		{
			var at = label.Placement switch
			{
				LayoutLabelPlacement.Head => BesideEnd(points[^1], Before(points, points.Count - 1, -1), label),
				LayoutLabelPlacement.Tail => BesideEnd(points[0], Before(points, 0, 1), label),
				_ => centre ?? Halfway(points),
			};
			label.X = at.X;
			label.Y = at.Y;
		}
	}

	/// <summary>The first point from <paramref name="end"/> in the direction <paramref name="step"/> that is not at the end's point.</summary>
	private static LayoutPoint Before(List<LayoutPoint> points, int end, int step)
	{
		for (var i = end + step; i >= 0 && i < points.Count; i += step)
		{
			if (points[i] != points[end])
			{
				return points[i];
			}
		}

		return points[end];
	}

	/// <summary>The centre of a label beside an edge's end: along the edge past the end, and to its side, clear of both.</summary>
	private static LayoutPoint BesideEnd(LayoutPoint end, LayoutPoint toward, LayoutLabel label)
	{
		var (dx, dy) = (toward.X - end.X, toward.Y - end.Y);
		var length = Math.Sqrt((dx * dx) + (dy * dy));
		if (length == 0)
		{
			return end;
		}

		var (ux, uy) = (dx / length, dy / length);
		var (nx, ny) = (-uy, ux);
		var along = EndLabelGap + (((Math.Abs(ux) * label.Width) + (Math.Abs(uy) * label.Height)) / 2);
		var aside = EndLabelGap + (((Math.Abs(nx) * label.Width) + (Math.Abs(ny) * label.Height)) / 2);
		return new LayoutPoint(end.X + (ux * along) + (nx * aside), end.Y + (uy * along) + (ny * aside));
	}

	/// <summary>The point halfway along the route.</summary>
	private static LayoutPoint Halfway(List<LayoutPoint> points)
	{
		var total = 0.0;
		for (var i = 1; i < points.Count; i++)
		{
			total += Distance(points[i - 1], points[i]);
		}

		var left = total / 2;
		for (var i = 1; i < points.Count; i++)
		{
			var length = Distance(points[i - 1], points[i]);
			if (length > 0 && left <= length)
			{
				var t = left / length;
				return new LayoutPoint(points[i - 1].X + ((points[i].X - points[i - 1].X) * t), points[i - 1].Y + ((points[i].Y - points[i - 1].Y) * t));
			}

			left -= length;
		}

		return points[^1];
	}

	private static double Distance(LayoutPoint a, LayoutPoint b) => Math.Sqrt(((b.X - a.X) * (b.X - a.X)) + ((b.Y - a.Y) * (b.Y - a.Y)));

	private static LayoutPoint EndCentre(LayoutGraph graph, int node, int group) =>
		node >= 0 ? new LayoutPoint(graph.Nodes[node].X, graph.Nodes[node].Y) : new LayoutPoint(graph.Groups[group].X, graph.Groups[group].Y);

	/// <summary>The index an id of <see cref="SugiyamaInput"/> with the prefix names, or null for another id.</summary>
	private static int? Index(string id, char prefix, int count) =>
		id.Length > 1 && id[0] == prefix && int.TryParse(id.AsSpan(1), NumberStyles.None, CultureInfo.InvariantCulture, out var index) && index < count ? index : null;
}
