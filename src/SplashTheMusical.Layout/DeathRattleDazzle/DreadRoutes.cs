namespace SplashTheMusical.Layout.DeathRattleDazzle;

/// <summary>
/// The route stage: gives each gap between two ranks its height, each rank its place along the flow, and each edge the
/// points of its route. A gap grows to hold its tracks, and a bend in a rank of bends alone is left out where the edge
/// can run straight past.
/// </summary>
/// <remarks>
/// It follows the part of <c>layOut</c> after <c>alignPorts</c>, with <c>straighten</c>, <c>pastLabels</c>,
/// <c>roomForEnds</c>, <c>markOuterHeads</c> and <c>ease</c>, of <c>layered.ts</c> in <c>@mermaid-js/core</c> 13.0.0, MIT.
/// </remarks>
internal sealed class DreadRoutes
{
	/// <summary>Where edges are not given tracks, a gap grows to keep the edges that cross it at least this steep.</summary>
	private const double MinSlope = 0.125;

	/// <summary>The most a gap grows, in times its usual height.</summary>
	private const double MaxGap = 3;

	/// <summary>A curve turns onto a level when it runs more than this many times as far across as its gap is high.</summary>
	private const double LevelWide = 2;

	private const double Twin = 1;

	private byte[] _onLine = [];
	private double[] _want = [];
	private double[] _from = [];
	private double[] _to = [];
	private int[] _row = [];
	private int[] _spare = [];
	private double[] _keys = [];
	private double[] _posKeys = [];
	private byte[] _labelled = [];
	private int[] _pieceStart = [];
	private int[] _trackCount = [];
	private double[] _run = [];
	private double[] _bandTop = [];
	private double[] _bandBottom = [];
	private double[] _gapUnder = [];
	private byte[] _between = [];
	private int[] _below = [];
	private byte[] _marked = [];
	private double[] _room = [];
	private double[] _tall = [];
	private byte[] _arrives = [];
	private byte[] _leaves = [];
	private double[] _endBelow = [];
	private double[] _endAbove = [];
	private int _pointCount;

	/// <summary>
	/// How far along the flow the handles of a plain S reach, as a share of the way it travels along it. Half gives an
	/// even S. One that runs more than eight times as far across as along turns sooner.
	/// </summary>
	public static double Ease(double across, double along)
	{
		var wide = Math.Abs(across);
		return Math.Max(0.25, Math.Min(0.5, 4 * Math.Abs(along) / (wide != 0 ? wide : 1)));
	}

