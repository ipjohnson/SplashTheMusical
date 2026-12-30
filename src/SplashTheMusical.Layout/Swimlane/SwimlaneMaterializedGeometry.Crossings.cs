using InauguralSwim;
using SplashTheMusical.Layout.Dagre;
using SplashTheMusical.Layout.Paths;
using static SplashTheMusical.Layout.Swimlane.SwimlaneGeometry;

namespace SplashTheMusical.Layout.Swimlane;

internal static partial class SwimlaneMaterializedGeometry
{
	private sealed class CrossingExternalRail
	{
		public required SwimlaneEdge Edge { get; init; }

		public required List<SwimlanePoint> Points { get; init; }

		public required int SegmentIndex { get; init; }

		public required bool Vertical { get; init; }

		public required SwimlaneSide Side { get; init; }

		public required double Coord { get; init; }

		public required double Min { get; init; }

		public required double Max { get; init; }
	}

	/// <summary>
	/// A horizontal or vertical segment as <see cref="SwimlaneGeometry.OrthogonalSegmentsStrictlyCross"/> reads it: the
	/// coordinate of its first point on the fixed axis, and its range on the other. The values are fields because the
	/// counts read them in their innermost loops, where a debug build would call a property getter.
	/// </summary>
	private readonly struct CrossingSegment(bool horizontal, double at, double min, double max)
	{
		public readonly bool Horizontal = horizontal;

		public readonly double At = at;

		public readonly double Min = min;

		public readonly double Max = max;

		public static CrossingSegment Of(SwimlaneSegment segment) => segment.Horizontal
			? new(true, segment.A.Y, Math.Min(segment.A.X, segment.B.X), Math.Max(segment.A.X, segment.B.X))
			: new(false, segment.A.X, Math.Min(segment.A.Y, segment.B.Y), Math.Max(segment.A.Y, segment.B.Y));

		public static CrossingSegment[] Of(List<SwimlaneSegment> segments)
		{
			var result = new CrossingSegment[segments.Count];
			for (var index = 0; index < result.Length; index++)
			{
				result[index] = Of(segments[index]);
			}

			return result;
		}

		/// <summary><see cref="Of(List{SwimlaneSegment})"/> of <see cref="SwimlaneGeometry.OrthogonalSegmentsForPoints"/>, without the list between.</summary>
		public static CrossingSegment[] OfPoints(IReadOnlyList<SwimlanePoint> points)
		{
			var result = new List<CrossingSegment>(Math.Max(0, points.Count - 1));
			for (var i = 0; i < points.Count - 1; i++)
			{
				var a = points[i];
				var b = points[i + 1];
				if (IsHorizontalSegment(a, b))
				{
					result.Add(new(true, a.Y, Math.Min(a.X, b.X), Math.Max(a.X, b.X)));
				}
				else if (IsVerticalSegment(a, b))
				{
					result.Add(new(false, a.X, Math.Min(a.Y, b.Y), Math.Max(a.Y, b.Y)));
				}
			}

			return [.. result];
		}

		/// <summary>The segments of one direction, in their order.</summary>
		public static CrossingSegment[] OfDirection(CrossingSegment[] segments, bool horizontal)
		{
			var result = new List<CrossingSegment>(segments.Length);
			foreach (var segment in segments)
			{
				if (segment.Horizontal == horizontal)
				{
					result.Add(segment);
				}
			}

			return [.. result];
		}

		/// <summary><see cref="SwimlaneGeometry.OrthogonalSegmentsStrictlyCross"/> of a horizontal and a vertical segment.</summary>
		public bool StrictlyCrosses(CrossingSegment other, double epsilon) =>
			Horizontal != other.Horizontal && other.At > Min + epsilon && other.At < Max - epsilon && At > other.Min + epsilon && At < other.Max - epsilon;

		/// <summary>
		/// The strict crossings of <paramref name="horizontal"/> with <paramref name="vertical"/>, added to
		/// <paramref name="count"/>. The count stops once it passes <paramref name="max"/>.
		/// </summary>
		public static int CountCrossings(CrossingSegment[] horizontal, CrossingSegment[] vertical, int count, int max, double epsilon)
		{
			foreach (ref readonly var h in horizontal.AsSpan())
			{
				var low = h.Min + epsilon;
				var high = h.Max - epsilon;
				foreach (ref readonly var v in vertical.AsSpan())
				{
					if (v.At > low && v.At < high && h.At > v.Min + epsilon && h.At < v.Max - epsilon && ++count > max)
					{
						return count;
					}
				}
			}

			return count;
		}
	}

	/// <summary>
	/// A candidate route of the crossing searches and what they read of it. Each value depends only on the route's points,
	/// and no candidate's points change once it is made, so each is worked out once in a pass, when a search first needs it.
	/// </summary>
	private sealed class CrossingCandidate(List<SwimlanePoint> points)
	{
		private int _bends = -1;

		public List<SwimlanePoint> Points { get; } = points;

		/// <summary><see cref="SwimlaneGeometry.CountOrthogonalBends"/> of the route as it is.</summary>
		public int Bends => _bends >= 0 ? _bends : _bends = CountOrthogonalBends(Points, EpsLocal);

		/// <summary>The segments of the route without consecutive repeats, as the single search counts them.</summary>
		public CrossingSegment[]? Segments { get; set; }

		/// <summary>The paired search's reading.</summary>
		public CrossingPairFacts? Paired { get; set; }

		/// <summary>The segments of the route as it is, which the tests of the nodes and the shared tracks read.</summary>
		public List<SwimlaneSegment> PathSegments => field ??= SegmentsFor(Points);

		public SwimlaneRouteShape Shape => field ??= RouteShape(Points);

		/// <summary>Whether the route runs through a node other than its edge's ends, once a test has read it.</summary>
		public bool? HitsNode { get; set; }

		/// <summary>The edge whose route the candidate's last shared a track with or touched at a bend.</summary>
		public SwimlaneEdge? LastConflict { get; set; }
	}

	/// <summary>
	/// The simplified route the paired search reads in place of a candidate, or <see cref="HitsNode"/> when that route
	/// runs through a node other than its edge's ends.
	/// </summary>
	private sealed class CrossingPairFacts
	{
		public required bool HitsNode { get; init; }

		public required List<SwimlanePoint> Path { get; init; }

		public string Key { get; init; } = "";

		public List<SwimlaneSegment> Segments { get; init; } = [];

		public CrossingSegment[] CrossingSegments { get; init; } = [];

		public CrossingSegment[] Horizontal { get; init; } = [];

		public CrossingSegment[] Vertical { get; init; } = [];

		public int Bends { get; init; }

		public int TotalBends { get; init; }

		public double Length { get; init; }

		public SwimlaneRouteShape? Shape { get; set; }

		/// <summary>The edges of the last shared-track conflicts the paired search found for the route, at most two.</summary>
		public SwimlaneEdge? FirstConflict { get; set; }

		public SwimlaneEdge? SecondConflict { get; set; }
	}

	/// <summary>
	/// The segments of every route by the index of its edge, each direction sorted by <see cref="CrossingSegment.At"/>, so a
	/// count of crossings reads only the segments whose fixed coordinate falls within a segment's range.
	/// </summary>
	private sealed class CrossingSegmentIndex
	{
		private readonly double[] _horizontalAt;
		private readonly CrossingSegment[] _horizontal;
		private readonly int[] _horizontalOwner;
		private readonly double[] _verticalAt;
		private readonly CrossingSegment[] _vertical;
		private readonly int[] _verticalOwner;

		public CrossingSegmentIndex(CrossingSegment[][] segmentsByOwner)
		{
			(_horizontalAt, _horizontal, _horizontalOwner) = Sorted(segmentsByOwner, true);
			(_verticalAt, _vertical, _verticalOwner) = Sorted(segmentsByOwner, false);
		}

		private static (double[] At, CrossingSegment[] Segments, int[] Owners) Sorted(CrossingSegment[][] segmentsByOwner, bool horizontal)
		{
			var segments = new List<CrossingSegment>();
			var owners = new List<int>();
			for (var owner = 0; owner < segmentsByOwner.Length; owner++)
			{
				foreach (var segment in segmentsByOwner[owner])
				{
					if (segment.Horizontal == horizontal)
					{
						segments.Add(segment);
						owners.Add(owner);
					}
				}
			}

			var at = new double[segments.Count];
			var order = new int[segments.Count];
			for (var index = 0; index < at.Length; index++)
			{
				at[index] = segments[index].At;
				order[index] = index;
			}

			// Only counts read the index, so the order of equal coordinates does not matter.
			Array.Sort(at, order);
			var sortedSegments = new CrossingSegment[order.Length];
			var sortedOwners = new int[order.Length];
			for (var index = 0; index < order.Length; index++)
			{
				sortedSegments[index] = segments[order[index]];
				sortedOwners[index] = owners[order[index]];
			}

			return (at, sortedSegments, sortedOwners);
		}

		/// <summary>
		/// The crossings of <paramref name="segments"/> with every route but <paramref name="skipOwner"/>'s, added to
		/// <paramref name="perOwner"/> by route when it is given. The count stops once it passes <paramref name="max"/>.
		/// </summary>
		public int Count(CrossingSegment[] segments, int skipOwner, int max, int[]? perOwner, double epsilon)
		{
			var count = 0;
			foreach (ref readonly var segment in segments.AsSpan())
			{
				var (at, others, owners) = segment.Horizontal ? (_verticalAt, _vertical, _verticalOwner) : (_horizontalAt, _horizontal, _horizontalOwner);
				var low = segment.Min + epsilon;
				var high = segment.Max - epsilon;
				// Array.Sort puts NaN first, where `at > low` is false as for every coordinate at or below low.
				var first = 0;
				var last = at.Length;
				while (first < last)
				{
					var middle = (first + last) >>> 1;
					if (at[middle] > low)
					{
						last = middle;
					}
					else
					{
						first = middle + 1;
					}
				}

				for (var index = first; index < at.Length && at[index] < high; index++)
				{
					if (owners[index] != skipOwner && segment.At > others[index].Min + epsilon && segment.At < others[index].Max - epsilon)
					{
						count++;
						if (perOwner is not null)
						{
							perOwner[owners[index]]++;
						}

						if (count > max)
						{
							return count;
						}
					}
				}
			}

			return count;
		}
	}

