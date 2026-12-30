using static SplashTheMusical.Layout.Swimlane.SwimlaneGeometry;

namespace SplashTheMusical.Layout.Swimlane;

/// <summary>
/// mermaid 12.3.0's <c>swimlanes/direction/endpointClip.ts</c>: the ends of each route clipped onto the faces of its
/// nodes, kept clear of their corners, and handed to the renderer with each end written twice.
/// </summary>
internal static class SwimlaneEndpointClip
{
	private const double Eps = 1e-3;
	private const double InsideEps = 0.5;
	private const double CornerClearance = 4;

	private readonly struct Range(double lo, double hi)
	{
		public double Lo { get; } = lo;

		public double Hi { get; } = hi;
	}

	private sealed class EndpointContext(SwimlaneEdge edge, List<SwimlanePoint> points, SwimlaneRect? srcRect, SwimlaneRect? dstRect)
	{
		public SwimlaneEdge Edge { get; } = edge;

		public List<SwimlanePoint> Points { get; } = points;

		public SwimlaneRect? SrcRect { get; } = srcRect;

		public SwimlaneRect? DstRect { get; } = dstRect;
	}

	private static EndpointContext? EndpointContextFor(SwimlaneEdge edge, SwimlaneNodeMap nodeByIdMap, int minPoints)
	{
		if (edge.IsLayoutOnly || edge.Points is not { } points || points.Count < minPoints)
		{
			return null;
		}

		var src = !string.IsNullOrEmpty(edge.Start) ? nodeByIdMap.Get(edge.Start) : null;
		var dst = !string.IsNullOrEmpty(edge.End) ? nodeByIdMap.Get(edge.End) : null;
		return new EndpointContext(edge, points, src is not null ? RectOfNodeBounds(src) : null, dst is not null ? RectOfNodeBounds(dst) : null);
	}

	private static SwimlanePoint SegmentEnterPoint(SwimlanePoint outside, SwimlanePoint inside, SwimlaneRect r)
	{
		if (SameY(outside, inside, Eps))
		{
			return new(outside.X < r.Left ? r.Left : r.Right, outside.Y);
		}

		if (SameX(outside, inside, Eps))
		{
			return new(outside.X, outside.Y < r.Top ? r.Top : r.Bottom);
		}

		return new(Math.Min(r.Right, Math.Max(r.Left, outside.X)), Math.Min(r.Bottom, Math.Max(r.Top, outside.Y)));
	}

	private static List<SwimlanePoint> ClipEndpoint(List<SwimlanePoint> points, SwimlaneRect rect, bool atStart)
	{
		var step = atStart ? 1 : -1;
		var outsideIndex = atStart ? 0 : points.Count - 1;
		while (outsideIndex >= 0 && outsideIndex < points.Count && PointInsideRect(points[outsideIndex], rect, InsideEps))
		{
			outsideIndex += step;
		}

		if (outsideIndex < 0 || outsideIndex >= points.Count)
		{
			return points;
		}

		var insideIndex = outsideIndex - step;
		if (insideIndex < 0 || insideIndex >= points.Count)
		{
			return points;
		}

		var entry = SegmentEnterPoint(points[outsideIndex], points[insideIndex], rect);
		if (atStart)
		{
			return [entry, .. points.GetRange(outsideIndex, points.Count - outsideIndex)];
		}

		return [.. points.GetRange(0, outsideIndex + 1), entry];
	}

	/// <summary><c>clipEdgeEndpointsToNodeBoundaries</c>.</summary>
	public static void ClipEdgeEndpointsToNodeBoundaries(List<SwimlaneEdge> edges, SwimlaneNodeMap nodeByIdMap)
	{
		foreach (var edge in edges)
		{
			if (EndpointContextFor(edge, nodeByIdMap, 2) is not { } context)
			{
				continue;
			}

			var next = new List<SwimlanePoint>(context.Points);
			if (context.SrcRect is { } srcRect)
			{
				next = ClipEndpoint(next, srcRect, true);
			}

			if (context.DstRect is { } dstRect)
			{
				next = ClipEndpoint(next, dstRect, false);
			}

			next = SimplifyPolyline(OrthogonalizePolyline(next));
			next = ClearStraightEndpointCornerConnections(next, context.SrcRect, context.DstRect);
			context.Edge.Points = SimplifyPolyline(OrthogonalizePolyline(next));
		}
	}

