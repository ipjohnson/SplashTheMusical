namespace SplashTheMusical.Layout.DeathRattleDazzle;

/// <summary>
/// The stage that brings edges into line once the items have their places: what leads to a held end is pulled towards
/// it, the labels and bends of an edge come into line with one of its ends, and a node or a bend moves a little where
/// that makes one more edge straight.
/// </summary>
/// <remarks>
/// It follows <c>pullToHeld</c>, <c>emptyRanks</c>, <c>follow</c>, <c>alignLabels</c>, <c>snap</c> and <c>alignPorts</c>
/// of <c>layered.ts</c> in <c>@mermaid-js/core</c> 13.0.0, MIT. <c>pullToHeld</c> is mermaid's, and the others are pele's.
/// </remarks>
internal sealed class DreadLines
{
	/// <summary>How far out of line two points may be and still count as in line.</summary>
	public const double InLine = 0.5;

	/// <summary>How far apart two edges may be at both ends and still count as twins.</summary>
	private const double Twin = 1;

	private byte[] _empty = [];
	private byte[] _pulled = [];
	private double[] _lo = [];
	private double[] _hi = [];
	private double[] _ends = [];
	private byte[] _done = [];
	private int[] _chain = [];
	private int _chainCount;
	private int[] _a = [];
	private int[] _b = [];
	private double[] _da = [];
	private double[] _db = [];
	private int _edgeCount;
	private int[] _block = [];
	private int[] _blockHead = [];
	private int[] _blockTail = [];
	private int[] _blockSize = [];
	private int[] _next = [];
	private int[] _near = [];
	private int[] _spare = [];
	private double[] _off = [];
	private double[] _to = [];
	private double _chainLo;
	private double _chainHi;
	private int _chainBottom;

	/// <summary>Whether a rank holds nothing but bends, so <see cref="Empty"/> has a 1.</summary>
	public bool HasEmpty { get; private set; }

	/// <summary>1 for each rank that holds nothing but the bends of edges.</summary>
	public byte[] Empty => _empty;

	public void EmptyRanks(DreadGraph g)
	{
		_empty = DreadScratch.Bytes(_empty, g.MaxRank + 1);
		Array.Clear(_empty, 0, g.MaxRank + 1);
		HasEmpty = false;
		for (var r = 1; r < g.MaxRank; r++)
		{
			var only = g.LayerStart[r + 1] > g.LayerStart[r];
			for (var i = g.LayerStart[r]; only && i < g.LayerStart[r + 1]; i++)
			{
				if (g.Kind[g.Order[i]] != DreadKind.Bend)
				{
					only = false;
				}
			}

			if (only)
			{
				_empty[r] = 1;
				HasEmpty = true;
			}
		}
	}

	/// <summary>
	/// The segment of an edge that reaches the next point held in place, on the way up from segment
	/// <paramref name="e"/> (side 0) or down: past the bends in ranks that hold nothing else.
	/// </summary>
	public int Follow(DreadGraph g, int e, int side)
	{
		if (!HasEmpty)
		{
			return e;
		}

		for (var hops = 0; hops < 100000; hops++)
		{
			var u = side == 0 ? g.From[e] : g.To[e];
			if (g.Kind[u] != DreadKind.Bend || _empty[g.Rank[u]] == 0)
			{
				break;
			}

			e = side == 0 ? g.PredEdges[g.PredStart[u]] : g.SuccEdges[g.SuccStart[u]];
		}

		return e;
	}

	/// <summary>Whether the last <see cref="PullToHeld"/> had a held end to pull towards.</summary>
	public bool Pulls { get; private set; }

	/// <summary>
	/// Pulls what leads to a held end towards it. Sweeping up the ranks from the held lower ends, then down from the
	/// held upper ends, a bend, or a node with no edges on the far side, moves to the median of where its edges end on
	/// the near side when one of those is held or was pulled in the same sweep. A rank with something out of place is
	/// then placed again, in order and no closer than the place stage keeps it.
	/// </summary>
	public void PullToHeld(DreadGraph g, DreadOptions options, double[] xs)
	{
		var any = false;
		for (var e = 0; e < g.Segments && !any; e++)
		{
			any = g.FromHeld[e] == 1 || g.ToHeld[e] == 1;
		}

		Pulls = any;
		if (!any)
		{
			return;
		}

		var widest = 0;
		var most = 0;
		for (var r = 0; r <= g.MaxRank; r++)
		{
			widest = Math.Max(widest, g.LayerStart[r + 1] - g.LayerStart[r]);
		}

		for (var v = 0; v < g.N; v++)
		{
			most = Math.Max(most, Math.Max(g.SuccStart[v + 1] - g.SuccStart[v], g.PredStart[v + 1] - g.PredStart[v]));
		}

		_pulled = DreadScratch.Bytes(_pulled, g.N);
		_lo = DreadScratch.Doubles(_lo, widest);
		_hi = DreadScratch.Doubles(_hi, widest);
		_ends = DreadScratch.Doubles(_ends, most);
		Array.Clear(_pulled, 0, g.N);
		PullSweep(g, options, xs, 1);
		PullSweep(g, options, xs, 2);
	}

