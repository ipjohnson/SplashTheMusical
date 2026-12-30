namespace SplashTheMusical.Layout.DeathRattleDazzle;

/// <summary>
/// The end stage: where each edge meets the side of its node. Before the nodes are placed it gives the ends of a side
/// places of their own around the side's middle, in the order of where they lead, so the order and place stages see
/// them.
/// </summary>
/// <remarks>
/// It follows <c>sideEnds</c> and <c>spread</c> of <c>layered.ts</c> in <c>@mermaid-js/core</c> 13.0.0, MIT, which are
/// pele's. When a side has too little room for a full pitch between each pair of ends, the ends that leave side by
/// side move closer, and with less room still, neighbours that run the same way share a place. That the ends of a short
/// side first come nearer its corners, by <see cref="DreadMetrics.CornerTight"/>, is our own.
/// </remarks>
internal sealed class DreadEnds
{
	private double[] _sum = [];
	private int[] _count = [];
	private double[] _value = [];
	private byte[] _line = [];
	private bool _wantedInLine;

	/// <summary>
	/// Whether a run of ends that settles between the places its ends ask for moves to the place that leaves the most
	/// of them in line with their edges. This is our own, from the owner's note of 2026-12-26 on a step of 2.7 px out
	/// of a node with three ends. pele and mermaid 13 leave the run at the mean.
	/// </summary>
	public bool InLineFirst { get; set; }

	/// <summary>Whether <see cref="Settle"/> moved a run of ends for <see cref="InLineFirst"/>.</summary>
	public bool InLineMoved { get; set; }

	/// <summary>The number of sides with an end that may move.</summary>
	public int SideCount { get; private set; }

	/// <summary>The node of each side.</summary>
	public int[] SideNode { get; private set; } = [];

	/// <summary>0 for the side a node's edges arrive at, 1 for the side they leave.</summary>
	public int[] SideSide { get; private set; } = [];

	/// <summary>How much of each side its ends may use.</summary>
	public double[] SideSpan { get; private set; } = [];

	/// <summary>The ends of each side are <see cref="Ids"/> from <c>SideStart[side]</c> to <c>SideStart[side + 1]</c>.</summary>
	public int[] SideStart { get; private set; } = [];

	/// <summary>The segments whose ends may move, side by side, left to right.</summary>
	public int[] Ids { get; private set; } = [];

	/// <summary>The room each end keeps from the end before it on its side.</summary>
	public double[] Room { get; private set; } = [];

	/// <summary>Gives the ends of every side their places and writes them to the graph's offsets.</summary>
	public void Spread(DreadLevel level, DreadGraph g, DreadMetrics metrics)
	{
		var real = g.Real;
		SideNode = DreadScratch.Ints(SideNode, 2 * real);
		SideSide = DreadScratch.Ints(SideSide, 2 * real);
		SideSpan = DreadScratch.Doubles(SideSpan, 2 * real);
		SideStart = DreadScratch.Ints(SideStart, (2 * real) + 1);
		Ids = DreadScratch.Ints(Ids, 2 * g.Segments);
		Room = DreadScratch.Doubles(Room, 2 * g.Segments);
		SideCount = 0;
		SideStart[0] = 0;
		var used = 0;
		for (var v = 0; v < real; v++)
		{
			var span = Math.Min(level.NodeSpan[v], g.W[v]);
			if (span <= 0 || level.NodeKind[v] != DreadKind.Node)
			{
				continue;
			}

			for (var side = 0; side < 2; side++)
			{
				var count = SideEnds(g, metrics, v, side, span, used, out var total, out var taken);
				if (count == 0)
				{
					continue;
				}

				if (total != 0)
				{
					var dx = side == 0 ? g.ToOffset : g.FromOffset;
					var at = -total / 2;
					for (var k = 0; k < count; k++)
					{
						at += Room[used + k];
						dx[Ids[used + k]] = at;
					}
				}

				if (count == 1)
				{
					Room[used] = 0;
				}

				SideNode[SideCount] = v;
				SideSide[SideCount] = side;
				SideSpan[SideCount] = taken;
				used += count;
				SideCount++;
				SideStart[SideCount] = used;
			}
		}
	}