	private static SwimlanePoint SnapEndpointToBoundary(SwimlanePoint inner, SwimlanePoint endpoint, SwimlaneRect r, bool useApproachSide = false)
	{
		if (SameY(inner, endpoint, Eps))
		{
			if (endpoint.Y < r.Top - Eps || endpoint.Y > r.Bottom + Eps)
			{
				return endpoint;
			}

			if (useApproachSide)
			{
				if (inner.X < r.Left - Eps)
				{
					return new(r.Left, inner.Y);
				}

				if (inner.X > r.Right + Eps)
				{
					return new(r.Right, inner.Y);
				}
			}

			var toLeft = Math.Abs(endpoint.X - r.Left) <= Math.Abs(endpoint.X - r.Right);
			return new(toLeft ? r.Left : r.Right, inner.Y);
		}

		if (SameX(inner, endpoint, Eps))
		{
			if (endpoint.X < r.Left - Eps || endpoint.X > r.Right + Eps)
			{
				return endpoint;
			}

			if (useApproachSide)
			{
				if (inner.Y < r.Top - Eps)
				{
					return new(inner.X, r.Top);
				}

				if (inner.Y > r.Bottom + Eps)
				{
					return new(inner.X, r.Bottom);
				}
			}

			var toTop = Math.Abs(endpoint.Y - r.Top) <= Math.Abs(endpoint.Y - r.Bottom);
			return new(inner.X, toTop ? r.Top : r.Bottom);
		}

		return endpoint;
	}

	private static SwimlanePoint? FirstDistinctAdjacent(List<SwimlanePoint> points, int endpointIndex, int step)
	{
		var endpoint = points[endpointIndex];
		for (var index = endpointIndex + step; index >= 0 && index < points.Count; index += step)
		{
			var candidate = points[index];
			if (!SamePoint(candidate, endpoint, Eps))
			{
				return candidate;
			}
		}

		var fallback = endpointIndex + step;
		return fallback >= 0 && fallback < points.Count ? points[fallback] : null;
	}

	private static Range CornerClearanceRange(double min, double max)
	{
		var lo = min + CornerClearance;
		var hi = max - CornerClearance;
		return lo <= hi ? new Range(lo, hi) : new Range((min + max) / 2, (min + max) / 2);
	}

	private static double ClampToCornerClearance(double value, double min, double max)
	{
		var range = CornerClearanceRange(min, max);
		return Math.Min(range.Hi, Math.Max(range.Lo, value));
	}

	private static Range? IntersectRanges(List<Range> ranges)
	{
		var lo = double.NegativeInfinity;
		var hi = double.PositiveInfinity;
		foreach (var range in ranges)
		{
			lo = Math.Max(lo, range.Lo);
		}

		foreach (var range in ranges)
		{
			hi = Math.Min(hi, range.Hi);
		}

		if (lo > hi)
		{
			return null;
		}

		return new Range(lo, hi);
	}

	private static Range ClearanceRangeForSide(SwimlaneRect r, SwimlaneSide side) =>
		IsHorizontalSide(side) ? CornerClearanceRange(r.Top, r.Bottom) : CornerClearanceRange(r.Left, r.Right);

	private static SwimlaneSide? TerminalSideForSegment(SwimlanePoint endpoint, SwimlanePoint adjacent, SwimlaneRect r)
	{
		var yWithin = endpoint.Y >= r.Top - Eps && endpoint.Y <= r.Bottom + Eps;
		var xWithin = endpoint.X >= r.Left - Eps && endpoint.X <= r.Right + Eps;
		if (SameY(endpoint, adjacent, Eps) && yWithin)
		{
			if (Math.Abs(endpoint.X - r.Left) < Eps)
			{
				return SwimlaneSide.Left;
			}

			if (Math.Abs(endpoint.X - r.Right) < Eps)
			{
				return SwimlaneSide.Right;
			}
		}

		if (SameX(endpoint, adjacent, Eps) && xWithin)
		{
			if (Math.Abs(endpoint.Y - r.Top) < Eps)
			{
				return SwimlaneSide.Top;
			}

			if (Math.Abs(endpoint.Y - r.Bottom) < Eps)
			{
				return SwimlaneSide.Bottom;
			}
		}

		return null;
	}

