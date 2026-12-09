using SplashTheMusical.Layout.Paths;
using static SplashTheMusical.Layout.Swimlane.SwimlaneGeometry;

namespace SplashTheMusical.Layout.Swimlane;

/// <summary>
/// mermaid 12.3.0's <c>swimlanes/direction/terminalStub.ts</c>: a short last segment that bends just before the
/// destination is removed by entering the destination on the face the route approaches.
/// </summary>
internal static class SwimlaneTerminalStub
{
	private const double MinStub = 10;
	private const double EpsLocal = 1e-3;
	private const double Buffer = 2;

	/// <summary><c>collapseShortTerminalStub</c>.</summary>
	public static void CollapseShortTerminalStub(List<SwimlaneEdge> edges, SwimlaneNodeMap nodeByIdMap)
	{
		var (realNodeRects, labelRects) = CollectNodeRectEntries(nodeByIdMap.Values);
		foreach (var edge in edges)
		{
			if (edge.IsLayoutOnly)
			{
				continue;
			}

			if (edge.Points is not { Count: >= 4 } rawPts)
			{
				continue;
			}

			var pts = DedupeConsecutivePoints(rawPts, EpsLocal);
			if (pts.Count < 4)
			{
				continue;
			}

			var nLast = pts.Count - 1;
			var endPt = pts[nLast];
			var penultPt = pts[nLast - 1];
			var prevPt = pts[nLast - 2];
			var lastLen = JsMath.Hypot(endPt.X - penultPt.X, endPt.Y - penultPt.Y);
			if (lastLen >= MinStub || lastLen < EpsLocal)
			{
				continue;
			}

			var penultDx = penultPt.X - prevPt.X;
			var penultDy = penultPt.Y - prevPt.Y;
			var penultLen = JsMath.Hypot(penultDx, penultDy);
			if (penultLen < EpsLocal)
			{
				continue;
			}

			var lastIsHoriz = IsHorizontalSegment(penultPt, endPt, EpsLocal);
			var lastIsVert = IsVerticalSegment(penultPt, endPt, EpsLocal);
			var penultIsHoriz = IsHorizontalSegment(prevPt, penultPt, EpsLocal);
			var penultIsVert = IsVerticalSegment(prevPt, penultPt, EpsLocal);
			if (!((lastIsHoriz && penultIsVert) || (lastIsVert && penultIsHoriz)))
			{
				continue;
			}

			var dstId = edge.End;
			var srcId = edge.Start;
			var dst = !string.IsNullOrEmpty(dstId) ? nodeByIdMap.Get(dstId) : null;
			if (dst is null)
			{
				continue;
			}

			var dstCx = dst.X ?? 0;
			var dstCy = dst.Y ?? 0;
			if (RectOfNodeBounds(dst) is not { } dstRect)
			{
				continue;
			}

			SwimlanePoint newPrev;
			SwimlanePoint newEnd;
			if (penultIsVert)
			{
				var approachFromBelow = penultDy < 0;
				newPrev = new(dstCx, prevPt.Y);
				newEnd = new(dstCx, approachFromBelow ? dstRect.Bottom : dstRect.Top);
			}
			else
			{
				var approachFromLeft = penultDx > 0;
				newPrev = new(prevPt.X, dstCy);
				newEnd = new(approachFromLeft ? dstRect.Right : dstRect.Left, dstCy);
			}

			if (SegmentHitsAnyRect(newPrev, newEnd, realNodeRects, !string.IsNullOrEmpty(dstId) ? [dstId] : [], -Buffer))
			{
				continue;
			}

			if (SegmentHitsAnyRect(newPrev, newEnd, labelRects, [], -Buffer))
			{
				continue;
			}

			if (!string.IsNullOrEmpty(srcId))
			{
				var src = nodeByIdMap.Get(srcId);
				var srcRect = src is not null ? RectOfNodeBounds(src) : null;
				if (srcRect is { } rect && PointInsideRect(newPrev, rect, Buffer))
				{
					continue;
				}
			}

			static string OwnSegmentKey(SwimlanePoint a, SwimlanePoint b) =>
				$"{ToFixed(a.X, 3)},{ToFixed(a.Y, 3)}|{ToFixed(b.X, 3)},{ToFixed(b.Y, 3)}";

			var selfSegments = new HashSet<string>(StringComparer.Ordinal);
			for (var i = 0; i < pts.Count - 1; i++)
			{
				selfSegments.Add(OwnSegmentKey(pts[i], pts[i + 1]));
			}

			bool SegmentCrossesOtherEdge(SwimlanePoint from, SwimlanePoint to)
			{
				foreach (var other in edges)
				{
					if (ReferenceEquals(other, edge) || other.IsLayoutOnly)
					{
						continue;
					}

					if (other.Points is not { Count: >= 2 } oPts)
					{
						continue;
					}

					for (var i = 0; i < oPts.Count - 1; i++)
					{
						var a = oPts[i];
						var b = oPts[i + 1];
						if (selfSegments.Contains(OwnSegmentKey(a, b)))
						{
							continue;
						}

						if (OrthogonalSegmentsStrictlyCross(from, to, a, b, EpsLocal))
						{
							return true;
						}
					}
				}

				return false;
			}

			if (SegmentCrossesOtherEdge(newPrev, newEnd))
			{
				continue;
			}

			if (nLast - 3 >= 0)
			{
				var beforePrev = pts[nLast - 3];
				var endpointIds = new List<string>();
				foreach (var id in new[] { srcId, dstId })
				{
					if (!string.IsNullOrEmpty(id))
					{
						endpointIds.Add(id);
					}
				}

				if (SegmentHitsAnyRect(beforePrev, newPrev, realNodeRects, endpointIds, -Buffer))
				{
					continue;
				}

				if (SegmentCrossesOtherEdge(beforePrev, newPrev))
				{
					continue;
				}
			}

			var newPts = pts.GetRange(0, nLast - 2);
			newPts.Add(newPrev);
			newPts.Add(newEnd);
			edge.Points = newPts;

			if (string.IsNullOrEmpty(edge.LabelNodeId) || nodeByIdMap.Get(edge.LabelNodeId) is not { } labelNode)
			{
				continue;
			}

			var lw = labelNode.Width ?? 0;
			var lh = labelNode.Height ?? 0;
			if (lw <= 0 || lh <= 0)
			{
				continue;
			}

			double? bestMidX = null;
			double? bestMidY = null;
			var bestLen = -1.0;
			for (var i = 0; i < newPts.Count - 1; i++)
			{
				var a = newPts[i];
				var b = newPts[i + 1];
				var segLen = JsMath.Hypot(b.X - a.X, b.Y - a.Y);
				var isHoriz = SameY(a, b, EpsLocal);
				var isVert = SameX(a, b, EpsLocal);
				var fits = (isHoriz && segLen >= lw + 2) || (isVert && segLen >= lh + 2);
				if (!fits)
				{
					continue;
				}

				if (segLen > bestLen)
				{
					bestLen = segLen;
					bestMidX = (a.X + b.X) / 2;
					bestMidY = (a.Y + b.Y) / 2;
				}
			}

			if (bestMidX is { } midX && bestMidY is { } midY)
			{
				labelNode.X = midX;
				labelNode.Y = midY;
			}
		}
	}
}