	/// <summary>
	/// Brings the labels and bends of each edge into line with an end of the edge, so that it runs straight from that
	/// end and turns once, at the other: with the end that has fewer edges beside it on its node, or else with the
	/// other, and as near to that as what is beside them in their ranks leaves room.
	/// </summary>
	public void AlignLabels(DreadLevel level, DreadGraph g, DreadEnds ends, DreadOptions options, double[] xs)
	{
		_done = DreadScratch.Bytes(_done, g.N);
		_chain = DreadScratch.Ints(_chain, g.MaxRank + 1);
		Array.Clear(_done, 0, g.N);
		for (var r = 1; r < g.MaxRank; r++)
		{
			for (var i = g.LayerStart[r]; i < g.LayerStart[r + 1]; i++)
			{
				var v = g.Order[i];
				if (!InPlace(g, v) || _done[v] == 1)
				{
					continue;
				}

				AlignEdge(level, g, ends, options, xs, v);
			}
		}
	}

	/// <summary>
	/// Brings edges that are nearly straight into line, by moving a node or a bend a little across the flow along with
	/// everything it is in line with already, where the items beside them leave room.
	/// </summary>
	public void Snap(DreadGraph g, DreadOptions options, double[] xs)
	{
		var n = g.N;
		var metrics = options.Metrics;
		_a = DreadScratch.Ints(_a, g.Segments);
		_b = DreadScratch.Ints(_b, g.Segments);
		_da = DreadScratch.Doubles(_da, g.Segments);
		_db = DreadScratch.Doubles(_db, g.Segments);
		_near = DreadScratch.Ints(_near, g.Segments);
		_spare = DreadScratch.Ints(_spare, g.Segments);
		_off = DreadScratch.Doubles(_off, g.Segments);
		_block = DreadScratch.Ints(_block, n);
		_blockHead = DreadScratch.Ints(_blockHead, n);
		_blockTail = DreadScratch.Ints(_blockTail, n);
		_blockSize = DreadScratch.Ints(_blockSize, n);
		_next = DreadScratch.Ints(_next, n);
		_edgeCount = 0;
		for (var e = 0; e < g.Segments; e++)
		{
			var from = g.From[e];
			if (HasEmpty && g.Kind[from] == DreadKind.Bend && _empty[g.Rank[from]] == 1)
			{
				continue;
			}

			var f = Follow(g, e, 1);
			_a[_edgeCount] = from;
			_b[_edgeCount] = g.To[f];
			_da[_edgeCount] = g.FromOffset[e];
			_db[_edgeCount] = g.ToOffset[f];
			_edgeCount++;
		}

		for (var i = 0; i < n; i++)
		{
			_block[i] = i;
			_blockHead[i] = i;
			_blockTail[i] = i;
			_blockSize[i] = 1;
			_next[i] = -1;
		}

		var nearCount = 0;
		for (var k = 0; k < _edgeCount; k++)
		{
			var d = Math.Abs(Off(xs, k));
			_off[k] = d;
			if (d < 0.01)
			{
				Join(_a[k], _b[k]);
			}
			else if (d <= metrics.BendSnap)
			{
				_near[nearCount++] = k;
			}
		}

		DreadSort.StableByKey(_near, 0, nearCount, _off, _spare);
		for (var i = 0; i < nearCount; i++)
		{
			SnapOne(g, options, xs, _near[i]);
		}
	}

	/// <summary>
	/// Brings the ports of the first and the last rank into line with the ends on their nodes, so edges run straight
	/// across the gap. A rank is left alone unless every port can move without passing or meeting its neighbours.
	/// </summary>
	public void AlignPorts(DreadGraph g, double[] xs)
	{
		AlignPortRank(g, xs, 0, DreadKind.StartPort);
		AlignPortRank(g, xs, g.MaxRank, DreadKind.EndPort);
	}

