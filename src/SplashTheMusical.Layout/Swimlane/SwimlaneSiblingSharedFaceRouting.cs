using static SplashTheMusical.Layout.Swimlane.SwimlaneGeometry;

namespace SplashTheMusical.Layout.Swimlane;

/// <summary>
/// mermaid 12.3.0's <c>swimlanes/direction/siblingSharedFaceRouting.ts</c>: a three-segment detour between two nodes in
/// one row or column becomes a straight line, shifted along the faces when the plain one is taken.
/// </summary>
internal static class SwimlaneSiblingSharedFaceRouting
{
	private const double Eps = 1e-6;
	private const double MinPortSpacing = 8;
	private const double PortShift = MinPortSpacing / 2;
	private const double LabelClearanceBuffer = 3;

	/// <summary><c>EDGE_ROUTING.MIN_ARROWHEAD_SPACING</c>.</summary>
	private const double MinArrowheadSpacing = 12;

	/// <summary>
	/// <c>crowdsFaceNeighbour</c>: whether another edge already ends or starts on the same face of the node within an
	/// arrowhead of <paramref name="end"/>. <paramref name="alongX"/> says the face runs along x.
	/// </summary>
	private static bool CrowdsFaceNeighbour(List<SwimlaneEdge> edges, SwimlaneEdge edge, string nodeId, SwimlaneNodeBounds info, SwimlanePoint end,
		bool alongX)
	{
		double Along(SwimlanePoint p) => alongX ? p.X : p.Y;
		double Across(SwimlanePoint p) => alongX ? p.Y : p.X;
		var centreAcross = alongX ? info.Cy : info.Cx;
		var faceSide = Sign(Across(end) - centreAcross);
		foreach (var other in edges)
		{
			if (ReferenceEquals(other, edge) || other.IsLayoutOnly || other.Points is not { Count: > 0 } points)
			{
				continue;
			}

			var attached = new List<SwimlanePoint>();
			if (other.End == nodeId)
			{
				attached.Add(points[^1]);
			}

			if (other.Start == nodeId)
			{
				attached.Add(points[0]);
			}

			if (attached.Exists(p => Sign(Across(p) - centreAcross) == faceSide && Math.Abs(Along(p) - Along(end)) < MinArrowheadSpacing))
			{
				return true;
			}
		}

		return false;
	}

	private static string PairKey(string a, string b) => string.CompareOrdinal(a, b) < 0 ? $"{a}::{b}" : $"{b}::{a}";

	/// <summary><c>straightenCollinearSiblingDetours</c>.</summary>
	public static void StraightenCollinearSiblingDetours(List<SwimlaneEdge> edges, List<SwimlaneNode> nodes)
	{
		var (nodeInfoById, realNodeRects) = CollectRealNodeBounds(nodes);
		var labelDimById = new Dictionary<string, (double W, double H)>(StringComparer.Ordinal);
		foreach (var n in nodes)
		{
			if (n.IsGroup)
			{
				continue;
			}

			if (n.IsEdgeLabel)
			{
				labelDimById[n.Id] = (n.Width ?? 0, n.Height ?? 0);
			}
		}

		double LabelClearanceFor(SwimlaneEdge thisEdge, string thisSrcId, string thisDstId, bool axisX)
		{
			var targetPair = PairKey(thisSrcId, thisDstId);
			var maxHalf = 0.0;
			void Consider(string? labelId)
			{
				if (string.IsNullOrEmpty(labelId) || !labelDimById.TryGetValue(labelId, out var dim))
				{
					return;
				}

				var half = axisX ? dim.W / 2 : dim.H / 2;
				if (half > maxHalf)
				{
					maxHalf = half;
				}
			}

			Consider(thisEdge.LabelNodeId);
			foreach (var other in edges)
			{
				if (ReferenceEquals(other, thisEdge) || other.IsLayoutOnly)
				{
					continue;
				}

				if (string.IsNullOrEmpty(other.Start) || string.IsNullOrEmpty(other.End))
				{
					continue;
				}

				if (PairKey(other.Start, other.End) != targetPair)
				{
					continue;
				}

				Consider(other.LabelNodeId);
			}

			return maxHalf > 0 ? maxHalf + LabelClearanceBuffer : 0;
		}

		foreach (var edge in edges)
		{
			if (edge.IsLayoutOnly)
			{
				continue;
			}

			if (ClassifyThreeSegmentRoute(edge.Points, Eps) is null)
			{
				continue;
			}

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
			if (collinearX == collinearY)
			{
				continue;
			}

			SwimlanePoint targetSrc;
			SwimlanePoint targetDst;
			if (collinearX)
			{
				var dstBelow = dstInfo.Cy > srcInfo.Cy;
				targetSrc = new(srcInfo.Cx, dstBelow ? srcInfo.Rect.Bottom : srcInfo.Rect.Top);
				targetDst = new(dstInfo.Cx, dstBelow ? dstInfo.Rect.Top : dstInfo.Rect.Bottom);
			}
			else
			{
				var dstEast = dstInfo.Cx > srcInfo.Cx;
				targetSrc = new(dstEast ? srcInfo.Rect.Right : srcInfo.Rect.Left, srcInfo.Cy);
				targetDst = new(dstEast ? dstInfo.Rect.Left : dstInfo.Rect.Right, dstInfo.Cy);
			}

			string[] excluded = [srcId, dstId];
			if (SegmentHitsAnyRect(targetSrc, targetDst, realNodeRects, excluded, 1))
			{
				continue;
			}

			var shiftAxisX = collinearX;
			var labelShift = LabelClearanceFor(edge, srcId, dstId, shiftAxisX);
			var effectiveShift = labelShift > PortShift ? labelShift : PortShift;
			double[] deltas = [0, effectiveShift, -effectiveShift];
			List<SwimlanePoint>? crowded = null;
			foreach (var delta in deltas)
			{
				var shiftedSrc = targetSrc.Copy();
				var shiftedDst = targetDst.Copy();
				if (collinearX)
				{
					shiftedSrc.X += delta;
					shiftedDst.X += delta;
					if (shiftedSrc.X <= srcInfo.Rect.Left || shiftedSrc.X >= srcInfo.Rect.Right)
					{
						continue;
					}

					if (shiftedDst.X <= dstInfo.Rect.Left || shiftedDst.X >= dstInfo.Rect.Right)
					{
						continue;
					}
				}
				else
				{
					shiftedSrc.Y += delta;
					shiftedDst.Y += delta;
					if (shiftedSrc.Y <= srcInfo.Rect.Top || shiftedSrc.Y >= srcInfo.Rect.Bottom)
					{
						continue;
					}

					if (shiftedDst.Y <= dstInfo.Rect.Top || shiftedDst.Y >= dstInfo.Rect.Bottom)
					{
						continue;
					}
				}

				if (SegmentHitsAnyRect(shiftedSrc, shiftedDst, realNodeRects, excluded, 1))
				{
					continue;
				}

				if (SegmentConflictsWithAnyEdge(shiftedSrc, shiftedDst, edges, edge, Eps))
				{
					continue;
				}

				List<SwimlanePoint> rescued = [shiftedSrc, shiftedDst];
				if (CrowdsFaceNeighbour(edges, edge, srcId, srcInfo, shiftedSrc, shiftAxisX)
					|| CrowdsFaceNeighbour(edges, edge, dstId, dstInfo, shiftedDst, shiftAxisX))
				{
					crowded ??= rescued;
					continue;
				}

				edge.Points = rescued;
				crowded = null;
				break;
			}

			if (crowded is not null)
			{
				edge.Points = crowded;
			}
		}
	}
}