	public void Run(DreadLevel level, DreadOptions options, DreadScratch scratch, double[] xs)
	{
		var g = scratch.Graph;
		var lines = scratch.Lines;
		var tracks = scratch.Tracks;
		var metrics = options.Metrics;
		var n = g.N;
		var real = g.Real;
		var m = level.EdgeCount;
		var maxRank = g.MaxRank;
		var step = g.Step;
		var layerStart = g.LayerStart;
		var order = g.Order;
		var rank = g.Rank;
		var hasEmpty = lines.HasEmpty;
		var empty = lines.Empty;
		_onLine = DreadScratch.Bytes(_onLine, n);
		Array.Clear(_onLine, 0, n);
		if (hasEmpty && !options.Tracks)
		{
			Straighten(g, lines, xs, options.Apart ? 0 : options.EdgeSep);
		}

		if (!options.Tracks)
		{
			PastLabels(g, xs, options.EdgeSep);
		}

		// With tracks, every piece that does not run straight gets a track to run across on at right angles.
		// Otherwise, where edges spread along their nodes, a piece gets one only if it needs a level to turn onto.
		_pieceStart = DreadScratch.Ints(_pieceStart, m + 1);
		_trackCount = DreadScratch.Ints(_trackCount, maxRank + 1);
		Array.Clear(_trackCount, 0, maxRank + 1);
		Array.Clear(_pieceStart, 0, m + 1);
		var pieces = options.Tracks || (g.HasEnds && !options.Straight);
		tracks.Clear();
		if (pieces)
		{
			for (var ei = 0; ei < m; ei++)
			{
				_pieceStart[ei] = tracks.Count;
				if (g.Direct[ei] == 1)
				{
					continue;
				}

				var d0 = g.FirstBend[ei];
				var end = d0 < 0 ? d0 : d0 + g.Span[ei] - 1;

				// An edge that keeps a bend to stay clear of its twin is drawn through the bend, as it is. So is one
				// that has a bend left out in a rank of labels.
				var twin = false;
				for (var d = d0; d < end; d++)
				{
					var bare = hasEmpty && empty[rank[d]] == 1;
					if (!options.Tracks && bare != (_onLine[d] == 1))
					{
						twin = true;
					}
				}

				if (twin)
				{
					continue;
				}

				var first = g.FirstSegment[ei];
				var last = g.LastSegment[ei];
				var x = xs[g.From[first]] + g.FromOffset[first];
				var r = rank[g.From[first]];
				var shared = g.FromShared[first] == 1 ? DreadTracks.SharedFrom : (byte)0;
				for (var d = d0; d < end; d++)
				{
					if (hasEmpty && empty[rank[d]] == 1)
					{
						continue;
					}

					tracks.Add(x, xs[d], r, d, level.EdgePort[ei], shared);
					shared = 0;
					x = xs[d];
					r = rank[d];
				}

				shared |= g.ToShared[last] == 1 ? DreadTracks.SharedTo : (byte)0;
				tracks.Add(x, xs[g.To[last]] + g.ToOffset[last], r, -1, level.EdgePort[ei], shared);
			}

			_pieceStart[m] = tracks.Count;
		}

		// Ranks that hold only border ports or the bends that pass them need little room of their own.
		var startRanks = PortOnly(g, 0, DreadKind.StartPort) ? step : 0;
		var endRanks = PortOnly(g, maxRank, DreadKind.EndPort) ? step : 0;
		_run = DreadScratch.Doubles(_run, maxRank + 1);
		_bandTop = DreadScratch.Doubles(_bandTop, maxRank + 1);
		_bandBottom = DreadScratch.Doubles(_bandBottom, maxRank + 1);
		_gapUnder = DreadScratch.Doubles(_gapUnder, maxRank + 1);
		_between = DreadScratch.Bytes(_between, maxRank + 1);
		_below = DreadScratch.Ints(_below, maxRank + 1);
		_marked = DreadScratch.Bytes(_marked, maxRank + 1);
		_room = DreadScratch.Doubles(_room, maxRank + 1);
		_tall = DreadScratch.Doubles(_tall, maxRank + 1);
		_arrives = DreadScratch.Bytes(_arrives, maxRank + 1);
		_leaves = DreadScratch.Bytes(_leaves, maxRank + 1);
		Array.Clear(_run, 0, maxRank + 1);
		Array.Clear(_gapUnder, 0, maxRank + 1);
		Array.Clear(_below, 0, maxRank + 1);
		Array.Clear(_marked, 0, maxRank + 1);
		Array.Clear(_room, 0, maxRank + 1);
		Array.Clear(_tall, 0, maxRank + 1);
		Array.Clear(_arrives, 0, maxRank + 1);
		Array.Clear(_leaves, 0, maxRank + 1);

		// The longest way across that any edge travels in the gap below each rank.
		for (var e = 0; e < g.Segments; e++)
		{
			var across = Math.Abs(xs[g.From[e]] + g.FromOffset[e] - xs[g.To[e]] - g.ToOffset[e]);
			if (across > _run[rank[g.From[e]]])
			{
				_run[rank[g.From[e]]] = across;
			}
		}

		// The room under each rank. Edges that are not cut into pieces need more where they run far across.
		for (var r = 0; r < maxRank; r++)
		{
			var usual = (r < startRanks || r >= maxRank - endRanks ? options.PortSep : options.RankSep) / step;
			_gapUnder[r] = pieces ? usual : Math.Max(usual, Math.Min(MaxGap * options.RankSep / step, _run[r] * MinSlope));
		}

		// A rank between two ranks of nodes, which holds labels and bends only.
		for (var r = 0; r <= maxRank; r++)
		{
			_between[r] = 1;
		}

		for (var i = 0; i < real; i++)
		{
			_between[rank[i]] = 0;
		}

		for (var r = 1; r < maxRank; r++)
		{
			if (_between[r] == 0 || (g.Heads[r] != 1 && g.Heads[r] != 2))
			{
				continue;
			}

			var shift = Math.Min(options.HeadRoom / 2, _gapUnder[g.Heads[r] == 1 ? r - 1 : r] / 2);
			_gapUnder[r - 1] += g.Heads[r] == 1 ? -shift : shift;
			_gapUnder[r] += g.Heads[r] == 1 ? shift : -shift;
		}

		// The rank that the pieces leaving each rank arrive at, past any that hold only bends, and the room between the
		// two, which grows to hold the gap's tracks or levels.
		var margin = options.Tracks ? metrics.TrackMargin : metrics.LevelMargin;
		var leastPitch = options.Tracks ? metrics.TrackPitch : metrics.LevelPitch;
		var mostPitch = options.Tracks ? metrics.TrackSpread : metrics.LevelPitch;

		// Only an outer track next to an arrowhead needs more room, on that side of the gap.
		var marks = options.Tracks && options.HeadRoom != 0;
		var headRoom = options.HeadRoom;
		if (pieces)
		{
			for (var r = 0; r < maxRank; r++)
			{
				if (hasEmpty && empty[r] == 1)
				{
					continue;
				}

				var next = r + 1;
				_room[r] = _gapUnder[r];
				while (next < maxRank && hasEmpty && empty[next] == 1)
				{
					_room[r] += _gapUnder[next++];
				}

				_below[r] = next;
			}

			tracks.MarkWide(_room, LevelWide);
			tracks.Assign(_trackCount, !options.Tracks, _room, _tall, metrics, maxRank);
			if (marks)
			{
				MarkOuterHeads(level, tracks);
			}

			for (var r = 0; r < maxRank; r++)
			{
				if (_trackCount[r] > 0)
				{
					var ends = marks ? _marked[r] : 0;
					var extra = ((ends & 1) + (ends >> 1)) * headRoom;
					_gapUnder[r] += Math.Max(0, (2 * margin) + extra + ((_trackCount[r] - 1) * leastPitch) - _room[r]);
				}
				else if (_tall[r] > 0)
				{
					_gapUnder[r] += Math.Max(0, Math.Min(MaxGap * options.RankSep, _tall[r]) - _room[r]);
				}
			}
		}

		RoomForEnds(level, g, lines);
		double y = 0;
		for (var r = 0; r <= maxRank; r++)
		{
			double h = 0;
			for (var i = layerStart[r]; i < layerStart[r + 1]; i++)
			{
				if (g.H[order[i]] > h)
				{
					h = g.H[order[i]];
				}
			}

			_bandTop[r] = y;
			_bandBottom[r] = y + h;
			y += h + _gapUnder[r];
		}

		var height = y;

		// How far the rooms of the items reach each way.
		var minX = double.PositiveInfinity;
		var maxX = double.NegativeInfinity;
		for (var i = 0; i < n; i++)
		{
			if (xs[i] - g.Left[i] < minX)
			{
				minX = xs[i] - g.Left[i];
			}

			if (xs[i] + g.Right[i] > maxX)
			{
				maxX = xs[i] + g.Right[i];
			}
		}

		// Where edges spread along their nodes, a rank whose nodes only send edges on stands on one line, and a rank
		// whose nodes only receive them hangs from one. In any other rank the nodes are centred.
		for (var i = 0; i < real; i++)
		{
			if (g.Kind[i] != DreadKind.Node || !g.HasEnds)
			{
				continue;
			}

			if (g.PredStart[i + 1] > g.PredStart[i])
			{
				_arrives[rank[i]] = 1;
			}

			if (g.SuccStart[i + 1] > g.SuccStart[i])
			{
				_leaves[rank[i]] = 1;
			}
		}

		for (var i = 0; i < real; i++)
		{
			var r = level.NodeRank[i];
			level.NodeX[i] = xs[i] - minX;
			if (g.Kind[i] == DreadKind.Node && _leaves[r] == 1 && _arrives[r] == 0)
			{
				level.NodeY[i] = _bandBottom[r] - (level.NodeHeight[i] / 2);
			}
			else if (g.Kind[i] == DreadKind.Node && _arrives[r] == 1 && _leaves[r] == 0)
			{
				level.NodeY[i] = _bandTop[r] + (level.NodeHeight[i] / 2);
			}
			else
			{
				level.NodeY[i] = (_bandTop[r] + _bandBottom[r]) / 2;
			}
		}

		_pointCount = 0;
		for (var ei = 0; ei < m; ei++)
		{
			level.EdgePointStart[ei] = _pointCount;
			var turned = level.EdgeTurned[ei];
			var firstNode = turned ? level.EdgeHead[ei] : level.EdgeTail[ei];
			var lastNode = turned ? level.EdgeTail[ei] : level.EdgeHead[ei];
			Point(level, level.NodeX[firstNode] + (turned ? level.EdgeHeadOffset[ei] : level.EdgeTailOffset[ei]), level.NodeY[firstNode] + (level.NodeHeight[firstNode] / 2));
			var d0 = g.FirstBend[ei];
			if (pieces && _pieceStart[ei + 1] > _pieceStart[ei])
			{
				for (var k = _pieceStart[ei]; k < _pieceStart[ei + 1]; k++)
				{
					if (tracks.Track[k] >= 0 && (options.Tracks || tracks.Wide[k] == 1))
					{
						var across = TrackY(options, tracks, k, tracks.Track[k], marks, margin, mostPitch, headRoom);
						Point(level, tracks.From[k] - minX, across);
						Point(level, tracks.To[k] - minX, across);
					}
					else if (tracks.Track[k] > 0)
					{
						// A short piece among levels runs straight until it is past the level before its own, and turns
						// in one S from there, so that it crosses none of them.
						Point(level, tracks.From[k] - minX, TrackY(options, tracks, k, tracks.Track[k] - 1, marks, margin, mostPitch, headRoom));
					}

					var d = tracks.Lower[k];
					if (d < 0)
					{
						continue;
					}

					Point(level, xs[d] - minX, _bandTop[rank[d]] + Inset(g, options, d));
					if (_bandBottom[rank[d]] > _bandTop[rank[d]])
					{
						Point(level, xs[d] - minX, _bandBottom[rank[d]] - Inset(g, options, d));
					}
				}
			}
			else if (d0 >= 0)
			{
				for (var d = d0; d < d0 + g.Span[ei] - 1; d++)
				{
					if (_onLine[d] == 1)
					{
						continue;
					}

					var x = xs[d] - minX;
					var top = _bandTop[rank[d]];
					var bottom = _bandBottom[rank[d]];
					Point(level, x, top + Inset(g, options, d));
					if (bottom > top)
					{
						Point(level, x, bottom - Inset(g, options, d));
					}
				}
			}

			Point(level, level.NodeX[lastNode] + (turned ? level.EdgeTailOffset[ei] : level.EdgeHeadOffset[ei]), level.NodeY[lastNode] - (level.NodeHeight[lastNode] / 2));
			var points = level.Points;
			var start = level.EdgePointStart[ei];
			if (turned)
			{
				for (int i = start, j = _pointCount - 2; i < j; i += 2, j -= 2)
				{
					var tx = points[i];
					var ty = points[i + 1];
					points[i] = points[j];
					points[i + 1] = points[j + 1];
					points[j] = tx;
					points[j + 1] = ty;
				}
			}

			var label = g.LabelItem[ei];
			if (label >= 0)
			{
				level.EdgeLabelX[ei] = xs[label] - minX;
				level.EdgeLabelY[ei] = (_bandTop[rank[label]] + _bandBottom[rank[label]]) / 2;
			}
			else if (level.EdgeLabelWidth[ei] > 0)
			{
				level.EdgeLabelX[ei] = (points[start] + points[_pointCount - 2]) / 2;
				level.EdgeLabelY[ei] = (points[start + 1] + points[_pointCount - 1]) / 2;
			}
		}

		level.EdgePointStart[m] = _pointCount;
		level.Width = maxX - minX;
		level.Height = height;
	}