	private static Range? StraightClearanceRange(SwimlanePoint start, SwimlanePoint end, SwimlaneRect? srcRect, SwimlaneRect? dstRect, bool horizontal)
	{
		var ranges = new List<Range>();
		var srcSide = srcRect is { } s ? TerminalSideForSegment(start, end, s) : null;
		var dstSide = dstRect is { } d ? TerminalSideForSegment(end, start, d) : null;
		if (srcRect is { } src && srcSide is { } srcFace && IsHorizontalSide(srcFace) == horizontal)
		{
			ranges.Add(ClearanceRangeForSide(src, srcFace));
		}

		if (dstRect is { } dst && dstSide is { } dstFace && IsHorizontalSide(dstFace) == horizontal)
		{
			ranges.Add(ClearanceRangeForSide(dst, dstFace));
		}

		return ranges.Count > 0 ? IntersectRanges(ranges) : null;
	}

	private static List<SwimlanePoint>? ClearStraightEndpointCornerAxis(SwimlanePoint start, SwimlanePoint end, SwimlaneRect? srcRect, SwimlaneRect? dstRect,
		bool horizontal)
	{
		if (StraightClearanceRange(start, end, srcRect, dstRect, horizontal) is not { } range)
		{
			return null;
		}

		var current = horizontal ? start.Y : start.X;
		var next = Math.Min(range.Hi, Math.Max(range.Lo, current));
		if (Math.Abs(next - current) < Eps)
		{
			return null;
		}

		return horizontal
			? [new(start.X, next), new(end.X, next)]
			: [new(next, start.Y), new(next, end.Y)];
	}

	private static List<SwimlanePoint> ClearStraightEndpointCornerConnections(List<SwimlanePoint> points, SwimlaneRect? srcRect = null, SwimlaneRect? dstRect = null)
	{
		if (points.Count != 2)
		{
			return points;
		}

		var start = points[0];
		var end = points[1];
		if (SameY(start, end, Eps))
		{
			return ClearStraightEndpointCornerAxis(start, end, srcRect, dstRect, true) ?? points;
		}

		if (SameX(start, end, Eps))
		{
			return ClearStraightEndpointCornerAxis(start, end, srcRect, dstRect, false) ?? points;
		}

		return points;
	}

	private static SwimlanePoint CornerClearedEndpoint(SwimlanePoint endpoint, SwimlaneRect r, SwimlaneSide side) =>
		IsHorizontalSide(side)
			? new(endpoint.X, ClampToCornerClearance(endpoint.Y, r.Top, r.Bottom))
			: new(ClampToCornerClearance(endpoint.X, r.Left, r.Right), endpoint.Y);

	private static List<SwimlanePoint> MoveCollinearEndpointRun(List<SwimlanePoint> points, int endpointIndex, int step, SwimlanePoint endpoint,
		SwimlanePoint adjusted, bool horizontalTerminal)
	{
		var next = points.ConvertAll(point => point.Copy());
		for (var index = endpointIndex; index >= 0 && index < points.Count; index += step)
		{
			var point = points[index];
			if (horizontalTerminal && !SameY(point, endpoint, Eps))
			{
				break;
			}

			if (!horizontalTerminal && !SameX(point, endpoint, Eps))
			{
				break;
			}

			if (horizontalTerminal)
			{
				next[index].Y = adjusted.Y;
			}
			else
			{
				next[index].X = adjusted.X;
			}
		}

		return next;
	}

	private static List<SwimlanePoint> ClearEndpointCornerConnection(List<SwimlanePoint> points, SwimlaneRect r, bool atStart)
	{
		if (points.Count < 2)
		{
			return points;
		}

		var endpointIndex = atStart ? 0 : points.Count - 1;
		var step = atStart ? 1 : -1;
		var endpoint = points[endpointIndex];
		if (FirstDistinctAdjacent(points, endpointIndex, step) is not { } adjacent)
		{
			return points;
		}

		if (TerminalSideForSegment(endpoint, adjacent, r) is not { } side)
		{
			return points;
		}

		var horizontalTerminal = IsHorizontalSide(side);
		var adjusted = CornerClearedEndpoint(endpoint, r, side);
		if (SamePoint(endpoint, adjusted, Eps))
		{
			return points;
		}

		return MoveCollinearEndpointRun(points, endpointIndex, step, endpoint, adjusted, horizontalTerminal);
	}

