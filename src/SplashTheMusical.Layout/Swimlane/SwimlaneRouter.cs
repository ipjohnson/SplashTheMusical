using InauguralSwim;
using SplashTheMusical.Layout.Dagre;
using SplashTheMusical.Layout.Paths;

namespace SplashTheMusical.Layout.Swimlane;

/// <summary>
/// mermaid 12.3.0's <c>orthogonalRouter/router.ts</c>: the swimlane layout's edge routes, laid top to bottom before the
/// direction transform. Each edge leaves and enters its nodes on the faces <c>chooseOrthogonalSide</c> picks, spread
/// along the face, and runs from anchor to anchor on pipes around the obstacles, by an L where one is clear and by A*
/// otherwise. Crossing reduction then moves segments between the tracks of a pipe, and the tracks spread apart.
/// mermaid 12.3.0's diagrams anchor no node and set no <c>metadata.drawnExtent</c>, so every node is an obstacle and its
/// drawn size is its box.
/// </summary>
internal static class SwimlaneRouter
{
	private const double Eps = 1e-6;
	private const double NodePadding = 8;
	private const double HorizontalPipeMargin = 15;
	private const double VerticalPipeMargin = 15;
	private const double RoutingMargin = 25;
	private const double AnchorOffset = 20;
	private const double TrackSpacing = 10;
	private const double CrossingPenalty = 1000;
	private const double MinPortSpacing = 8;
	private const double MaxPortSpacing = 20;
	private const int MaxIterations = 10;

	/// <summary>
	/// <c>routeEdgesOrthogonal</c>: sets the points of every edge that is not layout-only, removes the layout-only edges
	/// from the layout, and moves each route's ends onto the boxes of its nodes.
	/// </summary>
	public static void RouteEdgesOrthogonal(SwimlaneGraph layout, string direction) => new Router(layout, direction).Run();

	private enum Orientation
	{
		Horizontal,
		Vertical,
	}

	private sealed class Pipe
	{
		public required string Id { get; init; }

		public required Orientation Orientation { get; init; }

		public required double Coord { get; init; }

		public double SpanMin { get; set; }

		public double SpanMax { get; set; }

		public List<Track> Tracks { get; } = [];
	}

	private sealed class Track
	{
		public required int Index { get; init; }

		public required double Coord { get; init; }

		public List<SegmentRef> Segments { get; set; } = [];
	}

	private readonly struct SegmentRef(int edgeIndex, int segmentIndex, double from, double to)
	{
		public int EdgeIndex { get; } = edgeIndex;

		public int SegmentIndex { get; } = segmentIndex;

		public double From { get; } = from;

		public double To { get; } = to;
	}

	private sealed class RoutedSegment
	{
		public required int EdgeIndex { get; init; }

		public required int SegmentIndex { get; init; }

		public required Orientation Orientation { get; init; }

		public required Pipe Pipe { get; init; }

		public int TrackIndex { get; set; }

		public required double From { get; init; }

		public required double To { get; init; }
	}

	private readonly struct RoutedLine(Orientation orient, double coord, double from, double to)
	{
		public Orientation Orient { get; } = orient;

		public double Coord { get; } = coord;

		public double From { get; } = from;

		public double To { get; } = to;
	}

	private sealed class Obstacle(string nodeId, double minX, double minY, double maxX, double maxY, double visualXHalfExtent)
	{
		public string NodeId { get; } = nodeId;

		public double MinX { get; } = minX;

		public double MinY { get; } = minY;

		public double MaxX { get; } = maxX;

		public double MaxY { get; } = maxY;

		public double VisualXHalfExtent { get; } = visualXHalfExtent;
	}

	private sealed class RoutingEdge
	{
		public required SwimlaneEdge Original { get; init; }

		public List<SwimlanePoint>? Points { get; set; }

		public string? Start => Original.Start;

		public string? End => Original.End;
	}

	private sealed class EdgeSideInfo
	{
		public required int EdgeIdx { get; init; }

		public required string SrcId { get; init; }

		public required string DstId { get; init; }

		public SwimlaneSide SrcSide { get; set; }

		public SwimlaneSide DstSide { get; set; }

		public double AbsDx { get; init; }

		public double AbsDy { get; init; }

		public double DxSign { get; init; }

		public double DySign { get; init; }
	}

	private readonly struct PortEntry(int edgeIdx, double oppositeCoord)
	{
		public int EdgeIdx { get; } = edgeIdx;

		public double OppositeCoord { get; } = oppositeCoord;
	}

	private readonly struct DestInfo(double dest, double deviation, double @base, double delta)
	{
		public double Dest { get; } = dest;

		public double Deviation { get; } = deviation;

		public double Base { get; } = @base;

		public double Delta { get; } = delta;
	}

	private sealed class OpenEntry
	{
		public required string Key { get; init; }

		public double F { get; set; }

		public required SwimlanePoint Pt { get; init; }
	}

	private sealed class Router
	{
		private readonly SwimlaneGraph _layout;
		private readonly List<RoutingEdge> _edges = [];
		private readonly Dictionary<string, SwimlaneNode> _nodeById = new(StringComparer.Ordinal);
		private readonly Dictionary<string, string> _laneByNodeId = new(StringComparer.Ordinal);
		private readonly List<Pipe> _pipes = [];
		private readonly bool _isLR;
		private readonly List<Obstacle> _obstacles = [];
		private readonly List<RoutedSegment> _allRoutedSegments = [];
		private readonly List<int>?[] _edgeSegmentIndices;
		private readonly HashSet<int> _straightIntraLaneEdges = [];
		private readonly Dictionary<string, int> _incidentEdgeTotals = new(StringComparer.Ordinal);
		private readonly List<EdgeSideInfo> _sideInfos = [];
		private readonly Dictionary<int, EdgeSideInfo> _sideInfoByIdx = [];
		private readonly Dictionary<(string, SwimlaneSide), int> _sideLoad = [];
		private readonly List<(string NodeId, SwimlaneSide Side, bool Src, List<PortEntry> Group)> _portGroupList = [];
		private readonly Dictionary<(string, SwimlaneSide, bool), List<PortEntry>> _portGroups = [];
		private readonly Dictionary<(int, bool), double> _portOffsets = [];
		private readonly Dictionary<int, DestInfo> _destInfoCache = [];

		public Router(SwimlaneGraph layout, string direction)
		{
			_layout = layout;
			foreach (var oe in layout.Edges)
			{
				if (oe.IsLayoutOnly)
				{
					continue;
				}

				_edges.Add(new RoutingEdge { Original = oe, Points = oe.Points });
			}

			_edgeSegmentIndices = new List<int>?[_edges.Count];
			_isLR = direction == "LR";
			var nodes = layout.Nodes;
			foreach (var n in nodes)
			{
				_nodeById[n.Id] = n;
			}

			var laneModel = new SwimlaneLanes(nodes);
			var laneGroups = new List<SwimlaneNode>();
			foreach (var n in nodes)
			{
				if (laneModel.IsLane(n.Id))
				{
					laneGroups.Add(n);
				}
			}

			foreach (var group in laneGroups)
			{
				AssignLane(group, group.Id, []);
			}

			foreach (var n in nodes)
			{
				if (n.IsGroup || n.IsEdgeLabel)
				{
					continue;
				}

				var w = n.Width ?? 10;
				var h = n.Height ?? 10;
				var x = n.X ?? 0;
				var y = n.Y ?? 0;
				_obstacles.Add(new Obstacle(n.Id, x - (w / 2) - NodePadding, y - (h / 2) - NodePadding, x + (w / 2) + NodePadding, y + (h / 2) + NodePadding,
					_isLR ? (h / 2) + NodePadding : (w / 2) + NodePadding));
			}
		}

		/// <summary>Gives a lane to a group's descendants. A node that is its own ancestor ends the walk, where mermaid recurses without end.</summary>
		private void AssignLane(SwimlaneNode n, string lane, HashSet<SwimlaneNode> path)
		{
			_laneByNodeId[n.Id] = lane;
			path.Add(n);
			var children = new List<SwimlaneNode>();
			foreach (var c in _layout.Nodes)
			{
				if (c.ParentId == n.Id)
				{
					children.Add(c);
				}
			}

			foreach (var child in children)
			{
				if (!path.Contains(child))
				{
					AssignLane(child, lane, path);
				}
			}

			path.Remove(n);
		}

		public void Run()
		{
			var routingOrder = RoutingOrder();
			AssignSides();
			BuildPortOffsets();
			foreach (var i in routingOrder)
			{
				RouteEdge(i);
			}

			for (var iterations = 0; iterations < MaxIterations; iterations++)
			{
				var changed = 0;
				changed += FixSourceHandleCrossings();
				changed += FixTargetHandleCrossings();
				changed += FixPipeCrossings();
				if (changed == 0)
				{
					break;
				}
			}

			RebuildGeometry();
			foreach (var re in _edges)
			{
				if (re.Points is not null)
				{
					re.Original.Points = re.Points;
				}
			}

			_layout.Edges.RemoveAll(e => e.IsLayoutOnly);
			foreach (var edge in _layout.Edges)
			{
				if (edge.Points is not { Count: >= 2 } pts)
				{
					continue;
				}

				if (!string.IsNullOrEmpty(edge.Start) && _nodeById.TryGetValue(edge.Start, out var src))
				{
					pts[0] = NodeBoundaryClamp(pts[0], src);
				}

				if (!string.IsNullOrEmpty(edge.End) && _nodeById.TryGetValue(edge.End, out var dst))
				{
					pts[^1] = NodeBoundaryClamp(pts[^1], dst);
				}
			}
		}

		private Pipe GetOrAddPipe(Orientation orientation, double coord, double spanMin, double spanMax)
		{
			var pipe = _pipes.Find(p => p.Orientation == orientation && Math.Abs(p.Coord - coord) < 1);
			if (pipe is null)
			{
				pipe = new Pipe
				{
					Id = $"pipe-{(orientation == Orientation.Horizontal ? "horizontal" : "vertical")}-{SwimlaneGeometry.ToFixed(coord, 0)}",
					Orientation = orientation,
					Coord = coord,
					SpanMin = spanMin,
					SpanMax = spanMax,
				};
				_pipes.Add(pipe);
			}

			pipe.SpanMin = Math.Min(pipe.SpanMin, spanMin);
			pipe.SpanMax = Math.Max(pipe.SpanMax, spanMax);
			return pipe;
		}

