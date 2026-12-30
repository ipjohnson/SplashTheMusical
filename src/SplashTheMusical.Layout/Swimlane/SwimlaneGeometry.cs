using InauguralSwim;
using SplashTheMusical.Layout.Paths;

namespace SplashTheMusical.Layout.Swimlane;

/// <summary>A face of a node: <c>RectSide</c> and the router's <c>OrthogonalSide</c>.</summary>
internal enum SwimlaneSide
{
	Top,
	Bottom,
	Left,
	Right,
}

/// <summary><c>RectEntry</c>: a node's box by its id.</summary>
internal sealed class SwimlaneRectEntry(string id, SwimlaneRect rect)
{
	public string Id { get; } = id;

	public SwimlaneRect Rect { get; } = rect;
}

/// <summary><c>NodeBoundsInfo</c>: a node's centre and box.</summary>
internal sealed class SwimlaneNodeBounds(string id, double cx, double cy, SwimlaneRect rect)
{
	public string Id { get; } = id;

	public double Cx { get; } = cx;

	public double Cy { get; } = cy;

	public SwimlaneRect Rect { get; } = rect;
}

/// <summary><c>NodePairGeometry</c>: the boxes of an edge's two nodes, and whether their centres share an axis.</summary>
internal sealed class SwimlaneNodePair(string srcId, string dstId, SwimlaneNodeBounds srcInfo, SwimlaneNodeBounds dstInfo,
	bool collinearX, bool collinearY)
{
	public string SrcId { get; } = srcId;

	public string DstId { get; } = dstId;

	public SwimlaneNodeBounds SrcInfo { get; } = srcInfo;

	public SwimlaneNodeBounds DstInfo { get; } = dstInfo;

	public bool CollinearX { get; } = collinearX;

	public bool CollinearY { get; } = collinearY;
}

/// <summary><c>LayoutNodeRect</c>: the box of a node that is not a group.</summary>
internal sealed class SwimlaneLayoutNodeRect(string nodeId, SwimlaneRect rect)
{
	public string NodeId { get; } = nodeId;

	public SwimlaneRect Rect { get; } = rect;
}

/// <summary><c>ThreeSegmentRoute</c>: a route of four points, horizontal-vertical-horizontal or the other way.</summary>
internal sealed class SwimlaneThreeSegmentRoute(bool hvh, SwimlanePoint p0, SwimlanePoint p1, SwimlanePoint p2, SwimlanePoint p3)
{
	public bool Hvh { get; } = hvh;

	public SwimlanePoint P0 { get; } = p0;

	public SwimlanePoint P1 { get; } = p1;

	public SwimlanePoint P2 { get; } = p2;

	public SwimlanePoint P3 { get; } = p3;
}

/// <summary><c>OrthogonalSegment</c>: an axis-aligned segment of a route, from its point at <see cref="Index"/>.</summary>
internal readonly struct SwimlaneSegment(int index, SwimlanePoint a, SwimlanePoint b, bool horizontal, bool vertical)
{
	public int Index { get; } = index;

	public SwimlanePoint A { get; } = a;

	public SwimlanePoint B { get; } = b;

	public bool Horizontal { get; } = horizontal;

	public bool Vertical { get; } = vertical;
}

/// <summary>A route's segments without consecutive repeats, and the points where it turns.</summary>
internal sealed class SwimlaneRouteShape(List<SwimlaneSegment> segments, List<SwimlanePoint> bends)
{
	public List<SwimlaneSegment> Segments { get; } = segments;

	public List<SwimlanePoint> Bends { get; } = bends;
}

/// <summary>
/// mermaid 12.3.0's <c>swimlanes/direction/geometry.ts</c>, the helpers the swimlane router's cleanup passes share.
/// </summary>
internal static class SwimlaneGeometry
{
	public const double Epsilon = 1e-3;

	public static bool IsHorizontalSide(SwimlaneSide side) => side is SwimlaneSide.Left or SwimlaneSide.Right;

	/// <summary><c>Math.sign</c>, which keeps NaN and the sign of zero where .NET's throws on NaN.</summary>
	public static double Sign(double value) => value > 0 ? 1 : value < 0 ? -1 : value;

	/// <summary><c>toFixed</c>, for the keys mermaid builds of numbers.</summary>
	public static string ToFixed(double value, int digits) => JsNumber.ToFixed(value, digits);

