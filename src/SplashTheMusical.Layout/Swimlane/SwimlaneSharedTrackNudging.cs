using static SplashTheMusical.Layout.Swimlane.SwimlaneGeometry;

namespace SplashTheMusical.Layout.Swimlane;

/// <summary>
/// mermaid 12.3.0's <c>swimlanes/direction/sharedTrackNudging.ts</c>: an interior segment that runs on or close beside
/// another edge's segment moves to a parallel track, or its edge leaves its source by a short stub onto that track.
/// </summary>
internal static class SwimlaneSharedTrackNudging
{
	private const double EpsLocal = 1e-3;
	private const double MinShared = 8;
	private const double TrackShift = 7;
	private const double MinTrackGap = TrackShift;
	private const double SourceDetourStub = 20;
	private const double Buffer = 2;
	private const int MaxIterations = 12;

	private static readonly double[] Shifts = [-TrackShift, TrackShift, -2 * TrackShift, 2 * TrackShift, -3 * TrackShift, 3 * TrackShift];

	private sealed class SegmentLite(SwimlaneSegment segment, SwimlaneEdge edge, bool interior)
	{
		public SwimlaneSegment Segment { get; } = segment;

		public SwimlaneEdge Edge { get; } = edge;

		public bool Interior { get; } = interior;

		public int Index => Segment.Index;

		public SwimlanePoint A => Segment.A;

		public SwimlanePoint B => Segment.B;

		public bool Horizontal => Segment.Horizontal;

		public bool Vertical => Segment.Vertical;
	}

	private sealed class SourceDetourContext(SwimlanePoint sourceCenter, SwimlanePoint targetCenter, SwimlaneRect sourceRect, List<SwimlanePoint> tail)
	{
		public SwimlanePoint SourceCenter { get; } = sourceCenter;

		public SwimlanePoint TargetCenter { get; } = targetCenter;

		public SwimlaneRect SourceRect { get; } = sourceRect;

		public List<SwimlanePoint> Tail { get; } = tail;
	}

