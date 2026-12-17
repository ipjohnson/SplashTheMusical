namespace SplashTheMusical.Layout.DeathRattleDazzle;

/// <summary>
/// The blocks the order search moves. Each rank has a top list of blocks, each a loose item or the band of an outermost
/// group, and each band has a list of its own items and the bands of its groups in each rank it spans. A rank's order is
/// its top list with each band laid out as its top border, its list and its bottom border, so nothing foreign lies
/// inside a group's frame.
/// </summary>
/// <remarks>
/// <para>
/// It is the part of <c>LayeredLayout.Layout</c> in the research code of ipjohnson/SplashTheMusical#824 from the comment
/// that begins "Each rank is a list of blocks", with the start order: a top list by the key of each block, a band's key
/// being the least key of its nodes, and a band's list by item key, each with ties broken by the block's number. A band
/// that moves as one block follows the idea of compound graph layout, such as Sander, "Layout of compound directed
/// graphs", 1996, and not that paper's method. The research code cites the paper from memory, and the citation should
/// be checked before it is relied on. The lists and the start order are the research code's own. A band as a block of
/// its parent band's list, at every depth, is our own, and gives the research code's lists when no group is nested.
/// When frames are kept clear, <see cref="DreadGroupOrder"/> gives the bands their keys before the lists are sorted, and
/// <see cref="DreadSides"/> moves each item to its gap after.
/// </para>
/// <para>
/// The research code keeps a list per rank and per rank and group, and a flattened list per rank. Here every list is a
/// run of <see cref="DreadScratch.Blocks"/>, in the research code's order of its lists, and the flattened ranks are
/// runs of <see cref="DreadScratch.RankItems"/>, with <see cref="DreadScratch.ItemPlace"/> as the research code's
/// <c>pos</c>.
/// </para>
/// </remarks>
internal static class DreadBlocks
{
	public static void Run(DreadScratch scratch)
	{
		if (scratch.ClearFrames)
		{
			DreadGroupOrder.Run(scratch);
		}
		var ranks = scratch.RankCount;
		var bands = scratch.BandCount;
		var items = scratch.ItemCount;
		scratch.TopList = DreadScratch.Ints(scratch.TopList, ranks);
		scratch.InnerList = DreadScratch.Ints(scratch.InnerList, ranks * bands);
		var lists = 0;
		for (var r = 0; r < ranks; r++)
		{
			lists++;
			for (var b = 0; b < bands; b++)
			{
				lists += Spans(scratch, b, r) ? 1 : 0;
			}
		}

		scratch.ListStart = DreadScratch.Ints(scratch.ListStart, lists + 1);
		scratch.ListRank = DreadScratch.Ints(scratch.ListRank, lists);
		scratch.ListCount = lists;
		var listStart = scratch.ListStart;
		var l = 0;
		for (var r = 0; r < ranks; r++)
		{
			scratch.TopList[r] = l;
			scratch.ListRank[l++] = r;
			for (var b = 0; b < bands; b++)
			{
				if (Spans(scratch, b, r))
				{
					scratch.InnerList[r * bands + b] = l;
					scratch.ListRank[l++] = r;
				}
				else
				{
					scratch.InnerList[r * bands + b] = -1;
				}
			}
		}

		// The lists' sizes, then their starts, which count on while the blocks are placed and step back one list after.
		Array.Clear(listStart, 0, lists + 1);
		for (var r = 0; r < ranks; r++)
		{
			for (var b = 0; b < bands; b++)
			{
				if (Spans(scratch, b, r))
				{
					listStart[ParentList(scratch, b, r) + 1]++;
				}
			}
		}

		for (var i = 0; i < items; i++)
		{
			scratch.Check.Tick();
			if (!IsBorder(scratch, i))
			{
				listStart[ListOf(scratch, i) + 1]++;
			}
		}

		var longestList = 0;
		for (var k = 0; k < lists; k++)
		{
			scratch.Check.Tick();
			longestList = Math.Max(longestList, listStart[k + 1]);
			listStart[k + 1] += listStart[k];
		}

		scratch.Blocks = DreadScratch.Ints(scratch.Blocks, listStart[lists]);
		var blocks = scratch.Blocks;
		for (var r = 0; r < ranks; r++)
		{
			for (var b = 0; b < bands; b++)
			{
				if (Spans(scratch, b, r))
				{
					blocks[listStart[ParentList(scratch, b, r)]++] = -(b + 1);
				}
			}
		}

		for (var i = 0; i < items; i++)
		{
			scratch.Check.Tick();
			if (!IsBorder(scratch, i))
			{
				blocks[listStart[ListOf(scratch, i)]++] = i;
			}
		}

		for (var k = lists; k > 0; k--)
		{
			listStart[k] = listStart[k - 1];
		}

		listStart[0] = 0;
		scratch.SortBlocks = DreadScratch.Ints(scratch.SortBlocks, longestList);
		scratch.SortKeys = DreadScratch.Doubles(scratch.SortKeys, longestList);
		for (var k = 0; k < lists; k++)
		{
			scratch.Check.Tick();
			var start = listStart[k];
			var count = listStart[k + 1] - start;
			for (var i = 0; i < count; i++)
			{
				var block = blocks[start + i];
				scratch.SortBlocks[i] = block;
				scratch.SortKeys[i] = block >= 0 ? scratch.ItemKey[block] : scratch.BandKey[-block - 1];
			}

			DreadSort.Sort(scratch.SortBlocks, scratch.SortKeys, count, true);
			Array.Copy(scratch.SortBlocks, 0, blocks, start, count);
		}

		if (scratch.ClearFrames)
		{
			DreadSides.Run(scratch);
		}

		scratch.FlattenList = DreadScratch.Ints(scratch.FlattenList, bands + 1);
		scratch.FlattenAt = DreadScratch.Ints(scratch.FlattenAt, bands + 1);
		scratch.FlattenSlot = DreadScratch.Ints(scratch.FlattenSlot, bands + 1);
		SegmentsOfRanks(scratch);
		scratch.RankStart = DreadScratch.Ints(scratch.RankStart, ranks + 1);
		scratch.RankItems = DreadScratch.Ints(scratch.RankItems, items);
		scratch.ItemPlace = DreadScratch.Ints(scratch.ItemPlace, items);
		var rankStart = scratch.RankStart;
		Array.Clear(rankStart, 0, ranks + 1);
		for (var i = 0; i < items; i++)
		{
			scratch.Check.Tick();
			rankStart[scratch.ItemRank[i] + 1]++;
		}

		for (var r = 0; r < ranks; r++)
		{
			rankStart[r + 1] += rankStart[r];
		}

		Flatten(scratch);
	}