	private void AlignPortRank(DreadGraph g, double[] xs, int r, int kind)
	{
		var s = g.LayerStart[r];
		var end = g.LayerStart[r + 1];
		_to = DreadScratch.Doubles(_to, end - s);
		var count = 0;
		var start = kind == DreadKind.StartPort;
		for (var i = s; i < end; i++)
		{
			var v = g.Order[i];
			if (g.Kind[v] != kind || (start ? g.SuccStart[v + 1] - g.SuccStart[v] : g.PredStart[v + 1] - g.PredStart[v]) != 1)
			{
				break;
			}

			var e = Follow(g, start ? g.SuccEdges[g.SuccStart[v]] : g.PredEdges[g.PredStart[v]], start ? 1 : 0);
			var at = start ? xs[g.To[e]] + g.ToOffset[e] : xs[g.From[e]] + g.FromOffset[e];
			if (count > 0 && at < _to[count - 1] + Twin)
			{
				break;
			}

			_to[count++] = at;
		}

		if (count == 0 || count != end - s)
		{
			return;
		}

		for (var i = s; i < end; i++)
		{
			xs[g.Order[i]] = _to[i - s];
		}
	}

	private void PullSweep(DreadGraph g, DreadOptions options, double[] xs, byte bit)
	{
		var down = bit > 1;
		var from = down ? g.PredStart : g.SuccStart;
		var list = down ? g.PredEdges : g.SuccEdges;
		var other = down ? g.From : g.To;
		var held = down ? g.FromHeld : g.ToHeld;
		var away = down ? g.SuccStart : g.PredStart;
		var order = g.Order;
		for (var step = 1; step <= g.MaxRank; step++)
		{
			var s = g.LayerStart[down ? step : g.MaxRank - step];
			var end = g.LayerStart[(down ? step : g.MaxRank - step) + 1];
			var any = false;
			for (var i = s; i < end; i++)
			{
				var v = order[i];
				_lo[i - s] = xs[v];
				if (_pulled[v] != 0 || g.Kind[v] > DreadKind.Label || (g.Kind[v] == DreadKind.Node && away[v + 1] > away[v]))
				{
					continue;
				}

				var count = 0;
				var pull = false;
				for (var k = from[v]; k < from[v + 1]; k++)
				{
					var e = list[k];
					var w = other[e];
					if (held[e] == 1 || _pulled[w] == bit)
					{
						pull = true;
					}

					_ends[count++] = xs[w] + (down ? g.FromOffset[e] - g.ToOffset[e] : g.ToOffset[e] - g.FromOffset[e]);
				}

				if (!pull)
				{
					continue;
				}

				SortDoubles(_ends, count);
				_lo[i - s] = (_ends[(count - 1) >> 1] + _ends[count >> 1]) / 2;
				_pulled[v] = bit;
				if (Math.Abs(_lo[i - s] - xs[v]) > InLine)
				{
					any = true;
				}
			}

			if (!any)
			{
				continue;
			}

			Array.Copy(_lo, _hi, end - s);
			for (var i = s + 1; i < end; i++)
			{
				_lo[i - s] = Math.Max(_lo[i - s], _lo[i - s - 1] + Gap(g, options, i));
			}

			for (var i = end - 1; i > s; i--)
			{
				_hi[i - s - 1] = Math.Min(_hi[i - s - 1], _hi[i - s] - Gap(g, options, i));
			}

			for (var i = s; i < end; i++)
			{
				xs[order[i]] = (_lo[i - s] + _hi[i - s]) / 2;
			}
		}
	}

	private static double Gap(DreadGraph g, DreadOptions options, int i) =>
		DreadPlaces.HalfRoom(g, options, g.Order[i - 1], 1) + DreadPlaces.HalfRoom(g, options, g.Order[i], -1);

	private static void SortDoubles(double[] values, int count)
	{
		for (var i = 1; i < count; i++)
		{
			var value = values[i];
			var j = i - 1;
			while (j >= 0 && values[j] > value)
			{
				values[j + 1] = values[j];
				j--;
			}

			values[j + 1] = value;
		}
	}

	// Whether an item is a label, or a bend in a rank that holds something besides bends.
	private bool InPlace(DreadGraph g, int v) =>
		g.Kind[v] == DreadKind.Label || (g.Kind[v] == DreadKind.Bend && !(HasEmpty && _empty[g.Rank[v]] == 1));

	private static bool Passing(int kind) => kind == DreadKind.Bend || kind == DreadKind.Label;

	// Where a segment ends on the way up (side 0) or down.
	private static double EndAt(DreadGraph g, double[] xs, int e, int side)
	{
		var u = side == 0 ? g.From[e] : g.To[e];
		return side == 0 ? xs[u] + g.FromOffset[e] : xs[u] + g.ToOffset[e];
	}