	/// <summary><c>nudgeSharedInteriorSubpaths</c>.</summary>
	public static void NudgeSharedInteriorSubpaths(List<SwimlaneEdge> edges, SwimlaneNodeMap nodeByIdMap)
	{
		var (realNodeRects, labelRects) = CollectNodeRectEntries(nodeByIdMap.Values);

		static List<SegmentLite> SegmentsFor(SwimlaneEdge edge, List<SwimlanePoint> points) =>
			OrthogonalSegmentsForPoints(points, EpsLocal)
				.ConvertAll(segment => new SegmentLite(segment, edge, segment.Index >= 1 && segment.Index <= points.Count - 3));

		List<SegmentLite> AllSegments()
		{
			var result = new List<SegmentLite>();
			foreach (var edge in edges)
			{
				if (edge.IsLayoutOnly || edge.Points is not { Count: >= 2 } points)
				{
					continue;
				}

				result.AddRange(SegmentsFor(edge, DedupeConsecutivePoints(points)));
			}

			return result;
		}

		static bool HasCrowdedParallelTrack(SegmentLite a, SegmentLite b)
		{
			if (a.Horizontal && b.Horizontal)
			{
				return OverlapLength(a.A.X, a.B.X, b.A.X, b.B.X) >= MinShared && Math.Abs(a.A.Y - b.A.Y) < MinTrackGap;
			}

			if (a.Vertical && b.Vertical)
			{
				return OverlapLength(a.A.Y, a.B.Y, b.A.Y, b.B.Y) >= MinShared && Math.Abs(a.A.X - b.A.X) < MinTrackGap;
			}

			return false;
		}

		bool CandidateIsSafe(SwimlaneEdge edge, List<SwimlanePoint> candidate)
		{
			var candidateSegments = SegmentsFor(edge, candidate);
			if (candidateSegments.Count != candidate.Count - 1)
			{
				return false;
			}

			var endpointIds = new List<string>();
			if (!string.IsNullOrEmpty(edge.Start))
			{
				endpointIds.Add(edge.Start);
			}

			if (!string.IsNullOrEmpty(edge.End))
			{
				endpointIds.Add(edge.End);
			}

			string[] ownLabelIds = string.IsNullOrEmpty(edge.LabelNodeId) ? [] : [edge.LabelNodeId];
			foreach (var segment in candidateSegments)
			{
				if (SegmentHitsAnyRect(segment.A, segment.B, realNodeRects, endpointIds, -Buffer))
				{
					return false;
				}

				if (SegmentHitsAnyRect(segment.A, segment.B, labelRects, ownLabelIds, -Buffer))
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
					foreach (var otherSegment in SegmentsFor(other, DedupeConsecutivePoints(otherPoints)))
					{
						if (HasCrowdedParallelTrack(candidateSegment, otherSegment))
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

		static List<SwimlanePoint>? ShiftedCandidate(SegmentLite segment, double shift)
		{
			var points = DedupeConsecutivePoints(segment.Edge.Points ?? []);
			if (points.Count < 4 || segment.Index >= points.Count - 1)
			{
				return null;
			}

			var candidate = points.ConvertAll(p => p.Copy());
			if (segment.Horizontal)
			{
				candidate[segment.Index].Y += shift;
				candidate[segment.Index + 1].Y += shift;
			}
			else if (segment.Vertical)
			{
				candidate[segment.Index].X += shift;
				candidate[segment.Index + 1].X += shift;
			}
			else
			{
				return null;
			}

			return SegmentsFor(segment.Edge, candidate).Count == candidate.Count - 1 ? candidate : null;
		}

		static SwimlanePoint NodeCenter(SwimlaneNode node, SwimlaneRect rect) =>
			new(node.X ?? ((rect.Left + rect.Right) / 2), node.Y ?? ((rect.Top + rect.Bottom) / 2));

		SourceDetourContext? SourceDetourContextFor(SegmentLite segment)
		{
			var edge = segment.Edge;
			var points = DedupeConsecutivePoints(edge.Points ?? []);
			if (points.Count != 4 || segment.Index != 1)
			{
				return null;
			}

			var sourceNode = string.IsNullOrEmpty(edge.Start) ? null : nodeByIdMap.Get(edge.Start);
			var targetNode = string.IsNullOrEmpty(edge.End) ? null : nodeByIdMap.Get(edge.End);
			var sourceRect = sourceNode is null ? null : RectOfNodeBounds(sourceNode);
			var targetRect = targetNode is null ? null : RectOfNodeBounds(targetNode);
			var tail = points.GetRange(segment.Index + 2, points.Count - (segment.Index + 2));
			if (sourceNode is null || targetNode is null || sourceRect is not { } source || targetRect is not { } target || tail.Count == 0)
			{
				return null;
			}

			return new SourceDetourContext(NodeCenter(sourceNode, source), NodeCenter(targetNode, target), source, tail);
		}

		static List<SwimlanePoint>? VerticalSourceDetour(SegmentLite segment, double shift, SourceDetourContext context)
		{
			var targetBelow = context.TargetCenter.Y >= context.SourceCenter.Y;
			var sourcePortY = targetBelow ? context.SourceRect.Bottom : context.SourceRect.Top;
			var stubY = sourcePortY + (targetBelow ? SourceDetourStub : -SourceDetourStub);
			if ((targetBelow && segment.B.Y <= stubY + EpsLocal) || (!targetBelow && segment.B.Y >= stubY - EpsLocal))
			{
				return null;
			}

			var railX = segment.A.X + shift;
			List<SwimlanePoint> path =
			[
				new(context.SourceCenter.X, sourcePortY),
				new(context.SourceCenter.X, stubY),
				new(railX, stubY),
				new(railX, segment.B.Y),
				.. context.Tail,
			];
			return DedupeConsecutivePoints(path, EpsLocal);
		}

		static List<SwimlanePoint>? HorizontalSourceDetour(SegmentLite segment, double shift, SourceDetourContext context)
		{
			var targetRight = context.TargetCenter.X >= context.SourceCenter.X;
			var sourcePortX = targetRight ? context.SourceRect.Right : context.SourceRect.Left;
			var stubX = sourcePortX + (targetRight ? SourceDetourStub : -SourceDetourStub);
			if ((targetRight && segment.B.X <= stubX + EpsLocal) || (!targetRight && segment.B.X >= stubX - EpsLocal))
			{
				return null;
			}

			var railY = segment.A.Y + shift;
			List<SwimlanePoint> path =
			[
				new(sourcePortX, context.SourceCenter.Y),
				new(stubX, context.SourceCenter.Y),
				new(stubX, railY),
				new(segment.B.X, railY),
				.. context.Tail,
			];
			return DedupeConsecutivePoints(path, EpsLocal);
		}

		List<SwimlanePoint>? SourceDetourCandidate(SegmentLite segment, double shift)
		{
			if (SourceDetourContextFor(segment) is not { } context)
			{
				return null;
			}

			if (segment.Vertical)
			{
				return VerticalSourceDetour(segment, shift, context);
			}

			return segment.Horizontal ? HorizontalSourceDetour(segment, shift, context) : null;
		}

		for (var iteration = 0; iteration < MaxIterations; iteration++)
		{
			var segments = AllSegments();
			var fix = false;
			for (var i = 0; i < segments.Count && !fix; i++)
			{
				for (var j = i + 1; j < segments.Count && !fix; j++)
				{
					var first = segments[i];
					var second = segments[j];
					if (ReferenceEquals(first.Edge, second.Edge) || !HasCrowdedParallelTrack(first, second))
					{
						continue;
					}

					var candidates = new List<SegmentLite>();
					if (first.Interior)
					{
						candidates.Add(first);
					}

					if (second.Interior)
					{
						candidates.Add(second);
					}

					foreach (var segment in candidates)
					{
						foreach (var shift in Shifts)
						{
							var direct = ShiftedCandidate(segment, shift);
							if (direct is not null && CandidateIsSafe(segment.Edge, direct))
							{
								segment.Edge.Points = direct;
								fix = true;
								break;
							}

							var detoured = SourceDetourCandidate(segment, shift);
							if (detoured is not null && CandidateIsSafe(segment.Edge, detoured))
							{
								segment.Edge.Points = detoured;
								fix = true;
								break;
							}
						}

						if (fix)
						{
							break;
						}
					}
				}
			}

			if (!fix)
			{
				return;
			}
		}
	}
}