	private void Point(DreadLevel level, double x, double y)
	{
		if (_pointCount + 2 > level.Points.Length)
		{
			var grown = new double[Math.Max(64, level.Points.Length * 2)];
			Array.Copy(level.Points, grown, _pointCount);
			level.Points = grown;
		}

		level.Points[_pointCount++] = x;
		level.Points[_pointCount++] = y;
	}

	// The part of its rank that an edge runs straight through at a bend. A bare bend beside labels keeps to the middle
	// half, which leaves the curves either side of it more room.
	private double Inset(DreadGraph g, DreadOptions options, int d) =>
		g.Kind[d] == DreadKind.Bend && _between[g.Rank[d]] == 1 && !options.Tracks ? (_bandBottom[g.Rank[d]] - _bandTop[g.Rank[d]]) / 4 : 0;

	// Where a piece runs across its gap on a track: the tracks sit in the middle of the gap, the first at the top.
	private double TrackY(DreadOptions options, DreadTracks tracks, int piece, int onTrack, bool marks, double margin, double mostPitch, double headRoom)
	{
		var r = tracks.Rank[piece];
		var count = options.Tracks ? _trackCount[r] : tracks.Levels[piece];
		var top = _bandBottom[r];
		var bottom = _bandTop[_below[r]];
		var ends = marks ? _marked[r] : 0;
		var min = top + margin + ((ends & 1) * headRoom);
		var max = bottom - margin - ((ends >> 1) * headRoom);
		var pitch = count > 1 ? Math.Min(mostPitch, Math.Max(0, max - min) / (count - 1)) : 0;
		var trackWidth = (count - 1) * pitch;
		var first = Math.Max(min, Math.Min(max - trackWidth, (top + bottom - trackWidth) / 2));
		return ends != 0 ? first + (onTrack * pitch) : ((top + bottom) / 2) + ((onTrack - ((count - 1) / 2.0)) * pitch);
	}

