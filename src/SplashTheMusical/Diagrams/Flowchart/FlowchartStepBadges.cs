using InauguralSwim;
using SplashTheMusical.Layout.Paths;
using SplashTheMusical.Themes;

namespace SplashTheMusical.Diagrams.Flowchart;

/// <summary>
/// <c>placeQueuedStepBadges</c> of mermaid's <c>edgeStepAnimation.ts</c>: once the drawing is in place, each step
/// edge with <c>flowchart.stepNumbers</c> gets a badge at the first of its preferred places clear of the nodes, the edge
/// labels, the arrowheads and the badges placed before it, else at the roomiest of them.
/// </summary>
internal static class FlowchartStepBadges
{
	/// <summary><c>STEP_BADGE_RADIUS</c>.</summary>
	public const double Radius = 9;

	/// <summary><c>STEP_BADGE_FONT_SIZE</c>.</summary>
	public const double FontSize = 11;

	/// <summary><c>STEP_BADGE_FRACTIONS</c>: the places along the edge, as fractions of its length, in order of preference.</summary>
	private static readonly double[] Fractions = [0.25, 0.35, 0.15, 0.65, 0.75, 0.5, 0.85, 0.1, 0.9];

	private const double Gap = 2;
	private const double ArrowheadLength = 12;
	private const double ArrowheadHalfWidth = 6;
	private const double Offset = 14;
	private const double TangentStep = 0.01;
	private const double MinTextContrast = 4.5;

	/// <summary>Something a badge must not cover: a box around a centre.</summary>
	private readonly struct Obstacle(double x, double y, double halfWidth, double halfHeight)
	{
		public double X { get; init; } = x;

		public double Y { get; init; } = y;

		public double HalfWidth { get; } = halfWidth;

		public double HalfHeight { get; } = halfHeight;
	}

	/// <summary>Places the badge of every step edge of <paramref name="root"/> that shows its number.</summary>
	public static void Place(FlowchartDrawing root)
	{
		var obstacles = new List<Obstacle>();
		var queue = new List<(FlowchartEdgeDrawing Edge, double Dx, double Dy)>();
		Collect(root, 0, 0, obstacles, queue);
		if (queue.Count == 0)
		{
			return;
		}

		foreach (var (edge, dx, dy) in queue)
		{
			var local = new List<Obstacle>(obstacles.Count + 1);
			foreach (var obstacle in obstacles)
			{
				local.Add(obstacle with { X = obstacle.X - dx, Y = obstacle.Y - dy });
			}

			if (edge.Label is { HasText: true } label && edge.LinePoints.Count > 0)
			{
				var at = FlowchartDagre.CalcLabelPosition(edge.LinePoints);
				local.Add(new Obstacle(at.X, at.Y, label.Width / 2, label.Height / 2));
			}

			if (Choose(Sampler(edge), local) is not { } position)
			{
				continue;
			}

			edge.Badge = new FlowchartStepBadge(position.X, position.Y);
			obstacles.Add(new Obstacle(position.X + dx, position.Y + dy, Radius, Radius));
		}
	}

	/// <summary><c>pickBadgeTextColor</c>: the first colour readable on <paramref name="fill"/> at 4.5 to 1, else the one with the most contrast.</summary>
	public static string TextColor(string fill, IReadOnlyList<string?> candidates)
	{
		var options = new List<string>();
		foreach (var candidate in candidates)
		{
			if (!string.IsNullOrEmpty(candidate))
			{
				options.Add(candidate);
			}
		}

		options.Add("#ffffff");
		options.Add("#000000");
		var best = options[0];
		var bestRatio = ContrastRatio(fill, best);
		foreach (var option in options)
		{
			var ratio = ContrastRatio(fill, option);
			if (ratio >= MinTextContrast)
			{
				return option;
			}

			if (ratio > bestRatio)
			{
				(best, bestRatio) = (option, ratio);
			}
		}

		return best;
	}

