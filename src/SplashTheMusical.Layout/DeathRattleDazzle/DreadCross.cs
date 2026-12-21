namespace SplashTheMusical.Layout.DeathRattleDazzle;

/// <summary>
/// The layered path's cross coordinates: where each item lies across its rank. Each rank is stacked, each band is
/// pushed on until its borders line up across its ranks, and then each item slides toward the median of what it joins,
/// as far as its neighbours leave room, while the dummies of one long edge move to one line together. A band inside a
/// band lies between its parent's borders, so its parent's frame holds its own.
/// </summary>
/// <remarks>
/// <para>
/// It is the part of <c>LayeredLayout.Layout</c> in the research code of ipjohnson/SplashTheMusical#824 that follows the
/// ports, up to the flow coordinates. Placing an item at the median of its neighbours is the heuristic of section 4.1,
/// <c>medianpos</c>, of Gansner, Koutsofios, North and Vo, "A technique for drawing directed graphs", IEEE Transactions
/// on Software Engineering 19(3), 1993, which that paper then replaces with an optimal placement by network simplex.
/// The gaps, the band alignment, the order of the slides and the straightening of a long edge are the research code's
/// own. The stage is simple, and it is why few edges come out straight, which #824 lists among the known faults.
/// </para>
/// <para>
/// The research code sorts what an item's segments ask for with .NET's sort of doubles, and so does this, with
/// <c>Array.Sort</c>, which InauguralSwim writes as a port of .NET's introsort. The segments are read in the order of
/// <see cref="DreadScratch.PortIn"/> and <see cref="DreadScratch.PortOut"/>, which is the research code's order after
/// its port stage sorted them in place.
/// </para>
/// <para>
/// When a border moves to line up, the research code moves every later item of its rank by the same shift, even an item
/// that already had room, and over the rounds the shifts pile up, so a frame ran far past its last node. Here each later
/// item moves only as far as its gap to the item before it needs, which is our own.
/// </para>
/// <para>
/// The research code aligns the bands in 50 rounds. Here the rounds stop at the first that moves nothing, because each
/// round after it would read what it read and move nothing either. Nested
/// bands may need more than 50 rounds, because a push of an outer border passes on to the borders inside it, so the
/// most rounds is the larger of 50 and two for each band, which is our own.
/// </para>
/// </remarks>
internal static class DreadCross
{
	/// <summary>The gap before a band's top border, and after its bottom border.</summary>
	public const double BandGap = 30;

	/// <summary>The gap inside a band, between a border and the band's own items.</summary>
	public const double BorderGap = 4;

	/// <summary>The gap between a dummy and a node.</summary>
	private const double DummyGap = 22;

	public static void Run(DreadInput input, DreadScratch scratch)
	{
		var items = scratch.ItemCount;
		var ranks = scratch.RankCount;
		scratch.ItemStart = DreadScratch.Doubles(scratch.ItemStart, items);
		var start = scratch.ItemStart;
		var rankItems = scratch.RankItems;
		var rankStart = scratch.RankStart;
		for (var r = 0; r < ranks; r++)
		{
			for (var x = rankStart[r]; x < rankStart[r + 1]; x++)
			{
				scratch.Check.Tick();
				var item = rankItems[x];
				start[item] = x == rankStart[r] ? 0 : End(scratch, rankItems[x - 1]) + Gap(input, scratch, rankItems[x - 1], item);
			}
		}

		// A round that moves nothing leaves what the next round reads as it was, so the rounds after it would move nothing.
		// Nested bands may need more rounds than the research code's 50, one for each border a push passes on to.
		var rounds = Math.Max(50, 2 * scratch.BandCount + 2);
		for (var round = 0; round < rounds; round++)
		{
			var moved = Align(input, scratch, scratch.BorderTop);
			moved = Align(input, scratch, scratch.BorderBottom) || moved;
			if (!moved)
			{
				break;
			}
		}

		var most = 0;
		for (var i = 0; i < items; i++)
		{
			scratch.Check.Tick();
			most = Math.Max(most, scratch.ItemInStart[i + 1] - scratch.ItemInStart[i]);
			most = Math.Max(most, scratch.ItemOutStart[i + 1] - scratch.ItemOutStart[i]);
		}

		scratch.Wanted = DreadScratch.Doubles(scratch.Wanted, most);
		for (var round = 0; round < 12; round++)
		{
			Straighten(input, scratch);
			for (var r = 1; r < ranks; r++)
			{
				Slide(input, scratch, r, true, round % 2 == 0);
				Slide(input, scratch, r, true, round % 2 != 0);
			}

			for (var r = ranks - 2; r >= 0; r--)
			{
				Slide(input, scratch, r, false, round % 2 == 0);
				Slide(input, scratch, r, false, round % 2 != 0);
			}
		}

		Straighten(input, scratch);
	}

