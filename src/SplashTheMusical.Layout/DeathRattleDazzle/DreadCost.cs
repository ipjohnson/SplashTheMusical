namespace SplashTheMusical.Layout.DeathRattleDazzle;

/// <summary>
/// The cost of an order, which the order search and the swap rule lower. It is the sum over the channels between
/// neighbouring ranks, plus a charge for two bands that swap sides between ranks. A channel costs its crossings, and
/// how far apart the two ends of each segment sit, which only breaks ties.
/// </summary>
/// <remarks>
/// <para>
/// It is the cost of <c>LayeredLayout.Layout</c> in the research code of ipjohnson/SplashTheMusical#824, and its terms
/// and weights are the research code's own, but for the charge of <see cref="Foreign"/> for a segment that passes a band
/// that holds neither end of its edge, which is our own and counts only when frames are kept clear. Lowering the
/// crossings between neighbouring ranks is the aim of the layered method of Sugiyama, Tagawa and Toda, "Methods for
/// visual understanding of hierarchical system structures", IEEE Transactions on Systems, Man, and Cybernetics 11(2),
/// 1981. A channel of more than 48 segments is counted as the inversions of its far ends once the segments are ordered
/// by their near ends, as Barth, Jünger and Mutzel show in "Simple and efficient bilayer cross counting",
/// Graph Drawing 2002, LNCS 2528. They count the inversions with an accumulator tree, and this code with a binary
/// indexed tree, which counts the same.
/// </para>
/// <para>
/// The research code orders a long channel's segments with <c>Array.Sort</c> of a long that packs both ends. Here they
/// are ordered by their near ends in buckets, which gives the same count, because segments with the same near end are
/// counted against the tree before any of them enters it and so never count each other. The count is a double, whose
/// sums of integers are exact, so no target needs a 64-bit integer. Two segments of a short channel cross when their
/// ends differ in opposite directions, which the research code tests with the sign of a product and this code with
/// comparisons, so a rank of more than 46,340 items cannot overflow.
/// </para>
/// </remarks>
internal static class DreadCost
{
	/// <summary>The most segments a channel has for its crossings to be counted pair by pair.</summary>
	private const int PairwiseSegments = 48;

	/// <summary>
	/// The charge for one segment that passes a band that holds neither end of its edge, above any count of crossings a
	/// real diagram has, and below <see cref="Bands"/>' charge.
	/// </summary>
	public const double ForeignCharge = 1e6;

	/// <summary>Flattens every rank, and gives the cost of the order with each channel's cost in <see cref="DreadScratch.ChannelCost"/>.</summary>
	public static double Full(DreadScratch scratch)
	{
		DreadBlocks.Flatten(scratch);
		var ranks = scratch.RankCount;
		scratch.ChannelCost = DreadScratch.Doubles(scratch.ChannelCost, ranks);
		var cost = Bands(scratch) + AllHeld(scratch);
		for (var r = 0; r < ranks; r++)
		{
			scratch.Check.Tick();
			scratch.ChannelCost[r] = Channel(scratch, r);
			cost += scratch.ChannelCost[r];
		}

		return cost;
	}