	private sealed class CrossingEdgePair(SwimlaneEdge first, SwimlaneEdge second, int count)
	{
		public SwimlaneEdge First { get; } = first;

		public SwimlaneEdge Second { get; } = second;

		public int Count { get; } = count;
	}

	private sealed class CrossingSnapshot(int count, List<CrossingEdgePair> pairs, HashSet<SwimlaneEdge> edgeSet, List<SwimlaneEdge> edges)
	{
		public int Count { get; } = count;

		public List<CrossingEdgePair> Pairs { get; } = pairs;

		public HashSet<SwimlaneEdge> EdgeSet { get; } = edgeSet;

		public List<SwimlaneEdge> Edges { get; } = edges;
	}

	private sealed class CrossingPairCandidate(CrossingPairFacts facts, CrossingSegment[] horizontal, CrossingSegment[] vertical, int totalBends,
		double length, int[] crossingsWith, int otherCrossings)
	{
		/// <summary>The route and what is read of it. The other values copy some of it for the pair loop.</summary>
		public CrossingPairFacts Facts { get; } = facts;

		public CrossingSegment[] Horizontal { get; } = horizontal;

		public CrossingSegment[] Vertical { get; } = vertical;

		public int TotalBends { get; } = totalBends;

		public double Length { get; } = length;

		/// <summary>The candidate's crossings with each visible edge's route, by the edge's index; 0 for its own edge.</summary>
		public int[] CrossingsWith { get; } = crossingsWith;

		/// <summary>The sum of <see cref="CrossingsWith"/>.</summary>
		public int OtherCrossings { get; } = otherCrossings;

		public List<SwimlanePoint> Path => Facts.Path;

		/// <summary>
		/// How many edges' routes share a track with the candidate's or touch it at a bend, counted up to 2, or -1 before a
		/// pair that would win first reads it. A pair needs at most one such edge, the other of the pair, so the count
		/// stops at 2.
		/// </summary>
		public int SharedTrackConflictCount { get; set; } = -1;

		/// <summary>The edge of the first shared-track conflict, when <see cref="SharedTrackConflictCount"/> is 1.</summary>
		public SwimlaneEdge? SharedTrackConflict { get; set; }
	}

	private sealed class CrossingPairOption(SwimlaneEdge edge, List<CrossingPairCandidate> candidates)
	{
		public SwimlaneEdge Edge { get; } = edge;

		public List<CrossingPairCandidate> Candidates { get; } = candidates;
	}

	private sealed class CrossingPairScore(Dictionary<SwimlaneEdge, List<SwimlanePoint>> replacements, int crossings, int bends, double length)
	{
		public Dictionary<SwimlaneEdge, List<SwimlanePoint>> Replacements { get; } = replacements;

		public int Crossings { get; } = crossings;

		public int Bends { get; } = bends;

		public double Length { get; } = length;
	}

	private sealed class CrossingPairScoring(CrossingSnapshot current, int currentBends, double currentLength,
		Dictionary<SwimlaneEdge, int> baseBendsByEdge, Dictionary<SwimlaneEdge, double> baseLengthByEdge)
	{
		public CrossingSnapshot Current { get; } = current;

		public int CurrentBends { get; } = currentBends;

		public double CurrentLength { get; } = currentLength;

		public Dictionary<SwimlaneEdge, int> BaseBendsByEdge { get; } = baseBendsByEdge;

		public Dictionary<SwimlaneEdge, double> BaseLengthByEdge { get; } = baseLengthByEdge;
	}

	private static Dictionary<SwimlaneEdge, List<SwimlanePoint>> NewCrossingReplacements() => new(ReferenceEqualityComparer.Instance);

	private static List<string> CrossingEndpointIds(SwimlaneEdge edge)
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

	private static string CrossingPathKey(List<SwimlanePoint> points)
	{
		var key = new System.Text.StringBuilder(points.Count * 20);
		for (var i = 0; i < points.Count; i++)
		{
			if (i > 0)
			{
				key.Append('|');
			}

			key.Append(ToFixed(points[i].X, 3)).Append(',').Append(ToFixed(points[i].Y, 3));
		}

		return key.ToString();
	}

