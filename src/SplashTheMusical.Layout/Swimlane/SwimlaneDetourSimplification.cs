using static SplashTheMusical.Layout.Swimlane.SwimlaneGeometry;

namespace SplashTheMusical.Layout.Swimlane;

/// <summary>
/// mermaid 12.3.0's <c>swimlanes/direction/detourSimplification.ts</c>: a route of four or more bends is replaced by the
/// port pair with fewer bends that hits no node, claims no face another edge uses and adds no conflict.
/// </summary>
internal static class SwimlaneDetourSimplification
{
	private const double Eps = 1e-3;
	private const double MinShared = 8;
	private const double Anchor = 20;
	private const int BendThreshold = 4;

	private static readonly SwimlaneSide[] Sides = [SwimlaneSide.Top, SwimlaneSide.Bottom, SwimlaneSide.Left, SwimlaneSide.Right];

	private readonly struct FaceClaim(SwimlaneSide side, string edgeId)
	{
		public SwimlaneSide Side { get; } = side;

		public string EdgeId { get; } = edgeId;
	}

	/// <summary><c>simplifyDetouredEdges</c>.</summary>
	public static void SimplifyDetouredEdges(List<SwimlaneEdge> edges, List<SwimlaneNode> nodes)
	{
		var (nodeInfoById, realNodeRects) = CollectRealNodeBounds(nodes);

		var outsideTop = double.PositiveInfinity;
		var outsideBottom = double.NegativeInfinity;
		var outsideLeft = double.PositiveInfinity;
		var outsideRight = double.NegativeInfinity;
		foreach (var node in realNodeRects)
		{
			outsideTop = Math.Min(outsideTop, node.Rect.Top);
			outsideBottom = Math.Max(outsideBottom, node.Rect.Bottom);
			outsideLeft = Math.Min(outsideLeft, node.Rect.Left);
			outsideRight = Math.Max(outsideRight, node.Rect.Right);
		}

		outsideTop -= Anchor;
		outsideBottom += Anchor;
		outsideLeft -= Anchor;
		outsideRight += Anchor;
		double OutsideTrack(SwimlaneSide side) => side switch
		{
			SwimlaneSide.Top => outsideTop,
			SwimlaneSide.Bottom => outsideBottom,
			SwimlaneSide.Left => outsideLeft,
			_ => outsideRight,
		};

		List<List<SwimlanePoint>> BuildOrthogonalPathCandidates(SwimlanePoint src, SwimlaneSide srcSide, SwimlanePoint dst, SwimlaneSide dstSide)
		{
			var paths = new List<List<SwimlanePoint>>();
			if (BuildOrthogonalPortPath(src, srcSide, dst, dstSide, Anchor, Eps) is { } basePath)
			{
				paths.Add(basePath);
			}

			if (srcSide == dstSide)
			{
				paths.Add(BuildSameSideTrackPath(src, srcSide, dst, OutsideTrack(srcSide)));
			}

			return paths;
		}

		bool PathHitsNode(List<SwimlanePoint> pts, string[] excludeIds)
		{
			for (var i = 0; i < pts.Count - 1; i++)
			{
				if (SegmentHitsAnyRect(pts[i], pts[i + 1], realNodeRects, excludeIds, 1))
				{
					return true;
				}
			}

			return false;
		}

		int PathConflictCount(List<SwimlanePoint> path, SwimlaneEdge currentEdge, bool includeIncidentEdges = false)
		{
			var conflicts = 0;
			var pathSegments = OrthogonalSegmentsForPoints(path, Eps);
			var currentStart = currentEdge.Start;
			var currentEnd = currentEdge.End;
			foreach (var other in edges)
			{
				if (ReferenceEquals(other, currentEdge) || other.IsLayoutOnly)
				{
					continue;
				}

				var otherStart = other.Start;
				var otherEnd = other.End;
				if (!includeIncidentEdges && !string.IsNullOrEmpty(currentStart) && !string.IsNullOrEmpty(currentEnd)
					&& (otherStart == currentStart || otherStart == currentEnd || otherEnd == currentStart || otherEnd == currentEnd))
				{
					continue;
				}

				if (other.Points is not { Count: >= 2 } otherPts)
				{
					continue;
				}

				foreach (var pathSegment in pathSegments)
				{
					foreach (var otherSegment in OrthogonalSegmentsForPoints(otherPts, Eps))
					{
						if (OrthogonalSegmentsCross(pathSegment.A, pathSegment.B, otherSegment.A, otherSegment.B, Eps, Eps))
						{
							conflicts++;
							continue;
						}

						if (SameAxisSegmentOverlapLength(pathSegment, otherSegment, Eps) >= MinShared)
						{
							conflicts++;
						}
					}
				}
			}

			return conflicts;
		}

		static SwimlaneSide NearestSideOfRect(SwimlanePoint pt, SwimlaneNodeBounds info)
		{
			var dTop = Math.Abs(pt.Y - info.Rect.Top);
			var dBottom = Math.Abs(pt.Y - info.Rect.Bottom);
			var dLeft = Math.Abs(pt.X - info.Rect.Left);
			var dRight = Math.Abs(pt.X - info.Rect.Right);
			var best = SwimlaneSide.Top;
			var bestDist = dTop;
			if (dBottom < bestDist)
			{
				best = SwimlaneSide.Bottom;
				bestDist = dBottom;
			}

			if (dLeft < bestDist)
			{
				best = SwimlaneSide.Left;
				bestDist = dLeft;
			}

			if (dRight < bestDist)
			{
				best = SwimlaneSide.Right;
			}

			return best;
		}

		var faceClaims = new Dictionary<string, List<FaceClaim>>(StringComparer.Ordinal);
		void AddFaceClaim(string nodeId, SwimlaneSide side, string edgeId)
		{
			if (!faceClaims.TryGetValue(nodeId, out var claims))
			{
				claims = [];
			}

			claims.Add(new FaceClaim(side, edgeId));
			faceClaims[nodeId] = claims;
		}

		foreach (var e in edges)
		{
			if (e.IsLayoutOnly)
			{
				continue;
			}

			var pts = e.Points ?? [];
			if (pts.Count < 1)
			{
				continue;
			}

			var eId = e.Id;
			if (!string.IsNullOrEmpty(e.Start) && nodeInfoById.TryGetValue(e.Start, out var startInfo))
			{
				AddFaceClaim(e.Start, NearestSideOfRect(pts[0], startInfo), eId);
			}

			if (!string.IsNullOrEmpty(e.End) && nodeInfoById.TryGetValue(e.End, out var endInfo))
			{
				AddFaceClaim(e.End, NearestSideOfRect(pts[^1], endInfo), eId);
			}
		}

		bool FaceIsClaimed(string nodeId, SwimlaneSide side, string ignoreEdgeId) =>
			faceClaims.TryGetValue(nodeId, out var claims) && claims.Exists(c => c.EdgeId != ignoreEdgeId && c.Side == side);

		foreach (var edge in edges)
		{
			if (edge.IsLayoutOnly || edge.Points is not { Count: >= 2 } pts)
			{
				continue;
			}

			var currentBends = CountOrthogonalBends(pts, Eps);
			if (currentBends < BendThreshold)
			{
				continue;
			}

			var srcId = edge.Start;
			var dstId = edge.End;
			if (string.IsNullOrEmpty(srcId) || string.IsNullOrEmpty(dstId)
				|| !nodeInfoById.TryGetValue(srcId, out var srcInfo) || !nodeInfoById.TryGetValue(dstId, out var dstInfo))
			{
				continue;
			}

			var edgeId = edge.Id;
			var currentCrossingConflicts = PathConflictCount(pts, edge, true);
			var currentNonIncidentConflicts = PathConflictCount(pts, edge);

			List<SwimlanePoint>? bestPath = null;
			var bestCrossingConflicts = currentCrossingConflicts;
			var bestBends = currentBends;

			foreach (var srcSide in Sides)
			{
				if (FaceIsClaimed(srcId, srcSide, edgeId))
				{
					continue;
				}

				var srcPort = PortForRectSide(srcInfo, srcSide);
				foreach (var dstSide in Sides)
				{
					if (FaceIsClaimed(dstId, dstSide, edgeId))
					{
						continue;
					}

					var dstPort = PortForRectSide(dstInfo, dstSide);
					foreach (var path in BuildOrthogonalPathCandidates(srcPort, srcSide, dstPort, dstSide))
					{
						if (PathHitsNode(path, [srcId, dstId]))
						{
							continue;
						}

						var pathBends = CountOrthogonalBends(path, Eps);
						if (currentCrossingConflicts > 0)
						{
							var pathCrossingConflicts = PathConflictCount(path, edge, true);
							if (pathCrossingConflicts > bestCrossingConflicts
								|| (pathCrossingConflicts == bestCrossingConflicts && pathBends >= bestBends))
							{
								continue;
							}

							bestCrossingConflicts = pathCrossingConflicts;
							bestBends = pathBends;
							bestPath = path;
							continue;
						}

						if (PathConflictCount(path, edge) > currentNonIncidentConflicts)
						{
							continue;
						}

						if (pathBends < bestBends)
						{
							bestBends = pathBends;
							bestPath = path;
						}
					}
				}
			}

			if (bestPath is not null)
			{
				edge.Points = bestPath;
				if (faceClaims.TryGetValue(srcId, out var refreshSrc))
				{
					faceClaims[srcId] = refreshSrc.FindAll(c => c.EdgeId != edgeId);
				}

				if (faceClaims.TryGetValue(dstId, out var refreshDst))
				{
					faceClaims[dstId] = refreshDst.FindAll(c => c.EdgeId != edgeId);
				}

				AddFaceClaim(srcId, NearestSideOfRect(bestPath[0], srcInfo), edgeId);
				AddFaceClaim(dstId, NearestSideOfRect(bestPath[^1], dstInfo), edgeId);
			}
		}
	}
}
