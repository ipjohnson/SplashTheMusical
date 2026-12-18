namespace SplashTheMusical.Layout.DeathRattleDazzle;

/// <summary>
/// The start order of a crowded graph: each rank in turn is sorted by where its blocks' neighbours sit in the rank
/// before it, down and then up, twelve times, and the order of least cost is kept. It is cheap, so the search that
/// follows has less to do and gets a smaller allowance of steps.
/// </summary>
/// <remarks>
/// <para>
/// It is the part of <c>LayeredLayout.Layout</c> in the research code of ipjohnson/SplashTheMusical#824 that runs when a
/// graph has more than <see cref="DreadOptions.CrowdedItems"/> items. Sorting by the mean place of the neighbours is the
/// barycentric method of Sugiyama, Tagawa and Toda, "Methods for visual understanding of hierarchical system
/// structures", IEEE Transactions on Systems, Man, and Cybernetics 11(2), 1981, as section 3 of Gansner, Koutsofios,
/// North and Vo, 1993, credits it. Sweeping the ranks down and up in turn is the scheme that section describes. The
/// twelve sweeps, the rule for a block with no neighbour on that side and the tie term are the research code's own.
/// </para>
/// <para>
/// A block with no neighbour on that side keeps its share of the way along the rank. Each key gains its place times
/// 1e-7, and the research code sorts with .NET's unstable sort, which <see cref="DreadSort"/> repeats, so keys that are
/// still equal end in the research code's order.
/// </para>
/// </remarks>
internal static class DreadSweeps
{
	/// <summary>Runs the sweeps from the order of cost <paramref name="best"/>, and gives the cost of the order it keeps.</summary>
	public static double Run(DreadScratch scratch, double best)
	{
		var total = scratch.ListStart[scratch.ListCount];
		scratch.KeptBlocks = DreadScratch.Ints(scratch.KeptBlocks, total);
		Array.Copy(scratch.Blocks, scratch.KeptBlocks, total);
		for (var sweep = 0; sweep < 12; sweep++)
		{
			Sweep(scratch, sweep % 2 == 0);
			scratch.Sweeps++;
			var cost = DreadCost.Full(scratch);
			if (cost < best - 1e-9)
			{
				best = cost;
				Array.Copy(scratch.Blocks, scratch.KeptBlocks, total);
			}
		}

		Array.Copy(scratch.KeptBlocks, scratch.Blocks, total);
		return DreadCost.Full(scratch);
	}

	private static void Sweep(DreadScratch scratch, bool down)
	{
		var ranks = scratch.RankCount;
		var blocks = scratch.Blocks;
		var sortBlocks = scratch.SortBlocks;
		var sortKeys = scratch.SortKeys;
		for (var step = 1; step < ranks; step++)
		{
			var r = down ? step : ranks - 1 - step;
			for (var l = 0; l < scratch.ListCount; l++)
			{
				scratch.Check.Tick();
				var start = scratch.ListStart[l];
				var count = scratch.ListStart[l + 1] - start;
				if (scratch.ListRank[l] != r || count < 2)
				{
					continue;
				}

				for (var i = 0; i < count; i++)
				{
					sortBlocks[i] = blocks[start + i];
					sortKeys[i] = Middle(scratch, blocks[start + i], r, down, i, count) + i * 1e-7;
				}

				DreadSort.Sort(sortBlocks, sortKeys, count, false);
				Array.Copy(sortBlocks, 0, blocks, start, count);
			}

			DreadBlocks.FlattenRank(scratch, r);
		}
	}

	/// <summary>
	/// The mean place of the neighbours of <paramref name="block"/> in the rank before <paramref name="r"/>, or in the
	/// rank after it when <paramref name="fromPrevious"/> is not set. A block with none keeps its share of the way along.
	/// </summary>
	private static double Middle(DreadScratch scratch, int block, int r, bool fromPrevious, int index, int count)
	{
		var upper = scratch.Upper;
		var items = DreadBlocks.ItemsOf(scratch, block, r, upper);
		var place = scratch.ItemPlace;
		var sum = 0.0;
		var seen = 0;
		for (var x = 0; x < items; x++)
		{
			var it = upper[x];
			if (fromPrevious)
			{
				for (var n = scratch.ItemInStart[it]; n < scratch.ItemInStart[it + 1]; n++)
				{
					sum += place[scratch.SegmentFrom[scratch.ItemIn[n]]];
					seen++;
				}
			}
			else
			{
				for (var o = scratch.ItemOutStart[it]; o < scratch.ItemOutStart[it + 1]; o++)
				{
					sum += place[scratch.SegmentTo[scratch.ItemOut[o]]];
					seen++;
				}
			}
		}

		var neighbour = fromPrevious ? r - 1 : r + 1;
		var other = scratch.RankStart[neighbour + 1] - scratch.RankStart[neighbour];
		return seen > 0 ? sum / seen : count > 1 ? (double)index / (count - 1) * Math.Max(other - 1, 0) : 0;
	}
}