	private static (double Cx, double Cy, SwimlaneRect Rect)? MeasuredNodeRect(SwimlaneNode node)
	{
		var cx = node.X ?? 0;
		var cy = node.Y ?? 0;
		var width = node.Width ?? 0;
		var height = node.Height ?? 0;
		return width > 0 && height > 0 ? (cx, cy, RectFromCenterSize(cx, cy, width, height)) : null;
	}

	private static SwimlaneNodeBounds? NodeBoundsInfoFor(SwimlaneNode node)
	{
		if (node.IsGroup || MeasuredNodeRect(node) is not { } measured)
		{
			return null;
		}

		return new SwimlaneNodeBounds(node.Id, measured.Cx, measured.Cy, measured.Rect);
	}

	public static bool SamePoint(SwimlanePoint a, SwimlanePoint b, double epsilon = Epsilon) =>
		Math.Abs(a.X - b.X) < epsilon && Math.Abs(a.Y - b.Y) < epsilon;

	public static bool SameX(SwimlanePoint a, SwimlanePoint b, double epsilon = Epsilon) => Math.Abs(a.X - b.X) < epsilon;

	public static bool SameY(SwimlanePoint a, SwimlanePoint b, double epsilon = Epsilon) => Math.Abs(a.Y - b.Y) < epsilon;

	public static bool IsHorizontalSegment(SwimlanePoint a, SwimlanePoint b, double epsilon = Epsilon) =>
		SameY(a, b, epsilon) && Math.Abs(a.X - b.X) > epsilon;

	public static bool IsVerticalSegment(SwimlanePoint a, SwimlanePoint b, double epsilon = Epsilon) =>
		SameX(a, b, epsilon) && Math.Abs(a.Y - b.Y) > epsilon;

	public static double OverlapLength(double a1, double a2, double b1, double b2) =>
		Math.Max(0, Math.Min(Math.Max(a1, a2), Math.Max(b1, b2)) - Math.Max(Math.Min(a1, a2), Math.Min(b1, b2)));

	public static double SameAxisSegmentOverlapLength(SwimlaneSegment a, SwimlaneSegment b, double epsilon = Epsilon)
	{
		if (a.Horizontal && b.Horizontal && SameY(a.A, b.A, epsilon))
		{
			return OverlapLength(a.A.X, a.B.X, b.A.X, b.B.X);
		}

		if (a.Vertical && b.Vertical && SameX(a.A, b.A, epsilon))
		{
			return OverlapLength(a.A.Y, a.B.Y, b.A.Y, b.B.Y);
		}

		return 0;
	}

	public static List<SwimlaneSegment> OrthogonalSegmentsForPoints(IReadOnlyList<SwimlanePoint> points, double epsilon = Epsilon)
	{
		var result = new List<SwimlaneSegment>(Math.Max(0, points.Count - 1));
		for (var i = 0; i < points.Count - 1; i++)
		{
			var a = points[i];
			var b = points[i + 1];
			var horizontal = IsHorizontalSegment(a, b, epsilon);
			var vertical = IsVerticalSegment(a, b, epsilon);
			if (horizontal || vertical)
			{
				result.Add(new SwimlaneSegment(i, a, b, horizontal, vertical));
			}
		}

		return result;
	}

	public static int CountOrthogonalBends(IReadOnlyList<SwimlanePoint> points, double epsilon = Epsilon)
	{
		// The bends between consecutive segments of OrthogonalSegmentsForPoints, counted without building the list.
		var bends = 0;
		bool? previousHorizontal = null;
		for (var i = 0; i < points.Count - 1; i++)
		{
			var horizontal = IsHorizontalSegment(points[i], points[i + 1], epsilon);
			if (!horizontal && !IsVerticalSegment(points[i], points[i + 1], epsilon))
			{
				continue;
			}

			if (previousHorizontal is { } previous && previous != horizontal)
			{
				bends++;
			}

			previousHorizontal = horizontal;
		}

		return bends;
	}

	/// <summary>
	/// The segments of a route without consecutive repeats and the points where it bends, which
	/// <see cref="RoutesTouchAtBend(SwimlaneRouteShape, SwimlaneRouteShape, double)"/> compares.
	/// </summary>
	public static SwimlaneRouteShape RouteShape(IReadOnlyList<SwimlanePoint> points)
	{
		var segments = OrthogonalSegmentsForPoints(DedupeConsecutivePoints(points));
		return new SwimlaneRouteShape(segments, BendPoints(segments));
	}