	/// <summary><c>contrastRatio</c>: the WCAG contrast of two colours, or 0 when khroma reads either not.</summary>
	internal static double ContrastRatio(string first, string second)
	{
		if (Luminance(first) is not { } a || Luminance(second) is not { } b)
		{
			return 0;
		}

		return (Math.Max(a, b) + 0.05) / (Math.Min(a, b) + 0.05);

		static double? Luminance(string color)
		{
			if (!Khroma.TryRgba(color, out var r, out var g, out var b, out _))
			{
				return null;
			}

			return (0.2126 * Linear(r)) + (0.7152 * Linear(g)) + (0.0722 * Linear(b));
		}

		static double Linear(double value)
		{
			var srgb = value / 255;
			return srgb <= 0.03928 ? srgb / 12.92 : JsMath.Pow((srgb + 0.055) / 1.055, 2.4);
		}
	}

	// collectBadgeObstacles, in the SVG's space: each node and edge label by its box, and the arrowheads at every marked
	// end. The queue is insertEdge's order, in which an extracted subgraph's edges come with its node, before the edges
	// of the graph that holds it.
	private static void Collect(FlowchartDrawing drawing, double dx, double dy, List<Obstacle> obstacles, List<(FlowchartEdgeDrawing, double, double)> queue)
	{
		foreach (var node in drawing.Nodes)
		{
			if (node.Subgraph is { } subgraph)
			{
				Collect(subgraph, dx + node.X, dy + node.Y, obstacles, queue);
			}
			else if (!node.IsDummy && node.Geometry is { } geometry && !geometry.Bounds.IsEmpty)
			{
				var bounds = geometry.Bounds;
				obstacles.Add(new Obstacle(dx + node.X + bounds.MinX + (bounds.Width / 2), dy + node.Y + bounds.MinY + (bounds.Height / 2), bounds.Width / 2, bounds.Height / 2));
			}
		}

		foreach (var edge in drawing.Edges)
		{
			if (edge.Label is { HasText: true } label)
			{
				obstacles.Add(new Obstacle(dx + edge.LabelX, dy + edge.LabelY, label.Width / 2, label.Height / 2));
			}

			var points = edge.DataPoints;
			if (points.Count > 0)
			{
				var last = points.Count - 1;
				if (edge.MarkerStart is not null)
				{
					obstacles.Add(Arrowhead(points[0], points[Math.Min(1, last)], dx, dy));
				}

				if (edge.MarkerEnd is not null)
				{
					obstacles.Add(Arrowhead(points[last], points[Math.Max(last - 1, 0)], dx, dy));
				}
			}

			if (edge.Step is { ShowNumber: true })
			{
				queue.Add((edge, dx, dy));
			}
		}
	}

	// arrowheadObstacle: from the tip back towards the point before it for the arrowhead's length.
	private static Obstacle Arrowhead(PathPoint tip, PathPoint from, double dx, double dy)
	{
		var (tx, ty) = (tip.X + dx, tip.Y + dy);
		var (fx, fy) = (from.X + dx, from.Y + dy);
		var length = Math.Sqrt(((tx - fx) * (tx - fx)) + ((ty - fy) * (ty - fy)));
		if (length == 0)
		{
			return new Obstacle(tx, ty, ArrowheadLength, ArrowheadLength);
		}

		var (ax, ay) = ((tx - fx) / length, (ty - fy) / length);
		const double Half = ArrowheadLength / 2;
		return new Obstacle(
			tx - (ax * Half),
			ty - (ay * Half),
			(Math.Abs(ax) * Half) + (Math.Abs(ay) * ArrowheadHalfWidth),
			(Math.Abs(ay) * Half) + (Math.Abs(ax) * ArrowheadHalfWidth));
	}

	// createPathSampler: the drawn path by length, or the line's points when the path has no length.
	private static Func<double, PathPoint?> Sampler(FlowchartEdgeDrawing edge)
	{
		if (PathSampler.Read(edge.PathData) is { TotalLength: > 0 } path)
		{
			var length = path.TotalLength;
			return fraction => path.PointAtLength(length * fraction);
		}

		var points = edge.LinePoints;
		return fraction => PointAlongPolyline(points, fraction);
	}

