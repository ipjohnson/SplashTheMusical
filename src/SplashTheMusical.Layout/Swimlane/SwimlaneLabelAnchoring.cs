using SplashTheMusical.Layout.Dagre;
using static SplashTheMusical.Layout.Swimlane.SwimlaneGeometry;

namespace SplashTheMusical.Layout.Swimlane;

/// <summary>
/// mermaid 12.3.0's <c>swimlanes/direction/labelAnchoring.ts</c>: each edge label moves onto a segment of its routed
/// edge, inside a lane and clear of other nodes, edges, labels and its own arrowheads, and joins that lane.
/// </summary>
internal static class SwimlaneLabelAnchoring
{
	private const double Eps = 1e-3;
	private const double MarkerClearanceLength = 10;
	private const double MarkerClearanceHalfWidth = 7;
	private const double LabelPlacementBuffer = 3;
	private const double LabelLaneMargin = 1;
	private const double LabelEndpointClearance = 12;

	private static readonly double[] AlongSegmentTs = [0.5, 0.25, 0.75, 0.05, 0.95, 0.15, 0.85, 0.1, 0.9];

	private sealed class SegmentLite(string edgeId, SwimlanePoint p1, SwimlanePoint p2)
	{
		public string EdgeId { get; } = edgeId;

		public SwimlanePoint P1 { get; } = p1;

		public SwimlanePoint P2 { get; } = p2;
	}

	private sealed class NamedRect(string id, SwimlaneRect rect)
	{
		public string Id { get; } = id;

		public SwimlaneRect Rect { get; } = rect;
	}

	private sealed class PlacedLabel(string labelId, SwimlaneRect rect)
	{
		public string LabelId { get; } = labelId;

		public SwimlaneRect Rect { get; set; } = rect;
	}

	/// <summary>A segment of a route; compared by reference, as the JavaScript compares its objects.</summary>
	private sealed class SegmentCandidate(int idx, double length, bool horizontal, double midX, double midY)
	{
		public int Idx { get; } = idx;

		public double Length { get; } = length;

		public bool Horizontal { get; } = horizontal;

		public double MidX { get; } = midX;

		public double MidY { get; } = midY;
	}

	private readonly struct Anchor(double midX, double midY)
	{
		public double MidX { get; } = midX;

		public double MidY { get; } = midY;
	}

	private sealed class Placement(string laneId, Anchor anchor, SwimlaneRect rect)
	{
		public string LaneId { get; } = laneId;

		public Anchor Anchor { get; } = anchor;

		public SwimlaneRect Rect { get; } = rect;
	}

	private static SwimlaneRect? MarkerClearanceRectFor(List<SwimlanePoint> pts, bool atStart)
	{
		var terminalIndex = atStart ? 0 : pts.Count - 1;
		var step = atStart ? 1 : -1;
		var innerIndex = terminalIndex + step;
		if (terminalIndex < 0 || terminalIndex >= pts.Count || innerIndex < 0 || innerIndex >= pts.Count)
		{
			return null;
		}

		var tip = pts[terminalIndex];
		var inner = pts[innerIndex];
		var dx = inner.X - tip.X;
		var dy = inner.Y - tip.Y;
		var len = Math.Abs(dx) + Math.Abs(dy);
		if (len < Eps)
		{
			return null;
		}

		if (Math.Abs(dy) <= Eps)
		{
			var x2 = tip.X + (Sign(dx) * MarkerClearanceLength);
			return new SwimlaneRect(Math.Min(tip.X, x2), Math.Max(tip.X, x2), tip.Y - MarkerClearanceHalfWidth, tip.Y + MarkerClearanceHalfWidth);
		}

		if (Math.Abs(dx) <= Eps)
		{
			var y2 = tip.Y + (Sign(dy) * MarkerClearanceLength);
			return new SwimlaneRect(tip.X - MarkerClearanceHalfWidth, tip.X + MarkerClearanceHalfWidth, Math.Min(tip.Y, y2), Math.Max(tip.Y, y2));
		}

		return new SwimlaneRect(Math.Min(tip.X, inner.X), Math.Max(tip.X, inner.X), Math.Min(tip.Y, inner.Y), Math.Max(tip.Y, inner.Y));
	}