	private static bool PortOnly(DreadGraph g, int r, int kind)
	{
		var found = false;
		for (var i = g.LayerStart[r]; i < g.LayerStart[r + 1]; i++)
		{
			var k = g.Kind[g.Order[i]];
			if (k == kind)
			{
				found = true;
			}
			else if (k != DreadKind.Bend)
			{
				return false;
			}
		}

		return found;
	}

	// A gap can hold pieces of long edges. A marker counts only at the piece that touches its node, and only if its
	// track is the one nearest that node.
	private void MarkOuterHeads(DreadLevel level, DreadTracks tracks)
	{
		for (var i = 0; i < level.EdgeCount; i++)
		{
			var first = _pieceStart[i];
			var last = _pieceStart[i + 1] - 1;
			if (first > last)
			{
				continue;
			}

			var top = tracks.Rank[first];
			var bottom = tracks.Rank[last];
			var heads = level.EdgeHeads[i];
			var turned = level.EdgeTurned[i];
			if (_trackCount[top] > 1 && tracks.Track[first] == 0 && (heads & (turned ? 1 : 2)) != 0)
			{
				_marked[top] |= 1;
			}

			if (_trackCount[bottom] > 1 && tracks.Track[last] == _trackCount[bottom] - 1 && (heads & (turned ? 2 : 1)) != 0)
			{
				_marked[bottom] |= 2;
			}
		}
	}

