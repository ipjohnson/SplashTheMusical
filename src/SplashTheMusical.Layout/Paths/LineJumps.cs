// Upstream: packages/mermaid/src/rendering-util/rendering-elements/lineJump.ts
using System.Runtime.InteropServices;
using System.Text;
using InauguralSwim;
using SplashTheMusical.Layout.Dagre;
using SplashTheMusical.Layout.Markers;

namespace SplashTheMusical.Layout.Paths;

/// <summary>
/// mermaid's line jumps, <c>lineJump.ts</c>: where two edges cross, the path of one is rewritten so the crossing is a
/// small arc or a gap. Crossings are found on the edges' polylines, and the horizontal segment of a crossing between a
/// horizontal and a vertical segment jumps, otherwise the later edge.
/// </summary>
internal static class LineJumps
{
	/// <summary><c>ROUNDED_CORNER_RADIUS</c>, the radius of <c>generateRoundedPath</c>.</summary>
	private const double RoundedCornerRadius = 5;

	private const double CornerEpsilon = 1e-5;

	private const double CornerJumpClearance = 2;

	private const double MinUsefulRadiusRatio = 0.6;

	private const double EndpointEpsilon = 1e-6;

	/// <summary><c>EdgeGeom</c>: an edge's id, its points before the marker offsets, its curve's name and its markers.</summary>
	public sealed class Edge(string id, List<PathPoint> points, string? curve, string? arrowTypeStart, string? arrowTypeEnd)
	{
		public string Id { get; } = id;

		public List<PathPoint> Points { get; } = points;

		public string? Curve { get; } = curve;

		public string? ArrowTypeStart { get; } = arrowTypeStart;

		public string? ArrowTypeEnd { get; } = arrowTypeEnd;
	}

	/// <summary>A crossing the edge <see cref="JumpEdgeId"/> jumps, on its segment <see cref="SegIndex"/> at <see cref="T"/>.</summary>
	public sealed class Crossing(string jumpEdgeId, string otherEdgeId, int segIndex, double t, PathPoint point)
	{
		public string JumpEdgeId { get; } = jumpEdgeId;

		public string OtherEdgeId { get; } = otherEdgeId;

		public int SegIndex { get; } = segIndex;

		public double T { get; } = t;

		public PathPoint Point { get; } = point;
	}

	/// <summary><c>curveSupportsLineHops</c>: no curve, or one drawn as its polyline.</summary>
	public static bool CurveSupportsLineHops(string? curve) =>
		curve is null or "linear" or "rounded" or "step" or "stepBefore" or "stepAfter";

	/// <summary>
	/// <c>applyLineJumpsToSvg</c> on the drawn edges: the new <c>d</c> of each edge that jumps a crossing, by id. A later
	/// edge of an id replaces the path an earlier one wrote.
	/// </summary>
	/// <param name="gap">The <c>gap</c> style, a break in the line, rather than an arc.</param>
	public static Dictionary<string, string> Apply(IReadOnlyList<Edge> edges, double radius, bool gap)
	{
		var rewritten = new Dictionary<string, string>(StringComparer.Ordinal);
		var crossings = FindEdgeIntersections(edges);
		if (crossings.Count == 0)
		{
			return rewritten;
		}

		var jumpsByEdge = new Dictionary<string, List<Crossing>>(StringComparer.Ordinal);
		foreach (var crossing in crossings)
		{
			if (!jumpsByEdge.TryGetValue(crossing.JumpEdgeId, out var list))
			{
				jumpsByEdge[crossing.JumpEdgeId] = list = [];
			}

			list.Add(crossing);
		}

		var meta = new Dictionary<string, Edge>(StringComparer.Ordinal);
		foreach (var edge in edges)
		{
			meta[edge.Id] = edge;
		}

		foreach (var edge in edges)
		{
			if (!jumpsByEdge.TryGetValue(edge.Id, out var jumps) || jumps.Count == 0)
			{
				continue;
			}

			var curve = meta[edge.Id].Curve;
			if (curve is not null && !CurveSupportsLineHops(curve))
			{
				continue;
			}

			rewritten[edge.Id] = RewriteEdgePath(edge, jumps, radius, gap);
		}

		return rewritten;
	}