	/// <summary>The cost of the channel between rank <paramref name="r"/> and the next, or 0 when there is none.</summary>
	public static double Channel(DreadScratch scratch, int r)
	{
		if (r < 0 || r + 1 >= scratch.RankCount)
		{
			return 0;
		}

		var place = scratch.ItemPlace;
		var segmentFrom = scratch.SegmentFrom;
		var segmentTo = scratch.SegmentTo;
		var segments = scratch.RankSegments;
		var start = scratch.RankSegmentStart[r];
		var count = scratch.RankSegmentStart[r + 1] - start;
		var here = scratch.RankStart[r + 1] - scratch.RankStart[r];
		var width = scratch.RankStart[r + 2] - scratch.RankStart[r + 1];
		var middle = (here - 1) / 2.0;
		var middleNext = (width - 1) / 2.0;
		var cost = 0.0;
		if (count <= PairwiseSegments)
		{
			scratch.Compared += (long)count * count / 2;
			for (var i = 0; i < count; i++)
			{
				scratch.Check.Tick();
				var from = place[segmentFrom[segments[start + i]]];
				var to = place[segmentTo[segments[start + i]]];
				cost += 0.02 * Math.Abs((from - middle) - (to - middleNext));
				for (var j = i + 1; j < count; j++)
				{
					var nearer = place[segmentFrom[segments[start + j]]];
					var farther = place[segmentTo[segments[start + j]]];
					if ((from < nearer && to > farther) || (from > nearer && to < farther))
					{
						cost += 1;
					}
				}
			}

			return cost + Foreign(scratch, r);
		}

		scratch.Compared += count * 12L;
		scratch.Fenwick = DreadScratch.Ints(scratch.Fenwick, width + 1);
		scratch.BucketEnd = DreadScratch.Ints(scratch.BucketEnd, here);
		scratch.BucketPlaces = DreadScratch.Ints(scratch.BucketPlaces, count);
		var tree = scratch.Fenwick;
		var bucketEnd = scratch.BucketEnd;
		var bucketPlaces = scratch.BucketPlaces;
		Array.Clear(tree, 0, width + 1);
		Array.Clear(bucketEnd, 0, here);
		var closeness = 0.0;
		for (var i = 0; i < count; i++)
		{
			scratch.Check.Tick();
			var from = place[segmentFrom[segments[start + i]]];
			var to = place[segmentTo[segments[start + i]]];
			closeness += Math.Abs((from - middle) - (to - middleNext));
			bucketEnd[from]++;
		}

		// Each near place's run of far places starts where the runs before it end. The start counts on while the far
		// places are placed, and so ends as the run's end.
		var sum = 0;
		for (var p = 0; p < here; p++)
		{
			scratch.Check.Tick();
			var size = bucketEnd[p];
			bucketEnd[p] = sum;
			sum += size;
		}

		for (var i = 0; i < count; i++)
		{
			scratch.Check.Tick();
			var from = place[segmentFrom[segments[start + i]]];
			bucketPlaces[bucketEnd[from]++] = place[segmentTo[segments[start + i]]];
		}

		var crossings = 0.0;
		var entered = 0;
		var begin = 0;
		for (var p = 0; p < here; p++)
		{
			scratch.Check.Tick();
			var end = bucketEnd[p];
			for (var k = begin; k < end; k++)
			{
				var atOrBefore = 0;
				for (var x = bucketPlaces[k] + 1; x > 0; x -= x & -x)
				{
					atOrBefore += tree[x];
				}

				crossings += entered - atOrBefore;
			}

			for (var k = begin; k < end; k++)
			{
				for (var x = bucketPlaces[k] + 1; x <= width; x += x & -x)
				{
					tree[x]++;
				}
			}

			entered += end - begin;
			begin = end;
		}

		return 0.02 * closeness + crossings + Foreign(scratch, r);
	}

	/// <summary>
	/// The charge for the segments of the channel between rank <paramref name="r"/> and the next that pass a foreign
	/// band: a band that spans both ranks, holds neither end of the segment's edge, and has the segment's two ends on
	/// its two sides.
	/// </summary>
	public static double Foreign(DreadScratch scratch, int r) => scratch.ClearFrames ? ChannelPasses(scratch, r) * ForeignCharge : 0;

	/// <summary>
	/// The segments of every channel that pass a foreign band, and the edges the item stage found joined onto a dummy
	/// in a foreign band, whether or not frames are kept clear.
	/// </summary>
	public static int Passes(DreadScratch scratch)
	{
		var passes = scratch.Unfit;
		for (var r = 0; r + 1 < scratch.RankCount; r++)
		{
			passes += ChannelPasses(scratch, r);
		}

		return passes;
	}