	/// <summary>Writes the items of rank <paramref name="r"/> in the order of its lists, and their places.</summary>
	public static void FlattenRank(DreadScratch scratch, int r)
	{
		var rankItems = scratch.RankItems;
		var first = scratch.RankStart[r];
		var at = Lay(scratch, scratch.TopList[r], -1, r, rankItems, first);
		for (var i = first; i < at; i++)
		{
			scratch.ItemPlace[rankItems[i]] = i - first;
		}
	}

	public static void Flatten(DreadScratch scratch)
	{
		for (var r = 0; r < scratch.RankCount; r++)
		{
			FlattenRank(scratch, r);
		}
	}

	/// <summary>
	/// Writes the items of <paramref name="block"/> of rank <paramref name="r"/> to <paramref name="into"/> and gives
	/// their count: the item itself, or a band's top border, its own items and bands and its bottom border.
	/// </summary>
	public static int ItemsOf(DreadScratch scratch, int block, int r, int[] into)
	{
		if (block >= 0)
		{
			into[0] = block;
			return 1;
		}

		var slot = r * scratch.BandCount - block - 1;
		return Lay(scratch, scratch.InnerList[slot], slot, r, into, 0);
	}

	/// <summary>The list that holds item <paramref name="item"/>, which is not a border item.</summary>
	public static int ListOf(DreadScratch scratch, int item)
	{
		var band = scratch.ItemBand[item];
		var r = scratch.ItemRank[item];
		return band >= 0 ? scratch.InnerList[r * scratch.BandCount + band] : scratch.TopList[r];
	}