	// How many ends share the side of the node a segment ends on: none for a point that is not on a node.
	private static int EndShare(DreadLevel level, DreadGraph g, DreadEnds ends, int e, int side)
	{
		var u = side == 0 ? g.From[e] : g.To[e];
		return u < g.Real && level.NodeKind[u] == DreadKind.Node ? (side == 0 ? ends.FreeLeaving[u] : ends.FreeArriving[u]) : 0;
	}

	// The room a label or bend keeps from its neighbour: a full gap from a node or between two of a kind, half of one otherwise.
	private static double GapBetween(int other, int self, double nodeSep, double sep)
	{
		if (other == DreadKind.Node)
		{
			return (nodeSep / 2) + (sep / 2);
		}

		return other == self ? sep : sep / 2;
	}

	private static double Least(DreadGraph g, DreadOptions options, double[] xs, int v)
	{
		var s = g.LayerStart[g.Rank[v]];
		var i = s + g.Pos[v];
		if (i <= s)
		{
			return double.NegativeInfinity;
		}

		var left = g.Order[i - 1];
		return xs[left] + (g.Right[left] + (g.W[v] / 2) + GapBetween(g.Kind[left], g.Kind[v], options.NodeSep, options.EdgeSep));
	}

	private static double Most(DreadGraph g, DreadOptions options, double[] xs, int v)
	{
		var s = g.LayerStart[g.Rank[v]];
		var i = s + g.Pos[v];
		if (i + 1 >= g.LayerStart[g.Rank[v] + 1])
		{
			return double.PositiveInfinity;
		}

		var right = g.Order[i + 1];
		return xs[right] - (g.Left[right] + (g.W[v] / 2) + GapBetween(g.Kind[right], g.Kind[v], options.NodeSep, options.EdgeSep));
	}

	// The place between lo and hi that is in line with one of two ends, or else nearest the first choice.
	private static double Choose(double x, double upAt, int upShare, double downAt, int downShare, double lo, double hi)
	{
		var upFirst = upShare != downShare ? upShare < downShare : Math.Abs(upAt - x) <= Math.Abs(downAt - x);
		var first = upFirst ? upAt : downAt;
		var second = upFirst ? downAt : upAt;
		if (first >= lo && first <= hi)
		{
			return first;
		}

		if (second >= lo && second <= hi)
		{
			return second;
		}

		return Math.Max(lo, Math.Min(hi, first));
	}

	private void AlignEdge(DreadLevel level, DreadGraph g, DreadEnds ends, DreadOptions options, double[] xs, int v)
	{
		var top = v;
		while (Passing(g.Kind[g.From[g.PredEdges[g.PredStart[top]]]]))
		{
			top = g.From[g.PredEdges[g.PredStart[top]]];
		}

		ChainFrom(g, options, xs, top);
		if (!(_chainLo <= _chainHi))
		{
			AlignEach(level, g, ends, options, xs);
			return;
		}

		var up = g.PredEdges[g.PredStart[top]];
		var down = g.SuccEdges[g.SuccStart[_chainBottom]];
		var x = Choose(xs[_chain[0]], EndAt(g, xs, up, 0), EndShare(level, g, ends, up, 0), EndAt(g, xs, down, 1), EndShare(level, g, ends, down, 1), _chainLo, _chainHi);
		for (var i = 0; i < _chainCount; i++)
		{
			xs[_chain[i]] = x;
		}
	}

	// Gathers the edge's labels and bends from top down, marks them done, and finds the last and the room they share.
	private void ChainFrom(DreadGraph g, DreadOptions options, double[] xs, int top)
	{
		_chainBottom = top;
		_chainLo = double.NegativeInfinity;
		_chainHi = double.PositiveInfinity;
		_chainCount = 0;
		for (var d = top; Passing(g.Kind[d]); d = g.To[g.SuccEdges[g.SuccStart[d]]])
		{
			_chainBottom = d;
			if (!InPlace(g, d))
			{
				continue;
			}

			_done[d] = 1;
			_chain[_chainCount++] = d;
			var least = Least(g, options, xs, d);
			var most = Most(g, options, xs, d);
			if (least > _chainLo)
			{
				_chainLo = least;
			}

			if (most < _chainHi)
			{
				_chainHi = most;
			}
		}
	}