	/// <summary>How many ends that may move each node has on the side its edges arrive at.</summary>
	public int[] FreeArriving { get; private set; } = [];

	/// <summary>How many ends that may move each node has on the side its edges leave.</summary>
	public int[] FreeLeaving { get; private set; } = [];

	/// <summary>Counts the ends that may move on each side of each node. An end with a side to itself keeps to the middle.</summary>
	public void CountFree(DreadGraph g)
	{
		FreeArriving = DreadScratch.Ints(FreeArriving, g.N);
		FreeLeaving = DreadScratch.Ints(FreeLeaving, g.N);
		Array.Clear(FreeArriving, 0, g.N);
		Array.Clear(FreeLeaving, 0, g.N);
		for (var e = 0; e < g.Segments; e++)
		{
			if (g.ToEnd[e] != DreadItems.Held)
			{
				FreeArriving[g.To[e]]++;
			}

			if (g.FromEnd[e] != DreadItems.Held)
			{
				FreeLeaving[g.From[e]]++;
			}
		}
	}

	/// <summary>
	/// Once the nodes have their places, moves an end along its side when that lets its edge run straight. Any other
	/// end leans towards the point its edge runs to, where its side is long enough, and an end with a side to itself
	/// stays in the middle. The order and the spacing <see cref="Spread"/> found stay.
	/// </summary>
	/// <remarks>It follows <c>settle</c> of <c>layered.ts</c> in <c>@mermaid-js/core</c> 13.0.0, MIT, which is pele's.</remarks>
	public void Settle(DreadLevel level, DreadGraph g, DreadLines lines, DreadMetrics metrics, double[] xs)
	{
		_sum = DreadScratch.Doubles(_sum, g.Segments + 1);
		_count = DreadScratch.Ints(_count, g.Segments + 1);
		_value = DreadScratch.Doubles(_value, g.Segments + 1);
		_line = DreadScratch.Bytes(_line, g.Segments + 1);
		var moved = true;
		for (var pass = 0; moved && pass < 6; pass++)
		{
			moved = false;
			for (var index = 0; index < SideCount; index++)
			{
				var v = SideNode[index];
				var side = SideSide[index];
				var span = SideSpan[index];
				var kinds = side == 0 ? g.ToEnd : g.FromEnd;
				var dx = side == 0 ? g.ToOffset : g.FromOffset;
				var start = side == 0 ? g.PredStart : g.SuccStart;
				var all = side == 0 ? g.PredEdges : g.SuccEdges;
				var allCount = start[v + 1] - start[v];
				var k = SideStart[index];
				var lo = -span / 2;
				for (var i = 0; i <= allCount; i++)
				{
					var held = i < allCount && kinds[all[start[v] + i]] == DreadItems.Held;
					if (i < allCount && !held)
					{
						continue;
					}

					// The free ends since the last held end are the next `size` of the side's ends.
					var size = 0;
					for (var j = i - 1; j >= 0 && kinds[all[start[v] + j]] != DreadItems.Held; j--)
					{
						size++;
					}

					var hi = held ? dx[all[start[v] + i]] - metrics.PortPitch : span / 2;
					if (size > 0)
					{
						// Fitting to an order keeps the order and the spacing by pooling neighbours that are too close.
						var pools = 0;
						double before = 0;
						for (var j = 0; j < size; j++)
						{
							if (j > 0)
							{
								before += Room[k + j];
							}

							_sum[pools] = Wanted(level, g, lines, metrics, xs, Ids[k + j], side, v, span, pass > 0) - before;
							_value[j] = _sum[pools];
							_line[j] = (byte)(_wantedInLine ? 1 : 0);
							_count[pools] = 1;
							pools++;

							// Ends stay together when the spacing made them share a place.
							var together = j > 0 && Room[k + j] == 0;
							while (pools > 1 && (together || _sum[pools - 2] / _count[pools - 2] > _sum[pools - 1] / _count[pools - 1]))
							{
								together = false;
								_sum[pools - 2] += _sum[pools - 1];
								_count[pools - 2] += _count[pools - 1];
								pools--;
							}
						}

						var total = before;
						var at = 0;
						var last = lo;
						before = 0;
						for (var b = 0; b < pools; b++)
						{
							// A run that does not fit between held ends is centred.
							var place = hi - total < lo ? (lo + hi - total) / 2 : Math.Max(lo, Math.Min(hi - total, _sum[b] / _count[b]));
							if (InLineFirst && _count[b] > 1 && hi - total >= lo)
							{
								var least = b > 0 ? Math.Max(lo, last) : lo;
								var most = b + 1 < pools ? Math.Min(hi - total, _sum[b + 1] / _count[b + 1]) : hi - total;
								var inLine = InLinePlace(at, _count[b], place, least, most);
								if (Math.Abs(inLine - place) > 0.01)
								{
									InLineMoved = true;
								}

								place = inLine;
							}

							last = place;
							for (var c = 0; c < _count[b]; c++, at++)
							{
								if (at > 0)
								{
									before += Room[k + at];
								}

								if (Math.Abs(dx[Ids[k + at]] - place - before) > 0.01)
								{
									moved = true;
								}

								dx[Ids[k + at]] = place + before;
							}
						}

						k += size;
					}

					if (held)
					{
						lo = dx[all[start[v] + i]] + metrics.PortPitch;
					}
				}
			}
		}
	}

