namespace SplashTheMusical.Layout.DeathRattleDazzle;

/// <summary>
/// The layered path's rank stage: the longest path from a source, then each source moves next to its nearest target,
/// and the end points of an outermost band share the band's last rank. It also gives each band its first and last rank
/// and its key, from every node it holds at any depth.
/// </summary>
/// <remarks>
/// <para>
/// It is the part of <c>LayeredLayout.Layout</c> in the research code of ipjohnson/SplashTheMusical#824 that follows the
/// cycles. The longest path from a source gives each node the least rank its incoming edges allow, which is the
/// initial feasible ranking <c>init_rank</c> of section 2.3 of Gansner, Koutsofios, North and Vo, "A technique for
/// drawing directed graphs", IEEE Transactions on Software Engineering 19(3), 1993. That paper goes on to shorten the
/// edges with network simplex, and this stage does not. The two adjustments are the research code's own. The ranking
/// makes more dummy items than a ranking that minimises edge length would, which is the main cost on dense diagrams.
/// </para>
/// <para>
/// A source is a node no edge enters, and an end point is a node no edge leaves, both after the cycle stage turned its
/// edges and with the skipped edges left out.
/// </para>
/// <para>
/// The research code has no least length of an edge and no pair of nodes that share a rank. Here the longest path steps
/// an edge's least length, or one rank for a length under one, and a source moves to the nearest rank its edges'
/// lengths allow. An edge's least length is the δ of section 2 of Gansner, Koutsofios, North and Vo, 1993, which their
/// <c>init_rank</c> also steps. A class of <see cref="DreadScratch.NodeClass"/> is ranked as one node and its
/// nodes share its rank, and a node of a class of two or more keeps that rank when the end points of its band move. A
/// step is held under <see cref="MostRank"/>, so no length overflows a rank, and a graph whose ranks would need more
/// items than its bound is refused by <see cref="DreadItems"/>. These are our own. A graph with lengths of one and no
/// pair gets the research code's ranks.
/// </para>
/// </remarks>
internal static class DreadRanks
{
	/// <summary>The most rank a step of the longest path reaches, so a sum of lengths does not overflow.</summary>
	private const int MostRank = 1 << 29;

	public static void Run(DreadInput input, DreadScratch scratch)
	{
		var n = input.NodeCount;
		var m = input.EdgeCount;
		var bands = scratch.BandCount;
		scratch.NodeRank = DreadScratch.Ints(scratch.NodeRank, n);
		scratch.TailStart = DreadScratch.Ints(scratch.TailStart, n + 1);
		scratch.TailEdges = DreadScratch.Ints(scratch.TailEdges, m);
		scratch.InDegree = DreadScratch.Ints(scratch.InDegree, n);
		scratch.Waiting = DreadScratch.Ints(scratch.Waiting, n);
		scratch.Queue = DreadScratch.Ints(scratch.Queue, n);
		scratch.BandSinkRank = DreadScratch.Ints(scratch.BandSinkRank, bands);
		scratch.BandFirst = DreadScratch.Ints(scratch.BandFirst, bands);
		scratch.BandLast = DreadScratch.Ints(scratch.BandLast, bands);
		scratch.BandKey = DreadScratch.Doubles(scratch.BandKey, bands);

		var pins = scratch.Holds is null ? null : scratch.Holds.NodePin;
		var rank = scratch.NodeRank;
		var tailStart = scratch.TailStart;
		var tailEdges = scratch.TailEdges;
		var head = scratch.EdgeHead;
		var indeg = scratch.InDegree;
		var waiting = scratch.Waiting;
		var cls = scratch.NodeClass;
		var classNext = scratch.ClassNext;
		Array.Clear(rank, 0, n);
		Array.Clear(indeg, 0, n);
		Array.Clear(tailStart, 0, n + 1);
		for (var e = 0; e < m; e++)
		{
			scratch.Check.Tick();
			if (!scratch.EdgeSkipped[e])
			{
				tailStart[scratch.EdgeTail[e] + 1]++;
				indeg[cls[head[e]]]++;
			}
		}

		for (var v = 0; v < n; v++)
		{
			scratch.Check.Tick();
			tailStart[v + 1] += tailStart[v];
		}

		Array.Copy(tailStart, waiting, n);
		for (var e = 0; e < m; e++)
		{
			scratch.Check.Tick();
			if (!scratch.EdgeSkipped[e])
			{
				tailEdges[waiting[scratch.EdgeTail[e]]++] = e;
			}
		}

		// The longest path from a source, with the sources queued in declared order. A class is queued as its first node,
		// and leaves by the edges of each of its nodes.
		Array.Copy(indeg, waiting, n);
		var queue = scratch.Queue;
		var queued = 0;
		for (var i = 0; i < n; i++)
		{
			var v = scratch.NodeOrder[i];
			if (cls[v] == v && waiting[v] == 0)
			{
				queue[queued++] = v;
			}
		}

		for (var taken = 0; taken < queued; taken++)
		{
			var c = queue[taken];
			for (var u = c; u >= 0; u = classNext[u])
			{
				scratch.Check.Tick();
				for (var t = tailStart[u]; t < tailStart[u + 1]; t++)
				{
					var e = tailEdges[t];
					var w = cls[head[e]];
					rank[w] = Math.Max(rank[w], Step(rank[c], Length(input, e)));
					if (--waiting[w] == 0)
					{
						queue[queued++] = w;
					}
				}
			}
		}

		Spread(scratch, n);
		for (var v = 0; v < n; v++)
		{
			scratch.Check.Tick();
			if (cls[v] != v || indeg[v] != 0 || (pins is not null && pins[v] == DreadHolds.PinFirst))
			{
				continue;
			}

			var nearest = int.MaxValue;
			for (var u = v; u >= 0; u = classNext[u])
			{
				for (var t = tailStart[u]; t < tailStart[u + 1]; t++)
				{
					var e = tailEdges[t];
					nearest = Math.Min(nearest, rank[head[e]] - Length(input, e));
				}
			}

			if (nearest != int.MaxValue)
			{
				rank[v] = nearest;
			}
		}

		Spread(scratch, n);

		// The end points of an outermost band share the last rank of any of them, as the research code's bands, which are
		// the outermost groups, do.
		var sinkRank = scratch.BandSinkRank;
		Array.Fill(sinkRank, int.MinValue, 0, bands);
		for (var v = 0; v < n; v++)
		{
			scratch.Check.Tick();
			var b = DreadBands.Outermost(scratch, scratch.NodeBand[v]);
			if (b >= 0 && tailStart[v + 1] == tailStart[v] && Alone(scratch, v))
			{
				sinkRank[b] = Math.Max(sinkRank[b], rank[v]);
			}
		}

		for (var v = 0; v < n; v++)
		{
			scratch.Check.Tick();
			var b = DreadBands.Outermost(scratch, scratch.NodeBand[v]);
			if (b >= 0 && tailStart[v + 1] == tailStart[v] && Alone(scratch, v))
			{
				rank[v] = sinkRank[b];
			}
		}

		if (pins is not null)
		{
			Pin(pins, rank, n);
		}

		var lowest = int.MaxValue;
		var highest = int.MinValue;
		for (var v = 0; v < n; v++)
		{
			scratch.Check.Tick();
			lowest = Math.Min(lowest, rank[v]);
		}

		for (var v = 0; v < n; v++)
		{
			scratch.Check.Tick();
			rank[v] -= lowest;
			highest = Math.Max(highest, rank[v]);
		}

		scratch.RankCount = n == 0 ? 0 : highest + 1;

		var first = scratch.BandFirst;
		var last = scratch.BandLast;
		var key = scratch.BandKey;
		Array.Fill(first, int.MaxValue, 0, bands);
		Array.Fill(last, int.MinValue, 0, bands);
		Array.Fill(key, double.MaxValue, 0, bands);
		for (var v = 0; v < n; v++)
		{
			scratch.Check.Tick();
			for (var b = scratch.NodeBand[v]; b >= 0; b = scratch.BandParent[b])
			{
				scratch.Check.Tick();
				first[b] = Math.Min(first[b], rank[v]);
				last[b] = Math.Max(last[b], rank[v]);
				key[b] = Math.Min(key[b], scratch.NodeKey[v]);
			}
		}
	}