	/// <summary><c>findEdgeIntersections</c>: every crossing of two edges, inside both segments and outside both edges' rounded corners.</summary>
	public static List<Crossing> FindEdgeIntersections(IReadOnlyList<Edge> edges)
	{
		var crossings = new List<Crossing>();
		for (var i = 0; i < edges.Count; i++)
		{
			var edgeA = edges[i];
			var pointsA = CollectionsMarshal.AsSpan(edgeA.Points);
			for (var j = i + 1; j < edges.Count; j++)
			{
				var edgeB = edges[j];
				var pointsB = CollectionsMarshal.AsSpan(edgeB.Points);
				for (var si = 0; si < pointsA.Length - 1; si++)
				{
					var (a1, a2) = (pointsA[si], pointsA[si + 1]);
					for (var sj = 0; sj < pointsB.Length - 1; sj++)
					{
						var (b1, b2) = (pointsB[sj], pointsB[sj + 1]);
						if (SegmentIntersection(a1, a2, b1, b2) is not { } hit)
						{
							continue;
						}

						if (SitsInRoundedCorner(edgeA, si, hit.TA) || SitsInRoundedCorner(edgeB, sj, hit.TB))
						{
							continue;
						}

						var aHorizontal = IsHorizontal(a1, a2);
						var bHorizontal = IsHorizontal(b1, b2);
						var jumpOnA = aHorizontal != bHorizontal && aHorizontal;
						crossings.Add(jumpOnA
							? new Crossing(edgeA.Id, edgeB.Id, si, hit.TA, hit.Point)
							: new Crossing(edgeB.Id, edgeA.Id, sj, hit.TB, hit.Point));
					}
				}
			}
		}

		return crossings;
	}

	private static (PathPoint Point, double TA, double TB)? SegmentIntersection(PathPoint a1, PathPoint a2, PathPoint b1, PathPoint b2)
	{
		var dxA = a2.X - a1.X;
		var dyA = a2.Y - a1.Y;
		var dxB = b2.X - b1.X;
		var dyB = b2.Y - b1.Y;
		var denom = (dxA * dyB) - (dyA * dxB);
		if (denom == 0)
		{
			return null;
		}

		var dx = b1.X - a1.X;
		var dy = b1.Y - a1.Y;
		var tA = ((dx * dyB) - (dy * dxB)) / denom;
		var tB = ((dx * dyA) - (dy * dxA)) / denom;
		if (tA <= EndpointEpsilon || tA >= 1 - EndpointEpsilon || tB <= EndpointEpsilon || tB >= 1 - EndpointEpsilon)
		{
			return null;
		}

		return (new PathPoint(a1.X + (tA * dxA), a1.Y + (tA * dyA)), tA, tB);
	}

	private static bool IsHorizontal(PathPoint a, PathPoint b) => Math.Abs(b.X - a.X) >= Math.Abs(b.Y - a.Y);

	/// <summary><c>crossingSitsInRoundedCorner</c>: the crossing is where a rounded edge's stroke leaves its polyline.</summary>
	private static bool SitsInRoundedCorner(Edge edge, int segIndex, double t)
	{
		if (edge.Curve != "rounded")
		{
			return false;
		}

		var points = edge.Points;
		var a = points[segIndex];
		var b = points[segIndex + 1];
		var segLength = JsMath.Hypot(b.X - a.X, b.Y - a.Y);
		var d = t * segLength;
		if (segIndex > 0 && RoundedCorner(points[segIndex - 1], a, b) is { } entering && d < entering.CutLength)
		{
			return true;
		}

		return segIndex + 2 < points.Count && RoundedCorner(a, b, points[segIndex + 2]) is { } leaving && segLength - d < leaving.CutLength;
	}