	private static List<SwimlanePoint> BendPoints(List<SwimlaneSegment> segments)
	{
		var result = new List<SwimlanePoint>();
		for (var i = 1; i < segments.Count; i++)
		{
			if (segments[i - 1].Horizontal != segments[i].Horizontal)
			{
				result.Add(segments[i].A);
			}
		}

		return result;
	}

	/// <summary><c>distanceToSegment(p, segment) &lt; tolerance</c>.</summary>
	private static bool DistanceToSegmentIsBelow(SwimlanePoint p, SwimlaneSegment segment, double tolerance)
	{
		var dx = Math.Max(Math.Max(Math.Min(segment.A.X, segment.B.X) - p.X, 0), p.X - Math.Max(segment.A.X, segment.B.X));
		var dy = Math.Max(Math.Max(Math.Min(segment.A.Y, segment.B.Y) - p.Y, 0), p.Y - Math.Max(segment.A.Y, segment.B.Y));
		// JsMath.Hypot is never below the larger of its arguments, so it is needed only when both are under the tolerance.
		return dx < tolerance && dy < tolerance && JsMath.Hypot(dx, dy) < tolerance;
	}

	/// <summary>True when a bend of one route lies within <paramref name="tolerance"/> of the other route.</summary>
	public static bool RoutesTouchAtBend(IReadOnlyList<SwimlanePoint> first, IReadOnlyList<SwimlanePoint> second, double tolerance) =>
		RoutesTouchAtBend(RouteShape(first), RouteShape(second), tolerance);

	/// <summary><see cref="RoutesTouchAtBend(IReadOnlyList{SwimlanePoint}, IReadOnlyList{SwimlanePoint}, double)"/> of two shapes made once.</summary>
	public static bool RoutesTouchAtBend(SwimlaneRouteShape first, SwimlaneRouteShape second, double tolerance)
	{
		static bool Touches(SwimlaneRouteShape bendsOf, SwimlaneRouteShape path, double tolerance)
		{
			foreach (var bend in bendsOf.Bends)
			{
				foreach (var segment in path.Segments)
				{
					if (DistanceToSegmentIsBelow(bend, segment, tolerance))
					{
						return true;
					}
				}
			}

			return false;
		}

		return Touches(first, second, tolerance) || Touches(second, first, tolerance);
	}

	/// <summary>True when <see cref="DedupeConsecutivePoints"/> keeps every point.</summary>
	public static bool HasNoConsecutiveRepeats(IReadOnlyList<SwimlanePoint> points, double epsilon = Epsilon)
	{
		for (var i = 1; i < points.Count; i++)
		{
			if (SamePoint(points[i - 1], points[i], epsilon))
			{
				return false;
			}
		}

		return true;
	}

	/// <summary>The points without consecutive repeats, each a new object.</summary>
	public static List<SwimlanePoint> DedupeConsecutivePoints(IReadOnlyList<SwimlanePoint> points, double epsilon = Epsilon)
	{
		var result = new List<SwimlanePoint>(points.Count);
		foreach (var point in points)
		{
			if (result.Count == 0 || !SamePoint(result[^1], point, epsilon))
			{
				result.Add(point.Copy());
			}
		}

		return result;
	}

	public static SwimlaneThreeSegmentRoute? ClassifyThreeSegmentRoute(IReadOnlyList<SwimlanePoint>? points, double epsilon = Epsilon)
	{
		if (points is not { Count: 4 })
		{
			return null;
		}

		var (p0, p1, p2, p3) = (points[0], points[1], points[2], points[3]);
		if (IsHorizontalSegment(p0, p1, epsilon) && IsVerticalSegment(p1, p2, epsilon) && IsHorizontalSegment(p2, p3, epsilon))
		{
			return new SwimlaneThreeSegmentRoute(true, p0, p1, p2, p3);
		}

		return IsVerticalSegment(p0, p1, epsilon) && IsHorizontalSegment(p1, p2, epsilon) && IsVerticalSegment(p2, p3, epsilon)
			? new SwimlaneThreeSegmentRoute(false, p0, p1, p2, p3)
			: null;
	}

