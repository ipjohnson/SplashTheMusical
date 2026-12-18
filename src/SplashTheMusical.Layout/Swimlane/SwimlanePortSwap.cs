using static SplashTheMusical.Layout.Swimlane.SwimlaneGeometry;

namespace SplashTheMusical.Layout.Swimlane;

/// <summary>
/// mermaid 12.3.0's <c>swimlanes/direction/portSwap.ts</c>: a three-segment route between nodes in neither one row nor
/// one column leaves its source by the perpendicular face instead, as an L of one bend, when that L is clear.
/// </summary>
internal static class SwimlanePortSwap
{
	private const double Eps = 1e-6;
	private const double MinPortSpacing = 8;
	private const double PortShift = MinPortSpacing;

	private static readonly double[] TryDeltas = [0, PortShift, -PortShift, 2 * PortShift, -2 * PortShift];

	/// <summary><c>portSwapToLShape</c>.</summary>
	public static void PortSwapToLShape(List<SwimlaneEdge> edges, List<SwimlaneNode> nodes)
	{
		var (nodeInfoById, realNodeRects) = CollectRealNodeBounds(nodes);
		foreach (var edge in edges)
		{
			if (edge.IsLayoutOnly || edge.Points is not { Count: >= 4 } pts)
			{
				continue;
			}

			if (ClassifyThreeSegmentRoute(DedupeConsecutivePoints(pts, Eps), Eps) is not { } route)
			{
				continue;
			}

			var p3 = route.P3;
			var isHvh = route.Hvh;
			if (GetNodePairGeometry(edge, nodeInfoById, Eps) is not { } nodePair)
			{
				continue;
			}

			var srcId = nodePair.SrcId;
			var dstId = nodePair.DstId;
			var srcInfo = nodePair.SrcInfo;
			var dstInfo = nodePair.DstInfo;
			var collinearX = nodePair.CollinearX;
			var collinearY = nodePair.CollinearY;
			if (collinearX || collinearY)
			{
				continue;
			}

			List<SwimlanePoint>? newPts = null;
			var srcRect = srcInfo.Rect;
			foreach (var delta in TryDeltas)
			{
				SwimlanePoint np0;
				SwimlanePoint np1;
				SwimlanePoint np2;
				if (isHvh)
				{
					var dstBelow = dstInfo.Cy > srcInfo.Cy;
					var newSrcY = dstBelow ? srcRect.Bottom : srcRect.Top;
					var newSrcX = srcInfo.Cx + delta;
					if (newSrcX <= srcRect.Left + Eps || newSrcX >= srcRect.Right - Eps)
					{
						continue;
					}

					np0 = new(newSrcX, newSrcY);
					np1 = new(newSrcX, p3.Y);
					np2 = new(p3.X, p3.Y);
				}
				else
				{
					var dstEast = dstInfo.Cx > srcInfo.Cx;
					var newSrcX = dstEast ? srcRect.Right : srcRect.Left;
					var newSrcY = srcInfo.Cy + delta;
					if (newSrcY <= srcRect.Top + Eps || newSrcY >= srcRect.Bottom - Eps)
					{
						continue;
					}

					np0 = new(newSrcX, newSrcY);
					np1 = new(p3.X, newSrcY);
					np2 = new(p3.X, p3.Y);
				}

				var firstSegDegenerate = SamePoint(np0, np1, Eps);
				var secondSegDegenerate = SamePoint(np1, np2, Eps);
				if (firstSegDegenerate && secondSegDegenerate)
				{
					continue;
				}

				if (!firstSegDegenerate && SegmentHitsAnyRect(np0, np1, realNodeRects, [srcId], 1))
				{
					continue;
				}

				if (!secondSegDegenerate && SegmentHitsAnyRect(np1, np2, realNodeRects, [dstId], 1))
				{
					continue;
				}

				var firstSegConflicts = !firstSegDegenerate && SegmentConflictsWithAnyEdge(np0, np1, edges, edge, Eps, skipDegenerateOther: true);
				var secondSegConflicts = !secondSegDegenerate && SegmentConflictsWithAnyEdge(np1, np2, edges, edge, Eps, skipDegenerateOther: true);
				if (firstSegConflicts || secondSegConflicts)
				{
					continue;
				}

				newPts = firstSegDegenerate ? [np1, np2] : secondSegDegenerate ? [np0, np1] : [np0, np1, np2];
				break;
			}

			if (newPts is not null)
			{
				edge.Points = newPts;
			}
		}
	}
}