	/// <summary>The segments of the channel between rank <paramref name="r"/> and the next that pass a foreign band.</summary>
	private static int ChannelPasses(DreadScratch scratch, int r)
	{
		var bands = scratch.BandCount;
		var segments = scratch.RankSegments;
		var passes = 0;
		for (var x = scratch.RankSegmentStart[r]; x < scratch.RankSegmentStart[r + 1]; x++)
		{
			var s = segments[x];
			var e = scratch.SegmentEdge[s];
			for (var b = 0; b < bands; b++)
			{
				scratch.Check.Tick();
				if (scratch.BandFirst[b] <= r && scratch.BandLast[b] > r && Side(scratch, scratch.SegmentFrom[s], r, b) != Side(scratch, scratch.SegmentTo[s], r + 1, b)
					&& IsForeign(scratch, b, e))
				{
					passes++;
				}
			}
		}

		return passes;
	}

	/// <summary>
	/// The change in <see cref="Foreign"/> when the neighbouring blocks of rank <paramref name="r"/> whose items are the
	/// first <paramref name="uppers"/> of <paramref name="upper"/> and the first <paramref name="lowers"/> of
	/// <paramref name="lower"/>, in that order, trade places. Each item of one block passes every band of the other.
	/// </summary>
	public static double ForeignSwap(DreadScratch scratch, int[] upper, int uppers, int[] lower, int lowers, int r) =>
		Crossed(scratch, upper, uppers, lower, lowers, r, -1) + Crossed(scratch, lower, lowers, upper, uppers, r, 1);

	/// <summary>Whether band <paramref name="b"/> holds neither end of edge <paramref name="e"/>.</summary>
	public static bool IsForeign(DreadScratch scratch, int b, int e) =>
		!Holds(scratch, b, scratch.NodeBand[scratch.EdgeTail[e]]) && !Holds(scratch, b, scratch.NodeBand[scratch.EdgeHead[e]]);

