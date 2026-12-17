namespace SplashTheMusical.Layout.DeathRattleDazzle;

/// <summary>
/// The swap rule: two edges that leave one node side by side and cross further on trade places from the node up to the
/// crossing, and two that enter one node trade places from the crossing on. No single move of the order search finds
/// this, because moving one item only moves the crossing along. A trade is kept when the cost falls.
/// </summary>
/// <remarks>
/// <para>
/// It is the part of <c>LayeredLayout.Layout</c> in the research code of ipjohnson/SplashTheMusical#824 that follows the
/// order search, and the rule is the research code's own. No paper is behind it. It trades only dummy items of one list,
/// so it never moves a node or takes an item out of its band.
/// </para>
/// <para>
/// It runs in rounds of at most 100. A round looks at each edge, and at the later edges that share its tail or its head
/// in edge order, the tail's first, and ends at the first trade it keeps. It stops when a round keeps no trade or a limit
/// of <see cref="DreadOptions"/> is reached. A trade changes a few ranks, so only the channels beside them are counted
/// again, and the cost carries on from <see cref="DreadScratch.OrderCost"/>, which the order search left.
/// </para>
/// </remarks>
internal static class DreadSwapRule
{
	public static void Run(DreadInput input, DreadScratch scratch, DreadOptions options)
	{
		var n = input.NodeCount;
		var m = input.EdgeCount;
		var ranks = scratch.RankCount;
		scratch.HeadStart = DreadScratch.Ints(scratch.HeadStart, n + 1);
		scratch.HeadEdges = DreadScratch.Ints(scratch.HeadEdges, m);
		scratch.FreshCost = DreadScratch.Doubles(scratch.FreshCost, ranks);
		scratch.Marked = DreadScratch.Bools(scratch.Marked, ranks + 1);
		scratch.Touched = DreadScratch.Ints(scratch.Touched, ranks);
		scratch.Affected = DreadScratch.Ints(scratch.Affected, ranks + 1);
		Array.Clear(scratch.Marked, 0, ranks + 1);
		var headStart = scratch.HeadStart;
		Array.Clear(headStart, 0, n + 1);
		for (var e = 0; e < m; e++)
		{
			scratch.Check.Tick();
			if (!scratch.EdgeSkipped[e])
			{
				headStart[scratch.EdgeHead[e] + 1]++;
			}
		}

		for (var v = 0; v < n; v++)
		{
			headStart[v + 1] += headStart[v];
		}

		for (var e = 0; e < m; e++)
		{
			scratch.Check.Tick();
			if (!scratch.EdgeSkipped[e])
			{
				scratch.HeadEdges[headStart[scratch.EdgeHead[e]]++] = e;
			}
		}

		for (var v = n; v > 0; v--)
		{
			headStart[v] = headStart[v - 1];
		}

		headStart[0] = 0;
		var checks = options.Checks(scratch.ItemCount);
		var trades = options.Trades(scratch.ItemCount);
		var compares = options.Compares(scratch.ItemCount);
		for (var round = 0; round < 100 && Uncross(scratch, checks, trades, compares, m); round++)
		{
		}
	}

	/// <summary>Looks for a trade that lowers the cost, keeps the first it finds and tells whether it found one.</summary>
	private static bool Uncross(DreadScratch scratch, long checks, long trades, long compares, int m)
	{
		var tailStart = scratch.TailStart;
		var tailEdges = scratch.TailEdges;
		var headStart = scratch.HeadStart;
		var headEdges = scratch.HeadEdges;
		for (var e1 = 0; e1 < m; e1++)
		{
			if (scratch.EdgeSkipped[e1])
			{
				continue;
			}

			var a = scratch.EdgeTail[e1];
			var b = scratch.EdgeHead[e1];
			var i = IndexOf(tailEdges, tailStart[a], tailStart[a + 1], e1) + 1;
			var j = IndexOf(headEdges, headStart[b], headStart[b + 1], e1) + 1;
			var iEnd = tailStart[a + 1];
			var jEnd = headStart[b + 1];
			while (i < iEnd || j < jEnd)
			{
				scratch.Check.Tick();
				scratch.Checked++;
				if (scratch.Checked > checks || scratch.Trades >= trades || scratch.Compared > compares)
				{
					return false;
				}

				var fromSource = j >= jEnd || (i < iEnd && tailEdges[i] <= headEdges[j]);
				var e2 = fromSource ? tailEdges[i++] : headEdges[j++];
				if (TryTrade(scratch, e1, e2, fromSource))
				{
					return true;
				}
			}
		}

		return false;
	}