	/// <summary>
	/// Gives the nodes pinned first the first rank to themselves, and the nodes pinned last a rank of their own after
	/// every other node. Every other node moves a rank on when one of them shares the first rank with a pinned node.
	/// </summary>
	private static void Pin(int[] pins, int[] rank, int n)
	{
		var least = int.MaxValue;
		for (var v = 0; v < n; v++)
		{
			least = Math.Min(least, rank[v]);
		}

		var first = false;
		var shared = false;
		for (var v = 0; v < n; v++)
		{
			if (pins[v] == DreadHolds.PinFirst)
			{
				first = true;
				rank[v] = least;
			}
			else if (pins[v] != DreadHolds.PinLast && rank[v] == least)
			{
				shared = true;
			}
		}

		var after = least;
		for (var v = 0; v < n; v++)
		{
			if (pins[v] == DreadHolds.PinLast)
			{
				continue;
			}

			if (first && shared && pins[v] != DreadHolds.PinFirst)
			{
				rank[v]++;
			}

			after = Math.Max(after, rank[v] + 1);
		}

		for (var v = 0; v < n; v++)
		{
			if (pins[v] == DreadHolds.PinLast)
			{
				rank[v] = after;
			}
		}
	}

	/// <summary>The ranks edge <paramref name="e"/> spans at least: its least length, and one for a length under one.</summary>
	private static int Length(DreadInput input, int e) => Math.Min(Math.Max(1, input.EdgeMinLength[e]), MostRank);

	/// <summary><paramref name="rank"/> and <paramref name="length"/> more, held under <see cref="MostRank"/>.</summary>
	private static int Step(int rank, int length) => rank > MostRank - length ? MostRank : rank + length;

	/// <summary>Gives each node the rank of its class's first node.</summary>
	private static void Spread(DreadScratch scratch, int n)
	{
		var rank = scratch.NodeRank;
		var cls = scratch.NodeClass;
		for (var v = 0; v < n; v++)
		{
			scratch.Check.Tick();
			rank[v] = rank[cls[v]];
		}
	}

	/// <summary>Whether node <paramref name="v"/> is the only node of its class.</summary>
	private static bool Alone(DreadScratch scratch, int v) => scratch.NodeClass[v] == v && scratch.ClassNext[v] < 0;
}