	/// <summary>The centre of <paramref name="item"/> across its rank.</summary>
	public static double Centre(DreadScratch scratch, int item) => scratch.ItemStart[item] + scratch.ItemBreadth[item] / 2;

	/// <summary>Where <paramref name="item"/> ends across its rank.</summary>
	public static double End(DreadScratch scratch, int item) => scratch.ItemStart[item] + scratch.ItemBreadth[item];

	/// <summary>Whether <paramref name="item"/> is a node of <see cref="DreadHolds.NodePin"/>, which stands a pitch from the next.</summary>
	private static bool Pinned(DreadScratch scratch, int item) =>
		scratch.Holds is not null && scratch.Holds.NodePin is not null && scratch.ItemKind[item] == DreadItemKind.Node && scratch.Holds.NodePin[scratch.ItemNode[item]] != 0;

	/// <summary>The least room between <paramref name="a"/> and <paramref name="b"/>, which follows it in its rank.</summary>
	private static double Gap(DreadInput input, DreadScratch scratch, int a, int b)
	{
		var kindA = scratch.ItemKind[a];
		var kindB = scratch.ItemKind[b];
		return kindB == DreadItemKind.Top ? BandGap
			: kindA == DreadItemKind.Top ? BorderGap
			: kindB == DreadItemKind.Bottom ? BorderGap
			: kindA == DreadItemKind.Bottom ? BandGap
			: kindA == DreadItemKind.Dummy && kindB == DreadItemKind.Dummy ? input.Pitch
			: kindA == DreadItemKind.Dummy || kindB == DreadItemKind.Dummy ? DummyGap
			: Pinned(scratch, a) && Pinned(scratch, b) ? input.Pitch
			: input.NodeGap;
	}

	/// <summary>
	/// Pushes each band's border of <paramref name="border"/> on to the furthest place that border has in any of the
	/// band's ranks, and each item after it in its rank only as far as its gap to the item before it needs, and gives
	/// whether it moved anything.
	/// </summary>
	private static bool Align(DreadInput input, DreadScratch scratch, int[] border)
	{
		var moved = false;
		var bands = scratch.BandCount;
		var start = scratch.ItemStart;
		for (var b = 0; b < bands; b++)
		{
			var line = double.NegativeInfinity;
			for (var r = scratch.BandFirst[b]; r <= scratch.BandLast[b]; r++)
			{
				scratch.Check.Tick();
				line = Math.Max(line, start[border[r * bands + b]]);
			}

			for (var r = scratch.BandFirst[b]; r <= scratch.BandLast[b]; r++)
			{
				scratch.Check.Tick();
				var item = border[r * bands + b];
				var delta = line - start[item];
				if (delta > 1e-9)
				{
					moved = true;
					start[item] = line;
					for (var x = scratch.RankStart[r] + scratch.ItemPlace[item] + 1; x < scratch.RankStart[r + 1]; x++)
					{
						scratch.Check.Tick();
						var before = scratch.RankItems[x - 1];
						var at = scratch.RankItems[x];
						var least = End(scratch, before) + Gap(input, scratch, before, at);
						if (start[at] >= least)
						{
							break;
						}

						start[at] = least;
					}
				}
			}
		}

		return moved;
	}