		private double CrossingPenaltyOf(int edgeIdx, SwimlanePoint from, SwimlanePoint to)
		{
			if (_allRoutedSegments.Count == 0)
			{
				return 0;
			}

			var isHorizontal = Math.Abs(from.Y - to.Y) < Eps;
			var isVertical = Math.Abs(from.X - to.X) < Eps;
			if (!isHorizontal && !isVertical)
			{
				return 0;
			}

			double penalties = 0;
			if (isHorizontal)
			{
				var y = from.Y;
				var minX = Math.Min(from.X, to.X) - Eps;
				var maxX = Math.Max(from.X, to.X) + Eps;
				if (maxX <= minX)
				{
					return 0;
				}

				foreach (var seg in _allRoutedSegments)
				{
					if (seg.EdgeIndex == edgeIdx || seg.Orientation != Orientation.Vertical)
					{
						continue;
					}

					if (seg.Pipe.Coord < minX || seg.Pipe.Coord > maxX)
					{
						continue;
					}

					if (seg.From - Eps <= y && seg.To + Eps >= y)
					{
						penalties += CrossingPenalty;
					}
				}
			}
			else
			{
				var x = from.X;
				var minY = Math.Min(from.Y, to.Y) - Eps;
				var maxY = Math.Max(from.Y, to.Y) + Eps;
				if (maxY <= minY)
				{
					return 0;
				}

				foreach (var seg in _allRoutedSegments)
				{
					if (seg.EdgeIndex == edgeIdx || seg.Orientation != Orientation.Horizontal)
					{
						continue;
					}

					if (seg.Pipe.Coord < minY || seg.Pipe.Coord > maxY)
					{
						continue;
					}

					if (seg.From - Eps <= x && seg.To + Eps >= x)
					{
						penalties += CrossingPenalty;
					}
				}
			}

			return penalties;
		}

		private List<int> RoutingOrder()
		{
			var entries = new List<(int Idx, int CrossLane, double Dx, double Dy)>();
			for (var idx = 0; idx < _edges.Count; idx++)
			{
				var edge = _edges[idx];
				if (string.IsNullOrEmpty(edge.Start) || string.IsNullOrEmpty(edge.End))
				{
					entries.Add((idx, 0, 0, 0));
					continue;
				}

				var srcNode = _nodeById.GetValueOrDefault(edge.Start);
				var dstNode = _nodeById.GetValueOrDefault(edge.End);
				var srcLane = _laneByNodeId.GetValueOrDefault(edge.Start);
				var dstLane = _laneByNodeId.GetValueOrDefault(edge.End);
				var crossLane = srcLane is not null && dstLane is not null && srcLane != dstLane ? 1 : 0;
				var dx = srcNode is not null && dstNode is not null ? Math.Abs((dstNode.X ?? 0) - (srcNode.X ?? 0)) : 0;
				var dy = srcNode is not null && dstNode is not null ? Math.Abs((dstNode.Y ?? 0) - (srcNode.Y ?? 0)) : 0;
				entries.Add((idx, crossLane, dx, dy));
			}

			JsSort.Sort(entries, (a, b) =>
			{
				if (a.CrossLane != b.CrossLane)
				{
					return b.CrossLane - a.CrossLane;
				}

				var aDist = a.Dx + a.Dy;
				var bDist = b.Dx + b.Dy;
				if (Math.Abs(aDist - bDist) > 1)
				{
					return aDist - bDist;
				}

				return a.Idx - b.Idx;
			});
			var order = new List<int>(entries.Count);
			foreach (var entry in entries)
			{
				order.Add(entry.Idx);
			}

			return order;
		}

		private bool IsSegmentBlocked(SwimlanePoint p1, SwimlanePoint p2, string? excludeStart, string? excludeEnd)
		{
			var segMinX = Math.Min(p1.X, p2.X);
			var segMaxX = Math.Max(p1.X, p2.X);
			var segMinY = Math.Min(p1.Y, p2.Y);
			var segMaxY = Math.Max(p1.Y, p2.Y);
			foreach (var obs in _obstacles)
			{
				if (!string.IsNullOrEmpty(excludeStart) && obs.NodeId == excludeStart)
				{
					continue;
				}

				if (!string.IsNullOrEmpty(excludeEnd) && obs.NodeId == excludeEnd)
				{
					continue;
				}

				var blocks = Math.Abs(p1.X - p2.X) > Eps
					? obs.MinY < p1.Y && obs.MaxY > p1.Y && obs.MaxX > segMinX && obs.MinX < segMaxX
					: obs.MinX < p1.X && obs.MaxX > p1.X && obs.MaxY > segMinY && obs.MinY < segMaxY;
				if (blocks)
				{
					return true;
				}
			}

			return false;
		}

		private int Load(string nodeId, SwimlaneSide side) => _sideLoad.GetValueOrDefault((nodeId, side));

		/// <summary>Steps 6.1 to 6.2c: each end's face, sibling side splitting, and the diamond and hexagon face rules.</summary>
		private void AssignSides()
		{
			foreach (var edge in _edges)
			{
				if (string.IsNullOrEmpty(edge.Start) || string.IsNullOrEmpty(edge.End) || edge.Start == edge.End)
				{
					continue;
				}

				_incidentEdgeTotals[edge.Start] = _incidentEdgeTotals.GetValueOrDefault(edge.Start) + 1;
				_incidentEdgeTotals[edge.End] = _incidentEdgeTotals.GetValueOrDefault(edge.End) + 1;
			}

			for (var i = 0; i < _edges.Count; i++)
			{
				var e = _edges[i];
				if (string.IsNullOrEmpty(e.Start) || string.IsNullOrEmpty(e.End) || e.Start == e.End)
				{
					continue;
				}

				if (e.Points is { Count: > 0 })
				{
					continue;
				}

				if (!_nodeById.TryGetValue(e.Start, out var src) || !_nodeById.TryGetValue(e.End, out var dst))
				{
					continue;
				}

				var dx = (dst.X ?? 0) - (src.X ?? 0);
				var dy = (dst.Y ?? 0) - (src.Y ?? 0);
				var info = new EdgeSideInfo
				{
					EdgeIdx = i,
					SrcId = e.Start,
					DstId = e.End,
					SrcSide = ChooseOrthogonalSide(src, new(dst.X ?? 0, dst.Y ?? 0), SwimlaneSide.Bottom),
					DstSide = ChooseOrthogonalSide(dst, new(src.X ?? 0, src.Y ?? 0), SwimlaneSide.Bottom),
					AbsDx = Math.Abs(dx),
					AbsDy = Math.Abs(dy),
					DxSign = SwimlaneGeometry.Sign(dx),
					DySign = SwimlaneGeometry.Sign(dy),
				};
				_sideInfos.Add(info);
				_sideInfoByIdx[i] = info;
			}

			var sourceSideGroups = new List<List<EdgeSideInfo>>();
			var groupByKey = new Dictionary<(string, SwimlaneSide), List<EdgeSideInfo>>();
			foreach (var info in _sideInfos)
			{
				if (!groupByKey.TryGetValue((info.SrcId, info.SrcSide), out var group))
				{
					groupByKey[(info.SrcId, info.SrcSide)] = group = [];
					sourceSideGroups.Add(group);
				}

				group.Add(info);
			}

			foreach (var info in _sideInfos)
			{
				_sideLoad[(info.SrcId, info.SrcSide)] = Load(info.SrcId, info.SrcSide) + 1;
				_sideLoad[(info.DstId, info.DstSide)] = Load(info.DstId, info.DstSide) + 1;
			}

			foreach (var group in sourceSideGroups)
			{
				if (group.Count < 2)
				{
					continue;
				}

				JsSort.Sort(group, (a, b) =>
				{
					var sa = PreferenceStrength(a);
					var sb = PreferenceStrength(b);
					if (Math.Abs(sa - sb) > 1e-9)
					{
						return sb - sa;
					}

					return a.EdgeIdx - b.EdgeIdx;
				});
				for (var g = 1; g < group.Count; g++)
				{
					var info = group[g];
					var primaryLoad = Load(info.SrcId, info.SrcSide);
					var secondarySides = SecondarySides(info);
					var secondary = secondarySides[0];
					for (var k = 1; k < secondarySides.Length; k++)
					{
						if (Load(info.SrcId, secondarySides[k]) < Load(info.SrcId, secondary))
						{
							secondary = secondarySides[k];
						}
					}

					var secondaryLoad = Load(info.SrcId, secondary);
					if (secondaryLoad >= primaryLoad)
					{
						continue;
					}

					_sideLoad[(info.SrcId, info.SrcSide)] = primaryLoad - 1;
					_sideLoad[(info.SrcId, secondary)] = secondaryLoad + 1;
					info.SrcSide = secondary;
				}
			}

			// Step 6.2b: a diamond's out-edge leaves a face an in-edge arrives on.
			var inSidesByNode = new Dictionary<string, HashSet<SwimlaneSide>>(StringComparer.Ordinal);
			foreach (var info in _sideInfos)
			{
				if (!inSidesByNode.TryGetValue(info.DstId, out var set))
				{
					inSidesByNode[info.DstId] = set = [];
				}

				set.Add(info.DstSide);
			}

			foreach (var info in _sideInfos)
			{
				if (!IsDiamondNode(_nodeById.GetValueOrDefault(info.SrcId)))
				{
					continue;
				}

				if (!inSidesByNode.TryGetValue(info.SrcId, out var inSides) || !inSides.Contains(info.SrcSide))
				{
					continue;
				}

				var secondary = SecondarySides(info)[0];
				if (inSides.Contains(secondary) || Load(info.SrcId, secondary) > 0)
				{
					continue;
				}

				var primaryLoad = Load(info.SrcId, info.SrcSide);
				_sideLoad[(info.SrcId, info.SrcSide)] = Math.Max(0, primaryLoad - 1);
				_sideLoad[(info.SrcId, secondary)] = 1;
				info.SrcSide = secondary;
			}

			// Step 6.2c: an in-edge arrives on the vertex face of a hexagon an out-edge leaves.
			var outSidesByNode = new Dictionary<string, HashSet<SwimlaneSide>>(StringComparer.Ordinal);
			foreach (var info in _sideInfos)
			{
				if (!outSidesByNode.TryGetValue(info.SrcId, out var set))
				{
					outSidesByNode[info.SrcId] = set = [];
				}

				set.Add(info.SrcSide);
			}

			foreach (var info in _sideInfos)
			{
				if (!HasVertexFaces(_nodeById.GetValueOrDefault(info.DstId)))
				{
					continue;
				}

				if (!outSidesByNode.TryGetValue(info.DstId, out var outSides) || !outSides.Contains(info.DstSide))
				{
					continue;
				}

				var secondary = info.DstSide is SwimlaneSide.Top or SwimlaneSide.Bottom
					? (info.DxSign >= 0 ? SwimlaneSide.Left : SwimlaneSide.Right)
					: (info.DySign >= 0 ? SwimlaneSide.Top : SwimlaneSide.Bottom);
				if (outSides.Contains(secondary) || Load(info.DstId, secondary) > 0)
				{
					continue;
				}

				var primaryLoad = Load(info.DstId, info.DstSide);
				_sideLoad[(info.DstId, info.DstSide)] = Math.Max(0, primaryLoad - 1);
				_sideLoad[(info.DstId, secondary)] = 1;
				info.DstSide = secondary;
				var facing = info.DySign >= 0 ? SwimlaneSide.Bottom : SwimlaneSide.Top;
				var srcInSides = inSidesByNode.GetValueOrDefault(info.SrcId);
				if (secondary is SwimlaneSide.Top or SwimlaneSide.Bottom
					&& srcInSides is not null && srcInSides.Contains(info.SrcSide)
					&& !srcInSides.Contains(facing)
					&& Load(info.SrcId, facing) == 0)
				{
					var srcLoad = Load(info.SrcId, info.SrcSide);
					_sideLoad[(info.SrcId, info.SrcSide)] = Math.Max(0, srcLoad - 1);
					_sideLoad[(info.SrcId, facing)] = 1;
					info.SrcSide = facing;
				}
			}
		}