	/// <summary>Writes the offsets the ends settled on back to the level's edges.</summary>
	public static void WriteBack(DreadLevel level, DreadGraph g)
	{
		for (var ei = 0; ei < level.EdgeCount; ei++)
		{
			if (g.Direct[ei] == 1)
			{
				continue;
			}

			var a = g.FromOffset[g.FirstSegment[ei]];
			var b = g.ToOffset[g.LastSegment[ei]];
			level.EdgeTailOffset[ei] = level.EdgeTurned[ei] ? b : a;
			level.EdgeHeadOffset[ei] = level.EdgeTurned[ei] ? a : b;
		}
	}

	// The place for the ends `from` to `from + count` of a run, which settled on `place` between them, that leaves the
	// most of them in line with their edges: the place one of them asked for, between `least` and `most`, or `place`
	// when none is better. Of two that leave as many in line, the nearer to `place` wins.
	private double InLinePlace(int from, int count, double place, double least, double most)
	{
		var best = place;
		var bestCount = InLineAt(from, count, place);
		for (var j = from; j < from + count; j++)
		{
			var asked = _value[j];
			if (_line[j] == 0 || asked < least - 0.01 || asked > most + 0.01)
			{
				continue;
			}

			var inLine = InLineAt(from, count, asked);
			if (inLine > bestCount || (inLine == bestCount && Math.Abs(asked - place) < Math.Abs(best - place)))
			{
				best = asked;
				bestCount = inLine;
			}
		}

		return best;
	}

	private int InLineAt(int from, int count, double place)
	{
		var inLine = 0;
		for (var j = from; j < from + count; j++)
		{
			if (_line[j] == 1 && Math.Abs(_value[j] - place) < 0.01)
			{
				inLine++;
			}
		}

		return inLine;
	}

	// Where the end of segment e on node v should be, from the middle of its side. The edge is followed up from the
	// segment (side 0) or down to where it next comes to a point that is held in place or to another node's side.
	private double Wanted(DreadLevel level, DreadGraph g, DreadLines lines, DreadMetrics metrics, double[] xs, int e, int side, int v, double span, bool again)
	{
		_wantedInLine = false;
		if ((side == 0 ? FreeArriving[v] : FreeLeaving[v]) < 2)
		{
			return 0;
		}

		e = lines.Follow(g, e, side);
		var u = side == 0 ? g.From[e] : g.To[e];
		var point = side == 0 ? xs[u] + g.FromOffset[e] : xs[u] + g.ToOffset[e];

		// Once the other end has its place, this one comes into line with it if it can.
		if (again && Math.Abs(point - xs[v]) <= (span / 2) + DreadLines.InLine)
		{
			_wantedInLine = true;
			return Math.Max(-span / 2, Math.Min(span / 2, point - xs[v]));
		}

		// The part of the other side that its end may move along, if it may move.
		var middle = point;
		double width = 0;
		if (u < g.Real && level.NodeKind[u] == DreadKind.Node && (side == 0 ? g.FromEnd : g.ToEnd)[e] != DreadItems.Held && (side == 0 ? FreeLeaving[u] : FreeArriving[u]) >= 2)
		{
			width = Math.Max(0, Math.Min(level.NodeSpan[u], g.W[u]));
			if (width > 0)
			{
				middle = xs[u];
			}
		}

		var lo = Math.Max(xs[v] - (span / 2), middle - (width / 2));
		var hi = Math.Min(xs[v] + (span / 2), middle + (width / 2));

		// Two sides with no part in line: the end leans towards the other, if its side is long enough.
		if (lo > hi + DreadLines.InLine)
		{
			var lean = Math.Max(0, (span / 2) - metrics.LeanClear);
			return Math.Max(-lean, Math.Min(lean, point - xs[v]));
		}

		// Both ends settle on one place in the part the two sides share: nearer the middle of the narrower.
		var place = ((xs[v] * width) + (middle * span)) / (width + span);
		_wantedInLine = true;
		return Math.Max(lo, Math.Min(hi, place)) - xs[v];
	}

