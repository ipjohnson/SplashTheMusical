namespace SplashTheMusical.Layout.DeathRattleDazzle;

/// <summary>
/// The order of the groups, decided before the order of the items. The bands one band holds directly, and the outermost
/// bands, are put in the order in which the fewest segments pass a band that holds neither end of their edge, and the
/// order search starts from it. A band keeps its place among its siblings after that, because moving it in one rank
/// alone costs the charge of <see cref="DreadCost.Bands"/>.
/// </summary>
/// <remarks>
/// <para>
/// ipjohnson/SplashTheMusical#824 lists the group order decided before the node order among what a production version
/// of its research code needs. The research code orders a band by the least key of its nodes, and the method here is
/// our own.
/// </para>
/// <para>
/// Each segment asks something of the siblings that hold its ends. Of two siblings that hold its two ends, no spanning
/// sibling may lie between them. Of a sibling that holds one end while the other lies outside their parent, no spanning
/// sibling may lie between it and the end of the parent's list on one side. An item that lies in the parent's own list
/// may sit in any gap between the siblings, and takes the gap where its segments pass the fewest. A sibling counts for
/// a segment when it spans both ranks of the segment's channel and holds neither end of its edge. Two segments of items
/// in the parent's own list ask nothing, and the order search places them.
/// </para>
/// <para>
/// Up to <see cref="AllOrders"/> siblings, every order is scored, in lexicographic order from the order of the keys.
/// Past that, or when every order would cost more than <see cref="MostWork"/>, one sibling at a time moves to its best
/// place, round after round, until a round moves nothing or the work runs out. The order with the fewest passes is
/// kept, and of those the one whose siblings joined by a segment lie nearest, and it replaces the keys' order only when
/// it has fewer passes. The siblings then take the same keys in the new order, so each keeps a place among the items
/// of its parent's list that a sibling had before.
/// </para>
/// </remarks>
internal static class DreadGroupOrder
{
	/// <summary>The most siblings of which every order is scored.</summary>
	private const int AllOrders = 7;

	/// <summary>The most siblings the stage orders. Siblings past it keep the order of their keys.</summary>
	private const int MostSiblings = 64;

	/// <summary>The most visits of a segment's ask the stage spends on one parent's siblings.</summary>
	private const long MostWork = 4_000_000;

	/// <summary>The weight of a pass in a score, above any sum of the distances between joined siblings.</summary>
	private const double PassWeight = 1e9;

	public static void Run(DreadScratch scratch)
	{
		var bands = scratch.BandCount;
		if (bands == 0)
		{
			return;
		}

		scratch.GroupChildStart = DreadScratch.Ints(scratch.GroupChildStart, bands + 2);
		scratch.GroupChildren = DreadScratch.Ints(scratch.GroupChildren, bands);
		scratch.GroupKeys = DreadScratch.Doubles(scratch.GroupKeys, bands);
		scratch.GroupTrial = DreadScratch.Ints(scratch.GroupTrial, bands);
		scratch.GroupBest = DreadScratch.Ints(scratch.GroupBest, bands);
		scratch.GroupIndex = DreadScratch.Ints(scratch.GroupIndex, bands);
		scratch.GroupPlace = DreadScratch.Ints(scratch.GroupPlace, bands);
		scratch.GroupPrefix = DreadScratch.Ints(scratch.GroupPrefix, bands + 1);
		var start = scratch.GroupChildStart;
		var children = scratch.GroupChildren;

		// The siblings of each parent, the outermost bands first, as runs of GroupChildren. The starts count on while the
		// bands are placed, and step back one parent after.
		Array.Clear(start, 0, bands + 2);
		for (var b = 0; b < bands; b++)
		{
			start[scratch.BandParent[b] + 2]++;
		}

		for (var p = 0; p <= bands; p++)
		{
			start[p + 1] += start[p];
		}

		for (var b = 0; b < bands; b++)
		{
			children[start[scratch.BandParent[b] + 1]++] = b;
		}

		for (var p = bands + 1; p > 0; p--)
		{
			start[p] = start[p - 1];
		}

		start[0] = 0;
		var longest = 0;
		for (var p = 0; p <= bands; p++)
		{
			longest = Math.Max(longest, start[p + 1] - start[p]);
			ByKey(scratch, start[p], start[p + 1] - start[p]);
		}

		if (longest < 2)
		{
			return;
		}

		var segments = scratch.SegmentCount;
		var width = Math.Min(longest, MostSiblings);
		scratch.DemandU = DreadScratch.Ints(scratch.DemandU, segments);
		scratch.DemandW = DreadScratch.Ints(scratch.DemandW, segments);
		scratch.DemandUnit = DreadScratch.Ints(scratch.DemandUnit, segments);
		scratch.DemandMask = DreadScratch.Bools(scratch.DemandMask, segments * width);
		scratch.ItemUnit = DreadScratch.Ints(scratch.ItemUnit, scratch.ItemCount);
		scratch.UnitItem = DreadScratch.Ints(scratch.UnitItem, scratch.ItemCount);
		Array.Fill(scratch.ItemUnit, -1, 0, scratch.ItemCount);
		for (var p = 0; p <= bands; p++)
		{
			var count = start[p + 1] - start[p];
			if (count >= 2 && count <= MostSiblings)
			{
				Order(scratch, p - 1, start[p], count);
			}
		}
	}

