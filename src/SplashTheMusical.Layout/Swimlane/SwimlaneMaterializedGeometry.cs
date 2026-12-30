using SplashTheMusical.Layout.Dagre;
using static SplashTheMusical.Layout.Swimlane.SwimlaneGeometry;

namespace SplashTheMusical.Layout.Swimlane;

/// <summary>
/// The cleanup passes of mermaid 12.3.0's <c>swimlanes/direction/materializedGeometry.ts</c> that reshape routed
/// edges before and after the renderer's endpoints are materialized. The title band passes of the same file are
/// <see cref="SwimlaneTitleBands"/>.
/// </summary>
internal static partial class SwimlaneMaterializedGeometry
{
	private const double EpsLocal = 1e-3;
	private const double MinShared = 8;

	private static List<SwimlaneSegment> SegmentsFor(IReadOnlyList<SwimlanePoint> points) => OrthogonalSegmentsForPoints(points);

	private static bool OrthogonallyAligned(SwimlanePoint a, SwimlanePoint b) => SameX(a, b, EpsLocal) || SameY(a, b, EpsLocal);

	private static List<SwimlaneEdge> VisibleEdges(List<SwimlaneEdge> edges)
	{
		var visible = new List<SwimlaneEdge>(edges.Count);
		foreach (var edge in edges)
		{
			if (!edge.IsLayoutOnly)
			{
				visible.Add(edge);
			}
		}

		return visible;
	}

	private static List<SwimlanePoint> CopyPoints(List<SwimlanePoint> points)
	{
		var copy = new List<SwimlanePoint>(points.Count);
		foreach (var point in points)
		{
			copy.Add(point.Copy());
		}

		return copy;
	}

	// The least top and greatest bottom of the rects, or their least left and greatest right, as Enumerable.Min and Max
	// treat NaN: any NaN makes the least NaN, and the greatest is NaN only when every value is.
	private static (double Low, double High) Extent(List<SwimlaneRectEntry> rects, bool topAndBottom)
	{
		var low = topAndBottom ? rects[0].Rect.Top : rects[0].Rect.Left;
		var high = topAndBottom ? rects[0].Rect.Bottom : rects[0].Rect.Right;
		for (var i = 1; i < rects.Count; i++)
		{
			var rect = rects[i].Rect;
			var lo = topAndBottom ? rect.Top : rect.Left;
			var hi = topAndBottom ? rect.Bottom : rect.Right;
			if (lo < low || double.IsNaN(lo))
			{
				low = lo;
			}

			if (hi > high || double.IsNaN(high))
			{
				high = hi;
			}
		}

		return (low, high);
	}

	private static List<string> EndpointIds(SwimlaneEdge edge)
	{
		var ids = new List<string>();
		if (!string.IsNullOrEmpty(edge.Start))
		{
			ids.Add(edge.Start);
		}

		if (!string.IsNullOrEmpty(edge.End))
		{
			ids.Add(edge.End);
		}

		return ids;
	}

	private sealed class TerminalLane(SwimlaneEdge edge, string nodeId, bool atStart, bool vertical, double coord, double min,
		double max, SwimlanePoint boundary, SwimlanePoint railEnd, SwimlaneRect rect)
	{
		public SwimlaneEdge Edge { get; } = edge;

		public string NodeId { get; } = nodeId;

		public bool AtStart { get; } = atStart;

		public bool Vertical { get; } = vertical;

		public double Coord { get; } = coord;

		public double Min { get; } = min;

		public double Max { get; } = max;

		public SwimlanePoint Boundary { get; } = boundary;

		public SwimlanePoint RailEnd { get; } = railEnd;

		public SwimlaneRect Rect { get; } = rect;
	}