		private static double PreferenceStrength(EdgeSideInfo info) => info.SrcSide is SwimlaneSide.Top or SwimlaneSide.Bottom
			? (info.AbsDx == 0 ? double.PositiveInfinity : info.AbsDy / info.AbsDx)
			: (info.AbsDy == 0 ? double.PositiveInfinity : info.AbsDx / info.AbsDy);

		private static SwimlaneSide[] SecondarySides(EdgeSideInfo info)
		{
			if (info.SrcSide is SwimlaneSide.Top or SwimlaneSide.Bottom)
			{
				return info.DxSign == 0 ? [SwimlaneSide.Right, SwimlaneSide.Left] : [info.DxSign > 0 ? SwimlaneSide.Right : SwimlaneSide.Left];
			}

			return info.DySign == 0 ? [SwimlaneSide.Bottom, SwimlaneSide.Top] : [info.DySign > 0 ? SwimlaneSide.Bottom : SwimlaneSide.Top];
		}

		private static bool IsDiamondNode(SwimlaneNode? node) => node?.Shape is "question" or "diamond";

		private static bool HasVertexFaces(SwimlaneNode? node) => node?.Shape is "hexagon" or "notch-pent";

		private void AddPortEntry(string nodeId, SwimlaneSide side, bool src, PortEntry entry)
		{
			if (!_portGroups.TryGetValue((nodeId, side, src), out var group))
			{
				_portGroups[(nodeId, side, src)] = group = [];
				_portGroupList.Add((nodeId, side, src, group));
			}

			group.Add(entry);
		}

		/// <summary>Step 6.3: the ports of the edges on one face spread along it in the order of their other ends.</summary>
		private void BuildPortOffsets()
		{
			foreach (var info in _sideInfos)
			{
				var src = _nodeById[info.SrcId];
				var dst = _nodeById[info.DstId];
				var dstCoord = info.SrcSide is SwimlaneSide.Top or SwimlaneSide.Bottom ? dst.X ?? 0 : dst.Y ?? 0;
				AddPortEntry(info.SrcId, info.SrcSide, true, new PortEntry(info.EdgeIdx, dstCoord));
				var srcCoord = info.DstSide is SwimlaneSide.Top or SwimlaneSide.Bottom ? src.X ?? 0 : src.Y ?? 0;
				AddPortEntry(info.DstId, info.DstSide, false, new PortEntry(info.EdgeIdx, srcCoord));
			}

			foreach (var (nodeId, side, role, group) in _portGroupList)
			{
				if (group.Count < 2)
				{
					continue;
				}

				JsSort.Sort(group, (a, b) => a.OppositeCoord - b.OppositeCoord);
				if (!_nodeById.TryGetValue(nodeId, out var node))
				{
					continue;
				}

				var isVerticalSide = side is SwimlaneSide.Left or SwimlaneSide.Right;
				var (w, h) = DrawnSize(node, 10);
				var sideLength = isVerticalSide ? h : w;
				var effectiveLength = node.Shape is "question" or "diamond" ? sideLength * 0.3 : sideLength;
				var spacing = Math.Min(Math.Min(MaxPortSpacing, effectiveLength / (group.Count - 1)),
					Math.Max(MinPortSpacing, effectiveLength / (group.Count + 1)));
				var totalSpan = spacing * (group.Count - 1);
				var startOffset = -totalSpan / 2;
				for (var j = 0; j < group.Count; j++)
				{
					_portOffsets[(group[j].EdgeIdx, role)] = startOffset + (j * spacing);
				}
			}
		}

		private bool EdgeHasLabelNode(int edgeIdx) => edgeIdx >= 0 && edgeIdx < _edges.Count && !string.IsNullOrEmpty(_edges[edgeIdx].Original.LabelNodeId);

		private bool FaceHasLabelNode(string? nodeId, SwimlaneSide side)
		{
			if (string.IsNullOrEmpty(nodeId))
			{
				return false;
			}

			return GroupHasLabelNode(_portGroups.GetValueOrDefault((nodeId, side, true)))
				|| GroupHasLabelNode(_portGroups.GetValueOrDefault((nodeId, side, false)));
		}

		private bool GroupHasLabelNode(List<PortEntry>? group) => group is not null && group.Exists(entry => EdgeHasLabelNode(entry.EdgeIdx));

		private int FaceTotal(string? nodeId, SwimlaneSide side)
		{
			var outgoing = _portGroups.GetValueOrDefault((nodeId ?? "", side, true));
			var incoming = _portGroups.GetValueOrDefault((nodeId ?? "", side, false));
			return (outgoing?.Count ?? 0) + (incoming?.Count ?? 0);
		}

		private static SwimlanePoint ApplyPortOffset(SwimlanePoint basePort, SwimlaneSide side, double offset) =>
			side is SwimlaneSide.Top or SwimlaneSide.Bottom ? new(basePort.X + offset, basePort.Y) : new(basePort.X, basePort.Y + offset);

		private (SwimlanePoint PSrcPort, SwimlanePoint PDstPort, SwimlaneSide SrcSide, SwimlaneSide DstSide) PortsForEdge(int edgeIndex, SwimlaneNode src, SwimlaneNode dst)
		{
			var sideInfo = _sideInfoByIdx.GetValueOrDefault(edgeIndex);
			var srcTarget = new SwimlanePoint(dst.X ?? 0, dst.Y ?? 0);
			var dstTarget = new SwimlanePoint(src.X ?? 0, src.Y ?? 0);
			var srcSide = sideInfo?.SrcSide ?? ChooseOrthogonalSide(src, srcTarget, SwimlaneSide.Bottom);
			var dstSide = sideInfo?.DstSide ?? ChooseOrthogonalSide(dst, dstTarget, SwimlaneSide.Bottom);
			var pSrcPort = sideInfo is not null
				? PortForSide(src, sideInfo.SrcSide)
				: PortForSide(src, ChooseOrthogonalSide(src, srcTarget, SwimlaneSide.Bottom));
			var pDstPort = sideInfo is not null
				? PortForSide(dst, sideInfo.DstSide)
				: PortForSide(dst, ChooseOrthogonalSide(dst, dstTarget, SwimlaneSide.Top));
			if (_portOffsets.TryGetValue((edgeIndex, true), out var srcOffset))
			{
				pSrcPort = ApplyPortOffset(pSrcPort, srcSide, srcOffset);
			}

			if (_portOffsets.TryGetValue((edgeIndex, false), out var dstOffset))
			{
				pDstPort = ApplyPortOffset(pDstPort, dstSide, dstOffset);
			}

			return (pSrcPort, pDstPort, srcSide, dstSide);
		}

		private Obstacle? ObstacleAt(SwimlanePoint pt, string?[] excludeNodeIds)
		{
			foreach (var obs in _obstacles)
			{
				if (Array.IndexOf(excludeNodeIds, obs.NodeId) >= 0)
				{
					continue;
				}

				if (pt.X > obs.MinX && pt.X < obs.MaxX && pt.Y > obs.MinY && pt.Y < obs.MaxY)
				{
					return obs;
				}
			}

			return null;
		}

		private static (double X, double Y, bool LeavesPositiveSide) ObstacleDetour(SwimlanePoint port, SwimlaneNode node, SwimlaneNode opposite, Obstacle obs,
			bool portIsVertical)
		{
			if (portIsVertical)
			{
				var leavesDown = port.Y > (node.Y ?? 0);
				var goRight = (opposite.X ?? 0) >= port.X;
				return (goRight ? obs.MaxX + HorizontalPipeMargin : obs.MinX - HorizontalPipeMargin,
					leavesDown ? obs.MaxY + VerticalPipeMargin : obs.MinY - VerticalPipeMargin, leavesDown);
			}

			var leavesRight = port.X > (node.X ?? 0);
			var goDown = (opposite.Y ?? 0) >= port.Y;
			return (leavesRight ? obs.MaxX + HorizontalPipeMargin : obs.MinX - HorizontalPipeMargin,
				goDown ? obs.MaxY + VerticalPipeMargin : obs.MinY - VerticalPipeMargin, leavesRight);
		}

		private static string Key(double x, double y) => SwimlaneGeometry.ToFixed(x, 1) + "," + SwimlaneGeometry.ToFixed(y, 1);

