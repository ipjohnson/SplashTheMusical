namespace SplashTheMusical.Layout.DeathRattleDazzle;

/// <summary>
/// The cost of an order, which the order search and the swap rule lower. It is the sum over the channels between
/// neighbouring ranks, plus a charge for two bands that swap sides between ranks. A channel costs its crossings, and
/// how far apart the two ends of each segment sit, which only breaks ties.
/// </summary>
/// <remarks>
/// <para>
/// It is the cost of <c>LayeredLayout.Layout</c> in the research code of ipjohnson/SplashTheMusical#824, and its terms
/// and weights are the research code's own. Counting crossings between neighbouring ranks is the measure of the layered
/// method of Sugiyama, Tagawa and Toda, "Methods for visual understanding of hierarchical system structures", 1981. A
/// channel of more than 48 segments is counted as the inversions of its far ends once the segments are ordered by their
/// near ends, with a binary indexed tree, after Barth, Jünger and Mutzel, "Simple and efficient bilayer cross
/// counting", 2002. The research code cites both from memory, and the citations should be checked before they are
/// relied on.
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

	/// <summary>Flattens every rank, and gives the cost of the order with each channel's cost in <see cref="DreadScratch.ChannelCost"/>.</summary>
	public static double Full(DreadScratch scratch)
	{
		DreadBlocks.Flatten(scratch);
		var ranks = scratch.RankCount;
		scratch.ChannelCost = DreadScratch.Doubles(scratch.ChannelCost, ranks);
		var cost = Bands(scratch);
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

			return cost;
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

		return 0.02 * closeness + crossings;
	}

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

		return 0.02 * sum;
	}
}