	/// <summary>
	/// <c>separateSharedRenderedTerminalLanes</c>: where two edges leave or enter one face of a node on the same track,
	/// or on nearby tracks of the same face, one of them moves its terminal rail sideways.
	/// </summary>
	public static void SeparateSharedRenderedTerminalLanes(List<SwimlaneEdge> edges, SwimlaneNodeMap nodeByIdMap)
	{
		const double minFaceClearance = 16;
		const double trackShift = 7;

		static SwimlanePoint RectIntersect(SwimlaneNode node, SwimlanePoint point)
		{
			var x = node.X ?? 0;
			var y = node.Y ?? 0;
			var dx = point.X - x;
			var dy = point.Y - y;
			var w = (node.Width ?? 0) / 2;
			var h = (node.Height ?? 0) / 2;
			if (Math.Abs(dy) * w > Math.Abs(dx) * h)
			{
				if (dy < 0)
				{
					h = -h;
				}

				return new SwimlanePoint(x + (dy == 0 ? 0 : h * dx / dy), y + h);
			}

			if (dx < 0)
			{
				w = -w;
			}

			return new SwimlanePoint(x + w, y + (dx == 0 ? 0 : w * dy / dx));
		}

		// The edge's points, or the points a candidate would give it.
		TerminalLane? TerminalLaneFor(SwimlaneEdge edge, List<SwimlanePoint>? routePoints, bool atStart)
		{
			var points = DedupeConsecutivePoints(routePoints ?? []);
			if (points.Count < 2)
			{
				return null;
			}

			var nodeId = atStart ? edge.Start : edge.End;
			var node = string.IsNullOrEmpty(nodeId) ? null : nodeByIdMap.Get(nodeId);
			var rect = node is null ? null : RectOfNodeBounds(node);
			if (node is null || string.IsNullOrEmpty(nodeId) || rect is not { } r)
			{
				return null;
			}

			var endpoint = atStart ? points[0] : points[^1];
			var adjacent = atStart ? points[1] : points[^2];
			var boundary = RectIntersect(node, endpoint);
			var railEnd = endpoint;
			if (OrthogonallyAligned(adjacent, boundary))
			{
				railEnd = adjacent;
			}

			if (SameX(boundary, railEnd, EpsLocal))
			{
				return new TerminalLane(edge, nodeId, atStart, true, boundary.X, Math.Min(boundary.Y, railEnd.Y), Math.Max(boundary.Y, railEnd.Y),
					boundary, railEnd, r);
			}

			if (SameY(boundary, railEnd, EpsLocal))
			{
				return new TerminalLane(edge, nodeId, atStart, false, boundary.Y, Math.Min(boundary.X, railEnd.X), Math.Max(boundary.X, railEnd.X),
					boundary, railEnd, r);
			}

			return null;
		}

		static double ProjectedOverlapLength(TerminalLane a, TerminalLane b) => Math.Max(0, Math.Min(a.Max, b.Max) - Math.Max(a.Min, b.Min));

		static bool SameTerminalFace(TerminalLane a, TerminalLane b)
		{
			if (a.NodeId != b.NodeId || a.Vertical != b.Vertical)
			{
				return false;
			}

			if (!a.Vertical)
			{
				var aOnHorizontalFace = Math.Abs(a.Boundary.X - a.Rect.Left) < 1 || Math.Abs(a.Boundary.X - a.Rect.Right) < 1;
				return aOnHorizontalFace && SameX(a.Boundary, b.Boundary, 1);
			}

			var aOnVerticalFace = Math.Abs(a.Boundary.Y - a.Rect.Top) < 1 || Math.Abs(a.Boundary.Y - a.Rect.Bottom) < 1;
			return aOnVerticalFace && SameY(a.Boundary, b.Boundary, 1);
		}

		static bool ExactTerminalLaneConflict(TerminalLane a, TerminalLane b)
		{
			if (a.NodeId != b.NodeId || a.Vertical != b.Vertical)
			{
				return false;
			}

			var shared = ProjectedOverlapLength(a, b);
			return shared >= MinShared && Math.Abs(a.Coord - b.Coord) < 0.5;
		}

		static bool NearTerminalLaneConflict(TerminalLane a, TerminalLane b)
		{
			if (a.NodeId != b.NodeId || a.Vertical != b.Vertical || a.Vertical || a.AtStart == b.AtStart)
			{
				return false;
			}

			var shared = ProjectedOverlapLength(a, b);
			if (shared < MinShared)
			{
				return false;
			}

			var faceSpan = a.Rect.Bottom - a.Rect.Top;
			if (shared < faceSpan || shared > 2 * faceSpan)
			{
				return false;
			}

			return SameTerminalFace(a, b) && Math.Abs(a.Coord - b.Coord) < minFaceClearance;
		}

		static List<SwimlanePoint>? ShiftedCandidate(TerminalLane lane, double shift)
		{
			var points = DedupeConsecutivePoints(lane.Edge.Points ?? []);
			if (points.Count < 2)
			{
				return null;
			}

			var shiftedBoundary = lane.Vertical
				? new SwimlanePoint(lane.Boundary.X + shift, lane.Boundary.Y)
				: new SwimlanePoint(lane.Boundary.X, lane.Boundary.Y + shift);
			var shiftedRailEnd = lane.Vertical
				? new SwimlanePoint(lane.RailEnd.X + shift, lane.RailEnd.Y)
				: new SwimlanePoint(lane.RailEnd.X, lane.RailEnd.Y + shift);

			bool BoundaryStaysOnSameFace()
			{
				if (Math.Abs(lane.Boundary.Y - lane.Rect.Top) < 1 || Math.Abs(lane.Boundary.Y - lane.Rect.Bottom) < 1)
				{
					return SameY(shiftedBoundary, lane.Boundary, EpsLocal) && shiftedBoundary.X >= lane.Rect.Left + 1
						&& shiftedBoundary.X <= lane.Rect.Right - 1;
				}

				if (Math.Abs(lane.Boundary.X - lane.Rect.Left) < 1 || Math.Abs(lane.Boundary.X - lane.Rect.Right) < 1)
				{
					return SameX(shiftedBoundary, lane.Boundary, EpsLocal) && shiftedBoundary.Y >= lane.Rect.Top + 1
						&& shiftedBoundary.Y <= lane.Rect.Bottom - 1;
				}

				return false;
			}

			if (!BoundaryStaysOnSameFace())
			{
				return null;
			}

			if (lane.AtStart)
			{
				var railEndIsAdjacent = points.Count > 1 && SamePoint(points[1], lane.RailEnd, EpsLocal);
				var rest = points.GetRange(railEndIsAdjacent ? 2 : 1, points.Count - (railEndIsAdjacent ? 2 : 1));
				if (rest.Count > 0 && !OrthogonallyAligned(rest[0], shiftedRailEnd))
				{
					return null;
				}

				return [shiftedBoundary, shiftedRailEnd, .. rest];
			}

			var railEndIsBeforeLast = points.Count > 1 && SamePoint(points[^2], lane.RailEnd, EpsLocal);
			var before = points.GetRange(0, Math.Max(0, points.Count - (railEndIsBeforeLast ? 2 : 1)));
			if (before.Count > 0 && !OrthogonallyAligned(before[^1], shiftedRailEnd))
			{
				return null;
			}

			return [.. before, shiftedRailEnd, shiftedBoundary];
		}

		bool LaneIsStraightCollinearConnector(TerminalLane lane)
		{
			var edge = lane.Edge;
			var points = DedupeConsecutivePoints(edge.Points ?? []);
			if (points.Count != 2)
			{
				return false;
			}

			var start = string.IsNullOrEmpty(edge.Start) ? null : nodeByIdMap.Get(edge.Start);
			var end = string.IsNullOrEmpty(edge.End) ? null : nodeByIdMap.Get(edge.End);
			if (start is null || end is null)
			{
				return false;
			}

			var startX = start.X ?? 0;
			var startY = start.Y ?? 0;
			var endX = end.X ?? 0;
			var endY = end.Y ?? 0;
			var a = points[0];
			var b = points[1];
			return (SameY(a, b, EpsLocal) && Math.Abs(startY - endY) < 1 && Math.Abs(startX - endX) > 1)
				|| (SameX(a, b, EpsLocal) && Math.Abs(startX - endX) < 1 && Math.Abs(startY - endY) > 1);
		}

		double[] shifts = [-trackShift, trackShift, -2 * trackShift, 2 * trackShift, -3 * trackShift, 3 * trackShift];

		for (var iteration = 0; iteration < 8; iteration++)
		{
			var lanes = new List<TerminalLane>();
			foreach (var edge in edges)
			{
				if (edge.IsLayoutOnly)
				{
					continue;
				}

				if (TerminalLaneFor(edge, edge.Points, true) is { } startLane)
				{
					lanes.Add(startLane);
				}

				if (TerminalLaneFor(edge, edge.Points, false) is { } endLane)
				{
					lanes.Add(endLane);
				}
			}

			var fixedOne = false;
			for (var i = 0; i < lanes.Count && !fixedOne; i++)
			{
				for (var j = i + 1; j < lanes.Count && !fixedOne; j++)
				{
					var first = lanes[i];
					var second = lanes[j];
					if (ReferenceEquals(first.Edge, second.Edge) || !(ExactTerminalLaneConflict(first, second) || NearTerminalLaneConflict(first, second)))
					{
						continue;
					}

					var fixingNearConflict = !ExactTerminalLaneConflict(first, second);
					var candidates = new List<TerminalLane> { first, second };
					JsSort.Sort(candidates, (a, b) =>
					{
						var aPreservesStraight = LaneIsStraightCollinearConnector(a);
						var bPreservesStraight = LaneIsStraightCollinearConnector(b);
						if (aPreservesStraight != bPreservesStraight)
						{
							return (aPreservesStraight ? 1 : 0) - (bPreservesStraight ? 1 : 0);
						}

						return (!b.AtStart ? 1 : 0) - (!a.AtStart ? 1 : 0);
					});
					foreach (var lane in candidates)
					{
						foreach (var shift in shifts)
						{
							var candidate = ShiftedCandidate(lane, shift);
							if (candidate is null)
							{
								continue;
							}

							var nextLane = TerminalLaneFor(lane.Edge, candidate, lane.AtStart);
							if (nextLane is null || lanes.Exists(other => !ReferenceEquals(other.Edge, lane.Edge)
								&& (ExactTerminalLaneConflict(nextLane, other) || (fixingNearConflict && NearTerminalLaneConflict(nextLane, other)))))
							{
								continue;
							}

							lane.Edge.Points = candidate;
							fixedOne = true;
							break;
						}

						if (fixedOne)
						{
							break;
						}
					}
				}
			}

			if (!fixedOne)
			{
				return;
			}
		}
	}