		/// <summary>Phase 1 for one edge: its ports, anchors, path and segments.</summary>
		private void RouteEdge(int i)
		{
			var e = _edges[i];
			_edgeSegmentIndices[i] = [];
			if (string.IsNullOrEmpty(e.Start) || string.IsNullOrEmpty(e.End))
			{
				return;
			}

			if (e.Points is { Count: > 0 })
			{
				return;
			}

			if (e.Start == e.End)
			{
				return;
			}

			if (!_nodeById.TryGetValue(e.Start, out var src) || !_nodeById.TryGetValue(e.End, out var dst))
			{
				return;
			}

			var (pSrcPort, pDstPort, srcPortSide, dstPortSide) = PortsForEdge(i, src, dst);
			var pSrcAnchor = pSrcPort.Copy();
			var pDstAnchor = pDstPort.Copy();
			var srcPortIsVertical = srcPortSide is SwimlaneSide.Top or SwimlaneSide.Bottom;
			var dstPortIsVertical = dstPortSide is SwimlaneSide.Top or SwimlaneSide.Bottom;
			if (srcPortIsVertical)
			{
				pSrcAnchor.Y = pSrcPort.Y > (src.Y ?? 0) ? pSrcPort.Y + AnchorOffset : pSrcPort.Y - AnchorOffset;
			}
			else
			{
				pSrcAnchor.X = pSrcPort.X > (src.X ?? 0) ? pSrcPort.X + AnchorOffset : pSrcPort.X - AnchorOffset;
			}

			if (dstPortIsVertical)
			{
				pDstAnchor.Y = pDstPort.Y > (dst.Y ?? 0) ? pDstPort.Y + AnchorOffset : pDstPort.Y - AnchorOffset;
			}
			else
			{
				pDstAnchor.X = pDstPort.X > (dst.X ?? 0) ? pDstPort.X + AnchorOffset : pDstPort.X - AnchorOffset;
			}

			var srcHandleWaypoints = new List<SwimlanePoint>();
			string?[] endpointIds = [e.Start, e.End];
			if (ObstacleAt(pSrcAnchor, endpointIds) is { } srcObs)
			{
				if (srcPortIsVertical)
				{
					var detour = ObstacleDetour(pSrcPort, src, dst, srcObs, true);
					pSrcAnchor.X = detour.X;
					pSrcAnchor.Y = detour.Y;
					var gapY = detour.LeavesPositiveSide
						? Math.Min(srcObs.MinY - 2, pSrcPort.Y + AnchorOffset)
						: Math.Max(srcObs.MaxY + 2, pSrcPort.Y - AnchorOffset);
					srcHandleWaypoints = [new(pSrcPort.X, gapY), new(detour.X, gapY), new(detour.X, detour.Y)];
				}
				else
				{
					var detour = ObstacleDetour(pSrcPort, src, dst, srcObs, false);
					var gapX = detour.LeavesPositiveSide
						? Math.Min(srcObs.MinX - 2, pSrcPort.X + AnchorOffset)
						: Math.Max(srcObs.MaxX + 2, pSrcPort.X - AnchorOffset);
					pSrcAnchor.X = detour.X;
					pSrcAnchor.Y = detour.Y;
					srcHandleWaypoints = [new(gapX, pSrcPort.Y), new(gapX, detour.Y), new(detour.X, detour.Y)];
				}
			}

			var dstHandleWaypoints = new List<SwimlanePoint>();
			if (ObstacleAt(pDstAnchor, endpointIds) is { } dstObs)
			{
				if (dstPortIsVertical)
				{
					var detour = ObstacleDetour(pDstPort, dst, src, dstObs, true);
					pDstAnchor.X = detour.X;
					pDstAnchor.Y = detour.Y;
					dstHandleWaypoints = [new(detour.X, detour.Y), new(pDstPort.X, detour.Y)];
				}
				else
				{
					var detour = ObstacleDetour(pDstPort, dst, src, dstObs, false);
					pDstAnchor.X = detour.X;
					pDstAnchor.Y = detour.Y;
					dstHandleWaypoints = [new(detour.X, detour.Y), new(detour.X, pDstPort.Y)];
				}
			}

			if (srcHandleWaypoints.Count == 0 && dstHandleWaypoints.Count == 0 && TryFastPath(i, e, pSrcPort, pDstPort, pSrcAnchor, pDstAnchor, srcPortSide, dstPortSide))
			{
				return;
			}

			var srcPipe = GetOrAddPipe(Orientation.Vertical, pSrcAnchor.X, pSrcAnchor.Y, pSrcAnchor.Y);
			pSrcAnchor.X = srcPipe.Coord;
			var dstPipe = GetOrAddPipe(Orientation.Vertical, pDstAnchor.X, pDstAnchor.Y, pDstAnchor.Y);
			pDstAnchor.X = dstPipe.Coord;

			var bbMinX = Math.Min(pSrcAnchor.X, pDstAnchor.X) - 50;
			var bbMaxX = Math.Max(pSrcAnchor.X, pDstAnchor.X) + 50;
			var bbMinY = Math.Min(pSrcAnchor.Y, pDstAnchor.Y) - 50;
			var bbMaxY = Math.Max(pSrcAnchor.Y, pDstAnchor.Y) + 50;
			foreach (var obs in _obstacles)
			{
				var pathMinX = Math.Min(pSrcAnchor.X, pDstAnchor.X);
				var pathMaxX = Math.Max(pSrcAnchor.X, pDstAnchor.X);
				var pathMinY = Math.Min(pSrcAnchor.Y, pDstAnchor.Y);
				var pathMaxY = Math.Max(pSrcAnchor.Y, pDstAnchor.Y);
				if (obs.MinX < pathMaxX && obs.MaxX > pathMinX && obs.MinY < pathMaxY && obs.MaxY > pathMinY)
				{
					bbMinX = Math.Min(bbMinX, obs.MinX - RoutingMargin);
					bbMaxX = Math.Max(bbMaxX, obs.MaxX + RoutingMargin);
					bbMinY = Math.Min(bbMinY, obs.MinY - RoutingMargin);
					bbMaxY = Math.Max(bbMaxY, obs.MaxY + RoutingMargin);
				}
			}

			foreach (var obs in _obstacles)
			{
				if (obs.MaxX < bbMinX || obs.MinX > bbMaxX || obs.MaxY < bbMinY || obs.MinY > bbMaxY)
				{
					continue;
				}

				GetOrAddPipe(Orientation.Horizontal, obs.MinY - HorizontalPipeMargin, bbMinX, bbMaxX);
				GetOrAddPipe(Orientation.Horizontal, obs.MaxY + HorizontalPipeMargin, bbMinX, bbMaxX);
				GetOrAddPipe(Orientation.Vertical, obs.MinX - VerticalPipeMargin, bbMinY, bbMaxY);
				GetOrAddPipe(Orientation.Vertical, obs.MaxX + VerticalPipeMargin, bbMinY, bbMaxY);
			}

			GetOrAddPipe(Orientation.Horizontal, pSrcAnchor.Y, bbMinX, bbMaxX);
			GetOrAddPipe(Orientation.Horizontal, pDstAnchor.Y, bbMinX, bbMaxX);
			var hPipes = new List<Pipe>();
			var vPipes = new List<Pipe>();
			foreach (var p in _pipes)
			{
				if (p.Orientation == Orientation.Horizontal && p.Coord >= bbMinY && p.Coord <= bbMaxY)
				{
					hPipes.Add(p);
				}
				else if (p.Orientation == Orientation.Vertical && p.Coord >= bbMinX && p.Coord <= bbMaxX)
				{
					vPipes.Add(p);
				}
			}

			bool CheckSegmentBlocked(SwimlanePoint p1, SwimlanePoint p2) => IsSegmentBlocked(p1, p2, e.Start, e.End);

			var foundPath = new List<SwimlanePoint>();
			var cornerHV = new SwimlanePoint(pDstAnchor.X, pSrcAnchor.Y);
			var pathHVBlocked = CheckSegmentBlocked(pSrcAnchor, cornerHV) | CheckSegmentBlocked(cornerHV, pDstAnchor);
			var cornerVH = new SwimlanePoint(pSrcAnchor.X, pDstAnchor.Y);
			var pathVHBlocked = CheckSegmentBlocked(pSrcAnchor, cornerVH) | CheckSegmentBlocked(cornerVH, pDstAnchor);
			if (!pathHVBlocked)
			{
				foundPath = Math.Abs(pSrcAnchor.Y - pDstAnchor.Y) < Eps || Math.Abs(pSrcAnchor.X - pDstAnchor.X) < Eps
					? [pSrcAnchor, pDstAnchor]
					: [pSrcAnchor, cornerHV, pDstAnchor];
			}
			else if (!pathVHBlocked)
			{
				foundPath = Math.Abs(pSrcAnchor.X - pDstAnchor.X) < Eps ? [pSrcAnchor, pDstAnchor] : [pSrcAnchor, cornerVH, pDstAnchor];
			}

			if (foundPath.Count == 0)
			{
				foundPath = AStar(i, e, pSrcAnchor, pDstAnchor, hPipes, vPipes);
			}

			if (foundPath.Count == 0)
			{
				foundPath = [pSrcAnchor, new(pSrcAnchor.X, pDstAnchor.Y), pDstAnchor];
			}

			if (foundPath.Count > 4)
			{
				foundPath = SimplifyDetour(foundPath, CheckSegmentBlocked) ?? foundPath;
			}

			dstHandleWaypoints.Reverse();
			var fullPoints = new List<SwimlanePoint> { pSrcPort };
			fullPoints.AddRange(srcHandleWaypoints);
			fullPoints.AddRange(foundPath);
			fullPoints.AddRange(dstHandleWaypoints);
			fullPoints.Add(pDstPort);
			if (fullPoints.Count >= 3)
			{
				var c = fullPoints[^1];
				var b = fullPoints[^2];
				var a = fullPoints[^3];
				var isHoriz = Math.Abs(a.Y - b.Y) < Eps && Math.Abs(b.Y - c.Y) < Eps;
				var isVert = Math.Abs(a.X - b.X) < Eps && Math.Abs(b.X - c.X) < Eps;
				if (isHoriz)
				{
					var signAB = SwimlaneGeometry.Sign(b.X - a.X);
					var signAC = SwimlaneGeometry.Sign(c.X - a.X);
					if (signAB != 0 && signAB == signAC && Math.Abs(b.X - a.X) > Math.Abs(c.X - a.X))
					{
						fullPoints.RemoveAt(fullPoints.Count - 2);
					}
				}
				else if (isVert)
				{
					var signAB = SwimlaneGeometry.Sign(b.Y - a.Y);
					var signAC = SwimlaneGeometry.Sign(c.Y - a.Y);
					if (signAB != 0 && signAB == signAC && Math.Abs(b.Y - a.Y) > Math.Abs(c.Y - a.Y))
					{
						fullPoints.RemoveAt(fullPoints.Count - 2);
					}
				}
			}

			var simplified = new List<SwimlanePoint> { fullPoints[0] };
			for (var k = 1; k < fullPoints.Count - 1; k++)
			{
				if (k == 1)
				{
					simplified.Add(fullPoints[k]);
					continue;
				}

				var prev = simplified[^1];
				var curr = fullPoints[k];
				var next = fullPoints[k + 1];
				if (Math.Abs(prev.Y - curr.Y) < Eps && Math.Abs(curr.Y - next.Y) < Eps)
				{
					if (curr.X > prev.X != next.X > curr.X)
					{
						simplified.Add(curr);
					}

					continue;
				}

				if (Math.Abs(prev.X - curr.X) < Eps && Math.Abs(curr.X - next.X) < Eps)
				{
					if (curr.Y > prev.Y != next.Y > curr.Y)
					{
						simplified.Add(curr);
					}

					continue;
				}

				simplified.Add(curr);
			}

			simplified.Add(fullPoints[^1]);
			for (var k = 0; k < simplified.Count - 1; k++)
			{
				var p1 = simplified[k];
				var p2 = simplified[k + 1];
				var orientation = Math.Abs(p1.X - p2.X) < Eps ? Orientation.Vertical : Orientation.Horizontal;
				var coord = orientation == Orientation.Vertical ? p1.X : p1.Y;
				var from = orientation == Orientation.Vertical ? Math.Min(p1.Y, p2.Y) : Math.Min(p1.X, p2.X);
				var to = orientation == Orientation.Vertical ? Math.Max(p1.Y, p2.Y) : Math.Max(p1.X, p2.X);
				var pipe = GetOrAddPipe(orientation, coord, from, to);
				_allRoutedSegments.Add(new RoutedSegment
				{
					EdgeIndex = i,
					SegmentIndex = k,
					Orientation = orientation,
					Pipe = pipe,
					TrackIndex = 0,
					From = from,
					To = to,
				});
				_edgeSegmentIndices[i]!.Add(_allRoutedSegments.Count - 1);
				if (pipe.Tracks.Count == 0)
				{
					pipe.Tracks.Add(new Track { Index = 0, Coord = pipe.Coord });
				}

				pipe.Tracks[0].Segments.Add(new SegmentRef(i, k, from, to));
			}
		}