	private readonly struct Corner(double startX, double startY, double endX, double endY, double ctrlX, double ctrlY, double cutLength)
	{
		public double StartX { get; } = startX;

		public double StartY { get; } = startY;

		public double EndX { get; } = endX;

		public double EndY { get; } = endY;

		public double CtrlX { get; } = ctrlX;

		public double CtrlY { get; } = ctrlY;

		public double CutLength { get; } = cutLength;
	}

	/// <summary><c>computeRoundedCorner</c>, the corner <c>generateRoundedPath</c> cuts at <paramref name="current"/>, or null for none.</summary>
	private static Corner? RoundedCorner(PathPoint previous, PathPoint current, PathPoint next)
	{
		var dx1 = current.X - previous.X;
		var dy1 = current.Y - previous.Y;
		var dx2 = next.X - current.X;
		var dy2 = next.Y - current.Y;
		var length1 = JsMath.Hypot(dx1, dy1);
		var length2 = JsMath.Hypot(dx2, dy2);
		if (length1 < CornerEpsilon || length2 < CornerEpsilon)
		{
			return null;
		}

		var nx1 = dx1 / length1;
		var ny1 = dy1 / length1;
		var nx2 = dx2 / length2;
		var ny2 = dy2 / length2;
		var dot = (nx1 * nx2) + (ny1 * ny2);
		var angle = JsMath.Acos(Math.Max(-1, Math.Min(1, dot)));
		if (angle < CornerEpsilon || Math.Abs(Math.PI - angle) < CornerEpsilon)
		{
			return null;
		}

		var cut = Math.Min(Math.Min(RoundedCornerRadius / JsMath.Sin(angle / 2), length1 / 2), length2 / 2);
		return new Corner(current.X - (nx1 * cut), current.Y - (ny1 * cut), current.X + (nx2 * cut), current.Y + (ny2 * cut), current.X, current.Y, cut);
	}

	private sealed class Jump(double t, PathPoint point, double d, double r)
	{
		public double T { get; } = t;

		public PathPoint Point { get; } = point;

		public double D { get; } = d;

		public double R { get; set; } = r;
	}