	public static bool SegmentBoundsOverlapRect(SwimlanePoint a, SwimlanePoint b, SwimlaneRect rect, double buffer = 0)
	{
		var segMinX = Math.Min(a.X, b.X);
		var segMaxX = Math.Max(a.X, b.X);
		var segMinY = Math.Min(a.Y, b.Y);
		var segMaxY = Math.Max(a.Y, b.Y);
		return segMaxX > rect.Left - buffer && segMinX < rect.Right + buffer && segMaxY > rect.Top - buffer && segMinY < rect.Bottom + buffer;
	}

	public static bool PointInsideRect(SwimlanePoint point, SwimlaneRect rect, double buffer = 0) =>
		point.X > rect.Left + buffer && point.X < rect.Right - buffer && point.Y > rect.Top + buffer && point.Y < rect.Bottom - buffer;

	public static bool RectContainsRect(SwimlaneRect outer, SwimlaneRect inner) =>
		outer.Left <= inner.Left && outer.Right >= inner.Right && outer.Top <= inner.Top && outer.Bottom >= inner.Bottom;

	public static bool RectsOverlap(SwimlaneRect a, SwimlaneRect b) =>
		a.Left < b.Right && a.Right > b.Left && a.Top < b.Bottom && a.Bottom > b.Top;

	public static SwimlaneRect InflateRect(SwimlaneRect rect, double margin) =>
		new(rect.Left - margin, rect.Right + margin, rect.Top - margin, rect.Bottom + margin);

	public static SwimlaneRect RectFromCenterSize(double cx, double cy, double width, double height) =>
		new(cx - (width / 2), cx + (width / 2), cy - (height / 2), cy + (height / 2));

	public static SwimlaneRect? RectOfNodeBounds(SwimlaneNode node)
	{
		var measured = MeasuredNodeRect(node);
		return measured is null ? null : measured.Value.Rect;
	}

	public static SwimlanePoint PortForRectSide(SwimlaneNodeBounds node, SwimlaneSide side) => side switch
	{
		SwimlaneSide.Top => new(node.Cx, node.Rect.Top),
		SwimlaneSide.Bottom => new(node.Cx, node.Rect.Bottom),
		SwimlaneSide.Left => new(node.Rect.Left, node.Cy),
		_ => new(node.Rect.Right, node.Cy),
	};

	public static List<SwimlanePoint>? BuildOrthogonalPortPath(SwimlanePoint src, SwimlaneSide srcSide, SwimlanePoint dst, SwimlaneSide dstSide, double anchor,
		double epsilon = Epsilon)
	{
		var srcH = IsHorizontalSide(srcSide);
		var dstH = IsHorizontalSide(dstSide);
		if (srcH && dstH)
		{
			var opposingDir = (srcSide == SwimlaneSide.Right && dstSide == SwimlaneSide.Left && src.X < dst.X)
				|| (srcSide == SwimlaneSide.Left && dstSide == SwimlaneSide.Right && src.X > dst.X);
			if (opposingDir)
			{
				if (SameY(src, dst, epsilon))
				{
					return [src, dst];
				}

				var midX = (src.X + dst.X) / 2;
				return [src, new(midX, src.Y), new(midX, dst.Y), dst];
			}

			if (srcSide == dstSide)
			{
				if (SameY(src, dst, epsilon))
				{
					return null;
				}

				var intX = srcSide == SwimlaneSide.Left ? Math.Min(src.X, dst.X) - anchor : Math.Max(src.X, dst.X) + anchor;
				return [src, new(intX, src.Y), new(intX, dst.Y), dst];
			}

			return null;
		}

		if (!srcH && !dstH)
		{
			if (srcSide == dstSide)
			{
				if (SameX(src, dst, epsilon))
				{
					return null;
				}

				var intY = srcSide == SwimlaneSide.Top ? Math.Min(src.Y, dst.Y) - anchor : Math.Max(src.Y, dst.Y) + anchor;
				return [src, new(src.X, intY), new(dst.X, intY), dst];
			}

			var sameDir = (srcSide == SwimlaneSide.Bottom && dstSide == SwimlaneSide.Top && src.Y < dst.Y)
				|| (srcSide == SwimlaneSide.Top && dstSide == SwimlaneSide.Bottom && src.Y > dst.Y);
			if (!sameDir)
			{
				return null;
			}

			if (SameX(src, dst, epsilon))
			{
				return [src, dst];
			}

			var midY = (src.Y + dst.Y) / 2;
			return [src, new(src.X, midY), new(dst.X, midY), dst];
		}

		if (srcH && !dstH)
		{
			var sameDirSrc = (srcSide == SwimlaneSide.Right && dst.X > src.X) || (srcSide == SwimlaneSide.Left && dst.X < src.X);
			var sameDirDst = (dstSide == SwimlaneSide.Top && src.Y < dst.Y) || (dstSide == SwimlaneSide.Bottom && src.Y > dst.Y);
			return sameDirSrc && sameDirDst ? [src, new(dst.X, src.Y), dst] : null;
		}

		var verticalSrc = (srcSide == SwimlaneSide.Bottom && dst.Y > src.Y) || (srcSide == SwimlaneSide.Top && dst.Y < src.Y);
		var horizontalDst = (dstSide == SwimlaneSide.Left && src.X < dst.X) || (dstSide == SwimlaneSide.Right && src.X > dst.X);
		return verticalSrc && horizontalDst ? [src, new(src.X, dst.Y), dst] : null;
	}