		/// <summary>The centred straight-line fast path: true when it set the edge's points.</summary>
		private bool TryFastPath(int i, RoutingEdge e, SwimlanePoint pSrcPort, SwimlanePoint pDstPort, SwimlanePoint pSrcAnchor, SwimlanePoint pDstAnchor,
			SwimlaneSide srcPortSide, SwimlaneSide dstPortSide)
		{
			var anchorsSameX = Math.Abs(pSrcAnchor.X - pDstAnchor.X) < HorizontalPipeMargin;
			var anchorsSameY = Math.Abs(pSrcAnchor.Y - pDstAnchor.Y) < HorizontalPipeMargin;
			var hasPortOffset = _portOffsets.ContainsKey((i, true)) || _portOffsets.ContainsKey((i, false));
			var srcFaceTotal = FaceTotal(e.Start, srcPortSide);
			var dstFaceTotal = FaceTotal(e.End, dstPortSide);
			var faceContested = srcFaceTotal > 1 || dstFaceTotal > 1;
			var srcIncidentTotal = _incidentEdgeTotals.GetValueOrDefault(e.Start ?? "");
			var dstIncidentTotal = _incidentEdgeTotals.GetValueOrDefault(e.End ?? "");
			var contestedFaceHasLabel = (srcFaceTotal > 1 && FaceHasLabelNode(e.Start, srcPortSide)) || (dstFaceTotal > 1 && FaceHasLabelNode(e.End, dstPortSide));
			var srcAllows = srcFaceTotal <= 1 || srcIncidentTotal <= 2;
			var dstAllows = dstFaceTotal <= 1 || dstIncidentTotal <= 2;
			var canPreserveSimpleContestedStraight = faceContested && !contestedFaceHasLabel && srcAllows && dstAllows;
			if (!((anchorsSameX || anchorsSameY) && !hasPortOffset && (!faceContested || canPreserveSimpleContestedStraight)))
			{
				return false;
			}

			if (IsSegmentBlocked(pSrcPort, pDstPort, e.Start, e.End))
			{
				return false;
			}

			e.Points = [pSrcPort.Copy(), pSrcAnchor.Copy(), pDstAnchor.Copy(), pDstPort.Copy()];
			_straightIntraLaneEdges.Add(i);
			var orientation = anchorsSameY ? Orientation.Horizontal : Orientation.Vertical;
			var coord = anchorsSameY ? pSrcPort.Y : pSrcPort.X;
			var from = anchorsSameY ? Math.Min(pSrcPort.X, pDstPort.X) : Math.Min(pSrcPort.Y, pDstPort.Y);
			var to = anchorsSameY ? Math.Max(pSrcPort.X, pDstPort.X) : Math.Max(pSrcPort.Y, pDstPort.Y);
			var pipe = new Pipe
			{
				Id = $"fast-path-{(anchorsSameY ? "horizontal" : "vertical")}-{SwimlaneGeometry.ToFixed(coord, 0)}-{i}",
				Orientation = orientation,
				Coord = coord,
				SpanMin = from,
				SpanMax = to,
			};
			_allRoutedSegments.Add(new RoutedSegment
			{
				EdgeIndex = i,
				SegmentIndex = 0,
				Orientation = orientation,
				Pipe = pipe,
				TrackIndex = 0,
				From = from,
				To = to,
			});
			return true;
		}

		private List<SwimlanePoint> AStar(int i, RoutingEdge e, SwimlanePoint pSrcAnchor, SwimlanePoint pDstAnchor, List<Pipe> hPipes, List<Pipe> vPipes)
		{
			var startKey = Key(pSrcAnchor.X, pSrcAnchor.Y);
			var endKey = Key(pDstAnchor.X, pDstAnchor.Y);
			var gScore = new Dictionary<string, double>(StringComparer.Ordinal) { [startKey] = 0 };
			var cameFrom = new Dictionary<string, SwimlanePoint>(StringComparer.Ordinal);
			var arrivalDir = new Dictionary<string, char>(StringComparer.Ordinal) { [startKey] = 'n' };
			var openSet = new HashSet<string>(StringComparer.Ordinal) { startKey };
			var openList = new List<OpenEntry>
			{
				new() { Key = startKey, F = JsMath.Hypot(pDstAnchor.X - pSrcAnchor.X, pDstAnchor.Y - pSrcAnchor.Y), Pt = pSrcAnchor },
			};
			var foundPath = new List<SwimlanePoint>();
			while (openList.Count > 0)
			{
				JsSort.Sort(openList, (a, b) => a.F - b.F);
				var current = openList[0];
				openList.RemoveAt(0);
				openSet.Remove(current.Key);
				if (current.Key == endKey)
				{
					var currKey = endKey;
					foundPath = [pDstAnchor];
					while (cameFrom.TryGetValue(currKey, out var prev))
					{
						foundPath.Insert(0, prev);
						currKey = Key(prev.X, prev.Y);
					}

					break;
				}

				var cx = current.Pt.X;
				var cy = current.Pt.Y;
				JsSort.Sort(vPipes, (a, b) => a.Coord - b.Coord);
				var vIdx = vPipes.FindIndex(p => Math.Abs(p.Coord - cx) < 1);
				JsSort.Sort(hPipes, (a, b) => a.Coord - b.Coord);
				var hIdx = hPipes.FindIndex(p => Math.Abs(p.Coord - cy) < 1);
				var neighbors = new List<SwimlanePoint>();
				if (vIdx > 0)
				{
					neighbors.Add(new(vPipes[vIdx - 1].Coord, cy));
				}

				if (vIdx >= 0 && vIdx < vPipes.Count - 1)
				{
					neighbors.Add(new(vPipes[vIdx + 1].Coord, cy));
				}

				if (hIdx > 0)
				{
					neighbors.Add(new(cx, hPipes[hIdx - 1].Coord));
				}

				if (hIdx >= 0 && hIdx < hPipes.Count - 1)
				{
					neighbors.Add(new(cx, hPipes[hIdx + 1].Coord));
				}

				foreach (var neighbor in neighbors)
				{
					var minX = Math.Min(cx, neighbor.X);
					var maxX = Math.Max(cx, neighbor.X);
					var minY = Math.Min(cy, neighbor.Y);
					var maxY = Math.Max(cy, neighbor.Y);
					var blocked = _obstacles.Exists(obs =>
					{
						if (obs.NodeId == e.Start || obs.NodeId == e.End)
						{
							return false;
						}

						return minX != maxX
							? obs.MinY < cy && obs.MaxY > cy && obs.MaxX > minX && obs.MinX < maxX
							: obs.MinX < cx && obs.MaxX > cx && obs.MaxY > minY && obs.MinY < maxY;
					});
					if (blocked)
					{
						continue;
					}

					var nKey = Key(neighbor.X, neighbor.Y);
					var dist = Math.Abs(neighbor.X - cx) + Math.Abs(neighbor.Y - cy);
					var penalty = CrossingPenaltyOf(i, current.Pt, neighbor);
					double dirPenalty = 0;
					var destDx = pDstAnchor.X - pSrcAnchor.X;
					var destDy = pDstAnchor.Y - pSrcAnchor.Y;
					var moveDx = neighbor.X - cx;
					var moveDy = neighbor.Y - cy;
					if ((destDy > 10 && moveDy < -5) || (destDy < -10 && moveDy > 5))
					{
						dirPenalty = Math.Abs(moveDy) * 100;
					}

					if ((destDx > 10 && moveDx < -5) || (destDx < -10 && moveDx > 5))
					{
						dirPenalty += Math.Abs(moveDx) * 50;
					}

					double bendPenalty = 0;
					var currentDir = arrivalDir.TryGetValue(current.Key, out var dir) ? dir : 'n';
					var moveDir = Math.Abs(moveDx) > Eps ? 'h' : 'v';
					if (currentDir != 'n' && currentDir != moveDir)
					{
						bendPenalty = 50;
					}

					var stepCost = dist + penalty + dirPenalty + bendPenalty;
					var tentativeG = (gScore.TryGetValue(current.Key, out var g) ? g : double.PositiveInfinity) + stepCost;
					var h = Math.Abs(pDstAnchor.X - neighbor.X) + Math.Abs(pDstAnchor.Y - neighbor.Y);
					if (tentativeG < (gScore.TryGetValue(nKey, out var known) ? known : double.PositiveInfinity))
					{
						cameFrom[nKey] = current.Pt;
						gScore[nKey] = tentativeG;
						arrivalDir[nKey] = moveDir;
						if (!openSet.Contains(nKey))
						{
							openList.Add(new OpenEntry { Key = nKey, F = tentativeG + h, Pt = neighbor });
							openSet.Add(nKey);
						}
						else
						{
							var idx = openList.FindIndex(x => x.Key == nKey);
							if (idx != -1)
							{
								openList[idx].F = tentativeG + h;
							}
						}
					}
				}
			}

			return foundPath;
		}