	// Brings each label and bend of the chain into line with the nearest point above or below that is held in place.
	private void AlignEach(DreadLevel level, DreadGraph g, DreadEnds ends, DreadOptions options, double[] xs)
	{
		for (var i = 0; i < _chainCount; i++)
		{
			var d = _chain[i];
			var least = Least(g, options, xs, d);
			var most = Most(g, options, xs, d);
			if (least > most)
			{
				continue;
			}

			var up = Follow(g, g.PredEdges[g.PredStart[d]], 0);
			var down = Follow(g, g.SuccEdges[g.SuccStart[d]], 1);
			xs[d] = Choose(xs[d], EndAt(g, xs, up, 0), EndShare(level, g, ends, up, 0), EndAt(g, xs, down, 1), EndShare(level, g, ends, down, 1), least, most);
		}
	}

	// How far edge k is from straight.
	private double Off(double[] xs, int k) => xs[_b[k]] + _db[k] - xs[_a[k]] - _da[k];

	// Puts the blocks of x and y together, the smaller into the larger.
	private void Join(int x, int y)
	{
		var keep = _block[x];
		var drop = _block[y];
		if (keep == drop)
		{
			return;
		}

		if (_blockSize[keep] < _blockSize[drop])
		{
			var t = keep;
			keep = drop;
			drop = t;
		}

		for (var v = _blockHead[drop]; v >= 0; v = _next[v])
		{
			_block[v] = keep;
		}

		_next[_blockTail[keep]] = _blockHead[drop];
		_blockTail[keep] = _blockTail[drop];
		_blockSize[keep] += _blockSize[drop];
		_blockSize[drop] = 0;
		_blockHead[drop] = -1;
	}

	// Snaps edge k straight if it is still near: the smaller of its two blocks moves if it can, else the other.
	private void SnapOne(DreadGraph g, DreadOptions options, double[] xs, int k)
	{
		var d = Off(xs, k);
		if (Math.Abs(d) < 0.01)
		{
			Join(_a[k], _b[k]);
			return;
		}

		if (Math.Abs(d) > options.Metrics.BendSnap || _block[_a[k]] == _block[_b[k]])
		{
			return;
		}

		var upper = _block[_a[k]];
		var lower = _block[_b[k]];
		var first = _blockSize[upper] <= _blockSize[lower] ? upper : lower;
		var second = first == upper ? lower : upper;
		if (ShiftBlock(g, options, xs, first, first == upper ? d : -d, d) || ShiftBlock(g, options, xs, second, second == upper ? d : -d, d))
		{
			Join(_a[k], _b[k]);
		}
	}

	// Moves a block by shift if it may: a block with a node in it only by the small distance, and only where the
	// items beside its members keep their room.
	private bool ShiftBlock(DreadGraph g, DreadOptions options, double[] xs, int id, double shift, double d)
	{
		if (Math.Abs(d) > options.Metrics.Snap)
		{
			for (var v = _blockHead[id]; v >= 0; v = _next[v])
			{
				if (g.Kind[v] != DreadKind.Bend)
				{
					return false;
				}
			}
		}

		for (var v = _blockHead[id]; v >= 0; v = _next[v])
		{
			var start = g.LayerStart[g.Rank[v]];
			var end = g.LayerStart[g.Rank[v] + 1];
			var i = start + g.Pos[v];
			if (!((i == start || RoomTo(g, options, xs, id, v, g.Order[i - 1], -1, shift)) && (i + 1 == end || RoomTo(g, options, xs, id, v, g.Order[i + 1], 1, shift))))
			{
				return false;
			}
		}

		for (var v = _blockHead[id]; v >= 0; v = _next[v])
		{
			xs[v] += shift;
		}

		return true;
	}

	// Whether v keeps its room from its neighbour w on a side once it has moved. A neighbour in its own block moves with it.
	private bool RoomTo(DreadGraph g, DreadOptions options, double[] xs, int id, int v, int w, int side, double shift)
	{
		if (_block[w] == id)
		{
			return true;
		}

		var gap = DreadPlaces.HalfRoom(g, options, v, side) + DreadPlaces.HalfRoom(g, options, w, -side);
		return !(side * (xs[w] - xs[v] - shift) < gap - 0.01);
	}

	/// <summary>The numbers its buffers have room for, which a host that keeps it between layouts reads to bound what it keeps.</summary>
	public long Size =>
		_empty.Length + _pulled.Length + _lo.Length + _hi.Length + _ends.Length + _done.Length
		+ _chain.Length + _a.Length + _b.Length + _da.Length + _db.Length + _block.Length + _blockHead.Length
		+ _blockTail.Length + _blockSize.Length + _next.Length + _near.Length + _spare.Length + _off.Length
		+ _to.Length + Empty.Length;
}