	/// <summary><c>reassignCrossingExternalRailChannels</c>.</summary>
	public static void ReassignCrossingExternalRailChannels(List<SwimlaneEdge> edges, SwimlaneNodeMap nodeByIdMap)
	{
		const double Buffer = 2;
		const double RailChannelGap = 12;
		const int MaxIterations = 4;
		const int MaxExhaustiveComponent = 6;

		var (realNodeRects, labelRects) = CollectNodeRectEntries(nodeByIdMap.Values);
		var visibleEdges = VisibleEdges(edges);

		List<SwimlanePoint> ReplacementPointsFor(SwimlaneEdge edge, Dictionary<SwimlaneEdge, List<SwimlanePoint>>? replacements = null) =>
			DedupeConsecutivePoints(replacements is not null && replacements.TryGetValue(edge, out var replaced) ? replaced : edge.Points ?? []);

		static int PairCrossings(List<SwimlaneSegment> firstSegments, List<SwimlaneSegment> secondSegments)
		{
			var count = 0;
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

			return count;
		}

		// No route changes between an iteration's count of the current routes and its counts with replacements, so those
		// recount only the pairs with a replaced edge.
		var baseSegmentsByEdge = new List<SwimlaneSegment>[visibleEdges.Count];
		var basePairCrossings = new int[visibleEdges.Count, visibleEdges.Count];
		var baseCrossings = 0;
		int CurrentStrictCrossingCount()
		{
			for (var i = 0; i < visibleEdges.Count; i++)
			{
				baseSegmentsByEdge[i] = SegmentsFor(ReplacementPointsFor(visibleEdges[i]));
			}

			baseCrossings = 0;
			for (var i = 0; i < visibleEdges.Count; i++)
			{
				for (var j = i + 1; j < visibleEdges.Count; j++)
				{
					basePairCrossings[i, j] = PairCrossings(baseSegmentsByEdge[i], baseSegmentsByEdge[j]);
					baseCrossings += basePairCrossings[i, j];
				}
			}

			return baseCrossings;
		}

		int StrictCrossingCount(Dictionary<SwimlaneEdge, List<SwimlanePoint>> replacements)
		{
			var segmentsByEdge = new List<SwimlaneSegment>[visibleEdges.Count];
			var replaced = new bool[visibleEdges.Count];
			for (var i = 0; i < visibleEdges.Count; i++)
			{
				replaced[i] = replacements.ContainsKey(visibleEdges[i]);
				segmentsByEdge[i] = replaced[i] ? SegmentsFor(ReplacementPointsFor(visibleEdges[i], replacements)) : baseSegmentsByEdge[i];
			}

			var count = baseCrossings;
			for (var i = 0; i < visibleEdges.Count; i++)
			{
				for (var j = i + 1; j < visibleEdges.Count; j++)
				{
					if (replaced[i] || replaced[j])
					{
						count += PairCrossings(segmentsByEdge[i], segmentsByEdge[j]) - basePairCrossings[i, j];
					}
				}
			}

			return count;
		}

		int TotalBends(Dictionary<SwimlaneEdge, List<SwimlanePoint>>? replacements = null)
		{
			var sum = 0;
			foreach (var edge in visibleEdges)
			{
				sum += CountOrthogonalBends(ReplacementPointsFor(edge, replacements));
			}

			return sum;
		}

		(SwimlaneRect Src, SwimlaneRect Dst)? EndpointRectsFor(SwimlaneEdge edge)
		{
			var srcNode = string.IsNullOrEmpty(edge.Start) ? null : nodeByIdMap.Get(edge.Start);
			var dstNode = string.IsNullOrEmpty(edge.End) ? null : nodeByIdMap.Get(edge.End);
			var src = srcNode is null ? null : RectOfNodeBounds(srcNode);
			var dst = dstNode is null ? null : RectOfNodeBounds(dstNode);
			return src is { } s && dst is { } d ? (s, d) : null;
		}

		CrossingExternalRail? CrossingExternalRailForSegment(SwimlaneEdge edge, List<SwimlanePoint> points, SwimlaneSegment segment)
		{
			if (segment.Index <= 0 || segment.Index + 1 >= points.Count - 1)
			{
				return null;
			}

			if (EndpointRectsFor(edge) is not { } endpointRects)
			{
				return null;
			}

			if (segment.Vertical)
			{
				var coord = segment.A.X;
				var leftBound = Math.Min(endpointRects.Src.Left, endpointRects.Dst.Left);
				var rightBound = Math.Max(endpointRects.Src.Right, endpointRects.Dst.Right);
				SwimlaneSide? side = coord < leftBound - EpsLocal ? SwimlaneSide.Left : coord > rightBound + EpsLocal ? SwimlaneSide.Right : null;
				if (side is not { } s)
				{
					return null;
				}

				return new CrossingExternalRail
				{
					Edge = edge,
					Points = points,
					SegmentIndex = segment.Index,
					Vertical = true,
					Side = s,
					Coord = coord,
					Min = Math.Min(segment.A.Y, segment.B.Y),
					Max = Math.Max(segment.A.Y, segment.B.Y),
				};
			}

			if (segment.Horizontal)
			{
				var coord = segment.A.Y;
				var topBound = Math.Min(endpointRects.Src.Top, endpointRects.Dst.Top);
				var bottomBound = Math.Max(endpointRects.Src.Bottom, endpointRects.Dst.Bottom);
				SwimlaneSide? side = coord < topBound - EpsLocal ? SwimlaneSide.Top : coord > bottomBound + EpsLocal ? SwimlaneSide.Bottom : null;
				if (side is not { } s)
				{
					return null;
				}

				return new CrossingExternalRail
				{
					Edge = edge,
					Points = points,
					SegmentIndex = segment.Index,
					Vertical = false,
					Side = s,
					Coord = coord,
					Min = Math.Min(segment.A.X, segment.B.X),
					Max = Math.Max(segment.A.X, segment.B.X),
				};
			}

			return null;
		}

		List<CrossingExternalRail> CollectCrossingExternalRails()
		{
			var rails = new List<CrossingExternalRail>();
			foreach (var edge in visibleEdges)
			{
				var points = ReplacementPointsFor(edge);
				foreach (var segment in SegmentsFor(points))
				{
					if (CrossingExternalRailForSegment(edge, points, segment) is { } rail)
					{
						rails.Add(rail);
					}
				}
			}

			return rails;
		}

		bool RailsInteract(CrossingExternalRail a, CrossingExternalRail b) =>
			!ReferenceEquals(a.Edge, b.Edge) && a.Vertical == b.Vertical && a.Side == b.Side && OverlapLength(a.Min, a.Max, b.Min, b.Max) >= MinShared;

		List<List<CrossingExternalRail>> ConnectedComponents(List<CrossingExternalRail> rails)
		{
			var result = new List<List<CrossingExternalRail>>();
			var seen = new HashSet<CrossingExternalRail>(ReferenceEqualityComparer.Instance);
			foreach (var rail in rails)
			{
				if (seen.Contains(rail))
				{
					continue;
				}

				var queue = new List<CrossingExternalRail> { rail };
				var component = new List<CrossingExternalRail>();
				seen.Add(rail);
				while (queue.Count > 0)
				{
					var current = queue[^1];
					queue.RemoveAt(queue.Count - 1);
					component.Add(current);
					foreach (var next in rails)
					{
						if (!seen.Contains(next) && RailsInteract(current, next))
						{
							seen.Add(next);
							queue.Add(next);
						}
					}
				}

				if (component.Count > 1)
				{
					result.Add(component);
				}
			}

			return result;
		}

		List<double> UniqueCoordsFor(List<CrossingExternalRail> component)
		{
			var coords = new List<double>();
			foreach (var rail in component)
			{
				if (!coords.Exists(coord => Math.Abs(coord - rail.Coord) < EpsLocal))
				{
					coords.Add(rail.Coord);
				}
			}

			while (coords.Count < component.Count)
			{
				var min = double.PositiveInfinity;
				var max = double.NegativeInfinity;
				foreach (var coord in coords)
				{
					min = Math.Min(min, coord);
					max = Math.Max(max, coord);
				}

				var side = component[0].Side;
				coords.Add(side is SwimlaneSide.Left or SwimlaneSide.Top
					? min - (RailChannelGap * (component.Count - coords.Count))
					: max + (RailChannelGap * (component.Count - coords.Count)));
			}

			return coords;
		}

		List<List<double>> CoordinateAssignmentsFor(List<CrossingExternalRail> component)
		{
			var current = new List<double>(component.Count);
			foreach (var rail in component)
			{
				current.Add(rail.Coord);
			}

			var coords = UniqueCoordsFor(component);
			var assignments = new List<List<double>>();
			if (component.Count <= MaxExhaustiveComponent)
			{
				var used = new bool[coords.Count];
				var next = new List<double>();
				void Visit()
				{
					if (next.Count == component.Count)
					{
						var differs = false;
						for (var index = 0; index < next.Count; index++)
						{
							if (Math.Abs(next[index] - current[index]) >= EpsLocal)
							{
								differs = true;
								break;
							}
						}

						if (differs)
						{
							assignments.Add([.. next]);
						}

						return;
					}

					for (var i = 0; i < coords.Count; i++)
					{
						if (used[i])
						{
							continue;
						}

						used[i] = true;
						next.Add(coords[i]);
						Visit();
						next.RemoveAt(next.Count - 1);
						used[i] = false;
					}
				}

				Visit();
				return assignments;
			}

			for (var i = 0; i < current.Count; i++)
			{
				for (var j = i + 1; j < current.Count; j++)
				{
					var assignment = new List<double>(current);
					(assignment[i], assignment[j]) = (assignment[j], assignment[i]);
					assignments.Add(assignment);
				}
			}

			return assignments;
		}

		Dictionary<SwimlaneEdge, List<SwimlanePoint>>? ReplacementsForAssignment(List<CrossingExternalRail> component, List<double> assignment)
		{
			var draftByEdge = NewCrossingReplacements();
			for (var i = 0; i < component.Count; i++)
			{
				var rail = component[i];
				var coord = assignment[i];
				if (!draftByEdge.TryGetValue(rail.Edge, out var points))
				{
					points = new List<SwimlanePoint>(rail.Points.Count);
					foreach (var point in rail.Points)
					{
						points.Add(new SwimlanePoint(point.X, point.Y));
					}
				}

				if (rail.Vertical)
				{
					points[rail.SegmentIndex].X = coord;
					points[rail.SegmentIndex + 1].X = coord;
				}
				else
				{
					points[rail.SegmentIndex].Y = coord;
					points[rail.SegmentIndex + 1].Y = coord;
				}

				draftByEdge[rail.Edge] = points;
			}

			var replacements = NewCrossingReplacements();
			foreach (var (edge, points) in draftByEdge)
			{
				var simplified = SimplifyPolyline(DedupeConsecutivePoints(points));
				if (SegmentsFor(simplified).Count != simplified.Count - 1)
				{
					return null;
				}

				replacements[edge] = simplified;
			}

			return replacements;
		}

		bool CandidateIsSafe(Dictionary<SwimlaneEdge, List<SwimlanePoint>> replacements)
		{
			foreach (var (edge, points) in replacements)
			{
				var endpointIds = CrossingEndpointIds(edge);
				foreach (var segment in SegmentsFor(points))
				{
					if (SegmentHitsAnyRect(segment.A, segment.B, realNodeRects, endpointIds, -Buffer))
					{
						return false;
					}

					if (SegmentHitsAnyRect(segment.A, segment.B, labelRects, [], -Buffer))
					{
						return false;
					}
				}
			}

			for (var i = 0; i < visibleEdges.Count; i++)
			{
				var first = visibleEdges[i];
				var firstChanged = replacements.ContainsKey(first);
				var firstSegments = SegmentsFor(ReplacementPointsFor(first, replacements));
				for (var j = i + 1; j < visibleEdges.Count; j++)
				{
					var second = visibleEdges[j];
					if (!firstChanged && !replacements.ContainsKey(second))
					{
						continue;
					}

					var secondSegments = SegmentsFor(ReplacementPointsFor(second, replacements));
					foreach (var firstSegment in firstSegments)
					{
						foreach (var secondSegment in secondSegments)
						{
							if (SameAxisSegmentOverlapLength(firstSegment, secondSegment, 0.5) >= MinShared)
							{
								return false;
							}
						}
					}
				}
			}

			return true;
		}

		for (var iteration = 0; iteration < MaxIterations; iteration++)
		{
			var currentCrossings = CurrentStrictCrossingCount();
			if (currentCrossings == 0)
			{
				return;
			}

			Dictionary<SwimlaneEdge, List<SwimlanePoint>>? bestReplacements = null;
			var bestCrossings = currentCrossings;
			var bestBends = TotalBends();
			var bestDisplacement = double.PositiveInfinity;
			foreach (var component in ConnectedComponents(CollectCrossingExternalRails()))
			{
				foreach (var assignment in CoordinateAssignmentsFor(component))
				{
					var replacements = ReplacementsForAssignment(component, assignment);
					if (replacements is null || !CandidateIsSafe(replacements))
					{
						continue;
					}

					var candidateCrossings = StrictCrossingCount(replacements);
					if (candidateCrossings >= currentCrossings)
					{
						continue;
					}

					var candidateBends = TotalBends(replacements);
					var candidateDisplacement = 0.0;
					for (var index = 0; index < component.Count; index++)
					{
						candidateDisplacement += Math.Abs(assignment[index] - component[index].Coord);
					}

					if (candidateCrossings > bestCrossings
						|| (candidateCrossings == bestCrossings
							&& (candidateBends > bestBends || (candidateBends == bestBends && candidateDisplacement >= bestDisplacement))))
					{
						continue;
					}

					bestReplacements = replacements;
					bestCrossings = candidateCrossings;
					bestBends = candidateBends;
					bestDisplacement = candidateDisplacement;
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

	/// <summary><c>shortcutRedundantOrthogonalJogs</c>.</summary>
	public static void ShortcutRedundantOrthogonalJogs(List<SwimlaneEdge> edges, SwimlaneNodeMap nodeByIdMap)
	{
		const double Buffer = 2;
		const int MaxIterations = 8;

		var (realNodeRects, labelRects) = CollectNodeRectEntries(nodeByIdMap.Values);
		var visibleEdges = VisibleEdges(edges);

		List<SwimlanePoint> PointsFor(SwimlaneEdge edge, SwimlaneEdge? replacementEdge = null, List<SwimlanePoint>? replacement = null) =>
			DedupeConsecutivePoints(replacementEdge is not null && ReferenceEquals(edge, replacementEdge) ? replacement ?? [] : edge.Points ?? []);

		double PathLength(List<SwimlanePoint> points)
		{
			var sum = 0.0;
			foreach (var segment in SegmentsFor(points))
			{
				sum += JsMath.Hypot(segment.A.X - segment.B.X, segment.A.Y - segment.B.Y);
			}

			return sum;
		}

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

		static bool SegmentRunsAlongRectBorder(SwimlaneSegment segment, SwimlaneRect rect)
		{
			if (segment.Horizontal)
			{
				var y = segment.A.Y;
				var onBorder = Math.Abs(y - rect.Top) < 1 || Math.Abs(y - rect.Bottom) < 1;
				return onBorder && OverlapLength(segment.A.X, segment.B.X, rect.Left, rect.Right) >= MinShared;
			}

			if (segment.Vertical)
			{
				var x = segment.A.X;
				var onBorder = Math.Abs(x - rect.Left) < 1 || Math.Abs(x - rect.Right) < 1;
				return onBorder && OverlapLength(segment.A.Y, segment.B.Y, rect.Top, rect.Bottom) >= MinShared;
			}

			return false;
		}

		List<SwimlaneRect> EndpointRectsFor(SwimlaneEdge edge)
		{
			var rects = new List<SwimlaneRect>();
			foreach (var id in CrossingEndpointIds(edge))
			{
				var node = nodeByIdMap.Get(id);
				if (node is not null && RectOfNodeBounds(node) is { } rect)
				{
					rects.Add(rect);
				}
			}

			return rects;
		}

		static List<List<SwimlanePoint>> ShortcutCandidatesAt(List<SwimlanePoint> points, int index)
		{
			if (index + 3 >= points.Count)
			{
				return [];
			}

			var p0 = points[index];
			var p1 = points[index + 1];
			var p2 = points[index + 2];
			var p3 = points[index + 3];
			var isHvh = IsHorizontalSegment(p0, p1, EpsLocal) && IsVerticalSegment(p1, p2, EpsLocal) && IsHorizontalSegment(p2, p3, EpsLocal);
			var isVhv = IsVerticalSegment(p0, p1, EpsLocal) && IsHorizontalSegment(p1, p2, EpsLocal) && IsVerticalSegment(p2, p3, EpsLocal);
			if (!isHvh && !isVhv)
			{
				return [];
			}

			var outerSegmentsOppose = isHvh ? Sign(p1.X - p0.X) != Sign(p3.X - p2.X) : Sign(p1.Y - p0.Y) != Sign(p3.Y - p2.Y);
			if (!outerSegmentsOppose)
			{
				return [];
			}

			var head = points.GetRange(0, index + 1);
			var tail = points.GetRange(index + 3, points.Count - (index + 3));
			var rawCandidates = new List<List<SwimlanePoint>>();
			if (SameX(p0, p3, EpsLocal) || SameY(p0, p3, EpsLocal))
			{
				rawCandidates.Add([.. head, .. tail]);
			}
			else
			{
				foreach (var corner in new[] { new SwimlanePoint(p0.X, p3.Y), new SwimlanePoint(p3.X, p0.Y) })
				{
					rawCandidates.Add([.. head, corner, .. tail]);
				}
			}

			var seen = new HashSet<string>(StringComparer.Ordinal);
			var result = new List<List<SwimlanePoint>>();
			foreach (var raw in rawCandidates)
			{
				var candidate = SimplifyPolyline(DedupeConsecutivePoints(raw));
				if (SegmentsFor(candidate).Count != candidate.Count - 1)
				{
					continue;
				}

				if (!candidate.Exists(point => SamePoint(point, p3, EpsLocal)))
				{
					continue;
				}

				if (!seen.Add(CrossingPathKey(candidate)))
				{
					continue;
				}

				result.Add(candidate);
			}

			return result;
		}

		bool CandidateIsSafe(SwimlaneEdge edge, List<SwimlanePoint> candidate, int currentCrossings)
		{
			var endpointIds = CrossingEndpointIds(edge);
			var endpointRects = EndpointRectsFor(edge);
			foreach (var segment in SegmentsFor(candidate))
			{
				if (SegmentHitsAnyRect(segment.A, segment.B, realNodeRects, endpointIds, -Buffer))
				{
					return false;
				}

				if (SegmentHitsAnyRect(segment.A, segment.B, labelRects, [], -Buffer))
				{
					return false;
				}

				if (endpointRects.Exists(rect => SegmentRunsAlongRectBorder(segment, rect)))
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

				foreach (var candidateSegment in SegmentsFor(candidate))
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

		for (var iteration = 0; iteration < MaxIterations; iteration++)
		{
			var currentCrossings = StrictCrossingCount();
			SwimlaneEdge? bestEdge = null;
			List<SwimlanePoint>? bestPath = null;
			var bestCrossings = currentCrossings;
			var bestBends = double.PositiveInfinity;
			var bestLength = double.PositiveInfinity;
			foreach (var edge in visibleEdges)
			{
				var currentPoints = PointsFor(edge);
				var currentBends = CountOrthogonalBends(currentPoints, EpsLocal);
				var currentLength = PathLength(currentPoints);
				for (var index = 0; index <= currentPoints.Count - 4; index++)
				{
					foreach (var candidate in ShortcutCandidatesAt(currentPoints, index))
					{
						var candidateBends = CountOrthogonalBends(candidate, EpsLocal);
						var candidateLength = PathLength(candidate);
						var improvesShape = candidateBends < currentBends
							|| (candidateBends == currentBends && candidateLength < currentLength - EpsLocal);
						if (!improvesShape || !CandidateIsSafe(edge, candidate, currentCrossings))
						{
							continue;
						}

						var candidateCrossings = StrictCrossingCount(edge, candidate);
						if (candidateCrossings > bestCrossings
							|| (candidateCrossings == bestCrossings
								&& (candidateBends > bestBends || (candidateBends == bestBends && candidateLength >= bestLength))))
						{
							continue;
						}

						bestEdge = edge;
						bestPath = candidate;
						bestCrossings = candidateCrossings;
						bestBends = candidateBends;
						bestLength = candidateLength;
					}
				}
			}

			if (bestEdge is null || bestPath is null)
			{
				return;
			}

			bestEdge.Points = bestPath;
		}
	}

	/// <summary><c>resolveRenderedOrthogonalCrossings</c>.</summary>

	public static void ResolveRenderedOrthogonalCrossings(List<SwimlaneEdge> edges, SwimlaneNodeMap nodeByIdMap)
	{
		const double Anchor = 20;
		const int ExtraChannelCount = 2;
		const int MaxIterations = 4;
		const int MaxCrossingPairCandidatesPerEdge = 48;
		// EDGE_ROUTING.ROUTE_TOUCH_TOLERANCE: ARROWHEAD_GAP + EDGE_STROKE_WIDTH.
		const double RouteTouchTolerance = 4 + 2;

		var realNodes = new List<SwimlaneNodeBounds>();
		foreach (var node in nodeByIdMap.Values)
		{
			if (node.IsGroup || node.IsEdgeLabel)
			{
				continue;
			}

			var cx = node.X ?? 0;
			var cy = node.Y ?? 0;
			if (RectOfNodeBounds(node) is not { } rect)
			{
				continue;
			}

			realNodes.Add(new SwimlaneNodeBounds(node.Id, cx, cy, rect));
		}

		if (realNodes.Count == 0)
		{
			return;
		}

		var nodeInfoById = new Dictionary<string, SwimlaneNodeBounds>(StringComparer.Ordinal);
		foreach (var node in realNodes)
		{
			nodeInfoById[node.Id] = node;
		}

		var realNodeRects = new List<SwimlaneRectEntry>(realNodes.Count);
		var minTop = double.PositiveInfinity;
		var maxBottom = double.NegativeInfinity;
		var minLeft = double.PositiveInfinity;
		var maxRight = double.NegativeInfinity;
		foreach (var node in realNodes)
		{
			realNodeRects.Add(new SwimlaneRectEntry(node.Id, node.Rect));
			minTop = Math.Min(minTop, node.Rect.Top);
			maxBottom = Math.Max(maxBottom, node.Rect.Bottom);
			minLeft = Math.Min(minLeft, node.Rect.Left);
			maxRight = Math.Max(maxRight, node.Rect.Right);
		}

		SwimlaneSide[] sides = [SwimlaneSide.Top, SwimlaneSide.Bottom, SwimlaneSide.Left, SwimlaneSide.Right];
		var outsideTop = minTop - Anchor;
		var outsideBottom = maxBottom + Anchor;
		var outsideLeft = minLeft - Anchor;
		var outsideRight = maxRight + Anchor;
		double OutsideTrack(SwimlaneSide side) => side switch
		{
			SwimlaneSide.Top => outsideTop,
			SwimlaneSide.Bottom => outsideBottom,
			SwimlaneSide.Left => outsideLeft,
			_ => outsideRight,
		};

		var visibleEdges = VisibleEdges(edges);
		var edgeIndex = new Dictionary<SwimlaneEdge, int>(ReferenceEqualityComparer.Instance);
		for (var index = 0; index < visibleEdges.Count; index++)
		{
			edgeIndex[visibleEdges[index]] = index;
		}

		double IndexOf(SwimlaneEdge edge) => edgeIndex.TryGetValue(edge, out var index) ? index : 0;

		List<double> OutwardTracksForSide(SwimlaneSide side)
		{
			var outward = side is SwimlaneSide.Left or SwimlaneSide.Top ? -1 : 1;
			var tracks = new List<double>();
			for (var channel = 0; channel <= ExtraChannelCount; channel++)
			{
				tracks.Add(OutsideTrack(side) + (outward * Anchor * channel));
			}

			return tracks;
		}

		List<SwimlanePoint> ReplacementPointsFor(SwimlaneEdge edge, Dictionary<SwimlaneEdge, List<SwimlanePoint>>? replacements = null) =>
			DedupeConsecutivePoints(replacements is not null && replacements.TryGetValue(edge, out var replaced) ? replaced : edge.Points ?? []);

		// Every segment here is horizontal or vertical within EpsLocal, and two of one direction never cross strictly.
		static int CrossingCountBetweenSegments(CrossingSegment[] firstSegments, CrossingSegment[] secondSegments)
		{
			var count = 0;
			foreach (ref readonly var firstSegment in firstSegments.AsSpan())
			{
				foreach (ref readonly var secondSegment in secondSegments.AsSpan())
				{
					if (firstSegment.StrictlyCrosses(secondSegment, EpsLocal))
					{
						count++;
					}
				}
			}

			return count;
		}

		// No route changes within an iteration, so each edge's points, segments and shape are made once per iteration
		// instead of inside the candidate loops, which gives the same counts.
		var basePoints = new Dictionary<SwimlaneEdge, List<SwimlanePoint>>(ReferenceEqualityComparer.Instance);
		var baseSegmentsOf = new Dictionary<SwimlaneEdge, List<SwimlaneSegment>>(ReferenceEqualityComparer.Instance);
		var baseCrossingSegments = new CrossingSegment[visibleEdges.Count][];
		var baseIndex = new CrossingSegmentIndex([]);
		var baseShapes = new Dictionary<SwimlaneEdge, SwimlaneRouteShape>(ReferenceEqualityComparer.Instance);
		var candidatePaths = new Dictionary<SwimlaneEdge, List<CrossingCandidate>>(ReferenceEqualityComparer.Instance);
		void RefreshBase()
		{
			candidatePaths.Clear();
			for (var index = 0; index < visibleEdges.Count; index++)
			{
				var edge = visibleEdges[index];
				var points = ReplacementPointsFor(edge);
				basePoints[edge] = points;
				baseSegmentsOf[edge] = SegmentsFor(points);
				baseCrossingSegments[index] = CrossingSegment.Of(baseSegmentsOf[edge]);
				baseShapes[edge] = RouteShape(points);
			}

			baseIndex = new CrossingSegmentIndex(baseCrossingSegments);
		}

		CrossingSnapshot TakeCrossingSnapshot()
		{
			var count = 0;
			var pairs = new List<CrossingEdgePair>();
			var edgeSet = new HashSet<SwimlaneEdge>(ReferenceEqualityComparer.Instance);
			var edgeOrder = new List<SwimlaneEdge>();
			for (var i = 0; i < visibleEdges.Count; i++)
			{
				var first = visibleEdges[i];
				var firstSegments = baseCrossingSegments[i];
				for (var j = i + 1; j < visibleEdges.Count; j++)
				{
					var second = visibleEdges[j];
					var pairCount = CrossingCountBetweenSegments(firstSegments, baseCrossingSegments[j]);
					if (pairCount > 0)
					{
						count += pairCount;
						pairs.Add(new CrossingEdgePair(first, second, pairCount));
						if (edgeSet.Add(first))
						{
							edgeOrder.Add(first);
						}

						if (edgeSet.Add(second))
						{
							edgeOrder.Add(second);
						}
					}
				}
			}

			JsSort.Sort(edgeOrder, (a, b) => IndexOf(a) - IndexOf(b));
			return new CrossingSnapshot(count, pairs, edgeSet, edgeOrder);
		}

		List<List<SwimlaneEdge>> CrossingComponents(CrossingSnapshot snapshot)
		{
			var neighbors = new Dictionary<SwimlaneEdge, List<SwimlaneEdge>>(ReferenceEqualityComparer.Instance);
			void AddNeighbor(SwimlaneEdge edge, SwimlaneEdge neighbor)
			{
				if (!neighbors.TryGetValue(edge, out var list))
				{
					neighbors[edge] = list = [];
				}

				if (!list.Exists(existing => ReferenceEquals(existing, neighbor)))
				{
					list.Add(neighbor);
				}
			}

			foreach (var pair in snapshot.Pairs)
			{
				AddNeighbor(pair.First, pair.Second);
				AddNeighbor(pair.Second, pair.First);
			}

			var components = new List<List<SwimlaneEdge>>();
			var seen = new HashSet<SwimlaneEdge>(ReferenceEqualityComparer.Instance);
			foreach (var edge in snapshot.Edges)
			{
				if (seen.Contains(edge))
				{
					continue;
				}

				var queue = new List<SwimlaneEdge> { edge };
				var component = new List<SwimlaneEdge>();
				seen.Add(edge);
				while (queue.Count > 0)
				{
					var current = queue[^1];
					queue.RemoveAt(queue.Count - 1);
					component.Add(current);
					foreach (var next in neighbors.GetValueOrDefault(current) ?? [])
					{
						if (seen.Add(next))
						{
							queue.Add(next);
						}
					}
				}

				JsSort.Sort(component, (a, b) => IndexOf(a) - IndexOf(b));
				if (component.Count > 1)
				{
					components.Add(component);
				}
			}

			return components;
		}

		List<List<SwimlaneEdge>> PairSearchGroups(CrossingSnapshot snapshot)
		{
			var groups = new List<List<SwimlaneEdge>>();
			foreach (var component in CrossingComponents(snapshot))
			{
				var componentSet = new HashSet<SwimlaneEdge>(component, ReferenceEqualityComparer.Instance);
				var componentEndpointIds = new HashSet<string>(StringComparer.Ordinal);
				foreach (var edge in component)
				{
					componentEndpointIds.UnionWith(CrossingEndpointIds(edge));
				}

				var group = new List<SwimlaneEdge>(component);
				foreach (var edge in visibleEdges)
				{
					if (componentSet.Contains(edge))
					{
						continue;
					}

					if (CrossingEndpointIds(edge).Exists(componentEndpointIds.Contains))
					{
						group.Add(edge);
					}
				}

				JsSort.Sort(group, (a, b) => IndexOf(a) - IndexOf(b));
				groups.Add(group);
			}

			return groups;
		}

		// crossingCountWithReplacements with one replaced edge: the crossings of its other pairs, and of the replacement
		// with every other edge. A count of crossings is the same either way round. The count stops past maxCrossings,
		// and then returns int.MaxValue.
		int CrossingCountWithSingleReplacement(CrossingSnapshot current, int currentAffected, SwimlaneEdge edge, CrossingCandidate candidate, int maxCrossings)
		{
			var others = current.Count - currentAffected;
			if (others > maxCrossings)
			{
				return int.MaxValue;
			}

			// The segments of the route without consecutive repeats are those of the route when it has none.
			var points = candidate.Points;
			var replacementSegments = candidate.Segments ??= CrossingSegment.OfPoints(HasNoConsecutiveRepeats(points) ? points : DedupeConsecutivePoints(points));
			var count = others + baseIndex.Count(replacementSegments, edgeIndex[edge], maxCrossings - others, null, EpsLocal);
			return count <= maxCrossings ? count : int.MaxValue;
		}

		static Dictionary<SwimlaneEdge, int> CurrentCrossingsByEdge(CrossingSnapshot current)
		{
			var result = new Dictionary<SwimlaneEdge, int>(ReferenceEqualityComparer.Instance);
			foreach (var pair in current.Pairs)
			{
				result[pair.First] = result.GetValueOrDefault(pair.First) + pair.Count;
				result[pair.Second] = result.GetValueOrDefault(pair.Second) + pair.Count;
			}

			return result;
		}

		static double PathLength(List<SwimlanePoint> points)
		{
			var sum = 0.0;
			for (var index = 1; index < points.Count; index++)
			{
				var previous = points[index - 1];
				sum += Math.Abs(points[index].X - previous.X) + Math.Abs(points[index].Y - previous.Y);
			}

			return sum;
		}

		int TotalBends()
		{
			var sum = 0;
			foreach (var edge in visibleEdges)
			{
				sum += CountOrthogonalBends(basePoints[edge]);
			}

			return sum;
		}

		double TotalLength()
		{
			var sum = 0.0;
			foreach (var edge in visibleEdges)
			{
				sum += PathLength(basePoints[edge]);
			}

			return sum;
		}

		static bool TouchesAtBend(SwimlaneRouteShape first, SwimlaneRouteShape second) => RoutesTouchAtBend(first, second, RouteTouchTolerance);

		bool ConflictsWithRoute(CrossingCandidate candidate, SwimlaneEdge other)
		{
			var otherSegments = baseSegmentsOf[other];
			foreach (var candidateSegment in candidate.PathSegments)
			{
				foreach (var otherSegment in otherSegments)
				{
					if (SameAxisSegmentOverlapLength(candidateSegment, otherSegment, 0.5) >= MinShared)
					{
						return true;
					}
				}
			}

			return TouchesAtBend(candidate.Shape, baseShapes[other]);
		}

		// Any conflict fails a candidate, so the edge it last conflicted with in an earlier iteration is tested first.
		bool CandidateHasSegmentConflict(SwimlaneEdge edge, CrossingCandidate candidate)
		{
			if (candidate.LastConflict is { } last && ConflictsWithRoute(candidate, last))
			{
				return true;
			}

			foreach (var other in visibleEdges)
			{
				if (ReferenceEquals(other, edge) || ReferenceEquals(other, candidate.LastConflict))
				{
					continue;
				}

				if (ConflictsWithRoute(candidate, other))
				{
					candidate.LastConflict = other;
					return true;
				}
			}

			return false;
		}

		var endpointIdsByEdge = new Dictionary<SwimlaneEdge, List<string>>(ReferenceEqualityComparer.Instance);

		// No node moves in the pass, and a candidate belongs to one edge.
		bool CandidateHitsNode(SwimlaneEdge edge, CrossingCandidate candidate) => candidate.HitsNode ??= SegmentsHitNode(edge, candidate.PathSegments);

		bool SegmentsHitNode(SwimlaneEdge edge, List<SwimlaneSegment> segments)
		{
			if (!endpointIdsByEdge.TryGetValue(edge, out var endpointIds))
			{
				endpointIdsByEdge[edge] = endpointIds = CrossingEndpointIds(edge);
			}

			foreach (var segment in segments)
			{
				if (SegmentHitsAnyRect(segment.A, segment.B, realNodeRects, endpointIds, -2))
				{
					return true;
				}
			}

			return false;
		}

		static void PushOrthogonalCandidate(List<List<SwimlanePoint>> candidates, List<SwimlanePoint> points)
		{
			// A route with no repeats that SimplifyPolyline keeps whole is kept as it is. The searches only read a
			// candidate's points and copy those of a route they keep, so candidates may share point objects.
			var candidate = HasNoConsecutiveRepeats(points) && IsSimplified(points) ? points : SimplifyPolyline(DedupeConsecutivePoints(points));
			// mermaid keeps the route when SegmentsFor, which skips a step that is neither horizontal nor vertical, keeps all
			// Count - 1 steps. An empty route fails that test.
			if (candidate.Count == 0)
			{
				return;
			}

			for (var i = 0; i < candidate.Count - 1; i++)
			{
				if (!IsHorizontalSegment(candidate[i], candidate[i + 1]) && !IsVerticalSegment(candidate[i], candidate[i + 1]))
				{
					return;
				}
			}

			candidates.Add(candidate);
		}

		string PathKey(List<SwimlanePoint> points)
		{
			var key = new System.Text.StringBuilder(points.Count * 20);
			for (var i = 0; i < points.Count; i++)
			{
				if (i > 0)
				{
					key.Append('|');
				}

				key.Append(ToFixed(points[i].X, 3)).Append(',').Append(ToFixed(points[i].Y, 3));
			}

			return key.ToString();
		}

		static double LocalTrackForSameSide(SwimlanePoint src, SwimlaneSide side, SwimlanePoint dst) => side switch
		{
			SwimlaneSide.Left => Math.Min(src.X, dst.X) - Anchor,
			SwimlaneSide.Right => Math.Max(src.X, dst.X) + Anchor,
			SwimlaneSide.Top => Math.Min(src.Y, dst.Y) - Anchor,
			_ => Math.Max(src.Y, dst.Y) + Anchor,
		};

		void AddSameSideCandidates(List<List<SwimlanePoint>> candidates, SwimlanePoint src, SwimlaneSide srcSide, SwimlanePoint dst)
		{
			var outward = srcSide is SwimlaneSide.Left or SwimlaneSide.Top ? -1 : 1;
			double[] trackSeeds = [LocalTrackForSameSide(src, srcSide, dst), OutsideTrack(srcSide)];
			foreach (var seed in trackSeeds)
			{
				for (var channel = 0; channel <= ExtraChannelCount; channel++)
				{
					PushOrthogonalCandidate(candidates, BuildSameSideTrackPath(src, srcSide, dst, seed + (outward * Anchor * channel)));
				}
			}
		}

		void AddHorizontalToVerticalCandidates(List<List<SwimlanePoint>> candidates, SwimlanePoint src, SwimlaneSide srcSide, SwimlanePoint dst,
			SwimlaneSide dstSide)
		{
			foreach (var xTrack in OutwardTracksForSide(srcSide))
			{
				foreach (var yTrack in OutwardTracksForSide(dstSide))
				{
					PushOrthogonalCandidate(candidates, [src, new(xTrack, src.Y), new(xTrack, yTrack), new(dst.X, yTrack), dst]);
				}
			}
		}

		void AddVerticalToHorizontalCandidates(List<List<SwimlanePoint>> candidates, SwimlanePoint src, SwimlaneSide srcSide, SwimlanePoint dst,
			SwimlaneSide dstSide)
		{
			foreach (var yTrack in OutwardTracksForSide(srcSide))
			{
				foreach (var xTrack in OutwardTracksForSide(dstSide))
				{
					PushOrthogonalCandidate(candidates, [src, new(src.X, yTrack), new(xTrack, yTrack), new(xTrack, dst.Y), dst]);
				}
			}
		}

		void AddHorizontalCrossingPairCandidates(List<List<SwimlanePoint>> candidates, SwimlanePoint src, SwimlaneSide srcSide, SwimlanePoint dst,
			SwimlaneSide dstSide)
		{
			List<double> yTracks = [.. OutwardTracksForSide(SwimlaneSide.Top), .. OutwardTracksForSide(SwimlaneSide.Bottom)];
			foreach (var srcTrack in OutwardTracksForSide(srcSide))
			{
				foreach (var dstTrack in OutwardTracksForSide(dstSide))
				{
					foreach (var yTrack in yTracks)
					{
						PushOrthogonalCandidate(candidates,
							[src, new(srcTrack, src.Y), new(srcTrack, yTrack), new(dstTrack, yTrack), new(dstTrack, dst.Y), dst]);
					}
				}
			}
		}

		void AddVerticalCrossingPairCandidates(List<List<SwimlanePoint>> candidates, SwimlanePoint src, SwimlaneSide srcSide, SwimlanePoint dst,
			SwimlaneSide dstSide)
		{
			List<double> xTracks = [.. OutwardTracksForSide(SwimlaneSide.Left), .. OutwardTracksForSide(SwimlaneSide.Right)];
			foreach (var srcTrack in OutwardTracksForSide(srcSide))
			{
				foreach (var dstTrack in OutwardTracksForSide(dstSide))
				{
					foreach (var xTrack in xTracks)
					{
						PushOrthogonalCandidate(candidates,
							[src, new(src.X, srcTrack), new(xTrack, srcTrack), new(xTrack, dstTrack), new(dst.X, dstTrack), dst]);
					}
				}
			}
		}

		// Nothing changes a candidate's points, so a route without repeats is kept as it is rather than as a copy.
		List<List<SwimlanePoint>> DedupeCandidatePaths(List<List<SwimlanePoint>> candidates)
		{
			var seen = new HashSet<string>(StringComparer.Ordinal);
			var result = new List<List<SwimlanePoint>>();
			foreach (var raw in candidates)
			{
				var candidate = HasNoConsecutiveRepeats(raw) ? raw : DedupeConsecutivePoints(raw);
				var key = PathKey(candidate);
				if (seen.Contains(key) || candidate.Count < 2)
				{
					continue;
				}

				seen.Add(key);
				result.Add(candidate);
			}

			return result;
		}

		List<List<SwimlanePoint>> BuildCandidatesForSides(SwimlanePoint src, SwimlaneSide srcSide, SwimlanePoint dst, SwimlaneSide dstSide)
		{
			var candidates = new List<List<SwimlanePoint>>();
			if (BuildOrthogonalPortPath(src, srcSide, dst, dstSide, Anchor, EpsLocal) is { } path)
			{
				PushOrthogonalCandidate(candidates, path);
			}

			if (srcSide == dstSide)
			{
				AddSameSideCandidates(candidates, src, srcSide, dst);
			}

			var srcHorizontal = IsHorizontalSide(srcSide);
			var dstHorizontal = IsHorizontalSide(dstSide);
			if (srcHorizontal && !dstHorizontal)
			{
				AddHorizontalToVerticalCandidates(candidates, src, srcSide, dst, dstSide);
			}
			else if (!srcHorizontal && dstHorizontal)
			{
				AddVerticalToHorizontalCandidates(candidates, src, srcSide, dst, dstSide);
			}
			else if (srcHorizontal)
			{
				AddHorizontalCrossingPairCandidates(candidates, src, srcSide, dst, dstSide);
			}
			else
			{
				AddVerticalCrossingPairCandidates(candidates, src, srcSide, dst, dstSide);
			}

			return DedupeCandidatePaths(candidates);
		}

		void AddVerticalDepartureOuterTrackCandidates(List<List<SwimlanePoint>> candidates, SwimlanePoint first, SwimlanePoint departure,
			SwimlaneNodeBounds dstNode)
		{
			List<double> externalXTracks = [.. OutwardTracksForSide(SwimlaneSide.Left), .. OutwardTracksForSide(SwimlaneSide.Right)];
			List<double> externalYTracks = [.. OutwardTracksForSide(SwimlaneSide.Top), .. OutwardTracksForSide(SwimlaneSide.Bottom)];
			foreach (var side in sides)
			{
				var dst = PortForRectSide(dstNode, side);
				var targetYTracks = side is SwimlaneSide.Top or SwimlaneSide.Bottom ? OutwardTracksForSide(side) : externalYTracks;
				foreach (var track in externalXTracks)
				{
					if (IsHorizontalSide(side))
					{
						PushOrthogonalCandidate(candidates, [first, departure, new(track, departure.Y), new(track, dst.Y), dst]);
					}

					foreach (var targetTrack in targetYTracks)
					{
						PushOrthogonalCandidate(candidates,
							[first, departure, new(track, departure.Y), new(track, targetTrack), new(dst.X, targetTrack), dst]);
					}
				}
			}
		}

		void AddHorizontalDepartureOuterTrackCandidates(List<List<SwimlanePoint>> candidates, SwimlanePoint first, SwimlanePoint departure,
			SwimlaneNodeBounds dstNode)
		{
			List<double> externalXTracks = [.. OutwardTracksForSide(SwimlaneSide.Left), .. OutwardTracksForSide(SwimlaneSide.Right)];
			List<double> externalYTracks = [.. OutwardTracksForSide(SwimlaneSide.Top), .. OutwardTracksForSide(SwimlaneSide.Bottom)];
			foreach (var side in sides)
			{
				var dst = PortForRectSide(dstNode, side);
				var targetXTracks = side is SwimlaneSide.Left or SwimlaneSide.Right ? OutwardTracksForSide(side) : externalXTracks;
				foreach (var track in externalYTracks)
				{
					if (!IsHorizontalSide(side))
					{
						PushOrthogonalCandidate(candidates, [first, departure, new(departure.X, track), new(dst.X, track), dst]);
					}

					foreach (var targetTrack in targetXTracks)
					{
						PushOrthogonalCandidate(candidates,
							[first, departure, new(departure.X, track), new(targetTrack, track), new(targetTrack, dst.Y), dst]);
					}
				}
			}
		}

		List<List<SwimlanePoint>> TerminalPreservingOuterTrackCandidates(SwimlaneEdge edge)
		{
			var dstNode = string.IsNullOrEmpty(edge.End) ? null : nodeInfoById.GetValueOrDefault(edge.End);
			if (string.IsNullOrEmpty(edge.Start) || dstNode is null)
			{
				return [];
			}

			var points = DedupeConsecutivePoints(edge.Points ?? []);
			if (points.Count < 4)
			{
				return [];
			}

			var first = points[0];
			var departure = points[1];
			var candidates = new List<List<SwimlanePoint>>();
			if (IsVerticalSegment(first, departure, EpsLocal))
			{
				AddVerticalDepartureOuterTrackCandidates(candidates, first, departure, dstNode);
			}
			else if (IsHorizontalSegment(first, departure, EpsLocal))
			{
				AddHorizontalDepartureOuterTrackCandidates(candidates, first, departure, dstNode);
			}

			return candidates;
		}

		// The single and the paired search read the same candidates of an edge in an iteration and copy what they keep.
		List<CrossingCandidate> CandidatePathsFor(SwimlaneEdge edge)
		{
			if (!candidatePaths.TryGetValue(edge, out var paths))
			{
				candidatePaths[edge] = paths = BuildCandidatePathsFor(edge);
			}

			return paths;
		}

		// A candidate belongs to one edge, so whether its route hits a node is the same on every reading.
		CrossingPairFacts PairFactsOf(SwimlaneEdge edge, CrossingCandidate raw)
		{
			if (raw.Paired is { } paired)
			{
				return paired;
			}

			// A route with no repeats that SimplifyPolyline keeps whole comes back from both as copies of its points.
			var points = raw.Points;
			var candidate = HasNoConsecutiveRepeats(points) && IsSimplified(points)
				? points.ConvertAll(point => point.Copy())
				: SimplifyPolyline(DedupeConsecutivePoints(points));
			var segments = SegmentsFor(candidate);
			if (SegmentsHitNode(edge, segments))
			{
				return raw.Paired = new CrossingPairFacts { HitsNode = true, Path = candidate };
			}

			var crossingSegments = CrossingSegment.Of(segments);
			return raw.Paired = new CrossingPairFacts
			{
				HitsNode = false,
				Path = candidate,
				Key = PathKey(candidate),
				Segments = segments,
				CrossingSegments = crossingSegments,
				Horizontal = CrossingSegment.OfDirection(crossingSegments, true),
				Vertical = CrossingSegment.OfDirection(crossingSegments, false),
				Bends = CountOrthogonalBends(candidate, EpsLocal),
				TotalBends = CountOrthogonalBends(candidate),
				Length = PathLength(candidate),
			};
		}

		// The candidates between two faces read only the nodes' boxes, which no iteration moves, so they are made once.
		var sideCandidatePaths = new Dictionary<SwimlaneEdge, List<CrossingCandidate>>(ReferenceEqualityComparer.Instance);
		var terminalCandidatePaths =
			new Dictionary<SwimlaneEdge, (List<SwimlanePoint>? Points, List<CrossingCandidate> Candidates)>(ReferenceEqualityComparer.Instance);
		List<CrossingCandidate> BuildCandidatePathsFor(SwimlaneEdge edge)
		{
			var srcNode = string.IsNullOrEmpty(edge.Start) ? null : nodeInfoById.GetValueOrDefault(edge.Start);
			var dstNode = string.IsNullOrEmpty(edge.End) ? null : nodeInfoById.GetValueOrDefault(edge.End);
			if (srcNode is null || dstNode is null)
			{
				return [];
			}

			if (!sideCandidatePaths.TryGetValue(edge, out var sidePaths))
			{
				sidePaths = [];
				foreach (var srcSide in sides)
				{
					var srcPort = PortForRectSide(srcNode, srcSide);
					foreach (var dstSide in sides)
					{
						foreach (var path in BuildCandidatesForSides(srcPort, srcSide, PortForRectSide(dstNode, dstSide), dstSide))
						{
							sidePaths.Add(new CrossingCandidate(path));
						}
					}
				}

				sideCandidatePaths[edge] = sidePaths;
			}

			// The pass replaces an edge's points list and never changes one in place, so the same list gives the same candidates.
			if (!terminalCandidatePaths.TryGetValue(edge, out var terminal) || !ReferenceEquals(terminal.Points, edge.Points))
			{
				terminalCandidatePaths[edge] = terminal = (edge.Points, TerminalPreservingOuterTrackCandidates(edge).ConvertAll(path => new CrossingCandidate(path)));
			}

			var candidates = new List<CrossingCandidate>(sidePaths);
			candidates.AddRange(terminal.Candidates);
			return candidates;
		}

		// The count stops at 2, and any two conflicts give it, so the edges of the candidate's last two are tested first.
		void CountSharedTrackConflicts(SwimlaneEdge edge, CrossingPairCandidate candidate)
		{
			var facts = candidate.Facts;
			var candidateSegments = facts.Segments;
			var candidateShape = ShapeOf(candidate);
			var remembered = (facts.FirstConflict, facts.SecondConflict);
			var found = new SwimlaneEdge?[2];
			var count = 0;
			bool Conflicts(SwimlaneEdge other) =>
				SegmentsShareTrack(candidateSegments, baseSegmentsOf[other]) || TouchesAtBend(candidateShape, baseShapes[other]);

			foreach (var known in new[] { remembered.FirstConflict, remembered.SecondConflict })
			{
				if (known is not null && count < 2 && Conflicts(known))
				{
					found[count++] = known;
				}
			}

			foreach (var other in visibleEdges)
			{
				if (count == 2)
				{
					break;
				}

				if (ReferenceEquals(other, edge) || ReferenceEquals(other, remembered.FirstConflict) || ReferenceEquals(other, remembered.SecondConflict))
				{
					continue;
				}

				if (Conflicts(other))
				{
					found[count++] = other;
				}
			}

			(facts.FirstConflict, facts.SecondConflict) = (found[0], found[1]);
			candidate.SharedTrackConflictCount = count;
			candidate.SharedTrackConflict = found[0];
		}

		static bool SegmentsShareTrack(List<SwimlaneSegment> firstSegments, List<SwimlaneSegment> secondSegments)
		{
			foreach (var firstSegment in firstSegments)
			{
				foreach (var secondSegment in secondSegments)
				{
					if (SameAxisSegmentOverlapLength(firstSegment, secondSegment, 0.5) >= MinShared)
					{
						return true;
					}
				}
			}

			return false;
		}

		List<CrossingPairCandidate> CrossingPairCandidatesFor(SwimlaneEdge edge, CrossingSnapshot current, Dictionary<SwimlaneEdge, int> crossingCountByEdge)
		{
			var seen = new HashSet<string>(StringComparer.Ordinal);
			var scored = new List<(CrossingPairFacts Facts, int[] CrossingsWith, int OtherCrossings, int Crossings)>();
			foreach (var raw in CandidatePathsFor(edge))
			{
				var facts = PairFactsOf(edge, raw);
				if (facts.HitsNode)
				{
					continue;
				}

				if (seen.Contains(facts.Key) || facts.Path.Count < 2)
				{
					continue;
				}

				seen.Add(facts.Key);
				// A candidate with more crossings than the edge has now is dropped, so the count stops past them.
				var crossingsWith = new int[visibleEdges.Count];
				var currentAffected = crossingCountByEdge.GetValueOrDefault(edge);
				var replacementAffected = baseIndex.Count(facts.CrossingSegments, edgeIndex[edge], currentAffected, crossingsWith, EpsLocal);
				var crossings = current.Count - currentAffected + replacementAffected;
				if (crossings > current.Count)
				{
					continue;
				}

				scored.Add((facts, crossingsWith, replacementAffected, crossings));
			}

			JsSort.Sort(scored, (a, b) =>
			{
				double order = a.Crossings - b.Crossings;
				if (order != 0)
				{
					return order;
				}

				order = a.Facts.Bends - b.Facts.Bends;
				return order != 0 ? order : a.Facts.Length - b.Facts.Length;
			});
			var result = new List<CrossingPairCandidate>();
			for (var i = 0; i < scored.Count && i < MaxCrossingPairCandidatesPerEdge; i++)
			{
				var candidate = scored[i];
				var facts = candidate.Facts;
				result.Add(new CrossingPairCandidate(facts, facts.Horizontal, facts.Vertical, facts.TotalBends, facts.Length, candidate.CrossingsWith,
					candidate.OtherCrossings));
			}

			return result;
		}

		static SwimlaneRouteShape ShapeOf(CrossingPairCandidate candidate) => candidate.Facts.Shape ??= RouteShape(candidate.Path);

		static int CurrentPairAffected(CrossingSnapshot current, SwimlaneEdge firstEdge, SwimlaneEdge secondEdge)
		{
			var currentAffected = 0;
			foreach (var pair in current.Pairs)
			{
				if (ReferenceEquals(pair.First, firstEdge) || ReferenceEquals(pair.Second, firstEdge) || ReferenceEquals(pair.First, secondEdge)
					|| ReferenceEquals(pair.Second, secondEdge))
				{
					currentAffected += pair.Count;
				}
			}

			return currentAffected;
		}

		bool ConflictsOnlyWith(SwimlaneEdge candidateEdge, CrossingPairCandidate candidate, SwimlaneEdge edge)
		{
			if (candidate.SharedTrackConflictCount < 0)
			{
				CountSharedTrackConflicts(candidateEdge, candidate);
			}

			return candidate.SharedTrackConflictCount == 0 || (candidate.SharedTrackConflictCount == 1 && ReferenceEquals(candidate.SharedTrackConflict, edge));
		}

		static bool CandidatesShareTrack(CrossingPairCandidate firstCandidate, CrossingPairCandidate secondCandidate) =>
			SegmentsShareTrack(firstCandidate.Facts.Segments, secondCandidate.Facts.Segments) || TouchesAtBend(ShapeOf(firstCandidate), ShapeOf(secondCandidate));

		// A pair replaces the best when it lowers the current crossings, is compatible, and scores better: fewer crossings,
		// or as many with fewer bends, or as many bends with a shorter route. scorePairReplacement counts the crossings
		// first. Every test is pure, so here the bends and length come first, which bound the crossings a winning pair may
		// have, and the count between the two candidates stops past that bound. The compatibility is tested only for a pair
		// that would win. Its test of each candidate's shared tracks reads one candidate and the other's edge, so it runs
		// once for a row and once for a column, and a row that fails it is left. This gives mermaid's result.
		CrossingPairScore BestScoreForOptionPair(CrossingPairScoring context, CrossingPairOption first, CrossingPairOption second, CrossingPairScore best)
		{
			var pairBest = best;
			var currentCount = context.Current.Count;
			var currentAffected = CurrentPairAffected(context.Current, first.Edge, second.Edge);
			var firstIndex = edgeIndex[first.Edge];
			var secondIndex = edgeIndex[second.Edge];
			var otherBends = context.CurrentBends - context.BaseBendsByEdge.GetValueOrDefault(first.Edge) - context.BaseBendsByEdge.GetValueOrDefault(second.Edge);
			var otherLength = context.CurrentLength - context.BaseLengthByEdge.GetValueOrDefault(first.Edge)
				- context.BaseLengthByEdge.GetValueOrDefault(second.Edge);
			// Each candidate's crossings with every edge but the pair, from the counts it keeps.
			var secondOthers = new int[second.Candidates.Count];
			if (secondOthers.Length == 0)
			{
				return pairBest;
			}

			var fewestSecondOthers = int.MaxValue;
			for (var index = 0; index < secondOthers.Length; index++)
			{
				var candidate = second.Candidates[index];
				secondOthers[index] = candidate.OtherCrossings - candidate.CrossingsWith[firstIndex];
				fewestSecondOthers = Math.Min(fewestSecondOthers, secondOthers[index]);
			}

			// 0 until tested, then 1 when the candidate conflicts with no edge but the other of the pair, and -1 when it does.
			var secondConflictsOnlyWithFirst = new sbyte[secondOthers.Length];
			foreach (var firstCandidate in first.Candidates)
			{
				sbyte firstConflictsOnlyWithSecond = 0;
				var rowWithoutBetween = currentCount - currentAffected + firstCandidate.OtherCrossings - firstCandidate.CrossingsWith[secondIndex];
				// No pair of the row wins when even its fewest crossings reach the current count or pass the best.
				if (rowWithoutBetween + fewestSecondOthers > Math.Min(currentCount - 1, pairBest.Crossings))
				{
					continue;
				}

				for (var secondPosition = 0; secondPosition < secondOthers.Length; secondPosition++)
				{
					var secondCandidate = second.Candidates[secondPosition];
					var withoutBetween = rowWithoutBetween + secondOthers[secondPosition];
					if (withoutBetween > Math.Min(currentCount - 1, pairBest.Crossings))
					{
						continue;
					}

					var bends = otherBends + firstCandidate.TotalBends + secondCandidate.TotalBends;
					var length = otherLength + firstCandidate.Length + secondCandidate.Length;
					var tieWins = bends < pairBest.Bends || (bends == pairBest.Bends && length < pairBest.Length);
					var maxCrossings = Math.Min(currentCount - 1, tieWins ? pairBest.Crossings : pairBest.Crossings - 1);
					if (withoutBetween > maxCrossings)
					{
						continue;
					}

					if (firstConflictsOnlyWithSecond == 0)
					{
						firstConflictsOnlyWithSecond = ConflictsOnlyWith(first.Edge, firstCandidate, second.Edge) ? (sbyte)1 : (sbyte)-1;
					}

					if (firstConflictsOnlyWithSecond < 0)
					{
						break;
					}

					if (secondConflictsOnlyWithFirst[secondPosition] == 0)
					{
						secondConflictsOnlyWithFirst[secondPosition] = ConflictsOnlyWith(second.Edge, secondCandidate, first.Edge) ? (sbyte)1 : (sbyte)-1;
					}

					if (secondConflictsOnlyWithFirst[secondPosition] < 0)
					{
						continue;
					}

					var maxBetween = maxCrossings - withoutBetween;
					var between = CrossingSegment.CountCrossings(firstCandidate.Horizontal, secondCandidate.Vertical, 0, maxBetween, EpsLocal);
					if (between <= maxBetween)
					{
						between = CrossingSegment.CountCrossings(firstCandidate.Vertical, secondCandidate.Horizontal, between, maxBetween, EpsLocal);
					}

					if (between > maxBetween || CandidatesShareTrack(firstCandidate, secondCandidate))
					{
						continue;
					}

					var replacements = NewCrossingReplacements();
					replacements[first.Edge] = firstCandidate.Path;
					replacements[second.Edge] = secondCandidate.Path;
					pairBest = new CrossingPairScore(replacements, withoutBetween + between, bends, length);
				}
			}

			return pairBest;
		}

		Dictionary<SwimlaneEdge, List<SwimlanePoint>>? BestPairedReplacement(CrossingSnapshot current)
		{
			var currentBends = TotalBends();
			var currentLength = TotalLength();
			var crossingCountByEdge = CurrentCrossingsByEdge(current);
			var baseBendsByEdge = new Dictionary<SwimlaneEdge, int>(ReferenceEqualityComparer.Instance);
			var baseLengthByEdge = new Dictionary<SwimlaneEdge, double>(ReferenceEqualityComparer.Instance);
			foreach (var edge in visibleEdges)
			{
				baseBendsByEdge[edge] = CountOrthogonalBends(basePoints[edge]);
			}

			foreach (var edge in visibleEdges)
			{
				baseLengthByEdge[edge] = PathLength(basePoints[edge]);
			}

			var optionsByEdge = new Dictionary<SwimlaneEdge, CrossingPairOption>(ReferenceEqualityComparer.Instance);
			var groups = PairSearchGroups(current);
			foreach (var group in groups)
			{
				foreach (var edge in group)
				{
					if (optionsByEdge.ContainsKey(edge))
					{
						continue;
					}

					var candidates = CrossingPairCandidatesFor(edge, current, crossingCountByEdge);
					if (candidates.Count > 0)
					{
						optionsByEdge[edge] = new CrossingPairOption(edge, candidates);
					}
				}
			}

			var best = new CrossingPairScore(NewCrossingReplacements(), current.Count, currentBends, currentLength);
			var scoringContext = new CrossingPairScoring(current, currentBends, currentLength, baseBendsByEdge, baseLengthByEdge);
			foreach (var group in groups)
			{
				var crossingEdgeSet = new HashSet<SwimlaneEdge>(ReferenceEqualityComparer.Instance);
				foreach (var edge in group)
				{
					if (current.EdgeSet.Contains(edge))
					{
						crossingEdgeSet.Add(edge);
					}
				}

				var options = new List<CrossingPairOption>();
				foreach (var edge in group)
				{
					if (optionsByEdge.TryGetValue(edge, out var option))
					{
						options.Add(option);
					}
				}

				for (var i = 0; i < options.Count; i++)
				{
					var first = options[i];
					for (var j = i + 1; j < options.Count; j++)
					{
						var second = options[j];
						if (!crossingEdgeSet.Contains(first.Edge) && !crossingEdgeSet.Contains(second.Edge))
						{
							continue;
						}

						best = BestScoreForOptionPair(scoringContext, first, second, best);
					}
				}
			}

			return best.Replacements.Count > 0 ? best.Replacements : null;
		}

		for (var iteration = 0; iteration < MaxIterations; iteration++)
		{
			RefreshBase();
			var current = TakeCrossingSnapshot();
			var currentCrossings = current.Count;
			if (currentCrossings == 0)
			{
				return;
			}

			// mermaid keeps the first candidate with the fewest crossings, then the fewest bends, that improves its edge and
			// passes the tests of the nodes and the shared tracks. Every test is pure, so the candidates that improve their
			// edge are counted first, and the costly tests run in the order of that score until one passes.
			var improving = new List<(SwimlaneEdge Edge, CrossingCandidate Candidate, int Crossings, int Order)>();
			var crossingsByEdge = CurrentCrossingsByEdge(current);
			foreach (var edge in current.Edges)
			{
				var currentEdgeBends = CountOrthogonalBends(basePoints[edge], EpsLocal);
				var currentAffected = crossingsByEdge.GetValueOrDefault(edge);
				foreach (var candidate in CandidatePathsFor(edge))
				{
					var maxCrossings = candidate.Bends < currentEdgeBends ? currentCrossings : currentCrossings - 1;
					var candidateCrossings = CrossingCountWithSingleReplacement(current, currentAffected, edge, candidate, maxCrossings);
					if (candidateCrossings <= maxCrossings)
					{
						improving.Add((edge, candidate, candidateCrossings, improving.Count));
					}
				}
			}

			improving.Sort((a, b) => a.Crossings != b.Crossings ? a.Crossings.CompareTo(b.Crossings)
				: a.Candidate.Bends != b.Candidate.Bends ? a.Candidate.Bends.CompareTo(b.Candidate.Bends)
				: a.Order.CompareTo(b.Order));
			SwimlaneEdge? bestEdge = null;
			List<SwimlanePoint>? bestPath = null;
			foreach (var (edge, candidate, _, _) in improving)
			{
				if (!CandidateHitsNode(edge, candidate) && !CandidateHasSegmentConflict(edge, candidate))
				{
					bestEdge = edge;
					bestPath = candidate.Points;
					break;
				}
			}

			if (bestEdge is not null && bestPath is not null)
			{
				bestEdge.Points = bestPath.ConvertAll(point => point.Copy());
				continue;
			}

			if (BestPairedReplacement(current) is not { } pairedReplacement)
			{
				return;
			}

			foreach (var (edge, points) in pairedReplacement)
			{
				edge.Points = points;
			}
		}
	}
}
