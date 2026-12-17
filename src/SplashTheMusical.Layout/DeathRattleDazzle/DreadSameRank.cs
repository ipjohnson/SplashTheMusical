namespace SplashTheMusical.Layout.DeathRattleDazzle;

/// <summary>
/// The layered path's same-rank order: after the order search, the first node of each pair that shares a rank lies before
/// the second in the rank. The rank stage has put the two in one rank, and this stage moves blocks until each pair is in
/// its order or the rounds run out.
/// </summary>
/// <remarks>
/// <para>
/// The research code of ipjohnson/SplashTheMusical#824 has no such pair. The stage is our own, and no paper is behind it.
/// It runs after the search and the swap rule, so the crossings they count are those of an order the pairs may then
/// change, and a graph with no pair is not touched.
/// </para>
/// <para>
/// The two nodes of a pair are blocks of one list only when they lie in the same band. Otherwise the blocks that hold
/// them in the list of their deepest common band, or the rank's top list, are put in the pair's order. Only a block that
/// is a node moves, to just before or just after the other block, so no band passes another and a frame keeps one side
/// of another in every rank. A pair whose nodes lie in two groups side by side keeps the groups' order and may not hold.
/// Pairs that ask for both orders of two nodes cannot all hold either, so the rounds stop after one more than there are
/// pairs.
/// </para>
/// </remarks>
internal static class DreadSameRank
{
	public static void Run(DreadInput input, DreadScratch scratch)
	{
		var pairs = input.SameRankCount;
		for (var round = 0; round <= pairs; round++)
		{
			var moved = false;
			for (var p = 0; p < pairs; p++)
			{
				scratch.Check.Tick();
				moved = Hold(scratch, scratch.NodeItem[input.SameRankFirst[p]], scratch.NodeItem[input.SameRankSecond[p]]) || moved;
			}

			if (!moved)
			{
				return;
			}
		}
	}

	/// <summary>Puts item <paramref name="a"/> before item <paramref name="b"/> in their rank, and gives whether it moved a block.</summary>
	private static bool Hold(DreadScratch scratch, int a, int b)
	{
		var r = scratch.ItemRank[a];
		if (a == b || r != scratch.ItemRank[b] || scratch.ItemPlace[a] < scratch.ItemPlace[b])
		{
			return false;
		}

		var common = Common(scratch, scratch.ItemBand[a], scratch.ItemBand[b]);
		var blockA = BlockIn(scratch, a, common);
		var blockB = BlockIn(scratch, b, common);
		if (blockA == blockB)
		{
			return false;
		}

		// Only an item moves, so no band passes another and the bands keep one order in every rank.
		if (blockA >= 0)
		{
			return Move(scratch, r, common, blockA, blockB, true);
		}

		return blockB >= 0 && Move(scratch, r, common, blockB, blockA, false);
	}

	/// <summary>
	/// Moves item block <paramref name="moving"/> to just before, or just after, block <paramref name="other"/> in the list
	/// of band <paramref name="common"/>, or the top list, of rank <paramref name="r"/>, when it is on the wrong side, and
	/// gives whether it did.
	/// </summary>
	private static bool Move(DreadScratch scratch, int r, int common, int moving, int other, bool before)
	{
		var list = common >= 0 ? scratch.InnerList[r * scratch.BandCount + common] : scratch.TopList[r];
		var start = scratch.ListStart[list];
		var count = scratch.ListStart[list + 1] - start;
		var at = -1;
		var to = -1;
		for (var x = 0; x < count; x++)
		{
			scratch.Check.Tick();
			var block = scratch.Blocks[start + x];
			at = block == moving ? x : at;
			to = block == other ? x : to;
		}

		if (at < 0 || to < 0 || (before ? at < to : at > to))
		{
			return false;
		}

		DreadBlocks.Move(scratch.Blocks, start, at, to);
		DreadBlocks.FlattenRank(scratch, r);
		return true;
	}

	/// <summary>The block that holds <paramref name="item"/> in the list of band <paramref name="common"/>, or of its rank's top list for -1.</summary>
	private static int BlockIn(DreadScratch scratch, int item, int common)
	{
		var band = scratch.ItemBand[item];
		if (band == common)
		{
			return item;
		}

		while (scratch.BandParent[band] != common)
		{
			scratch.Check.Tick();
			band = scratch.BandParent[band];
		}

		return -(band + 1);
	}

	/// <summary>The deepest band that holds both <paramref name="x"/> and <paramref name="y"/>, or -1.</summary>
	private static int Common(DreadScratch scratch, int x, int y)
	{
		for (var p = x; p >= 0; p = scratch.BandParent[p])
		{
			for (var q = y; q >= 0; q = scratch.BandParent[q])
			{
				scratch.Check.Tick();
				if (p == q)
				{
					return p;
				}
			}
		}

		return -1;
	}
}