	// Labels at the ends of an edge sit beside it next to its ends, each in the stretch of gaps between its end's rank
	// and the next rank that holds more than bends. A stretch too short for its labels grows, at the gap next to the end.
	private void RoomForEnds(DreadLevel level, DreadGraph g, DreadLines lines)
	{
		var m = level.EdgeCount;
		var any = false;
		for (var ei = 0; ei < m && !any; ei++)
		{
			any = level.EdgeTailEnd[ei] > 0 || level.EdgeHeadEnd[ei] > 0;
		}

		if (!any)
		{
			return;
		}

		_endBelow = DreadScratch.Doubles(_endBelow, g.Real);
		_endAbove = DreadScratch.Doubles(_endAbove, g.Real);
		Array.Clear(_endBelow, 0, g.Real);
		Array.Clear(_endAbove, 0, g.Real);
		for (var ei = 0; ei < m; ei++)
		{
			if (g.Direct[ei] == 1)
			{
				continue;
			}

			var turned = level.EdgeTurned[ei];
			var below = turned ? level.EdgeHeadEnd[ei] : level.EdgeTailEnd[ei];
			var above = turned ? level.EdgeTailEnd[ei] : level.EdgeHeadEnd[ei];
			if (below > 0)
			{
				_endBelow[turned ? level.EdgeHead[ei] : level.EdgeTail[ei]] += below;
			}

			if (above > 0)
			{
				_endAbove[turned ? level.EdgeTail[ei] : level.EdgeHead[ei]] += above;
			}
		}

		for (var ei = 0; ei < m; ei++)
		{
			if (g.Direct[ei] == 1 || (level.EdgeTailEnd[ei] <= 0 && level.EdgeHeadEnd[ei] <= 0))
			{
				continue;
			}

			var turned = level.EdgeTurned[ei];
			var a = turned ? level.EdgeHead[ei] : level.EdgeTail[ei];
			var b = turned ? level.EdgeTail[ei] : level.EdgeHead[ei];
			var ra = g.Rank[a];
			var rb = g.Rank[b];
			if (rb <= ra)
			{
				continue;
			}

			var upper = _endBelow[a];
			var lower = _endAbove[b];
			var next = ra + 1;
			while (next < rb && lines.HasEmpty && lines.Empty[next] == 1)
			{
				next++;
			}

			var prev = rb - 1;
			while (prev > ra && lines.HasEmpty && lines.Empty[prev] == 1)
			{
				prev--;
			}

			if (next == rb)
			{
				Grow(ra, rb, upper + lower, ra);
			}
			else
			{
				Grow(ra, next, upper, ra);
				Grow(prev, rb, lower, rb - 1);
			}
		}
	}