	/// <summary>
	/// <c>collapseRedundantRectangularDoglegs</c>: a jog out and back to the same line is cut out of a route when the
	/// shorter route crosses no node, label or edge and shares no track.
	/// </summary>
	public static void CollapseRedundantRectangularDoglegs(List<SwimlaneEdge> edges, SwimlaneNodeMap nodeByIdMap)
	{
		const double buffer = 2;
		const int maxIterations = 8;
		var (realNodeRects, labelRects) = CollectNodeRectEntries(nodeByIdMap.Values);

		bool CandidateIsSafe(SwimlaneEdge edge, List<SwimlanePoint> candidate)
		{
			var candidateSegments = SegmentsFor(candidate);
			if (candidateSegments.Count != candidate.Count - 1)
			{
				return false;
			}

			var endpointIds = EndpointIds(edge);
			foreach (var segment in candidateSegments)
			{
				if (SegmentHitsAnyRect(segment.A, segment.B, realNodeRects, endpointIds, -buffer))
				{
					return false;
				}

				if (SegmentHitsAnyRect(segment.A, segment.B, labelRects, [], -buffer))
				{
					return false;
				}
			}

			foreach (var other in edges)
			{
				if (ReferenceEquals(other, edge) || other.IsLayoutOnly || other.Points is not { Count: >= 2 } otherPoints)
				{
					continue;
				}

				foreach (var candidateSegment in candidateSegments)
				{
					foreach (var otherSegment in SegmentsFor(DedupeConsecutivePoints(otherPoints)))
					{
						if (SameAxisSegmentOverlapLength(candidateSegment, otherSegment, 0.5) >= MinShared)
						{
							return false;
						}

						if (OrthogonalSegmentsStrictlyCross(candidateSegment.A, candidateSegment.B, otherSegment.A, otherSegment.B, EpsLocal))
						{
							return false;
						}
					}
				}
			}

			return true;
		}

		static List<SwimlanePoint>? WithoutDogleg(List<SwimlanePoint> points, int i)
		{
			if (i + 4 >= points.Count)
			{
				return null;
			}

			var p0 = points[i];
			var p1 = points[i + 1];
			var p2 = points[i + 2];
			var p3 = points[i + 3];
			var p4 = points[i + 4];

			var terminalVerticalDogleg = IsHorizontalSegment(p0, p1) && IsVerticalSegment(p1, p2) && IsHorizontalSegment(p2, p3)
				&& IsVerticalSegment(p3, p4) && SameX(p0, p3, EpsLocal) && SameX(p0, p4, EpsLocal) && SameX(p1, p2, EpsLocal)
				&& (p1.X - p0.X) * (p3.X - p2.X) < 0;
			var terminalHorizontalDogleg = IsVerticalSegment(p0, p1) && IsHorizontalSegment(p1, p2) && IsVerticalSegment(p2, p3)
				&& IsHorizontalSegment(p3, p4) && SameY(p0, p3, EpsLocal) && SameY(p0, p4, EpsLocal) && SameY(p1, p2, EpsLocal)
				&& (p1.Y - p0.Y) * (p3.Y - p2.Y) < 0;
			if (terminalVerticalDogleg || terminalHorizontalDogleg)
			{
				return DedupeConsecutivePoints([.. points.GetRange(0, i + 1), p4, .. points.GetRange(i + 5, points.Count - (i + 5))]);
			}

			if (i + 5 >= points.Count)
			{
				return null;
			}

			var p5 = points[i + 5];
			var verticalDogleg = IsVerticalSegment(p0, p1) && IsHorizontalSegment(p1, p2) && IsVerticalSegment(p2, p3)
				&& IsHorizontalSegment(p3, p4) && IsVerticalSegment(p4, p5) && SameX(p0, p4, EpsLocal) && SameX(p0, p5, EpsLocal)
				&& SameX(p2, p3, EpsLocal) && (p2.X - p1.X) * (p4.X - p3.X) < 0;
			var horizontalDogleg = IsHorizontalSegment(p0, p1) && IsVerticalSegment(p1, p2) && IsHorizontalSegment(p2, p3)
				&& IsVerticalSegment(p3, p4) && IsHorizontalSegment(p4, p5) && SameY(p0, p4, EpsLocal) && SameY(p0, p5, EpsLocal)
				&& SameY(p2, p3, EpsLocal) && (p2.Y - p1.Y) * (p4.Y - p3.Y) < 0;
			if (!verticalDogleg && !horizontalDogleg)
			{
				return null;
			}

			return DedupeConsecutivePoints([.. points.GetRange(0, i + 1), p5, .. points.GetRange(i + 6, points.Count - (i + 6))]);
		}

		for (var iteration = 0; iteration < maxIterations; iteration++)
		{
			var fixedOne = false;
			foreach (var edge in edges)
			{
				if (edge.IsLayoutOnly)
				{
					continue;
				}

				var points = DedupeConsecutivePoints(edge.Points ?? []);
				for (var i = 0; i <= points.Count - 5; i++)
				{
					var candidate = WithoutDogleg(points, i);
					if (candidate is null || !CandidateIsSafe(edge, candidate))
					{
						continue;
					}

					edge.Points = candidate;
					fixedOne = true;
					break;
				}

				if (fixedOne)
				{
					break;
				}
			}

			if (!fixedOne)
			{
				return;
			}
		}
	}