	/// <summary>
	/// Sorts the <paramref name="count"/> siblings that start at <paramref name="begin"/> by their keys, and gives each
	/// its place among them in <see cref="DreadScratch.GroupPlace"/>. Leaves their keys in that order in
	/// <see cref="DreadScratch.GroupKeys"/>.
	/// </summary>
	private static void ByKey(DreadScratch scratch, int begin, int count)
	{
		var children = scratch.GroupChildren;
		var keys = scratch.GroupKeys;
		var trial = scratch.GroupTrial;
		for (var i = 0; i < count; i++)
		{
			trial[i] = children[begin + i];
			keys[i] = scratch.BandKey[children[begin + i]];
		}

		DreadSort.Sort(trial, keys, count, true);
		for (var i = 0; i < count; i++)
		{
			children[begin + i] = trial[i];
			scratch.GroupPlace[trial[i]] = i;
		}
	}

	/// <summary>
	/// Orders the <paramref name="count"/> siblings of parent <paramref name="parent"/>, which start at
	/// <paramref name="begin"/> in the order of their keys, and leaves them in their new order.
	/// </summary>
	private static void Order(DreadScratch scratch, int parent, int begin, int count)
	{
		var children = scratch.GroupChildren;
		var trial = scratch.GroupTrial;
		ByKey(scratch, begin, count);
		var keys = scratch.GroupKeys;
		var demands = Demands(scratch, parent, begin, count);
		if (demands == 0)
		{
			return;
		}

		for (var i = 0; i < count; i++)
		{
			trial[i] = i;
		}

		var identity = Score(scratch, demands, count);
		if (identity < PassWeight)
		{
			return;
		}

		var best = scratch.GroupBest;
		Array.Copy(trial, best, count);
		var bestScore = identity;
		var perOrder = (long)demands * 2 * (count + 1);
		var orders = 1L;
		for (var i = 2; i <= count && orders * perOrder <= MostWork; i++)
		{
			orders *= i;
		}

		if (count <= AllOrders && orders * perOrder <= MostWork)
		{
			while (Next(trial, 0, count))
			{
				var score = Score(scratch, demands, count);
				if (score < bestScore)
				{
					bestScore = score;
					Array.Copy(trial, best, count);
				}
			}
		}
		else
		{
			bestScore = Moves(scratch, demands, count, perOrder, bestScore);
		}

		if (Math.Floor(bestScore / PassWeight) >= Math.Floor(identity / PassWeight))
		{
			return;
		}

		// keys holds the siblings' keys in their order, which the siblings take again in the order kept.
		for (var i = 0; i < count; i++)
		{
			scratch.BandKey[children[begin + best[i]]] = keys[i];
			trial[i] = children[begin + best[i]];
		}

		for (var i = 0; i < count; i++)
		{
			children[begin + i] = trial[i];
			scratch.GroupPlace[trial[i]] = i;
		}
	}