		/// <summary>A path of more than four points rebuilt as a U around the farthest detour, or null when that is blocked.</summary>
		private List<SwimlanePoint>? SimplifyDetour(List<SwimlanePoint> foundPath, Func<SwimlanePoint, SwimlanePoint, bool> checkSegmentBlocked)
		{
			var start = foundPath[0];
			var end = foundPath[^1];
			var minX = Math.Min(start.X, end.X);
			var maxX = Math.Max(start.X, end.X);
			var minY = Math.Min(start.Y, end.Y);
			var maxY = Math.Max(start.Y, end.Y);
			foreach (var pt in foundPath)
			{
				minX = Math.Min(minX, pt.X);
				maxX = Math.Max(maxX, pt.X);
				minY = Math.Min(minY, pt.Y);
				maxY = Math.Max(maxY, pt.Y);
			}

			var wentRight = maxX > Math.Max(start.X, end.X);
			var wentLeft = minX < Math.Min(start.X, end.X);
			if (_isLR)
			{
				var margin = VerticalPipeMargin;
				if (wentRight)
				{
					var pathX = Math.Max(start.X, end.X);
					var pathMinY = Math.Min(start.Y, end.Y);
					var pathMaxY = Math.Max(start.Y, end.Y);
					var detourObstacles = new List<Obstacle>();
					foreach (var obs in _obstacles)
					{
						if (obs.MinX < pathX && obs.MaxX > pathX && obs.MinY < pathMaxY && obs.MaxY > pathMinY)
						{
							detourObstacles.Add(obs);
						}
					}

					if (detourObstacles.Count > 0)
					{
						var visualMaxX = Math.Max(start.X, end.X);
						foreach (var obs in detourObstacles)
						{
							var obsCenterX = (obs.MinX + obs.MaxX) / 2;
							if (double.IsNaN(obs.VisualXHalfExtent))
							{
								continue;
							}

							visualMaxX = Math.Max(visualMaxX, obsCenterX + obs.VisualXHalfExtent + margin);
						}

						if (!double.IsNaN(visualMaxX))
						{
							maxX = visualMaxX;
						}
					}
				}

				if (wentLeft)
				{
					var detourObstacles = new List<Obstacle>();
					foreach (var obs in _obstacles)
					{
						if (obs.MinX < Math.Min(start.X, end.X) + margin && obs.MinY < Math.Max(start.Y, end.Y) && obs.MaxY > Math.Min(start.Y, end.Y))
						{
							detourObstacles.Add(obs);
						}
					}

					if (detourObstacles.Count > 0)
					{
						var visualMinX = Math.Min(start.X, end.X);
						foreach (var obs in detourObstacles)
						{
							var obsCenterX = (obs.MinX + obs.MaxX) / 2;
							visualMinX = Math.Min(visualMinX, obsCenterX - obs.VisualXHalfExtent - margin);
						}

						minX = visualMinX;
					}
				}
			}

			double FindBestReturnY(double detourX)
			{
				var goingDown = end.Y > start.Y;
				var relevantObs = new List<Obstacle>();
				foreach (var obs in _obstacles)
				{
					if (Math.Min(start.X, end.X) < obs.MaxX && Math.Max(start.X, end.X) > obs.MinX
						&& Math.Min(start.Y, end.Y) < obs.MaxY && Math.Max(start.Y, end.Y) > obs.MinY)
					{
						relevantObs.Add(obs);
					}
				}

				var filteredObs = relevantObs;
				if (_isLR && relevantObs.Count > 0)
				{
					var obsAtDetourX = new List<Obstacle>();
					foreach (var obs in relevantObs)
					{
						if (obs.MinX < detourX && obs.MaxX > detourX)
						{
							obsAtDetourX.Add(obs);
						}
					}

					if (obsAtDetourX.Count > 0)
					{
						filteredObs = obsAtDetourX;
					}
				}

				if (filteredObs.Count == 0)
				{
					return end.Y;
				}

				if (goingDown)
				{
					var lowestObsBottom = double.NegativeInfinity;
					foreach (var obs in filteredObs)
					{
						lowestObsBottom = Math.Max(lowestObsBottom, obs.MaxY);
					}

					var bestY = lowestObsBottom + HorizontalPipeMargin;
					if (bestY < end.Y - Eps)
					{
						return bestY;
					}
				}
				else
				{
					var highestObsTop = double.PositiveInfinity;
					foreach (var obs in filteredObs)
					{
						highestObsTop = Math.Min(highestObsTop, obs.MinY);
					}

					var bestY = highestObsTop - HorizontalPipeMargin;
					if (bestY > end.Y + Eps)
					{
						return bestY;
					}
				}

				return end.Y;
			}

			List<SwimlanePoint>? TrySimplifyWithDetourX(double detourX)
			{
				var bestY = FindBestReturnY(detourX);
				var corner1 = new SwimlanePoint(detourX, start.Y);
				var corner2 = new SwimlanePoint(detourX, bestY);
				var corner3 = new SwimlanePoint(end.X, bestY);
				var seg1Blocked = checkSegmentBlocked(start, corner1);
				var seg2Blocked = checkSegmentBlocked(corner1, corner2);
				var seg3Blocked = checkSegmentBlocked(corner2, corner3);
				var seg4Blocked = bestY != end.Y && checkSegmentBlocked(corner3, end);
				if (!seg1Blocked && !seg2Blocked && !seg3Blocked && !seg4Blocked)
				{
					return Math.Abs(bestY - end.Y) < Eps ? [start, corner1, corner2, end] : [start, corner1, corner2, corner3, end];
				}

				return null;
			}

			return wentRight && !wentLeft
				? TrySimplifyWithDetourX(maxX)
				: wentLeft && !wentRight
					? TrySimplifyWithDetourX(minX)
					: null;
		}

		private static bool SegmentsOverlap(double from1, double to1, double from2, double to2) => from1 < to2 && from2 < to1;

		private static bool TrySwapSegmentsAcrossTracks(RoutedSegment s1, RoutedSegment s2, Track t1, Track t2)
		{
			var canS1GoT2 = !t2.Segments.Exists(r => (r.EdgeIndex != s2.EdgeIndex || r.SegmentIndex != s2.SegmentIndex) && SegmentsOverlap(r.From, r.To, s1.From, s1.To));
			var canS2GoT1 = !t1.Segments.Exists(r => (r.EdgeIndex != s1.EdgeIndex || r.SegmentIndex != s1.SegmentIndex) && SegmentsOverlap(r.From, r.To, s2.From, s2.To));
			if (canS1GoT2 && canS2GoT1)
			{
				s1.TrackIndex = t2.Index;
				s2.TrackIndex = t1.Index;
				t1.Segments = Without(t1.Segments, s1.EdgeIndex, s1.SegmentIndex);
				t1.Segments.Add(new SegmentRef(s2.EdgeIndex, s2.SegmentIndex, s2.From, s2.To));
				t2.Segments = Without(t2.Segments, s2.EdgeIndex, s2.SegmentIndex);
				t2.Segments.Add(new SegmentRef(s1.EdgeIndex, s1.SegmentIndex, s1.From, s1.To));
				return true;
			}

			return false;
		}

		private static List<SegmentRef> Without(List<SegmentRef> segments, int edgeIndex, int segmentIndex)
		{
			var kept = new List<SegmentRef>(segments.Count);
			foreach (var r in segments)
			{
				if (r.EdgeIndex != edgeIndex || r.SegmentIndex != segmentIndex)
				{
					kept.Add(r);
				}
			}

			return kept;
		}

		private static int CreateNewTrack(Pipe pipe)
		{
			var idx = pipe.Tracks.Count;
			pipe.Tracks.Add(new Track { Index = idx, Coord = pipe.Coord });
			return idx;
		}

		private static void MoveSegmentToTrack(RoutedSegment seg, int trackIdx)
		{
			var oldTrack = seg.Pipe.Tracks[seg.TrackIndex];
			oldTrack.Segments = Without(oldTrack.Segments, seg.EdgeIndex, seg.SegmentIndex);
			seg.TrackIndex = trackIdx;
			seg.Pipe.Tracks[trackIdx].Segments.Add(new SegmentRef(seg.EdgeIndex, seg.SegmentIndex, seg.From, seg.To));
		}

		private void MoveSegmentChainToTrack(RoutedSegment seg, int trackIdx)
		{
			foreach (var idx in _edgeSegmentIndices[seg.EdgeIndex]!)
			{
				var s = _allRoutedSegments[idx];
				if (ReferenceEquals(s.Pipe, seg.Pipe))
				{
					MoveSegmentToTrack(s, trackIdx);
				}
			}
		}