	/// <summary>Whether band <paramref name="b"/> is band <paramref name="inner"/> or holds it at any depth.</summary>
	public static bool Holds(DreadScratch scratch, int b, int inner)
	{
		for (var x = inner; x >= 0; x = scratch.BandParent[x])
		{
			scratch.Check.Tick();
			if (x == b)
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>
	/// Which side of band <paramref name="b"/> item <paramref name="item"/> of rank <paramref name="r"/> lies on: -1
	/// before its top border, 1 after its bottom border, and 0 inside.
	/// </summary>
	public static int Side(DreadScratch scratch, int item, int r, int b)
	{
		var slot = r * scratch.BandCount + b;
		var place = scratch.ItemPlace[item];
		return place < scratch.ItemPlace[scratch.BorderTop[slot]] ? -1 : place > scratch.ItemPlace[scratch.BorderBottom[slot]] ? 1 : 0;
	}

	/// <summary>
	/// The change in the foreign charge when each item of <paramref name="movers"/> passes each band of
	/// <paramref name="passed"/>, from its side <paramref name="from"/> to the other.
	/// </summary>
	private static double Crossed(DreadScratch scratch, int[] movers, int moverCount, int[] passed, int passedCount, int r, int from)
	{
		var delta = 0.0;
		for (var p = 0; p < passedCount; p++)
		{
			var top = passed[p];
			if (scratch.ItemKind[top] != DreadItemKind.Top)
			{
				continue;
			}

			var b = scratch.ItemBand[top];
			for (var x = 0; x < moverCount; x++)
			{
				var a = movers[x];
				for (var o = scratch.ItemOutStart[a]; o < scratch.ItemOutStart[a + 1]; o++)
				{
					var s = scratch.ItemOut[o];
					if (scratch.BandLast[b] > r && IsForeign(scratch, b, scratch.SegmentEdge[s]))
					{
						delta += Change(Side(scratch, scratch.SegmentTo[s], r + 1, b), from);
					}
				}

				for (var i = scratch.ItemInStart[a]; i < scratch.ItemInStart[a + 1]; i++)
				{
					var s = scratch.ItemIn[i];
					if (scratch.BandFirst[b] < r && IsForeign(scratch, b, scratch.SegmentEdge[s]))
					{
						delta += Change(Side(scratch, scratch.SegmentFrom[s], r - 1, b), from);
					}
				}
			}
		}

		return delta;
	}

	/// <summary>
	/// The change in the charge of a segment whose far end lies on side <paramref name="far"/> of a band when its near end
	/// moves from side <paramref name="from"/> of the band to the other.
	/// </summary>
	private static double Change(int far, int from) => far == from ? ForeignCharge : far == -from ? -ForeignCharge : 0;

	/// <summary>The charge for every two bands that swap sides between two ranks they both span.</summary>
	public static double Bands(DreadScratch scratch)
	{
		var bands = scratch.BandCount;
		var place = scratch.ItemPlace;
		var borderTop = scratch.BorderTop;
		var cost = 0.0;
		for (var g = 0; g < bands; g++)
		{
			scratch.Check.Tick();
			for (var h = g + 1; h < bands; h++)
			{
				var seen = 0;
				var last = Math.Min(scratch.BandLast[g], scratch.BandLast[h]);
				for (var r = Math.Max(scratch.BandFirst[g], scratch.BandFirst[h]); r <= last; r++)
				{
					var side = place[borderTop[r * bands + g]] < place[borderTop[r * bands + h]] ? 1 : -1;
					if (seen != 0 && side != seen)
					{
						cost += 1e9;
					}

					seen = side;
				}
			}
		}

		return cost;
	}

	/// <summary>
	/// The tie-breaking term of the segments of the first <paramref name="count"/> items of <paramref name="of"/>, which
	/// lie in rank <paramref name="r"/>: how far apart the two ends of each segment sit, each measured from its rank's
	/// middle.
	/// </summary>
	public static double Closeness(DreadScratch scratch, int[] of, int count, int r)
	{
		var place = scratch.ItemPlace;
		var middle = scratch.RankMiddle;
		var sum = 0.0;
		for (var i = 0; i < count; i++)
		{
			scratch.Check.Tick();
			var it = of[i];
			for (var o = scratch.ItemOutStart[it]; o < scratch.ItemOutStart[it + 1]; o++)
			{
				sum += Math.Abs((place[it] - middle[r]) - (place[scratch.SegmentTo[scratch.ItemOut[o]]] - middle[r + 1]));
			}

			for (var n = scratch.ItemInStart[it]; n < scratch.ItemInStart[it + 1]; n++)
			{
				sum += Math.Abs((place[scratch.SegmentFrom[scratch.ItemIn[n]]] - middle[r - 1]) - (place[it] - middle[r]));
			}
		}

		return 0.02 * sum + Held(scratch, of, count, r);
	}

	/// <summary>
	/// What the first <paramref name="count"/> items of <paramref name="of"/>, which are of rank <paramref name="r"/>,
	/// cost for the places they sit from the places they are held to: <see cref="DreadScratch.HeldWeight"/> for each
	/// place. An item held to no place costs nothing. This is our own.
	/// </summary>
	public static double Held(DreadScratch scratch, int[] of, int count, int r)
	{
		if (scratch.HeldWeight <= 0)
		{
			return 0;
		}

		var span = scratch.RankStart[r + 1] - scratch.RankStart[r] - 1;
		var sum = 0.0;
		for (var i = 0; i < count; i++)
		{
			var held = scratch.ItemHeld[of[i]];
			if (!double.IsNaN(held))
			{
				sum += Math.Abs(scratch.ItemPlace[of[i]] - held * span);
			}
		}

		return scratch.HeldWeight * sum;
	}

	/// <summary><see cref="Held"/> of every rank.</summary>
	private static double AllHeld(DreadScratch scratch)
	{
		if (scratch.HeldWeight <= 0)
		{
			return 0;
		}

		var sum = 0.0;
		for (var r = 0; r < scratch.RankCount; r++)
		{
			scratch.Check.Tick();
			var span = scratch.RankStart[r + 1] - scratch.RankStart[r] - 1;
			for (var x = scratch.RankStart[r]; x < scratch.RankStart[r + 1]; x++)
			{
				var item = scratch.RankItems[x];
				var held = scratch.ItemHeld[item];
				if (!double.IsNaN(held))
				{
					sum += Math.Abs(scratch.ItemPlace[item] - held * span);
				}
			}
		}

		return scratch.HeldWeight * sum;
	}
}
