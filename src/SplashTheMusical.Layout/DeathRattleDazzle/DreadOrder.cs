namespace SplashTheMusical.Layout.DeathRattleDazzle;

/// <summary>
/// The layered path's order stage: the order of the items in each rank. Each block is walked to every place of its list
/// one swap at a time, and the place of least cost is kept, until no move helps or the steps run out. A crowded graph
/// starts from barycentre sweeps, and the swap rule runs last.
/// </summary>
/// <remarks>
/// <para>
/// It is the part of <c>LayeredLayout.Layout</c> in the research code of ipjohnson/SplashTheMusical#824 from the comment
/// that begins "Each rank is a list of blocks" to the comment that begins "Everything after the order is fixed". Real
/// diagrams are small, so the order is found by search on the crossing count itself, and the limits of
/// <see cref="DreadOptions"/> keep the few crowded ones bounded. The search is the research code's own. A swap of two
/// neighbouring blocks changes only the crossings between their own segments, so a step counts only those, and the
/// tie-breaking term of the two blocks' items, and the band charge of <see cref="DreadCost"/> when both are bands.
/// </para>
/// <para>
/// The stages run as the research code runs them: <see cref="DreadBlocks"/>, the full cost, <see cref="DreadSweeps"/>
/// for a graph of more than <see cref="DreadOptions.CrowdedItems"/> items, the search, the full cost again, and
/// <see cref="DreadSwapRule"/>. The search carries its cost from step to step as the research code does, rounding and
/// all, and the swap rule starts from that cost, so each stage keeps the research code's order bit for bit. The
/// counters are in <see cref="DreadScratch"/>, and the research code's timers are left out.
/// </para>
/// <para>
/// When <see cref="DreadScratch.ClearFrames"/> is set, <see cref="DreadBlocks"/> starts from the order of
/// <see cref="DreadGroupOrder"/> and <see cref="DreadSides"/>, and the cost and a swap's change in it carry the charge of
/// <see cref="DreadCost.Foreign"/>. That is our own, and it leaves the order of a graph without groups as it was.
/// </para>
/// </remarks>
internal static class DreadOrder
{
	/// <summary>
	/// Gives each node's item the place <see cref="DreadHolds.NodePlace"/> holds it to in
	/// <see cref="DreadScratch.ItemHeld"/>, and every other item none, which <see cref="DreadCost.Held"/> reads.
	/// </summary>
	private static void Held(DreadInput input, DreadScratch scratch)
	{
		var holds = scratch.Holds;
		if (holds is null || holds.NodePlace is null || holds.PlaceWeight <= 0)
		{
			scratch.HeldWeight = 0;
			return;
		}

		scratch.HeldWeight = holds.PlaceWeight;

		scratch.ItemHeld = DreadScratch.Doubles(scratch.ItemHeld, scratch.ItemCount);
		Array.Fill(scratch.ItemHeld, double.NaN, 0, scratch.ItemCount);
		for (var v = 0; v < input.NodeCount; v++)
		{
			scratch.Check.Tick();
			scratch.ItemHeld[scratch.NodeItem[v]] = holds.NodePlace[v];
		}
	}

	/// <summary>
	/// Orders the ranks the item stage left in <paramref name="scratch"/>, within the limits of
	/// <paramref name="options"/>. Throws <see cref="ArgumentException"/> when <see cref="DreadOptions.Validate"/>
	/// refuses the options.
	/// </summary>
	public static void Run(DreadInput input, DreadScratch scratch, DreadOptions options)
	{
		options.Validate();
		scratch.SideWorkLimit = options.SideWorkLimit;
		Held(input, scratch);
		DreadBlocks.Run(scratch);
		scratch.Steps = 0;
		scratch.Trades = 0;
		scratch.Compared = 0;
		scratch.Checked = 0;
		scratch.Swaps = 0;
		scratch.Sweeps = 0;
		var best = DreadCost.Full(scratch);
		var ranks = scratch.RankCount;
		scratch.RankMiddle = DreadScratch.Doubles(scratch.RankMiddle, ranks);
		var longest = 0;
		for (var r = 0; r < ranks; r++)
		{
			var width = scratch.RankStart[r + 1] - scratch.RankStart[r];
			scratch.RankMiddle[r] = (width - 1) / 2.0;
			longest = Math.Max(longest, width);
		}

		scratch.PlaceCost = DreadScratch.Doubles(scratch.PlaceCost, longest + 1);
		scratch.Upper = DreadScratch.Ints(scratch.Upper, longest);
		scratch.Lower = DreadScratch.Ints(scratch.Lower, longest);
		var stepLimit = options.Steps(scratch.ItemCount);
		if (scratch.ItemCount > options.CrowdedItems)
		{
			// The comparison and not Math.Min, because InauguralSwim has no lowering of Math.Min of longs.
			if (options.CrowdedStepLimit != DreadOptions.Scale && options.CrowdedStepLimit < stepLimit)
			{
				stepLimit = options.CrowdedStepLimit;
			}

			best = DreadSweeps.Run(scratch, best);
		}

		best = Search(scratch, best, stepLimit, options.Reach);
		DreadCost.Full(scratch);
		scratch.OrderCost = best;
		if (options.SwapRule)
		{
			DreadSwapRule.Run(input, scratch, options);
		}
	}

