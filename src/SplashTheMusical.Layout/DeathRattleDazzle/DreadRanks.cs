namespace SplashTheMusical.Layout.DeathRattleDazzle;

/// <summary>
/// The layered path's rank stage: the longest path from a source, then each source moves next to its nearest target,
/// and the end points of an outermost band share the band's last rank. It also gives each band its first and last rank
/// and its key, from every node it holds at any depth.
/// </summary>
/// <remarks>
/// <para>
/// It is the part of <c>LayeredLayout.Layout</c> in the research code of ipjohnson/SplashTheMusical#824 that follows the
/// cycles. The longest path from a source is the plainest ranking of the layered method of Sugiyama, Tagawa and Toda,
/// "Methods for visual understanding of hierarchical system structures", 1981. The two adjustments are the research
/// code's own. The research code cites the paper from memory, and the citation should be checked before it is relied
/// on. The ranking makes more dummy items than a ranking that minimises edge length would, which is the main cost on
/// dense diagrams.
/// </para>
/// <para>
/// A source is a node no edge enters, and an end point is a node no edge leaves, both after the cycle stage turned its
/// edges and with the skipped edges left out. The research code has no least length of an edge and no pair of nodes
/// that share a rank, so this stage reads neither.
/// </para>
/// </remarks>
internal static class DreadRanks
{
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

		var rank = scratch.NodeRank;
		var tailStart = scratch.TailStart;
		var tailEdges = scratch.TailEdges;
		var head = scratch.EdgeHead;
		var indeg = scratch.InDegree;
		var waiting = scratch.Waiting;
		Array.Clear(rank, 0, n);
		Array.Clear(indeg, 0, n);
		Array.Clear(tailStart, 0, n + 1);
		for (var e = 0; e < m; e++)
		{
			scratch.Check.Tick();
			if (!scratch.EdgeSkipped[e])
			{
				tailStart[scratch.EdgeTail[e] + 1]++;
				indeg[head[e]]++;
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

		// The longest path from a source, with the sources queued in declared order.
		Array.Copy(indeg, waiting, n);
		var queue = scratch.Queue;
		var queued = 0;
		for (var i = 0; i < n; i++)
		{
			var v = scratch.NodeOrder[i];
			if (waiting[v] == 0)
			{
				queue[queued++] = v;
			}
		}

		for (var taken = 0; taken < queued; taken++)
		{
			scratch.Check.Tick();
			var v = queue[taken];
			for (var t = tailStart[v]; t < tailStart[v + 1]; t++)
			{
				var w = head[tailEdges[t]];
				rank[w] = Math.Max(rank[w], rank[v] + 1);
				if (--waiting[w] == 0)
				{
					queue[queued++] = w;
				}
			}
		}

		for (var v = 0; v < n; v++)
		{
			scratch.Check.Tick();
			if (indeg[v] == 0 && tailStart[v + 1] > tailStart[v])
			{
				var nearest = int.MaxValue;
				for (var t = tailStart[v]; t < tailStart[v + 1]; t++)
				{
					nearest = Math.Min(nearest, rank[head[tailEdges[t]]]);
				}

				rank[v] = nearest - 1;
			}
		}

		// The end points of an outermost band share the last rank of any of them, as the research code's bands, which are
		// the outermost groups, do.
		var sinkRank = scratch.BandSinkRank;
		Array.Fill(sinkRank, int.MinValue, 0, bands);
		for (var v = 0; v < n; v++)
		{
			scratch.Check.Tick();
			var b = DreadBands.Outermost(scratch, scratch.NodeBand[v]);
			if (b >= 0 && tailStart[v + 1] == tailStart[v])
			{
				sinkRank[b] = Math.Max(sinkRank[b], rank[v]);
			}
		}

		for (var v = 0; v < n; v++)
		{
			scratch.Check.Tick();
			var b = DreadBands.Outermost(scratch, scratch.NodeBand[v]);
			if (b >= 0 && tailStart[v + 1] == tailStart[v])
			{
				rank[v] = sinkRank[b];
			}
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
}