	public static List<SwimlanePoint> BuildSameSideTrackPath(SwimlanePoint src, SwimlaneSide side, SwimlanePoint dst, double track) =>
		IsHorizontalSide(side)
			? [src, new(track, src.Y), new(track, dst.Y), dst]
			: [src, new(src.X, track), new(dst.X, track), dst];

	public static (Dictionary<string, SwimlaneNodeBounds> NodeInfoById, List<SwimlaneRectEntry> RealNodeRects) CollectRealNodeBounds(IEnumerable<SwimlaneNode> nodes)
	{
		var nodeInfoById = new Dictionary<string, SwimlaneNodeBounds>(StringComparer.Ordinal);
		var realNodeRects = new List<SwimlaneRectEntry>();
		foreach (var node in nodes)
		{
			if (node.IsEdgeLabel || NodeBoundsInfoFor(node) is not { } info)
			{
				continue;
			}

			nodeInfoById[info.Id] = info;
			realNodeRects.Add(new SwimlaneRectEntry(info.Id, info.Rect));
		}

		return (nodeInfoById, realNodeRects);
	}

	public static (List<SwimlaneRectEntry> RealNodeRects, List<SwimlaneRectEntry> LabelNodeRects) CollectNodeRectEntries(IEnumerable<SwimlaneNode> nodes)
	{
		var realNodeRects = new List<SwimlaneRectEntry>();
		var labelNodeRects = new List<SwimlaneRectEntry>();
		foreach (var node in nodes)
		{
			if (NodeBoundsInfoFor(node) is not { } info)
			{
				continue;
			}

			(node.IsEdgeLabel ? labelNodeRects : realNodeRects).Add(new SwimlaneRectEntry(info.Id, info.Rect));
		}

		return (realNodeRects, labelNodeRects);
	}

	public static List<SwimlaneLayoutNodeRect> CollectLayoutNodeRects(IEnumerable<SwimlaneNode> nodes, bool includeEdgeLabels = true)
	{
		var result = new List<SwimlaneLayoutNodeRect>();
		foreach (var node in nodes)
		{
			if (node.IsGroup || (!includeEdgeLabels && node.IsEdgeLabel))
			{
				continue;
			}

			result.Add(new SwimlaneLayoutNodeRect(node.Id, RectFromCenterSize(node.X ?? 0, node.Y ?? 0, node.Width ?? 0, node.Height ?? 0)));
		}

		return result;
	}

	public static SwimlaneNodePair? GetNodePairGeometry(SwimlaneEdge edge, Dictionary<string, SwimlaneNodeBounds> nodeInfoById, double epsilon = Epsilon)
	{
		if (string.IsNullOrEmpty(edge.Start) || string.IsNullOrEmpty(edge.End)
			|| !nodeInfoById.TryGetValue(edge.Start, out var srcInfo) || !nodeInfoById.TryGetValue(edge.End, out var dstInfo))
		{
			return null;
		}

		return new SwimlaneNodePair(edge.Start, edge.End, srcInfo, dstInfo, Math.Abs(srcInfo.Cx - dstInfo.Cx) < epsilon,
			Math.Abs(srcInfo.Cy - dstInfo.Cy) < epsilon);
	}

	private static bool Includes(IReadOnlyList<string> ids, string id)
	{
		for (var i = 0; i < ids.Count; i++)
		{
			if (ids[i] == id)
			{
				return true;
			}
		}

		return false;
	}