	/// <summary>
	/// Moves the block at <paramref name="from"/> of the list that starts at <paramref name="start"/> to
	/// <paramref name="to"/>, as a removal and an insertion do, so the blocks between keep their order.
	/// </summary>
	public static void Move(int[] blocks, int start, int from, int to)
	{
		var block = blocks[start + from];
		if (from < to)
		{
			for (var x = start + from; x < start + to; x++)
			{
				blocks[x] = blocks[x + 1];
			}
		}
		else
		{
			for (var x = start + from; x > start + to; x--)
			{
				blocks[x] = blocks[x - 1];
			}
		}

		blocks[start + to] = block;
	}

	private static void SegmentsOfRanks(DreadScratch scratch)
	{
		var ranks = scratch.RankCount;
		var segments = scratch.SegmentCount;
		scratch.RankSegmentStart = DreadScratch.Ints(scratch.RankSegmentStart, ranks + 1);
		scratch.RankSegments = DreadScratch.Ints(scratch.RankSegments, segments);
		var start = scratch.RankSegmentStart;
		Array.Clear(start, 0, ranks + 1);
		for (var s = 0; s < segments; s++)
		{
			start[scratch.ItemRank[scratch.SegmentFrom[s]] + 1]++;
		}

		for (var r = 0; r < ranks; r++)
		{
			start[r + 1] += start[r];
		}

		for (var s = 0; s < segments; s++)
		{
			scratch.RankSegments[start[scratch.ItemRank[scratch.SegmentFrom[s]]]++] = s;
		}

		for (var r = ranks; r > 0; r--)
		{
			start[r] = start[r - 1];
		}

		start[0] = 0;
	}

	/// <summary>
	/// Writes the items of <paramref name="list"/> of rank <paramref name="r"/> to <paramref name="into"/> from
	/// <paramref name="at"/>, each band's between its borders, and gives where they end. When <paramref name="slot"/> is
	/// a band's slot, the list is that band's and its borders are written around it. The bands within bands are walked
	/// with a stack, so a deep nesting needs no deep call.
	/// </summary>
	private static int Lay(DreadScratch scratch, int list, int slot, int r, int[] into, int at)
	{
		var blocks = scratch.Blocks;
		var listStart = scratch.ListStart;
		var lists = scratch.FlattenList;
		var places = scratch.FlattenAt;
		var slots = scratch.FlattenSlot;
		var bands = scratch.BandCount;
		if (slot >= 0)
		{
			into[at++] = scratch.BorderTop[slot];
		}

		var depth = 0;
		lists[0] = list;
		places[0] = listStart[list];
		slots[0] = slot;
		while (depth >= 0)
		{
			var x = places[depth];
			if (x == listStart[lists[depth] + 1])
			{
				if (slots[depth] >= 0)
				{
					into[at++] = scratch.BorderBottom[slots[depth]];
				}

				depth--;
				continue;
			}

			places[depth] = x + 1;
			var block = blocks[x];
			if (block >= 0)
			{
				into[at++] = block;
				continue;
			}

			var inner = r * bands - block - 1;
			into[at++] = scratch.BorderTop[inner];
			depth++;
			lists[depth] = scratch.InnerList[inner];
			places[depth] = listStart[lists[depth]];
			slots[depth] = inner;
		}

		return at;
	}

	/// <summary>The list that holds the block of band <paramref name="b"/> in rank <paramref name="r"/>: its parent's, or the rank's top list.</summary>
	private static int ParentList(DreadScratch scratch, int b, int r)
	{
		var parent = scratch.BandParent[b];
		return parent >= 0 ? scratch.InnerList[r * scratch.BandCount + parent] : scratch.TopList[r];
	}

	private static bool IsBorder(DreadScratch scratch, int item) =>
		scratch.ItemKind[item] == DreadItemKind.Top || scratch.ItemKind[item] == DreadItemKind.Bottom;

	private static bool Spans(DreadScratch scratch, int band, int r) =>
		r >= scratch.BandFirst[band] && r <= scratch.BandLast[band];
}