	/// <summary>
	/// Moves one sibling at a time to the place of the best score, from the order in <see cref="DreadScratch.GroupBest"/>
	/// of score <paramref name="bestScore"/>, until a round moves nothing or the work runs out, and gives the best score.
	/// </summary>
	private static double Moves(DreadScratch scratch, int demands, int count, long perOrder, double bestScore)
	{
		var trial = scratch.GroupTrial;
		var best = scratch.GroupBest;
		var work = 0L;
		var moved = true;
		while (moved && work + perOrder <= MostWork)
		{
			moved = false;
			for (var i = 0; i < count && work + perOrder <= MostWork; i++)
			{
				for (var j = 0; j < count && work + perOrder <= MostWork; j++)
				{
					if (j == i)
					{
						continue;
					}

					Array.Copy(best, trial, count);
					DreadBlocks.Move(trial, 0, i, j);
					work += perOrder;
					var score = Score(scratch, demands, count);
					if (score < bestScore)
					{
						bestScore = score;
						Array.Copy(trial, best, count);
						moved = true;
					}
				}
			}
		}

		return bestScore;
	}

	/// <summary>
	/// Writes what each segment asks of the siblings of <paramref name="parent"/>, and gives how many ask something. A
	/// sibling is named by its place in the order of the keys. <see cref="DreadScratch.DemandUnit"/> is -1 for an ask
	/// of siblings alone, and else the item of the parent's list it is made for.
	/// <see cref="DreadScratch.DemandU"/> is the sibling that holds an end, or -1 when an item's other end lies outside
	/// the parent, and <see cref="DreadScratch.DemandW"/> the sibling that holds the other end, or -1 when it lies outside
	/// the parent.
	/// </summary>
	private static int Demands(DreadScratch scratch, int parent, int begin, int count)
	{
		var demands = 0;
		scratch.UnitCount = 0;
		var mask = scratch.DemandMask;
		var children = scratch.GroupChildren;
		for (var s = 0; s < scratch.SegmentCount; s++)
		{
			scratch.Check.Tick();
			var a = scratch.SegmentFrom[s];
			var c = scratch.SegmentTo[s];
			var ua = Under(scratch, scratch.ItemBand[a], parent);
			var uc = Under(scratch, scratch.ItemBand[c], parent);
			var u = -1;
			var w = -1;
			var unit = -1;
			if (ua >= 0 && uc >= 0)
			{
				if (ua == uc)
				{
					continue;
				}

				u = ua;
				w = uc;
			}
			else if (ua >= 0 && uc == -2)
			{
				u = ua;
			}
			else if (uc >= 0 && ua == -2)
			{
				u = uc;
			}
			else if (ua == -1 && uc != -1)
			{
				u = uc;
				unit = Unit(scratch, a);
			}
			else if (uc == -1 && ua != -1)
			{
				u = ua;
				unit = Unit(scratch, c);
			}
			else
			{
				continue;
			}

			var r = scratch.ItemRank[a];
			var e = scratch.SegmentEdge[s];
			var any = false;
			for (var j = 0; j < count; j++)
			{
				var b = children[begin + j];
				var counts = scratch.BandFirst[b] <= r && scratch.BandLast[b] > r && DreadCost.IsForeign(scratch, b, e);
				mask[demands * count + j] = counts;
				any |= counts;
			}

			if (!any)
			{
				continue;
			}

			scratch.DemandU[demands] = u >= 0 ? scratch.GroupPlace[u] : -1;
			scratch.DemandW[demands] = w >= 0 ? scratch.GroupPlace[w] : -1;
			scratch.DemandUnit[demands] = unit;
			demands++;
		}

		for (var k = 0; k < scratch.UnitCount; k++)
		{
			scratch.ItemUnit[scratch.UnitItem[k]] = -1;
		}

		return demands;
	}