	/// <summary>
	/// Moves each block to the place of least cost in its list, in rounds over every list, until a round moves nothing,
	/// 40 rounds have run or <paramref name="stepLimit"/> swaps were scored. Gives the cost of the order it keeps.
	/// </summary>
	private static double Search(DreadScratch scratch, double best, long stepLimit, int reach)
	{
		var blocks = scratch.Blocks;
		var costs = scratch.PlaceCost;
		for (var round = 0; round < 40; round++)
		{
			var improved = false;
			for (var l = 0; l < scratch.ListCount; l++)
			{
				var r = scratch.ListRank[l];
				var start = scratch.ListStart[l];
				var n1 = scratch.ListStart[l + 1] - start;
				for (var i = 0; i < n1 && scratch.Steps < stepLimit; i++)
				{
					scratch.Check.Tick();
					// The cost with the block at every place of its list, found by walking it there one swap at a time.
					var block = blocks[start + i];
					var running = best;
					var low = Math.Max(0, i - reach);
					var high = Math.Min(n1 - 1, i + Math.Min(reach, n1));
					for (var k = i; k > low; k--)
					{
						running += SwapStep(scratch, r, start, k - 1);
						costs[k - 1] = running;
					}

					DreadBlocks.Move(blocks, start, low, i);
					DreadBlocks.FlattenRank(scratch, r);
					running = best;
					for (var k = i; k < high; k++)
					{
						running += SwapStep(scratch, r, start, k);
						costs[k + 1] = running;
					}

					DreadBlocks.Move(blocks, start, high, i);
					var bestAt = i;
					for (var j = low; j <= high; j++)
					{
						if (j != i && costs[j] < best - 1e-9)
						{
							best = costs[j];
							bestAt = j;
						}
					}

					if (bestAt != i)
					{
						DreadBlocks.Move(blocks, start, i, bestAt);
						improved = true;
					}

					DreadBlocks.FlattenRank(scratch, r);
				}
			}

			if (!improved || scratch.Steps >= stepLimit)
			{
				break;
			}
		}

		return best;
	}

	/// <summary>
	/// Swaps the blocks at <paramref name="k"/> and <paramref name="k"/> + 1 of the list of rank <paramref name="r"/> that
	/// starts at <paramref name="start"/>, and gives the change in cost. The places of their items change and the rank is
	/// not flattened again.
	/// </summary>
	private static double SwapStep(DreadScratch scratch, int r, int start, int k)
	{
		scratch.Steps++;
		scratch.Check.Tick();
		var blocks = scratch.Blocks;
		var place = scratch.ItemPlace;
		var segmentFrom = scratch.SegmentFrom;
		var segmentTo = scratch.SegmentTo;
		var outStart = scratch.ItemOutStart;
		var inStart = scratch.ItemInStart;
		var upper = scratch.Upper;
		var lower = scratch.Lower;
		var uppers = DreadBlocks.ItemsOf(scratch, blocks[start + k], r, upper);
		var lowers = DreadBlocks.ItemsOf(scratch, blocks[start + k + 1], r, lower);
		var delta = 0.0;
		for (var x = 0; x < uppers; x++)
		{
			var a = upper[x];
			for (var y = 0; y < lowers; y++)
			{
				var b = lower[y];
				for (var sa = outStart[a]; sa < outStart[a + 1]; sa++)
				{
					var ta = place[segmentTo[scratch.ItemOut[sa]]];
					for (var sb = outStart[b]; sb < outStart[b + 1]; sb++)
					{
						var tb = place[segmentTo[scratch.ItemOut[sb]]];
						delta += ta < tb ? 1 : ta > tb ? -1 : 0;
					}
				}

				for (var sa = inStart[a]; sa < inStart[a + 1]; sa++)
				{
					var fa = place[segmentFrom[scratch.ItemIn[sa]]];
					for (var sb = inStart[b]; sb < inStart[b + 1]; sb++)
					{
						var fb = place[segmentFrom[scratch.ItemIn[sb]]];
						delta += fa < fb ? 1 : fa > fb ? -1 : 0;
					}
				}
			}
		}

		var bands = scratch.BandCount > 1 && blocks[start + k] < 0 && blocks[start + k + 1] < 0;
		if (scratch.ClearFrames && (blocks[start + k] < 0 || blocks[start + k + 1] < 0))
		{
			delta += DreadCost.ForeignSwap(scratch, upper, uppers, lower, lowers, r);
		}

		delta -= DreadCost.Closeness(scratch, upper, uppers, r) + DreadCost.Closeness(scratch, lower, lowers, r) + (bands ? DreadCost.Bands(scratch) : 0);
		for (var x = 0; x < uppers; x++)
		{
			place[upper[x]] += lowers;
		}

		for (var y = 0; y < lowers; y++)
		{
			place[lower[y]] -= uppers;
		}

		var swapped = blocks[start + k];
		blocks[start + k] = blocks[start + k + 1];
		blocks[start + k + 1] = swapped;
		delta += DreadCost.Closeness(scratch, upper, uppers, r) + DreadCost.Closeness(scratch, lower, lowers, r) + (bands ? DreadCost.Bands(scratch) : 0);
		return delta;
	}
}