	/// <summary>
	/// <c>liftObstacleHuggingSameSideRails</c>: the middle rail of a three-segment route that runs along or inside a node
	/// it does not join moves to the near side of the nodes it hugs, plus a clearance, when that crosses nothing new.
	/// </summary>
	public static void LiftObstacleHuggingSameSideRails(List<SwimlaneEdge> edges, SwimlaneNodeMap nodeByIdMap)
	{
		const double buffer = 2;
		const double clearance = 20;
		const int maxIterations = 8;
		var (realNodeRects, labelRects) = CollectNodeRectEntries(nodeByIdMap.Values);
		var visibleEdges = VisibleEdges(edges);

		static List<SwimlanePoint> PointsFor(SwimlaneEdge edge, SwimlaneEdge? replacementEdge = null, List<SwimlanePoint>? replacement = null) =>
			DedupeConsecutivePoints(ReferenceEquals(edge, replacementEdge) ? replacement ?? [] : edge.Points ?? []);

		int StrictCrossingCount(SwimlaneEdge? replacementEdge = null, List<SwimlanePoint>? replacement = null)
		{
			var segmentsByEdge = new List<SwimlaneSegment>[visibleEdges.Count];
			for (var i = 0; i < visibleEdges.Count; i++)
			{
				segmentsByEdge[i] = SegmentsFor(PointsFor(visibleEdges[i], replacementEdge, replacement));
			}

			var count = 0;
			for (var i = 0; i < visibleEdges.Count; i++)
			{
				var firstSegments = segmentsByEdge[i];
				for (var j = i + 1; j < visibleEdges.Count; j++)
				{
					var secondSegments = segmentsByEdge[j];
					foreach (var firstSegment in firstSegments)
					{
						foreach (var secondSegment in secondSegments)
						{
							if (OrthogonalSegmentsStrictlyCross(firstSegment.A, firstSegment.B, secondSegment.A, secondSegment.B, EpsLocal))
							{
								count++;
							}
						}
					}
				}
			}

			return count;
		}

		static SwimlaneSegment? MiddleRail(List<SwimlanePoint> points)
		{
			var segments = SegmentsFor(points);
			if (segments.Count != 3)
			{
				return null;
			}

			var middle = segments[1];
			if (segments[0].Horizontal == middle.Horizontal || segments[2].Horizontal == middle.Horizontal)
			{
				return null;
			}

			return middle;
		}

		List<SwimlaneRectEntry> BlockingRectsFor(SwimlaneEdge edge, SwimlaneSegment rail)
		{
			var endpointIds = EndpointIds(edge);
			var blocking = new List<SwimlaneRectEntry>();
			foreach (var entry in realNodeRects)
			{
				if (endpointIds.Contains(entry.Id))
				{
					continue;
				}

				var rect = entry.Rect;
				var blocks = rail.Horizontal
					? OverlapLength(rail.A.X, rail.B.X, rect.Left, rect.Right) >= MinShared && rail.A.Y >= rect.Top - buffer && rail.A.Y <= rect.Bottom + buffer
					: OverlapLength(rail.A.Y, rail.B.Y, rect.Top, rect.Bottom) >= MinShared && rail.A.X >= rect.Left - buffer && rail.A.X <= rect.Right + buffer;
				if (blocks)
				{
					blocking.Add(entry);
				}
			}

			return blocking;
		}

		static List<SwimlanePoint>? CandidateByMovingRail(List<SwimlanePoint> points, SwimlaneSegment rail, double coord)
		{
			var candidate = CopyPoints(points);
			if (rail.Horizontal)
			{
				candidate[rail.Index].Y = coord;
				candidate[rail.Index + 1].Y = coord;
			}
			else if (rail.Vertical)
			{
				candidate[rail.Index].X = coord;
				candidate[rail.Index + 1].X = coord;
			}
			else
			{
				return null;
			}

			var simplified = SimplifyPolyline(DedupeConsecutivePoints(candidate));
			return SegmentsFor(simplified).Count == simplified.Count - 1 ? simplified : null;
		}

		bool CandidateIsSafe(SwimlaneEdge edge, List<SwimlanePoint> candidate, int currentCrossings)
		{
			var endpointIds = EndpointIds(edge);
			var candidateSegments = SegmentsFor(candidate);
			if (candidateSegments.Count != candidate.Count - 1)
			{
				return false;
			}

			foreach (var segment in candidateSegments)
			{
				if (SegmentHitsAnyRect(segment.A, segment.B, realNodeRects, endpointIds, -buffer))
				{
					return false;
				}

				if (SegmentHitsAnyRect(segment.A, segment.B, labelRects, [], -buffer))
				{
					return false;
				}
			}

			foreach (var other in visibleEdges)
			{
				if (ReferenceEquals(other, edge))
				{
					continue;
				}

				foreach (var candidateSegment in candidateSegments)
				{
					foreach (var otherSegment in SegmentsFor(PointsFor(other)))
					{
						if (SameAxisSegmentOverlapLength(candidateSegment, otherSegment, 0.5) >= MinShared)
						{
							return false;
						}
					}
				}
			}

			return StrictCrossingCount(edge, candidate) <= currentCrossings;
		}

		for (var iteration = 0; iteration < maxIterations; iteration++)
		{
			var currentCrossings = StrictCrossingCount();
			var fixedOne = false;
			foreach (var edge in visibleEdges)
			{
				var points = PointsFor(edge);
				if (MiddleRail(points) is not { } rail)
				{
					continue;
				}

				var blockers = BlockingRectsFor(edge, rail);
				if (blockers.Count == 0)
				{
					continue;
				}

				var (low, high) = Extent(blockers, rail.Horizontal);
				double[] coords = [low - clearance, high + clearance];
				foreach (var coord in coords)
				{
					var candidate = CandidateByMovingRail(points, rail, coord);
					if (candidate is null || !CandidateIsSafe(edge, candidate, currentCrossings))
					{
						continue;
					}

					edge.Points = candidate;
					fixedOne = true;
					break;
				}

				if (fixedOne)
				{
					break;
				}
			}

			if (!fixedOne)
			{
				return;
			}
		}
	}