	/// <summary><c>rewriteEdgePath</c>: the edge's path with a hop at each of its jumps, its corners rounded when its curve is.</summary>
	public static string RewriteEdgePath(Edge edge, IReadOnlyList<Crossing> jumps, double radius, bool gap)
	{
		if (edge.Points.Count < 2)
		{
			return "";
		}

		var points = ApplyMarkerOffsets(edge);
		var rounded = edge.Curve == "rounded";
		var bySegment = new Dictionary<int, List<Jump>>();
		foreach (var jump in jumps)
		{
			if (jump.SegIndex < 0 || jump.SegIndex >= points.Length - 1)
			{
				continue;
			}

			var (a, b) = (points[jump.SegIndex], points[jump.SegIndex + 1]);
			var segLength = JsMath.Hypot(b.X - a.X, b.Y - a.Y);
			if (!bySegment.TryGetValue(jump.SegIndex, out var list))
			{
				bySegment[jump.SegIndex] = list = [];
			}

			list.Add(new Jump(jump.T, jump.Point, jump.T * segLength, radius));
		}

		var parts = new List<string> { "M" + PointText(points[0]) };
		var minUsefulRadius = radius * MinUsefulRadiusRatio;
		for (var i = 0; i < points.Length - 1; i++)
		{
			var (a, b) = (points[i], points[i + 1]);
			var segLength = JsMath.Hypot(b.X - a.X, b.Y - a.Y);
			var ux = segLength == 0 ? 0 : (b.X - a.X) / segLength;
			var uy = segLength == 0 ? 0 : (b.Y - a.Y) / segLength;
			var sweep = ArcSweepFlag(a, b);
			var consumed = 0.0;
			if (rounded && i > 0 && RoundedCorner(points[i - 1], points[i], i + 1 < points.Length ? points[i + 1] : points[i]) is { } previous)
			{
				consumed = previous.CutLength;
			}

			var stop = segLength;
			Corner? upcoming = null;
			if (rounded && i < points.Length - 2)
			{
				upcoming = RoundedCorner(points[i], points[i + 1], i + 2 < points.Length ? points[i + 2] : points[i + 1]);
				if (upcoming is { } corner)
				{
					stop = segLength - corner.CutLength;
				}
			}

			var segJumps = new List<Jump>();
			if (bySegment.TryGetValue(i, out var found))
			{
				JsSort.Sort(found, (p, q) => p.T - q.T);
				foreach (var j in found)
				{
					var room = Math.Min(j.D - consumed, stop - j.D) - CornerJumpClearance;
					j.R = Math.Min(j.R, room);
					if (j.R >= minUsefulRadius)
					{
						segJumps.Add(j);
					}
				}
			}

			for (var k = 0; k < segJumps.Count - 1; k++)
			{
				var space = segJumps[k + 1].D - segJumps[k].D;
				if (segJumps[k].R + segJumps[k + 1].R > space)
				{
					var half = space / 2;
					segJumps[k].R = Math.Min(segJumps[k].R, half);
					segJumps[k + 1].R = Math.Min(segJumps[k + 1].R, half);
				}
			}

			foreach (var jump in segJumps)
			{
				if (jump.R < minUsefulRadius)
				{
					continue;
				}

				var pre = new PathPoint(jump.Point.X - (ux * jump.R), jump.Point.Y - (uy * jump.R));
				var post = new PathPoint(jump.Point.X + (ux * jump.R), jump.Point.Y + (uy * jump.R));
				parts.Add("L" + PointText(pre));
				parts.Add(gap
					? "M" + PointText(post)
					: "A" + Format(jump.R) + "," + Format(jump.R) + " 0 0 " + (sweep ? "1" : "0") + " " + PointText(post));
			}

			if (rounded && upcoming is { } next)
			{
				parts.Add("L" + Format(next.StartX) + "," + Format(next.StartY));
				parts.Add("Q" + Format(next.CtrlX) + "," + Format(next.CtrlY) + " " + Format(next.EndX) + "," + Format(next.EndY));
			}
			else
			{
				parts.Add("L" + PointText(b));
			}
		}

		return string.Join(' ', parts);
	}

	/// <summary><c>getArcSweepFlag</c>: a horizontal segment bumps up and a vertical one right.</summary>
	private static bool ArcSweepFlag(PathPoint a, PathPoint b)
	{
		var dx = b.X - a.X;
		var dy = b.Y - a.Y;
		return Math.Abs(dx) >= Math.Abs(dy) ? dx >= 0 : dy >= 0;
	}

	/// <summary><c>applyMarkerOffsets</c>: the ends moved in by their markers' <c>markerOffsets</c>, as <c>applyMarkerOffsetsToPoints</c> does.</summary>
	private static PathPoint[] ApplyMarkerOffsets(Edge edge)
	{
		var points = edge.Points;
		var result = points.ToArray();
		if (points.Count < 2)
		{
			return result;
		}

		if (MarkerOffsets.LineOffset(edge.ArrowTypeStart) is { } start && start != 0)
		{
			var (a, b) = (points[0], points[1]);
			var angle = JsMath.Atan2(b.Y - a.Y, b.X - a.X);
			result[0] = new PathPoint(a.X + (start * JsMath.Cos(angle)), a.Y + (start * JsMath.Sin(angle)));
		}

		if (MarkerOffsets.LineOffset(edge.ArrowTypeEnd) is { } end && end != 0)
		{
			var n = points.Count;
			var (a, b) = (points[n - 2], points[n - 1]);
			var angle = JsMath.Atan2(b.Y - a.Y, b.X - a.X);
			result[n - 1] = new PathPoint(b.X - (end * JsMath.Cos(angle)), b.Y - (end * JsMath.Sin(angle)));
		}

		return result;
	}

	/// <summary><c>fmt</c>: the number rounded to 3 decimals, as JavaScript writes it.</summary>
	private static string Format(double value) => JsNumber.ToString(JsMath.Round(value * 1000) / 1000);

	private static string PointText(PathPoint point) => Format(point.X) + "," + Format(point.Y);
}