	// pointAlongPolyline.
	private static PathPoint? PointAlongPolyline(IReadOnlyList<PathPoint> points, double fraction)
	{
		var valid = new List<PathPoint>(points.Count);
		foreach (var p in points)
		{
			if (double.IsFinite(p.X) && double.IsFinite(p.Y))
			{
				valid.Add(p);
			}
		}

		if (valid.Count == 0)
		{
			return null;
		}

		var lengths = new double[valid.Count - 1];
		var total = 0.0;
		for (var i = 1; i < valid.Count; i++)
		{
			lengths[i - 1] = Math.Sqrt(((valid[i].X - valid[i - 1].X) * (valid[i].X - valid[i - 1].X)) + ((valid[i].Y - valid[i - 1].Y) * (valid[i].Y - valid[i - 1].Y)));
			total += lengths[i - 1];
		}

		var remaining = total * fraction;
		for (var i = 0; i < lengths.Length; i++)
		{
			if (remaining <= lengths[i] && lengths[i] > 0)
			{
				var ratio = remaining / lengths[i];
				var (from, to) = (valid[i], valid[i + 1]);
				return new PathPoint(from.X + ((to.X - from.X) * ratio), from.Y + ((to.Y - from.Y) * ratio));
			}

			remaining -= lengths[i];
		}

		return valid[^1];
	}

	// chooseBadgePosition: the preferred places on the edge, then beside it, the first with room, else the roomiest.
	private static PathPoint? Choose(Func<double, PathPoint?> sample, List<Obstacle> obstacles)
	{
		var candidates = new List<PathPoint?>();
		foreach (var fraction in Fractions)
		{
			candidates.Add(sample(fraction));
		}

		foreach (var fraction in Fractions)
		{
			Beside(sample, fraction, candidates);
		}

		PathPoint? best = null;
		var bestRoom = double.NegativeInfinity;
		foreach (var candidate in candidates)
		{
			if (candidate is not { } point || !double.IsFinite(point.X) || !double.IsFinite(point.Y))
			{
				continue;
			}

			var room = Room(point, obstacles);
			if (room >= Gap)
			{
				return point;
			}

			if (room > bestRoom)
			{
				(best, bestRoom) = (point, room);
			}
		}

		return best;
	}

	// besideThePath: the two points off the path at the fraction, along its normal.
	private static void Beside(Func<double, PathPoint?> sample, double fraction, List<PathPoint?> candidates)
	{
		if (sample(fraction) is not { } point || sample(Math.Max(fraction - TangentStep, 0)) is not { } before
			|| sample(Math.Min(fraction + TangentStep, 1)) is not { } after)
		{
			return;
		}

		var length = Math.Sqrt(((after.X - before.X) * (after.X - before.X)) + ((after.Y - before.Y) * (after.Y - before.Y)));
		if (length == 0)
		{
			return;
		}

		var (nx, ny) = (-(after.Y - before.Y) / length, (after.X - before.X) / length);
		candidates.Add(new PathPoint(point.X + (nx * Offset), point.Y + (ny * Offset)));
		candidates.Add(new PathPoint(point.X - (nx * Offset), point.Y - (ny * Offset)));
	}

	// roomAround: the distance to the nearest obstacle less the badge's radius.
	private static double Room(PathPoint point, List<Obstacle> obstacles)
	{
		var room = double.PositiveInfinity;
		foreach (var obstacle in obstacles)
		{
			var dx = Math.Max(Math.Abs(point.X - obstacle.X) - obstacle.HalfWidth, 0);
			var dy = Math.Max(Math.Abs(point.Y - obstacle.Y) - obstacle.HalfHeight, 0);
			room = Math.Min(room, Math.Sqrt((dx * dx) + (dy * dy)) - Radius);
		}

		return room;
	}
}