	public static bool SegmentHitsAnyRect(SwimlanePoint a, SwimlanePoint b, IEnumerable<SwimlaneRectEntry> rects, IReadOnlyList<string>? excludeIds = null,
		double shrink = 0)
	{
		foreach (var entry in rects)
		{
			if (excludeIds is not null && Includes(excludeIds, entry.Id))
			{
				continue;
			}

			if (SegmentBoundsOverlapRect(a, b, entry.Rect, -shrink))
			{
				return true;
			}
		}

		return false;
	}

	public static bool OrthogonalSegmentsCross(SwimlanePoint a1, SwimlanePoint b1, SwimlanePoint a2, SwimlanePoint b2, double epsilon = Epsilon,
		double endpointTolerance = 1e-6)
	{
		var s1H = SameY(a1, b1, epsilon);
		var s1V = SameX(a1, b1, epsilon);
		var s2H = SameY(a2, b2, epsilon);
		var s2V = SameX(a2, b2, epsilon);
		if ((s1H && s2H) || (s1V && s2V))
		{
			return false;
		}

		if (!(s1H || s1V) || !(s2H || s2V))
		{
			return false;
		}

		var (ha, hb) = s1H ? (a1, b1) : (a2, b2);
		var (va, vb) = s1V ? (a1, b1) : (a2, b2);
		var hY = ha.Y;
		var hX1 = Math.Min(ha.X, hb.X);
		var hX2 = Math.Max(ha.X, hb.X);
		var vX = va.X;
		var vY1 = Math.Min(va.Y, vb.Y);
		var vY2 = Math.Max(va.Y, vb.Y);
		if (vX < hX1 || vX > hX2 || hY < vY1 || hY > vY2)
		{
			return false;
		}

		var matchesHorizEndpoint = (Math.Abs(vX - ha.X) < endpointTolerance && Math.Abs(hY - ha.Y) < endpointTolerance)
			|| (Math.Abs(vX - hb.X) < endpointTolerance && Math.Abs(hY - hb.Y) < endpointTolerance);
		var matchesVertEndpoint = (Math.Abs(vX - va.X) < endpointTolerance && Math.Abs(hY - va.Y) < endpointTolerance)
			|| (Math.Abs(vX - vb.X) < endpointTolerance && Math.Abs(hY - vb.Y) < endpointTolerance);
		return !(matchesHorizEndpoint && matchesVertEndpoint);
	}

	public static bool SameAxisSegmentsOverlap(SwimlanePoint a1, SwimlanePoint b1, SwimlanePoint a2, SwimlanePoint b2, double epsilon = Epsilon)
	{
		var s1H = SameY(a1, b1, epsilon);
		var s1V = SameX(a1, b1, epsilon);
		var s2H = SameY(a2, b2, epsilon);
		var s2V = SameX(a2, b2, epsilon);
		if (s1V && s2V && SameX(a1, a2, epsilon))
		{
			return OverlapLength(a1.Y, b1.Y, a2.Y, b2.Y) > epsilon;
		}

		if (s1H && s2H && SameY(a1, a2, epsilon))
		{
			return OverlapLength(a1.X, b1.X, a2.X, b2.X) > epsilon;
		}

		return false;
	}

	public static bool SegmentConflictsWithAnyEdge(SwimlanePoint a, SwimlanePoint b, IEnumerable<SwimlaneEdge> edges, SwimlaneEdge? excludeEdge = null,
		double epsilon = Epsilon, bool skipDegenerateOther = false)
	{
		foreach (var other in edges)
		{
			if (ReferenceEquals(other, excludeEdge) || other.IsLayoutOnly || other.Points is not { Count: >= 2 } points)
			{
				continue;
			}

			for (var i = 0; i < points.Count - 1; i++)
			{
				var oa = points[i];
				var ob = points[i + 1];
				if (skipDegenerateOther && SamePoint(oa, ob, epsilon))
				{
					continue;
				}

				if (OrthogonalSegmentsCross(a, b, oa, ob, epsilon) || SameAxisSegmentsOverlap(a, b, oa, ob, epsilon))
				{
					return true;
				}
			}
		}

		return false;
	}