		private List<RoutedSegment> GetAdjacentSegmentsAlongEdge(RoutedSegment seg)
		{
			var indices = _edgeSegmentIndices[seg.EdgeIndex]!;
			var idxInList = indices.IndexOf(_allRoutedSegments.IndexOf(seg));
			var adj = new List<RoutedSegment>();
			if (idxInList > 0)
			{
				adj.Add(_allRoutedSegments[indices[idxInList - 1]]);
			}

			if (idxInList < indices.Count - 1)
			{
				adj.Add(_allRoutedSegments[indices[idxInList + 1]]);
			}

			return adj;
		}

		private static bool HaveAnyCrossing(RoutedSegment segA, RoutedSegment segB)
		{
			if (segA.Orientation == segB.Orientation)
			{
				return false;
			}

			var h = segA.Orientation == Orientation.Horizontal ? segA : segB;
			var v = segA.Orientation == Orientation.Horizontal ? segB : segA;
			return v.Pipe.Coord > h.From && v.Pipe.Coord < h.To && h.Pipe.Coord > v.From && h.Pipe.Coord < v.To;
		}

		private static int FindAvailableTrack(Pipe pipe, RoutedSegment seg)
		{
			foreach (var track in pipe.Tracks)
			{
				var overlap = track.Segments.Exists(r => (r.EdgeIndex != seg.EdgeIndex || r.SegmentIndex != seg.SegmentIndex) && SegmentsOverlap(r.From, r.To, seg.From, seg.To));
				if (!overlap)
				{
					return track.Index;
				}
			}

			return -1;
		}

		private bool SegmentsConflict(RoutedSegment s1, RoutedSegment s2)
		{
			if (s1.TrackIndex == s2.TrackIndex)
			{
				return SegmentsOverlap(s1.From, s1.To, s2.From, s2.To);
			}

			var adj1 = GetAdjacentSegmentsAlongEdge(s1);
			var adj2 = GetAdjacentSegmentsAlongEdge(s2);
			return adj1.Exists(a1 => adj2.Exists(a2 => HaveAnyCrossing(a1, a2)));
		}

		private static void ResolveTrackConflict(RoutedSegment s1, RoutedSegment s2, Action<RoutedSegment, int> move)
		{
			if (TrySwapSegmentsAcrossTracks(s1, s2, s1.Pipe.Tracks[s1.TrackIndex], s2.Pipe.Tracks[s2.TrackIndex]))
			{
				return;
			}

			var avail = FindAvailableTrack(s1.Pipe, s2);
			move(s2, avail != -1 ? avail : CreateNewTrack(s1.Pipe));
		}

		private int ResolveHandleConflicts(List<RoutedSegment> handles)
		{
			var crossings = 0;
			for (var i = 0; i < handles.Count; i++)
			{
				for (var j = i + 1; j < handles.Count; j++)
				{
					var h1 = handles[i];
					var h2 = handles[j];
					if (!ReferenceEquals(h1.Pipe, h2.Pipe))
					{
						continue;
					}

					if (SegmentsConflict(h1, h2))
					{
						crossings++;
						ResolveTrackConflict(h1, h2, MoveSegmentChainToTrack);
					}
				}
			}

			return crossings;
		}

		private DestInfo GetDestInfo(int edgeIdx)
		{
			if (_destInfoCache.TryGetValue(edgeIdx, out var cached))
			{
				return cached;
			}

			var indices = _edgeSegmentIndices[edgeIdx]!;
			if (indices.Count == 0)
			{
				var empty = new DestInfo(0, 0, 0, 0);
				_destInfoCache[edgeIdx] = empty;
				return empty;
			}

			var baseCoord = _allRoutedSegments[indices[0]].Pipe.Coord;
			var dest = baseCoord;
			for (var idx = 1; idx < indices.Count; idx++)
			{
				var seg = _allRoutedSegments[indices[idx]];
				if (seg.Orientation == Orientation.Horizontal)
				{
					dest = Math.Abs(seg.From - baseCoord) > Math.Abs(seg.To - baseCoord) ? seg.From : seg.To;
					break;
				}
			}

			var info = new DestInfo(dest, Math.Abs(dest - baseCoord), baseCoord, dest - baseCoord);
			_destInfoCache[edgeIdx] = info;
			return info;
		}

		private double GetEdgeDistance(int edgeIdx)
		{
			var edge = _edges[edgeIdx];
			if (string.IsNullOrEmpty(edge.Start) || string.IsNullOrEmpty(edge.End)
				|| !_nodeById.TryGetValue(edge.Start, out var srcNode) || !_nodeById.TryGetValue(edge.End, out var dstNode))
			{
				return 0;
			}

			return Math.Abs((dstNode.X ?? 0) - (srcNode.X ?? 0)) + Math.Abs((dstNode.Y ?? 0) - (srcNode.Y ?? 0));
		}

		private int FixSourceHandleCrossings()
		{
			var crossings = 0;
			var groups = new List<List<int>>();
			var bySource = new Dictionary<string, List<int>>(StringComparer.Ordinal);
			for (var i = 0; i < _edges.Count; i++)
			{
				var e = _edges[i];
				if (_edgeSegmentIndices[i]!.Count == 0 || string.IsNullOrEmpty(e.Start))
				{
					continue;
				}

				if (!bySource.TryGetValue(e.Start, out var group))
				{
					bySource[e.Start] = group = [];
					groups.Add(group);
				}

				group.Add(i);
			}

			foreach (var grp in groups)
			{
				JsSort.Sort(grp, (a, b) =>
				{
					var infoA = GetDestInfo(a);
					var infoB = GetDestInfo(b);
					if (Math.Abs(infoA.Deviation - infoB.Deviation) > 1)
					{
						return infoA.Deviation - infoB.Deviation;
					}

					if (Math.Abs(infoA.Dest - infoB.Dest) > 1)
					{
						return infoA.Dest - infoB.Dest;
					}

					var distA = GetEdgeDistance(a);
					var distB = GetEdgeDistance(b);
					if (Math.Abs(distA - distB) > 1)
					{
						return distB - distA;
					}

					var lenA = _edgeSegmentIndices[a]!.Count;
					var lenB = _edgeSegmentIndices[b]!.Count;
					if (lenA != lenB)
					{
						return lenA - lenB;
					}

					if (lenA == 1)
					{
						var segA = _allRoutedSegments[_edgeSegmentIndices[a]![0]];
						var segB = _allRoutedSegments[_edgeSegmentIndices[b]![0]];
						var spanA = Math.Abs(segA.To - segA.From);
						var spanB = Math.Abs(segB.To - segB.From);
						if (Math.Abs(spanA - spanB) > 1)
						{
							return spanA - spanB;
						}
					}

					return 0;
				});
				var handles = new List<RoutedSegment>(grp.Count);
				foreach (var ei in grp)
				{
					handles.Add(_allRoutedSegments[_edgeSegmentIndices[ei]![0]]);
				}

				crossings += ResolveHandleConflicts(handles);
			}

			return crossings;
		}

		private int FixTargetHandleCrossings()
		{
			var crossings = 0;
			var groups = new List<List<int>>();
			var byTarget = new Dictionary<string, List<int>>(StringComparer.Ordinal);
			for (var i = 0; i < _edges.Count; i++)
			{
				var e = _edges[i];
				if (_edgeSegmentIndices[i]!.Count == 0 || string.IsNullOrEmpty(e.End))
				{
					continue;
				}

				if (!byTarget.TryGetValue(e.End, out var group))
				{
					byTarget[e.End] = group = [];
					groups.Add(group);
				}

				group.Add(i);
			}

			double GetDist(int edgeIdx)
			{
				var indices = _edgeSegmentIndices[edgeIdx]!;
				if (indices.Count < 2)
				{
					return 0;
				}

				var prev = _allRoutedSegments[indices[^2]];
				return Math.Abs(prev.To - prev.From);
			}

			foreach (var grp in groups)
			{
				JsSort.Sort(grp, (a, b) =>
				{
					var scoreA = GetDist(a);
					var scoreB = GetDist(b);
					if (Math.Abs(scoreA - scoreB) > 0.1)
					{
						return scoreA - scoreB;
					}

					return a - b;
				});
				var handles = new List<RoutedSegment>(grp.Count);
				foreach (var ei in grp)
				{
					handles.Add(_allRoutedSegments[_edgeSegmentIndices[ei]![^1]]);
				}

				crossings += ResolveHandleConflicts(handles);
			}

			return crossings;
		}

		private int FixPipeCrossings()
		{
			var crossings = 0;
			foreach (var pipe in _pipes)
			{
				var pipeSegments = new List<RoutedSegment>();
				foreach (var t in pipe.Tracks)
				{
					foreach (var r in t.Segments)
					{
						var indices = _edgeSegmentIndices[r.EdgeIndex]!;
						var found = indices.FindIndex(ix => _allRoutedSegments[ix].SegmentIndex == r.SegmentIndex);
						if (found >= 0)
						{
							pipeSegments.Add(_allRoutedSegments[indices[found]]);
						}
					}
				}

				JsSort.Sort(pipeSegments, (a, b) => a.EdgeIndex != b.EdgeIndex ? a.EdgeIndex - b.EdgeIndex : a.SegmentIndex - b.SegmentIndex);
				for (var i = 0; i < pipeSegments.Count; i++)
				{
					for (var j = i + 1; j < pipeSegments.Count; j++)
					{
						var s1 = pipeSegments[i];
						var s2 = pipeSegments[j];
						if (SegmentsConflict(s1, s2))
						{
							crossings++;
							ResolveTrackConflict(s1, s2, MoveSegmentToTrack);
						}
					}
				}
			}

			return crossings;
		}

		private readonly struct SegmentInfo(int edgeIndex, int segmentIndex, int trackIndex, double from, double to)
		{
			public int EdgeIndex { get; } = edgeIndex;

			public int SegmentIndex { get; } = segmentIndex;

			public int TrackIndex { get; } = trackIndex;

			public double From { get; } = from;

			public double To { get; } = to;
		}