	private void Grow(int lo, int hi, double need, int at)
	{
		double sum = 0;
		for (var r = lo; r < hi; r++)
		{
			sum += _gapUnder[r];
		}

		var shortBy = need - sum;
		if (shortBy > 0)
		{
			_gapUnder[at] += shortBy;
		}
	}

	// Moves the bends in ranks that hold only bends onto the straight line between the nearest points of their edges
	// that are held in place, and marks the ones that can be left out of the route. Twins, the bends of edges that run
	// between the same two points, take places a little apart, around the line.
	private void Straighten(DreadGraph g, DreadLines lines, double[] xs, double sep)
	{
		var n = g.N;
		var empty = lines.Empty;
		_want = DreadScratch.Doubles(_want, n);
		_from = DreadScratch.Doubles(_from, n);
		_to = DreadScratch.Doubles(_to, n);
		_keys = DreadScratch.Doubles(_keys, n);
		_posKeys = DreadScratch.Doubles(_posKeys, n);
		for (var i = 0; i < n; i++)
		{
			_keys[i] = i;
			_posKeys[i] = g.Pos[i];
		}

		Array.Clear(_want, 0, n);
		Array.Clear(_from, 0, n);
		Array.Clear(_to, 0, n);
		for (var ei = 0; ei < g.EdgeCount; ei++)
		{
			var d0 = g.FirstBend[ei];
			if (d0 < 0)
			{
				continue;
			}

			var end = d0 + g.Span[ei] - 1;

			// A bend's rank is its place in the run, counted from the rank after the edge's first node.
			var first = g.Rank[d0];
			for (var d = d0; d < end; d++)
			{
				if (empty[first + d - d0] == 0)
				{
					continue;
				}

				var last = d;
				while (last + 1 < end && empty[first + last + 1 - d0] == 1)
				{
					last++;
				}

				var above = g.PredEdges[g.PredStart[d]];
				var below = g.SuccEdges[g.SuccStart[last]];
				var x0 = xs[g.From[above]] + g.FromOffset[above];
				var x1 = xs[g.To[below]] + g.ToOffset[below];
				var steps = last - d + 2;
				for (var k = d; k <= last; k++)
				{
					_want[k] = x0 + ((x1 - x0) * (k - d + 1) / steps);
					_from[k] = x0;
					_to[k] = x1;
				}

				d = last;
			}
		}

		for (var r = 1; r < g.MaxRank; r++)
		{
			if (empty[r] == 0)
			{
				continue;
			}

			var s = g.LayerStart[r];
			var count = g.LayerStart[r + 1] - s;
			_row = DreadScratch.Ints(_row, count);
			_spare = DreadScratch.Ints(_spare, count);

			// By where the edge comes from, then where it goes, then by item: three stable sorts, the last key first.
			for (var i = 0; i < count; i++)
			{
				_row[i] = g.Order[s + i];
			}

			DreadSort.StableByKey(_row, 0, count, _keys, _spare);
			DreadSort.StableByKey(_row, 0, count, _to, _spare);
			DreadSort.StableByKey(_row, 0, count, _from, _spare);
			for (var i = 0; i < count;)
			{
				var j = i;
				while (j < count && Math.Abs(_from[_row[j]] - _from[_row[i]]) < Twin && Math.Abs(_to[_row[j]] - _to[_row[i]]) < Twin)
				{
					j++;
				}

				// The twins keep the order the rank gave them, so two edges do not swap sides on the way.
				DreadSort.StableByKey(_row, i, j, _posKeys, _spare);
				var twins = j - i;
				for (var k = 0; k < twins; k++)
				{
					var d = _row[i + k];
					xs[d] = _want[d] + ((k - ((twins - 1) / 2.0)) * sep);
					if (twins == 1 || sep == 0)
					{
						_onLine[d] = 1;
					}
				}

				i = j;
			}
		}
	}