	// The ends that may move along one side of a node, from the place `at` of Ids on, left to right, with the room each
	// keeps from the one before. Gives their number, in `total` the room they take together, and in `taken` how much
	// of the side they may use, which is more than `span` when they need some of its corners.
	private int SideEnds(DreadGraph g, DreadMetrics metrics, int v, int side, double span, int at, out double total, out double taken)
	{
		var start = side == 0 ? g.PredStart : g.SuccStart;
		var list = side == 0 ? g.PredEdges : g.SuccEdges;
		var kinds = side == 0 ? g.ToEnd : g.FromEnd;
		var shared = side == 0 ? g.ToShared : g.FromShared;
		var count = 0;
		total = 0;
		taken = span;
		for (var k = start[v]; k < start[v + 1]; k++)
		{
			if (kinds[list[k]] != DreadItems.Held)
			{
				Ids[at + count++] = list[k];
			}
		}

		if (count < 2)
		{
			return count;
		}

		total = Fill(kinds, shared, at, count, 0);
		if (span < total * metrics.PortPitch)
		{
			taken = Math.Min(span + (2 * (DreadMetrics.Corner - metrics.CornerTight)), total * metrics.PortPitch);
		}

		if (taken / total < metrics.MinPitch)
		{
			total = Fill(kinds, shared, at, count, 1);
		}

		if (taken / total < metrics.MinPitch)
		{
			total = Fill(kinds, shared, at, count, 2);
		}

		if (total == 0)
		{
			return count;
		}

		var pitch = Math.Min(metrics.PortPitch, taken / total);
		for (var k = 1; k < count; k++)
		{
			Room[at + k] *= pitch;
		}

		total *= pitch;
		return count;
	}

	// The shares of a pitch between the ends: 0 a full pitch each, 1 half a pitch between two that leave side by side,
	// 2 none between two that run the same way.
	private double Fill(byte[] kinds, byte[] shared, int at, int count, int squeeze)
	{
		double total = 0;
		Room[at] = 0;
		for (var k = 1; k < count; k++)
		{
			var same = kinds[Ids[at + k]] == kinds[Ids[at + k - 1]];
			var leaves = same && kinds[Ids[at + k]] == DreadItems.Leaves;
			Room[at + k] = squeeze == 0 ? 1 : squeeze == 1 ? (leaves ? 0.5 : 1) : (same ? 0 : 1);
			if (shared[Ids[at + k]] == 1 && shared[Ids[at + k - 1]] == 1)
			{
				// Two neighbours that are to leave as one line take one place, which is ours and not pele's.
				Room[at + k] = 0;
			}

			total += Room[at + k];
		}

		return total;
	}

	/// <summary>The numbers its buffers have room for, which a host that keeps it between layouts reads to bound what it keeps.</summary>
	public long Size =>
		_sum.Length + _count.Length + _value.Length + _line.Length + SideNode.Length + SideSide.Length
		+ SideSpan.Length + SideStart.Length + Ids.Length + Room.Length + FreeArriving.Length
		+ FreeLeaving.Length;
}