	public static bool OrthogonalSegmentsStrictlyCross(SwimlanePoint a1, SwimlanePoint b1, SwimlanePoint a2, SwimlanePoint b2, double epsilon = Epsilon)
	{
		var aHoriz = SameY(a1, b1, epsilon);
		var aVert = SameX(a1, b1, epsilon);
		var bHoriz = SameY(a2, b2, epsilon);
		var bVert = SameX(a2, b2, epsilon);
		if (!((aHoriz && bVert) || (aVert && bHoriz)))
		{
			return false;
		}

		var (ha, hb) = aHoriz ? (a1, b1) : (a2, b2);
		var (va, vb) = aHoriz ? (a2, b2) : (a1, b1);
		var hY = ha.Y;
		var hXmin = Math.Min(ha.X, hb.X);
		var hXmax = Math.Max(ha.X, hb.X);
		var vX = va.X;
		var vYmin = Math.Min(va.Y, vb.Y);
		var vYmax = Math.Max(va.Y, vb.Y);
		return vX > hXmin + epsilon && vX < hXmax - epsilon && hY > vYmin + epsilon && hY < vYmax - epsilon;
	}

	private static bool StrictlyBetween(double value, double a, double b)
	{
		var lo = Math.Min(a, b);
		var hi = Math.Max(a, b);
		return value > lo + Epsilon && value < hi - Epsilon;
	}

	private static bool IsCollinearIntermediate(SwimlanePoint prev, SwimlanePoint cur, SwimlanePoint next)
	{
		if (SameX(prev, cur) && SameX(cur, next))
		{
			return StrictlyBetween(cur.Y, prev.Y, next.Y);
		}

		if (SameY(prev, cur) && SameY(cur, next))
		{
			return StrictlyBetween(cur.X, prev.X, next.X);
		}

		return false;
	}

	private static (List<SwimlanePoint> Points, bool Changed) SimplifyPolylineOnce(List<SwimlanePoint> points)
	{
		var changed = false;
		var output = new List<SwimlanePoint>();
		for (var i = 0; i < points.Count; i++)
		{
			var prev = output.Count > 0 ? output[^1] : null;
			var cur = points[i];
			var next = i + 1 < points.Count ? points[i + 1] : null;
			if (prev is not null && next is not null)
			{
				if (SamePoint(prev, next))
				{
					i++;
					changed = true;
					continue;
				}

				if (IsCollinearIntermediate(prev, cur, next))
				{
					changed = true;
					continue;
				}
			}

			output.Add(cur);
		}

		return (output, changed);
	}

	/// <summary><c>orthogonalizePolyline</c>: an L bend inserted at each diagonal step, and consecutive repeats removed.</summary>
	public static List<SwimlanePoint> OrthogonalizePolyline(List<SwimlanePoint> pts)
	{
		var cleaned = new List<SwimlanePoint> { pts[0] };
		for (var i = 1; i < pts.Count; i++)
		{
			var prev = cleaned[^1];
			var curr = pts[i];
			if (!SameX(prev, curr) && !SameY(prev, curr))
			{
				var incomingVertical = cleaned.Count >= 2 && SameX(cleaned[^2], prev);
				cleaned.Add(incomingVertical ? new SwimlanePoint(prev.X, curr.Y) : new SwimlanePoint(curr.X, prev.Y));
			}

			cleaned.Add(curr);
		}

		var deduped = new List<SwimlanePoint>();
		foreach (var p in cleaned)
		{
			if (deduped.Count == 0 || !SamePoint(deduped[^1], p))
			{
				deduped.Add(p);
			}
		}

		return deduped;
	}

	/// <summary>
	/// True when <see cref="SimplifyPolyline"/> keeps every point: its first pass changes nothing, so it returns the same
	/// points in a new list.
	/// </summary>
	public static bool IsSimplified(IReadOnlyList<SwimlanePoint> pts)
	{
		for (var i = 1; i < pts.Count - 1; i++)
		{
			if (SamePoint(pts[i - 1], pts[i + 1]) || IsCollinearIntermediate(pts[i - 1], pts[i], pts[i + 1]))
			{
				return false;
			}
		}

		return true;
	}

	/// <summary><c>simplifyPolyline</c>. A route of fewer than three points comes back as the same list.</summary>
	public static List<SwimlanePoint> SimplifyPolyline(List<SwimlanePoint> pts)
	{
		if (pts.Count < 3)
		{
			return pts;
		}

		var work = new List<SwimlanePoint>(pts);
		for (var guard = 0; guard < 32; guard++)
		{
			var (points, changed) = SimplifyPolylineOnce(work);
			work = points;
			if (!changed)
			{
				break;
			}
		}

		return work;
	}
}