	/// <summary>The unit of the ask of item <paramref name="item"/>, a new one when it has none yet.</summary>
	private static int Unit(DreadScratch scratch, int item)
	{
		if (scratch.ItemUnit[item] < 0)
		{
			scratch.ItemUnit[item] = scratch.UnitCount;
			scratch.UnitItem[scratch.UnitCount] = item;
			scratch.UnitCount++;
		}

		return scratch.ItemUnit[item];
	}

	/// <summary>
	/// The band held directly by <paramref name="parent"/> that is or holds <paramref name="band"/>: -1 when
	/// <paramref name="band"/> is the parent itself, and -2 when the parent does not hold it.
	/// </summary>
	private static int Under(DreadScratch scratch, int band, int parent)
	{
		var child = -1;
		for (var b = band; ; b = scratch.BandParent[b])
		{
			scratch.Check.Tick();
			if (b == parent)
			{
				return child;
			}

			if (b < 0)
			{
				return -2;
			}

			child = b;
		}
	}

	/// <summary>
	/// The score of the order of <see cref="DreadScratch.GroupTrial"/>, which names the siblings by their place in the
	/// order of the keys: the passes times <see cref="PassWeight"/>, plus how far apart two siblings joined by a segment
	/// lie.
	/// </summary>
	private static double Score(DreadScratch scratch, int demands, int count)
	{
		var trial = scratch.GroupTrial;
		var place = scratch.GroupIndex;
		var prefix = scratch.GroupPrefix;
		var mask = scratch.DemandMask;
		var units = scratch.UnitCount;
		var gaps = count + 1;
		scratch.UnitGap = DreadScratch.Ints(scratch.UnitGap, units * gaps);
		var unitGap = scratch.UnitGap;
		Array.Clear(unitGap, 0, units * gaps);
		for (var i = 0; i < count; i++)
		{
			place[trial[i]] = i;
		}

		var passes = 0;
		var distance = 0;
		for (var d = 0; d < demands; d++)
		{
			scratch.Check.Tick();
			prefix[0] = 0;
			for (var i = 0; i < count; i++)
			{
				prefix[i + 1] = prefix[i] + (mask[d * count + trial[i]] ? 1 : 0);
			}

			var u = scratch.DemandU[d];
			var w = scratch.DemandW[d];
			var unit = scratch.DemandUnit[d];
			if (unit < 0 && w >= 0)
			{
				var low = Math.Min(place[u], place[w]);
				var high = Math.Max(place[u], place[w]);
				passes += prefix[high] - prefix[low + 1];
				distance += high - low;
			}
			else if (unit < 0)
			{
				passes += Math.Min(prefix[place[u]], prefix[count] - prefix[place[u] + 1]);
			}
			else
			{
				var row = unit * gaps;
				for (var g = 0; g < gaps; g++)
				{
					unitGap[row + g] += u < 0 ? Math.Min(prefix[g], prefix[count] - prefix[g])
						: g <= place[u] ? prefix[place[u]] - prefix[g]
						: prefix[g] - prefix[place[u] + 1];
				}
			}
		}

		for (var k = 0; k < units; k++)
		{
			scratch.Check.Tick();
			var least = int.MaxValue;
			for (var g = 0; g < gaps; g++)
			{
				least = Math.Min(least, unitGap[k * gaps + g]);
			}

			passes += least;
		}

		return passes * PassWeight + distance;
	}

	/// <summary>
	/// Steps the <paramref name="count"/> places of <paramref name="order"/> from <paramref name="begin"/> to the next
	/// order in lexicographic order, and gives false after the last.
	/// </summary>
	public static bool Next(int[] order, int begin, int count)
	{
		var i = begin + count - 2;
		while (i >= begin && order[i] >= order[i + 1])
		{
			i--;
		}

		if (i < begin)
		{
			return false;
		}

		var j = begin + count - 1;
		while (order[j] <= order[i])
		{
			j--;
		}

		Swap(order, i, j);
		var x = i + 1;
		var y = begin + count - 1;
		while (x < y)
		{
			Swap(order, x, y);
			x++;
			y--;
		}

		return true;
	}

	private static void Swap(int[] order, int i, int j)
	{
		var kept = order[i];
		order[i] = order[j];
		order[j] = kept;
	}
}