	// In a rank that holds labels and bends but no nodes, a bend is there to take its edge straight through between
	// the labels. Where the edge would pass clear of every label anyway, the bend is left out.
	private void PastLabels(DreadGraph g, double[] xs, double clear)
	{
		var maxRank = g.MaxRank;
		_labelled = DreadScratch.Bytes(_labelled, maxRank + 1);
		Array.Clear(_labelled, 0, maxRank + 1);
		var any = false;
		for (var r = 1; r < maxRank; r++)
		{
			var labels = false;
			var others = false;
			for (var i = g.LayerStart[r]; i < g.LayerStart[r + 1]; i++)
			{
				var kind = g.Kind[g.Order[i]];
				if (kind == DreadKind.Label)
				{
					labels = true;
				}
				else if (kind != DreadKind.Bend)
				{
					others = true;
				}
			}

			if (labels && !others)
			{
				_labelled[r] = 1;
				any = true;
			}
		}

		if (!any)
		{
			return;
		}

		for (var ei = 0; ei < g.EdgeCount; ei++)
		{
			var d0 = g.FirstBend[ei];
			if (d0 < 0)
			{
				continue;
			}

			var end = d0 + g.Span[ei] - 1;
			for (var d = d0; d < end; d++)
			{
				if (g.Kind[d] != DreadKind.Bend || _labelled[g.Rank[d]] == 0)
				{
					continue;
				}

				// The points on either side that the edge is held at, past any bends already left out.
				var first = d;
				var last = d;
				while (first > d0 && _onLine[first - 1] == 1)
				{
					first--;
				}

				while (last + 1 < end && _onLine[last + 1] == 1)
				{
					last++;
				}

				var above = g.PredEdges[g.PredStart[first]];
				var below = g.SuccEdges[g.SuccStart[last]];
				var from = xs[g.From[above]] + g.FromOffset[above];
				var to = xs[g.To[below]] + g.ToOffset[below];
				var lo = Math.Min(from, to) - clear;
				var hi = Math.Max(from, to) + clear;
				var free = true;
				var r = g.Rank[d];
				for (var i = g.LayerStart[r]; free && i < g.LayerStart[r + 1]; i++)
				{
					var label = g.Order[i];
					if (g.Kind[label] == DreadKind.Label && xs[label] + (g.W[label] / 2) > lo && xs[label] - (g.W[label] / 2) < hi)
					{
						free = false;
					}
				}

				if (!free)
				{
					continue;
				}

				_onLine[d] = 1;

				// The bends left out between the two points lie on the line between them.
				var steps = last - first + 2;
				for (var k = first; k <= last; k++)
				{
					xs[k] = from + ((to - from) * (k - first + 1) / steps);
				}
			}
		}
	}

	/// <summary>The numbers its buffers have room for, which a host that keeps it between layouts reads to bound what it keeps.</summary>
	public long Size =>
		_onLine.Length + _want.Length + _from.Length + _to.Length + _row.Length + _spare.Length
		+ _keys.Length + _posKeys.Length + _labelled.Length + _pieceStart.Length + _trackCount.Length
		+ _run.Length + _bandTop.Length + _bandBottom.Length + _gapUnder.Length + _between.Length
		+ _below.Length + _marked.Length + _room.Length + _tall.Length + _arrives.Length + _leaves.Length
		+ _endBelow.Length + _endAbove.Length;
}