		/// <summary>Phase 3: the tracks of each cluster of overlapping segments spread about their pipe, and each edge's points rebuilt.</summary>
		private void RebuildGeometry()
		{
			var segmentCoords = new Dictionary<(int, int), double>();
			foreach (var pipe in _pipes)
			{
				var segments = new List<SegmentInfo>();
				foreach (var t in pipe.Tracks)
				{
					foreach (var s in t.Segments)
					{
						segments.Add(new SegmentInfo(s.EdgeIndex, s.SegmentIndex, t.Index, s.From, s.To));
					}
				}

				JsSort.Sort(segments, (a, b) => a.From - b.From);
				var clusters = new List<List<SegmentInfo>>();
				if (segments.Count > 0)
				{
					var currentCluster = new List<SegmentInfo> { segments[0] };
					var clusterEnd = segments[0].To;
					for (var k = 1; k < segments.Count; k++)
					{
						var s = segments[k];
						if (s.From < clusterEnd)
						{
							currentCluster.Add(s);
							clusterEnd = Math.Max(clusterEnd, s.To);
						}
						else
						{
							clusters.Add(currentCluster);
							currentCluster = [s];
							clusterEnd = s.To;
						}
					}

					clusters.Add(currentCluster);
				}

				foreach (var cluster in clusters)
				{
					var usedTracks = new List<int>();
					foreach (var s in cluster)
					{
						if (!usedTracks.Contains(s.TrackIndex))
						{
							usedTracks.Add(s.TrackIndex);
						}
					}

					var trackScores = new Dictionary<int, double>();
					foreach (var s in cluster)
					{
						trackScores[s.TrackIndex] = trackScores.GetValueOrDefault(s.TrackIndex) + GetDestInfo(s.EdgeIndex).Delta;
					}

					double Score(int t) => trackScores.GetValueOrDefault(t);
					var leftTracks = new List<int>();
					var rightTracks = new List<int>();
					var neutralTracks = new List<int>();
					foreach (var t in usedTracks)
					{
						var score = Score(t);
						if (score < -1)
						{
							leftTracks.Add(t);
						}
						else if (score > 1)
						{
							rightTracks.Add(t);
						}
						else if (Math.Abs(score) <= 1)
						{
							neutralTracks.Add(t);
						}
					}

					JsSort.Sort(leftTracks, (a, b) => Score(b) - Score(a));
					JsSort.Sort(rightTracks, (a, b) => Score(a) - Score(b));

					void AssignCoord(int trackIndex, double coord)
					{
						foreach (var s in cluster)
						{
							if (s.TrackIndex != trackIndex)
							{
								continue;
							}

							segmentCoords[(s.EdgeIndex, s.SegmentIndex)] = _straightIntraLaneEdges.Contains(s.EdgeIndex) ? pipe.Coord : coord;
						}
					}

					var leftCount = 0;
					foreach (var trackIndex in leftTracks)
					{
						leftCount++;
						AssignCoord(trackIndex, pipe.Coord - (leftCount * TrackSpacing));
					}

					if (neutralTracks.Count == 0 && usedTracks.Count > 0)
					{
						var byCentre = new List<int>(usedTracks);
						JsSort.Sort(byCentre, (a, b) => Math.Abs(Score(a)) - Math.Abs(Score(b)));
						var bestTrack = byCentre[0];
						leftTracks.Remove(bestTrack);
						rightTracks.Remove(bestTrack);
						neutralTracks.Add(bestTrack);
					}

					var neutralAssigned = 0;
					foreach (var trackIndex in neutralTracks)
					{
						if (neutralAssigned == 0)
						{
							AssignCoord(trackIndex, pipe.Coord);
						}
						else
						{
							var dir = neutralAssigned % 2 == 1 ? 1 : -1;
							var magnitude = Math.Ceiling(neutralAssigned / 2.0);
							AssignCoord(trackIndex, pipe.Coord + (dir * magnitude * TrackSpacing * 0.5));
						}

						neutralAssigned++;
					}

					var rightCount = 0;
					foreach (var trackIndex in rightTracks)
					{
						rightCount++;
						AssignCoord(trackIndex, pipe.Coord + (rightCount * TrackSpacing));
					}
				}
			}

			for (var i = 0; i < _edges.Count; i++)
			{
				var e = _edges[i];
				var indices = _edgeSegmentIndices[i] ?? [];
				if (indices.Count == 0)
				{
					continue;
				}

				var src = _nodeById[e.Start!];
				var dst = _nodeById[e.End!];
				var (pSrcPort, pDstPort, _, _) = PortsForEdge(i, src, dst);
				var lines = new List<RoutedLine>(indices.Count);
				foreach (var idx in indices)
				{
					var s = _allRoutedSegments[idx];
					var coord = segmentCoords.TryGetValue((s.EdgeIndex, s.SegmentIndex), out var c) ? c : s.Pipe.Coord;
					lines.Add(new RoutedLine(s.Orientation, coord, s.From, s.To));
				}

				var newPoints = new List<SwimlanePoint> { pSrcPort };
				for (var k = 0; k < lines.Count; k++)
				{
					var line = lines[k];
					var prevPt = newPoints[^1];
					var prevAlong = line.Orient == Orientation.Vertical ? prevPt.Y : prevPt.X;
					var prevTrackCoord = line.Orient == Orientation.Vertical ? prevPt.X : prevPt.Y;
					var hasNextLine = k < lines.Count - 1;
					if (Math.Abs(prevTrackCoord - line.Coord) > Eps)
					{
						newPoints.Add(PointOnLine(line, prevAlong));
					}

					if (hasNextLine && lines[k + 1].Orient == line.Orient)
					{
						var nextLine = lines[k + 1];
						if (Math.Abs(line.Coord - nextLine.Coord) > Eps)
						{
							var junction = line.Orient == Orientation.Vertical ? (prevAlong + nextLine.From) / 2 : SharedLineEndpointCoord(line, nextLine);
							newPoints.Add(PointOnLine(line, junction));
							newPoints.Add(PointOnLine(nextLine, junction));
						}
						else if (k == 0 || k == lines.Count - 2)
						{
							newPoints.Add(PointOnLine(line, SharedLineEndpointCoord(line, nextLine)));
						}
					}
					else if (hasNextLine)
					{
						newPoints.Add(PointOnLine(line, lines[k + 1].Coord));
					}
					else
					{
						var endAlong = Math.Abs(line.From - prevAlong) < Math.Abs(line.To - prevAlong) ? line.To : line.From;
						newPoints.Add(PointOnLine(line, endAlong));
					}
				}

				var last = newPoints[^1];
				if (Math.Abs(last.X - pDstPort.X) > Eps || Math.Abs(last.Y - pDstPort.Y) > Eps)
				{
					newPoints.Add(pDstPort);
				}

				var first = newPoints[0];
				if (Math.Abs(first.X - pSrcPort.X) > Eps || Math.Abs(first.Y - pSrcPort.Y) > Eps)
				{
					newPoints.Insert(0, pSrcPort);
				}

				var filtered = new List<SwimlanePoint> { newPoints[0] };
				for (var k = 1; k < newPoints.Count; k++)
				{
					var p = newPoints[k];
					var prev = filtered[^1];
					if (Math.Abs(p.X - prev.X) > Eps || Math.Abs(p.Y - prev.Y) > Eps)
					{
						filtered.Add(p);
					}
				}

				e.Points = filtered;
			}
		}
	}

	/// <summary><c>chooseOrthogonalSide</c>: the face towards the target, favouring the top and bottom three to one.</summary>
	private static SwimlaneSide ChooseOrthogonalSide(SwimlaneNode node, SwimlanePoint target, SwimlaneSide fallback)
	{
		var dx = target.X - (node.X ?? 0);
		var dy = target.Y - (node.Y ?? 0);
		var absDx = Math.Abs(dx);
		var absDy = Math.Abs(dy);
		if (absDx < Eps && absDy < Eps)
		{
			return fallback;
		}

		const double VerticalBias = 3.0;
		if (absDy > Eps && absDy * VerticalBias >= absDx)
		{
			return dy > 0 ? SwimlaneSide.Bottom : SwimlaneSide.Top;
		}

		if (absDx > Eps)
		{
			return dx > 0 ? SwimlaneSide.Right : SwimlaneSide.Left;
		}

		return fallback;
	}

	private static (double W, double H) DrawnSize(SwimlaneNode node, double fallback) => (node.Width ?? fallback, node.Height ?? fallback);

	/// <summary><c>portForSide</c>: the centre of the face.</summary>
	private static SwimlanePoint PortForSide(SwimlaneNode node, SwimlaneSide side)
	{
		var (w, h) = DrawnSize(node, 10);
		var cx = node.X ?? 0;
		var cy = node.Y ?? 0;
		return side switch
		{
			SwimlaneSide.Top => new(cx, cy - (h / 2)),
			SwimlaneSide.Bottom => new(cx, cy + (h / 2)),
			SwimlaneSide.Left => new(cx - (w / 2), cy),
			_ => new(cx + (w / 2), cy),
		};
	}

	private static double SharedLineEndpointCoord(RoutedLine line, RoutedLine nextLine) =>
		Math.Abs(line.To - nextLine.From) < Eps || Math.Abs(line.To - nextLine.To) < Eps ? line.To : line.From;

	private static SwimlanePoint PointOnLine(RoutedLine line, double along) =>
		line.Orient == Orientation.Vertical ? new(line.Coord, along) : new(along, line.Coord);

	/// <summary>
	/// The end of a route that lies on or inside its node's box moved to the nearest side of the box. An end outside the
	/// box stays.
	/// </summary>
	private static SwimlanePoint NodeBoundaryClamp(SwimlanePoint p, SwimlaneNode node)
	{
		var cx = node.X ?? 0;
		var cy = node.Y ?? 0;
		var (w, h) = DrawnSize(node, 0);
		if (w <= 0 || h <= 0)
		{
			return p;
		}

		var left = cx - (w / 2);
		var right = cx + (w / 2);
		var top = cy - (h / 2);
		var bottom = cy + (h / 2);
		if (p.X < left || p.X > right || p.Y < top || p.Y > bottom)
		{
			return p;
		}

		var dLeft = p.X - left;
		var dRight = right - p.X;
		var dTop = p.Y - top;
		var dBottom = bottom - p.Y;
		var minD = Math.Min(Math.Min(dLeft, dRight), Math.Min(dTop, dBottom));
		if (minD == dLeft)
		{
			return new(left, p.Y);
		}

		if (minD == dRight)
		{
			return new(right, p.Y);
		}

		if (minD == dTop)
		{
			return new(p.X, top);
		}

		return new(p.X, bottom);
	}
}