	/// <summary>
	/// Slides each item of rank <paramref name="r"/> that is not a border toward the median of where its segments from
	/// the rank before, or to the rank after, ask it to be, in the rank's order or against it.
	/// </summary>
	private static void Slide(DreadInput input, DreadScratch scratch, int r, bool fromPrevious, bool downward)
	{
		var first = scratch.RankStart[r];
		var count = scratch.RankStart[r + 1] - first;
		var rankItems = scratch.RankItems;
		var start = scratch.ItemStart;
		var wanted = scratch.Wanted;
		var segmentStart = fromPrevious ? scratch.ItemInStart : scratch.ItemOutStart;
		var segmentsOf = fromPrevious ? scratch.PortIn : scratch.PortOut;
		for (var step = 0; step < count; step++)
		{
			scratch.Check.Tick();
			var i = downward ? step : count - 1 - step;
			var item = rankItems[first + i];
			if (scratch.ItemKind[item] == DreadItemKind.Top || scratch.ItemKind[item] == DreadItemKind.Bottom)
			{
				continue;
			}

			var asked = 0;
			for (var x = segmentStart[item]; x < segmentStart[item + 1]; x++)
			{
				var s = segmentsOf[x];
				wanted[asked++] = fromPrevious
					? Centre(scratch, scratch.SegmentFrom[s]) + scratch.SegmentFromPort[s] - scratch.SegmentToPort[s]
					: Centre(scratch, scratch.SegmentTo[s]) + scratch.SegmentToPort[s] - scratch.SegmentFromPort[s];
			}

			if (asked == 0)
			{
				continue;
			}

			Array.Sort(wanted, 0, asked);
			var centre = asked % 2 == 1 ? wanted[asked / 2] : (wanted[asked / 2 - 1] + wanted[asked / 2]) / 2;
			var breadth = scratch.ItemBreadth[item];
			var low = i == 0 ? double.NegativeInfinity : End(scratch, rankItems[first + i - 1]) + Gap(input, scratch, rankItems[first + i - 1], item);
			var high = i == count - 1 ? double.PositiveInfinity : start[rankItems[first + i + 1]] - Gap(input, scratch, item, rankItems[first + i + 1]) - breadth;
			if (low <= high)
			{
				start[item] = Math.Clamp(centre - breadth / 2, low, high);
			}
		}
	}

	/// <summary>
	/// Moves the dummies of each edge that has any to one line together, when every rank they pass has room there: the
	/// line of the edge's port at its tail, or else at its head, or else as near the first as the room allows.
	/// </summary>
	private static void Straighten(DreadInput input, DreadScratch scratch)
	{
		var pitch = input.Pitch;
		var start = scratch.ItemStart;
		var rankItems = scratch.RankItems;
		var chain = scratch.Chain;
		for (var e = 0; e < input.EdgeCount; e++)
		{
			scratch.Check.Tick();
			var from = scratch.ChainStart[e];
			var count = scratch.ChainStart[e + 1] - from;
			if (count <= 1)
			{
				continue;
			}

			var low = double.NegativeInfinity;
			var high = double.PositiveInfinity;
			for (var k = 0; k + 1 < count; k++)
			{
				var item = scratch.SegmentTo[chain[from + k]];
				var r = scratch.ItemRank[item];
				var first = scratch.RankStart[r];
				var i = scratch.ItemPlace[item];
				var last = scratch.RankStart[r + 1] - first - 1;
				low = Math.Max(low, i == 0 ? double.NegativeInfinity : End(scratch, rankItems[first + i - 1]) + Gap(input, scratch, rankItems[first + i - 1], item));
				high = Math.Min(high, i == last ? double.PositiveInfinity : start[rankItems[first + i + 1]] - Gap(input, scratch, item, rankItems[first + i + 1]) - scratch.ItemBreadth[item]);
			}

			if (low > high)
			{
				continue;
			}

			var firstSegment = chain[from];
			var lastSegment = chain[from + count - 1];
			var fromSource = Centre(scratch, scratch.SegmentFrom[firstSegment]) + scratch.SegmentFromPort[firstSegment] - pitch / 2;
			var fromTarget = Centre(scratch, scratch.SegmentTo[lastSegment]) + scratch.SegmentToPort[lastSegment] - pitch / 2;
			var line = fromSource >= low && fromSource <= high ? fromSource
				: fromTarget >= low && fromTarget <= high ? fromTarget
				: Math.Clamp(fromSource, low, high);
			for (var k = 0; k + 1 < count; k++)
			{
				start[scratch.SegmentTo[chain[from + k]]] = line;
			}
		}
	}
}