	private static SwimlaneSide? BorderSideForSegment(SwimlanePoint a, SwimlanePoint b, SwimlaneRect r)
	{
		var xWithin = Math.Min(a.X, b.X) >= r.Left - Eps && Math.Max(a.X, b.X) <= r.Right + Eps;
		var yWithin = Math.Min(a.Y, b.Y) >= r.Top - Eps && Math.Max(a.Y, b.Y) <= r.Bottom + Eps;
		if (Math.Abs(a.Y - r.Top) < Eps && Math.Abs(b.Y - r.Top) < Eps && xWithin)
		{
			return SwimlaneSide.Top;
		}

		if (Math.Abs(a.Y - r.Bottom) < Eps && Math.Abs(b.Y - r.Bottom) < Eps && xWithin)
		{
			return SwimlaneSide.Bottom;
		}

		if (Math.Abs(a.X - r.Left) < Eps && Math.Abs(b.X - r.Left) < Eps && yWithin)
		{
			return SwimlaneSide.Left;
		}

		if (Math.Abs(a.X - r.Right) < Eps && Math.Abs(b.X - r.Right) < Eps && yWithin)
		{
			return SwimlaneSide.Right;
		}

		return null;
	}

	private static bool LeavesOutward(SwimlaneSide side, SwimlanePoint from, SwimlanePoint to, SwimlaneRect r) => side switch
	{
		SwimlaneSide.Top => SameX(from, to, Eps) && to.Y < r.Top - Eps,
		SwimlaneSide.Bottom => SameX(from, to, Eps) && to.Y > r.Bottom + Eps,
		SwimlaneSide.Left => SameY(from, to, Eps) && to.X < r.Left - Eps,
		_ => SameY(from, to, Eps) && to.X > r.Right + Eps,
	};

	private static List<SwimlanePoint> CollapseOwnBorderStub(List<SwimlanePoint> points, SwimlaneRect r, bool atStart)
	{
		if (points.Count < 3)
		{
			return points;
		}

		if (atStart)
		{
			var startSide = BorderSideForSegment(points[0], points[1], r);
			if (startSide is { } s && LeavesOutward(s, points[1], points[2], r))
			{
				return points.GetRange(1, points.Count - 1);
			}

			return points;
		}

		var last = points.Count - 1;
		var side = BorderSideForSegment(points[last - 1], points[last], r);
		if (side is { } face && LeavesOutward(face, points[last - 1], points[last - 2], r))
		{
			return points.GetRange(0, last);
		}

		return points;
	}

	private static List<SwimlanePoint> SnapAndCollapseEndpoints(List<SwimlanePoint> points, SwimlaneRect? srcRect = null, SwimlaneRect? dstRect = null)
	{
		var next = points;
		if (srcRect is { } src)
		{
			if (FirstDistinctAdjacent(next, 0, 1) is { } adjacent)
			{
				var snapped = SnapEndpointToBoundary(adjacent, next[0], src);
				if (!ReferenceEquals(snapped, next[0]))
				{
					next = [snapped, .. next.GetRange(1, next.Count - 1)];
				}
			}

			next = CollapseOwnBorderStub(next, src, true);
		}

		if (dstRect is { } dst)
		{
			var last = next.Count - 1;
			if (FirstDistinctAdjacent(next, last, -1) is { } adjacent)
			{
				var snapped = SnapEndpointToBoundary(adjacent, next[last], dst, true);
				if (!ReferenceEquals(snapped, next[last]))
				{
					next = [.. next.GetRange(0, last), snapped];
				}
			}

			next = CollapseOwnBorderStub(next, dst, false);
		}

		var straightCleared = ClearStraightEndpointCornerConnections(next, srcRect, dstRect);
		if (!ReferenceEquals(straightCleared, next) || next.Count == 2)
		{
			return straightCleared;
		}

		if (srcRect is { } srcAgain)
		{
			next = ClearEndpointCornerConnection(next, srcAgain, true);
		}

		if (dstRect is { } dstAgain)
		{
			next = ClearEndpointCornerConnection(next, dstAgain, false);
		}

		return next;
	}

	/// <summary><c>prepareEdgeEndpointsForRenderer</c>.</summary>
	public static void PrepareEdgeEndpointsForRenderer(List<SwimlaneEdge> edges, SwimlaneNodeMap nodeByIdMap)
	{
		foreach (var edge in edges)
		{
			if (EndpointContextFor(edge, nodeByIdMap, 2) is not { } context)
			{
				continue;
			}

			var input = DedupeConsecutivePoints(context.Points, Eps);
			var newPts = SnapAndCollapseEndpoints(input, context.SrcRect, context.DstRect);
			if (newPts.Count < 3)
			{
				context.Edge.Points = newPts;
				continue;
			}

			var duplicated = new List<SwimlanePoint> { newPts[0], newPts[0].Copy() };
			duplicated.AddRange(newPts.GetRange(1, newPts.Count - 2));
			duplicated.Add(newPts[^1]);
			duplicated.Add(newPts[^1].Copy());
			context.Edge.Points = duplicated;
		}
	}
}