	private static SwimlaneRect NormalizeRect(SwimlaneRect rect) =>
		new(Math.Min(rect.Left, rect.Right), Math.Max(rect.Left, rect.Right), Math.Min(rect.Top, rect.Bottom), Math.Max(rect.Top, rect.Bottom));

	private static bool LabelOverlapsOwnMarker(SwimlaneRect rect, List<SwimlanePoint> pts)
	{
		var visiblePts = DedupeConsecutivePoints(pts);
		var startMarker = MarkerClearanceRectFor(visiblePts, true);
		var endMarker = MarkerClearanceRectFor(visiblePts, false);
		return (startMarker is { } start && RectsOverlap(rect, NormalizeRect(start)))
			|| (endMarker is { } end && RectsOverlap(rect, NormalizeRect(end)));
	}

	/// <summary><c>anchorLabelsToPolyline</c>.</summary>
	public static void AnchorLabelsToPolyline(List<SwimlaneEdge> edges, SwimlaneNodeMap nodeByIdMap)
	{
		var allEdgeSegments = new List<SegmentLite>();
		foreach (var other in edges)
		{
			if (other.IsLayoutOnly || other.Points is not { Count: >= 2 } otherPts)
			{
				continue;
			}

			for (var i = 0; i < otherPts.Count - 1; i++)
			{
				allEdgeSegments.Add(new SegmentLite(other.Id, otherPts[i], otherPts[i + 1]));
			}
		}

		var foreignNodeRects = new List<NamedRect>();
		var laneGroups = new List<NamedRect>();
		var laneModel = new SwimlaneLanes(nodeByIdMap.Values);
		foreach (var n in nodeByIdMap.Values)
		{
			if (laneModel.IsLane(n.Id))
			{
				if (RectOfNodeBounds(n) is { } laneRect)
				{
					laneGroups.Add(new NamedRect(n.Id, laneRect));
				}

				continue;
			}

			if (n.IsGroup || n.IsEdgeLabel || RectOfNodeBounds(n) is not { } rect)
			{
				continue;
			}

			foreignNodeRects.Add(new NamedRect(n.Id, rect));
		}

		bool LabelOverlapsForeignNode(string labelId, SwimlaneRect rect)
		{
			var buffered = InflateRect(rect, LabelPlacementBuffer);
			foreach (var node in foreignNodeRects)
			{
				if (node.Id == labelId)
				{
					continue;
				}

				if (RectsOverlap(buffered, node.Rect))
				{
					return true;
				}
			}

			return false;
		}

		bool LabelOverlapsForeignEdge(string edgeId, SwimlaneRect rect)
		{
			var buffered = InflateRect(rect, LabelPlacementBuffer);
			foreach (var s in allEdgeSegments)
			{
				if (s.EdgeId == edgeId)
				{
					continue;
				}

				if (SegmentBoundsOverlapRect(s.P1, s.P2, buffered))
				{
					return true;
				}
			}

			return false;
		}

		bool LabelOverlapsAnything(string labelId, string edgeId, SwimlaneRect rect) =>
			LabelOverlapsForeignNode(labelId, rect) || LabelOverlapsForeignEdge(edgeId, rect);

		var placedLabelRects = new List<PlacedLabel>();

		string? FindContainingLane(SwimlaneRect rect)
		{
			foreach (var lane in laneGroups)
			{
				if (RectContainsRect(lane.Rect, rect))
				{
					return lane.Id;
				}
			}

			return null;
		}

		bool OverlapsPlacedLabel(string labelId, SwimlaneRect rect) =>
			placedLabelRects.Exists(placed => placed.LabelId != labelId && RectsOverlap(rect, placed.Rect));

		foreach (var edge in edges)
		{
			if (edge.IsLayoutOnly)
			{
				continue;
			}

			var labelId = edge.LabelNodeId;
			if (string.IsNullOrEmpty(labelId) || nodeByIdMap.Get(labelId) is not { } labelNode)
			{
				continue;
			}

			var pts = edge.Points;
			if (pts is not { Count: >= 2 })
			{
				continue;
			}

			var lw = labelNode.Width ?? 0;
			var lh = labelNode.Height ?? 0;
			if (lw <= 0 || lh <= 0)
			{
				continue;
			}

			var segments = new List<SegmentCandidate>();
			for (var i = 0; i < pts.Count - 1; i++)
			{
				var a = pts[i];
				var b = pts[i + 1];
				var dx = Math.Abs(a.X - b.X);
				var dy = Math.Abs(a.Y - b.Y);
				if (dx < Eps && dy < Eps)
				{
					continue;
				}

				if (dx >= Eps && dy >= Eps)
				{
					continue;
				}

				segments.Add(new SegmentCandidate(i, dx + dy, dx >= Eps, (a.X + b.X) / 2, (a.Y + b.Y) / 2));
			}

			if (segments.Count == 0)
			{
				continue;
			}

			var middleSegments = segments.Count >= 3 ? segments.FindAll(s => s.Idx > 0 && s.Idx < segments.Count - 1) : segments;
			var poolBase = middleSegments.Count > 0 ? middleSegments : segments;
			var labelLongAxisHorizontal = lw >= lh;

			List<SegmentCandidate> RankSegments(List<SegmentCandidate> pool)
			{
				var ranked = new List<SegmentCandidate>(pool);
				JsSort.Sort(ranked, (a, b) =>
				{
					var aLongAxis = a.Horizontal == labelLongAxisHorizontal;
					var bLongAxis = b.Horizontal == labelLongAxisHorizontal;
					if (aLongAxis != bLongAxis)
					{
						return aLongAxis ? -1 : 1;
					}

					var aFits = a.Length >= (a.Horizontal ? lw : lh) + 2;
					var bFits = b.Length >= (b.Horizontal ? lw : lh) + 2;
					if (aFits != bFits)
					{
						return aFits ? -1 : 1;
					}

					return b.Length - a.Length;
				});
				return ranked;
			}

			var firstVisibleSegment = segments[0];
			var lastVisibleSegment = segments[^1];

			Anchor AnchorAtT(SegmentCandidate seg, double t)
			{
				var a = pts[seg.Idx];
				var b = pts[seg.Idx + 1];
				return new Anchor(a.X + ((b.X - a.X) * t), a.Y + ((b.Y - a.Y) * t));
			}

			static double Clamp(double value, double min, double max) => Math.Min(max, Math.Max(min, value));

			static bool PointInsideRectInclusive(Anchor point, SwimlaneRect rect) =>
				point.MidX >= rect.Left - Eps && point.MidX <= rect.Right + Eps && point.MidY >= rect.Top - Eps && point.MidY <= rect.Bottom + Eps;

			Placement? PlacementForAnchor(Anchor anchor)
			{
				var centeredRect = RectFromCenterSize(anchor.MidX, anchor.MidY, lw, lh);
				if (FindContainingLane(centeredRect) is { Length: > 0 } centeredLane)
				{
					return new Placement(centeredLane, anchor, centeredRect);
				}

				var containingLane = laneGroups.Find(lane => PointInsideRectInclusive(anchor, lane.Rect));
				if (containingLane is null)
				{
					return null;
				}

				var minX = containingLane.Rect.Left + (lw / 2) + LabelLaneMargin;
				var maxX = containingLane.Rect.Right - (lw / 2) - LabelLaneMargin;
				var minY = containingLane.Rect.Top + (lh / 2) + LabelLaneMargin;
				var maxY = containingLane.Rect.Bottom - (lh / 2) - LabelLaneMargin;
				if (minX > maxX || minY > maxY)
				{
					return null;
				}

				var clampedAnchor = new Anchor(Clamp(anchor.MidX, minX, maxX), Clamp(anchor.MidY, minY, maxY));
				var clampedRect = RectFromCenterSize(clampedAnchor.MidX, clampedAnchor.MidY, lw, lh);
				return PointInsideRectInclusive(anchor, clampedRect) ? new Placement(containingLane.Id, clampedAnchor, clampedRect) : null;
			}

			static double DistanceAlongSegment(SegmentCandidate seg, Anchor anchor, SwimlanePoint endpoint) =>
				seg.Horizontal ? Math.Abs(anchor.MidX - endpoint.X) : Math.Abs(anchor.MidY - endpoint.Y);

			bool LabelClearsTerminalEndpoints(SegmentCandidate seg, Anchor anchor)
			{
				var labelHalfExtent = seg.Horizontal ? lw / 2 : lh / 2;
				var requiredDistance = labelHalfExtent + LabelEndpointClearance;
				if (ReferenceEquals(seg, firstVisibleSegment) && DistanceAlongSegment(seg, anchor, pts[seg.Idx]) + Eps < requiredDistance)
				{
					return false;
				}

				if (ReferenceEquals(seg, lastVisibleSegment) && DistanceAlongSegment(seg, anchor, pts[seg.Idx + 1]) + Eps < requiredDistance)
				{
					return false;
				}

				return true;
			}

			(string LaneId, Anchor Anchor)? TryPool(List<SegmentCandidate> pool)
			{
				foreach (var seg in RankSegments(pool))
				{
					foreach (var t in AlongSegmentTs)
					{
						var anchor = AnchorAtT(seg, t);
						if (!LabelClearsTerminalEndpoints(seg, anchor))
						{
							continue;
						}

						if (PlacementForAnchor(anchor) is not { } placement)
						{
							continue;
						}

						if (LabelOverlapsOwnMarker(placement.Rect, pts))
						{
							continue;
						}

						if (OverlapsPlacedLabel(labelId, placement.Rect))
						{
							continue;
						}

						if (!LabelOverlapsAnything(labelId, edge.Id, placement.Rect))
						{
							return (placement.LaneId, placement.Anchor);
						}
					}
				}

				return null;
			}

			(string LaneId, Anchor Anchor)? FindLaneContainingFallback(List<SegmentCandidate> pool, bool requireEndpointClearance, bool allowForeignEdgeOverlap = false)
			{
				foreach (var seg in RankSegments(pool))
				{
					var anchor = new Anchor(seg.MidX, seg.MidY);
					if (requireEndpointClearance && !LabelClearsTerminalEndpoints(seg, anchor))
					{
						continue;
					}

					var placement = PlacementForAnchor(anchor);
					if (placement is not null
						&& !LabelOverlapsOwnMarker(placement.Rect, pts)
						&& !OverlapsPlacedLabel(labelId, placement.Rect)
						&& !LabelOverlapsForeignNode(labelId, placement.Rect)
						&& (allowForeignEdgeOverlap || !LabelOverlapsForeignEdge(edge.Id, placement.Rect)))
					{
						return (placement.LaneId, placement.Anchor);
					}
				}

				return null;
			}

			var chosen = TryPool(poolBase);
			if (chosen is null && poolBase.Count < segments.Count)
			{
				chosen = TryPool(segments);
			}

			if (chosen is null)
			{
				chosen = FindLaneContainingFallback(segments, true);
			}

			if (chosen is null)
			{
				chosen = FindLaneContainingFallback(segments, false);
			}

			if (chosen is null)
			{
				chosen = FindLaneContainingFallback(segments, false, true);
			}

			if (chosen is not { } choice)
			{
				continue;
			}

			labelNode.X = choice.Anchor.MidX;
			labelNode.Y = choice.Anchor.MidY;
			labelNode.ParentId = choice.LaneId;
			var chosenRect = RectFromCenterSize(choice.Anchor.MidX, choice.Anchor.MidY, lw, lh);
			var priorIdx = placedLabelRects.FindIndex(placed => placed.LabelId == labelId);
			if (priorIdx >= 0)
			{
				placedLabelRects[priorIdx] = new PlacedLabel(labelId, chosenRect);
			}
			else
			{
				placedLabelRects.Add(new PlacedLabel(labelId, chosenRect));
			}
		}
	}
}