	/// <summary>
	/// Trades the items of <paramref name="e1"/> and <paramref name="e2"/> from their shared end up to where they cross,
	/// and keeps the trade when the cost falls. Gives whether it kept one.
	/// </summary>
	private static bool TryTrade(DreadScratch scratch, int e1, int e2, bool fromSource)
	{
		var place = scratch.ItemPlace;
		var length = Math.Min(scratch.ChainStart[e1 + 1] - scratch.ChainStart[e1], scratch.ChainStart[e2 + 1] - scratch.ChainStart[e2]);
		var first = Math.Sign(place[PathItem(scratch, e1, 0, fromSource)] - place[PathItem(scratch, e2, 0, fromSource)]);
		var flip = -1;
		for (var k = 1; first != 0 && k < length; k++)
		{
			var sign = Math.Sign(place[PathItem(scratch, e1, k, fromSource)] - place[PathItem(scratch, e2, k, fromSource)]);
			if (sign == 0)
			{
				break;
			}

			if (sign != first)
			{
				flip = k;
				break;
			}
		}

		if (flip < 0)
		{
			return false;
		}

		var traded = 0;
		var whole = true;
		for (var k = 0; k < flip && whole; k++)
		{
			var x = PathItem(scratch, e1, k, fromSource);
			var y = PathItem(scratch, e2, k, fromSource);
			whole = scratch.ItemKind[x] == DreadItemKind.Dummy && scratch.ItemKind[y] == DreadItemKind.Dummy && Trade(scratch, x, y);
			traded += whole ? 1 : 0;
		}

		if (!whole)
		{
			Undo(scratch, e1, e2, fromSource, traded);
			return false;
		}

		scratch.Trades++;
		var touched = scratch.Touched;
		var affected = scratch.Affected;
		var marked = scratch.Marked;
		var affectedCount = 0;
		for (var k = 0; k < traded; k++)
		{
			var r = scratch.ItemRank[PathItem(scratch, e1, k, fromSource)];
			touched[k] = r;
			DreadBlocks.FlattenRank(scratch, r);
		}

		for (var t = 0; t < traded; t++)
		{
			for (var q = touched[t] - 1; q <= touched[t]; q++)
			{
				if (q >= 0 && !marked[q])
				{
					marked[q] = true;
					affected[affectedCount++] = q;
				}
			}
		}

		var best = scratch.OrderCost;
		var cost = best;
		for (var x = 0; x < affectedCount; x++)
		{
			var q = affected[x];
			marked[q] = false;
			scratch.FreshCost[q] = DreadCost.Channel(scratch, q);
			cost += scratch.FreshCost[q] - scratch.ChannelCost[q];
		}

		if (cost < best - 1e-9)
		{
			scratch.OrderCost = cost;
			for (var x = 0; x < affectedCount; x++)
			{
				scratch.ChannelCost[affected[x]] = scratch.FreshCost[affected[x]];
			}

			scratch.Swaps++;
			return true;
		}

		Undo(scratch, e1, e2, fromSource, traded);
		for (var t = 0; t < traded; t++)
		{
			DreadBlocks.FlattenRank(scratch, touched[t]);
		}

		return false;
	}

	/// <summary>Trades back the first <paramref name="traded"/> items of the two edges' paths.</summary>
	private static void Undo(DreadScratch scratch, int e1, int e2, bool fromSource, int traded)
	{
		for (var k = 0; k < traded; k++)
		{
			Trade(scratch, PathItem(scratch, e1, k, fromSource), PathItem(scratch, e2, k, fromSource));
		}
	}

	/// <summary>
	/// The item <paramref name="k"/> steps along edge <paramref name="e"/> from its tail, or from its head when
	/// <paramref name="fromSource"/> is not set, not counting the end it starts from.
	/// </summary>
	private static int PathItem(DreadScratch scratch, int e, int k, bool fromSource) =>
		fromSource ? scratch.SegmentTo[scratch.Chain[scratch.ChainStart[e] + k]] : scratch.SegmentFrom[scratch.Chain[scratch.ChainStart[e + 1] - 1 - k]];

	/// <summary>Swaps items <paramref name="x"/> and <paramref name="y"/> in their list, when they share one.</summary>
	private static bool Trade(DreadScratch scratch, int x, int y)
	{
		var list = DreadBlocks.ListOf(scratch, x);
		if (list != DreadBlocks.ListOf(scratch, y))
		{
			return false;
		}

		var start = scratch.ListStart[list];
		var end = scratch.ListStart[list + 1];
		var i = IndexOf(scratch.Blocks, start, end, x);
		var j = IndexOf(scratch.Blocks, start, end, y);
		if (i < 0 || j < 0)
		{
			return false;
		}

		scratch.Blocks[i] = y;
		scratch.Blocks[j] = x;
		return true;
	}

	/// <summary>The index of <paramref name="value"/> in <paramref name="array"/> from <paramref name="start"/> to before <paramref name="end"/>, or -1.</summary>
	private static int IndexOf(int[] array, int start, int end, int value)
	{
		for (var x = start; x < end; x++)
		{
			if (array[x] == value)
			{
				return x;
			}
		}

		return -1;
	}
}