	/// <summary>
	/// <c>swapDestinationTerminalTailsToReduceCrossings</c>: two edges into one node exchange their last two points when
	/// that lowers the count of strict crossings, or keeps it and lowers the bends, without hitting a node or sharing a
	/// track.
	/// </summary>
	public static void SwapDestinationTerminalTailsToReduceCrossings(List<SwimlaneEdge> edges, SwimlaneNodeMap nodeByIdMap)
	{
		const double buffer = 2;
		const int maxIterations = 4;
		var (realNodeRects, _) = CollectNodeRectEntries(nodeByIdMap.Values);
		var visibleEdges = VisibleEdges(edges);
		var noReplacements = new Dictionary<SwimlaneEdge, List<SwimlanePoint>>(ReferenceEqualityComparer.Instance);

		static List<SwimlanePoint> ReplacementPointsFor(SwimlaneEdge edge, Dictionary<SwimlaneEdge, List<SwimlanePoint>> replacements) =>
			DedupeConsecutivePoints(replacements.TryGetValue(edge, out var replaced) ? replaced : edge.Points ?? []);

		int CrossingCount(Dictionary<SwimlaneEdge, List<SwimlanePoint>> replacements)
		{
			var segmentsByEdge = new List<SwimlaneSegment>[visibleEdges.Count];
			for (var i = 0; i < visibleEdges.Count; i++)
			{
				segmentsByEdge[i] = SegmentsFor(ReplacementPointsFor(visibleEdges[i], replacements));
			}

			var count = 0;
			for (var i = 0; i < visibleEdges.Count; i++)
			{
				var firstSegments = segmentsByEdge[i];
				for (var j = i + 1; j < visibleEdges.Count; j++)
				{
					var secondSegments = segmentsByEdge[j];
					foreach (var firstSegment in firstSegments)
					{
						foreach (var secondSegment in secondSegments)
						{
							if (OrthogonalSegmentsStrictlyCross(firstSegment.A, firstSegment.B, secondSegment.A, secondSegment.B, EpsLocal))
							{
								count++;
							}
						}
					}
				}
			}

			return count;
		}

		int TotalBends(Dictionary<SwimlaneEdge, List<SwimlanePoint>> replacements)
		{
			var sum = 0;
			foreach (var edge in visibleEdges)
			{
				sum += CountOrthogonalBends(ReplacementPointsFor(edge, replacements));
			}

			return sum;
		}

		(SwimlanePoint TailStart, SwimlanePoint Terminal)? TerminalTailFor(SwimlaneEdge edge)
		{
			var points = ReplacementPointsFor(edge, noReplacements);
			if (points.Count < 4)
			{
				return null;
			}

			var tailStart = points[^2];
			var terminal = points[^1];
			if (!IsHorizontalSegment(tailStart, terminal, EpsLocal) && !IsVerticalSegment(tailStart, terminal, EpsLocal))
			{
				return null;
			}

			return (tailStart, terminal);
		}

		List<SwimlanePoint>? CandidateWithDestinationTail(SwimlaneEdge edge, (SwimlanePoint TailStart, SwimlanePoint Terminal) tail)
		{
			var points = ReplacementPointsFor(edge, noReplacements);
			if (points.Count < 3)
			{
				return null;
			}

			var start = points[0];
			var firstTurn = points[1];
			SwimlanePoint connector;
			if (IsHorizontalSegment(start, firstTurn, EpsLocal))
			{
				connector = new SwimlanePoint(firstTurn.X, tail.TailStart.Y);
			}
			else if (IsVerticalSegment(start, firstTurn, EpsLocal))
			{
				connector = new SwimlanePoint(tail.TailStart.X, firstTurn.Y);
			}
			else
			{
				return null;
			}

			var candidate = SimplifyPolyline(DedupeConsecutivePoints([start, firstTurn, connector, tail.TailStart, tail.Terminal]));
			return SegmentsFor(candidate).Count == candidate.Count - 1 ? candidate : null;
		}

		bool PathHasNodeHit(SwimlaneEdge edge, List<SwimlanePoint> path)
		{
			var endpointIds = EndpointIds(edge);
			foreach (var segment in SegmentsFor(path))
			{
				if (SegmentHitsAnyRect(segment.A, segment.B, realNodeRects, endpointIds, -buffer))
				{
					return true;
				}
			}

			return false;
		}

		bool PathHasSharedTrack(SwimlaneEdge edge, List<SwimlanePoint> path, Dictionary<SwimlaneEdge, List<SwimlanePoint>> replacements)
		{
			foreach (var other in visibleEdges)
			{
				if (ReferenceEquals(other, edge))
				{
					continue;
				}

				foreach (var candidateSegment in SegmentsFor(path))
				{
					foreach (var otherSegment in SegmentsFor(ReplacementPointsFor(other, replacements)))
					{
						if (SameAxisSegmentOverlapLength(candidateSegment, otherSegment, 0.5) >= MinShared)
						{
							return true;
						}
					}
				}
			}

			return false;
		}

		bool CandidateIsSafe(SwimlaneEdge edge, List<SwimlanePoint> path, Dictionary<SwimlaneEdge, List<SwimlanePoint>> replacements) =>
			!PathHasNodeHit(edge, path) && !PathHasSharedTrack(edge, path, replacements);

		List<List<SwimlaneEdge>> EdgesByDestination()
		{
			var result = new List<List<SwimlaneEdge>>();
			var byId = new Dictionary<string, List<SwimlaneEdge>>(StringComparer.Ordinal);
			foreach (var edge in visibleEdges)
			{
				var dstId = edge.End;
				if (string.IsNullOrEmpty(dstId) || nodeByIdMap.Get(dstId) is null)
				{
					continue;
				}

				var points = ReplacementPointsFor(edge, noReplacements);
				if (points.Count < 4)
				{
					continue;
				}

				if (!byId.TryGetValue(dstId, out var bucket))
				{
					byId[dstId] = bucket = [];
					result.Add(bucket);
				}

				bucket.Add(edge);
			}

			return result;
		}

		for (var iteration = 0; iteration < maxIterations; iteration++)
		{
			var currentCrossings = CrossingCount(noReplacements);
			if (currentCrossings == 0)
			{
				return;
			}

			var currentBends = TotalBends(noReplacements);
			Dictionary<SwimlaneEdge, List<SwimlanePoint>>? bestReplacements = null;
			var bestCrossings = currentCrossings;
			var bestBends = currentBends;
			foreach (var destinationEdges in EdgesByDestination())
			{
				for (var i = 0; i < destinationEdges.Count; i++)
				{
					for (var j = i + 1; j < destinationEdges.Count; j++)
					{
						var first = destinationEdges[i];
						var second = destinationEdges[j];
						if (TerminalTailFor(first) is not { } firstTail || TerminalTailFor(second) is not { } secondTail)
						{
							continue;
						}

						var firstCandidate = CandidateWithDestinationTail(first, secondTail);
						var secondCandidate = CandidateWithDestinationTail(second, firstTail);
						if (firstCandidate is null || secondCandidate is null)
						{
							continue;
						}

						var replacements = new Dictionary<SwimlaneEdge, List<SwimlanePoint>>(ReferenceEqualityComparer.Instance)
						{
							[first] = firstCandidate,
						};
						replacements[second] = secondCandidate;
						if (!CandidateIsSafe(first, firstCandidate, replacements) || !CandidateIsSafe(second, secondCandidate, replacements))
						{
							continue;
						}

						var candidateCrossings = CrossingCount(replacements);
						var candidateBends = TotalBends(replacements);
						if (candidateCrossings >= currentCrossings)
						{
							continue;
						}

						if (candidateCrossings > bestCrossings || (candidateCrossings == bestCrossings && candidateBends >= bestBends))
						{
							continue;
						}

						bestReplacements = replacements;
						bestCrossings = candidateCrossings;
						bestBends = candidateBends;
					}
				}
			}

			if (bestReplacements is null)
			{
				return;
			}

			foreach (var (edge, points) in bestReplacements)
			{
				edge.Points = points;
			}
		}
	}
}
