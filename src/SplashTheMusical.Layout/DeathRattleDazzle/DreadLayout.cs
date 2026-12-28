namespace SplashTheMusical.Layout.DeathRattleDazzle;

/// <summary>
/// The layout of one level: cycles, ranks, items, order, places, ends, lines, tracks and routes, in that order. It
/// writes each node's place and rank and each edge's route and label into the <see cref="DreadLevel"/>.
/// </summary>
/// <remarks>
/// The order of the stages is that of <c>layOut</c> in <c>layered.ts</c> of pele 1.13.0 and of <c>@mermaid-js/core</c>
/// 13.0.0, both MIT. The choice between the layouts with and without our rules is our own, from the owner's picks of
/// 2026-12-26: in each of the five pairs of the centring page where the two drawings differed in their number of
/// straight edges, the pick was the one with more, no pick was for a centred drawing that took more room without
/// one, and the one pick against the in-line rule was for a drawing where the rule had bent a straight edge.
/// </remarks>
internal static class DreadLayout
{
	// The share of the room a one-sided layout may take to be worth what it costs in symmetry.
	private const double MuchNarrower = 0.8;

	/// <summary>
	/// Lays out <paramref name="level"/>. Two rules of ours are tried and kept only where they help: a parent over the
	/// middle of its children, <see cref="DreadOptions.Centre"/>, and the ends of a side settled where the most of them
	/// are in line, <see cref="DreadOptions.EndsInLine"/>. The level is laid out with both, and again without each one
	/// that changed anything. The layout with the most edges that run straight from end to end is kept, then the one
	/// that takes the least room, then the one with the rules on. With <see cref="DreadOptions.Narrow"/> a one-sided
	/// layout of the place stage is tried as well where its places are a fifth narrower, and kept where the whole
	/// layout is a fifth smaller and has no fewer straight edges. With <see cref="DreadOptions.ChoosePull"/> a level
	/// with a held end makes the same choice again without mermaid 13's pull towards held ends, and keeps the better.
	/// </summary>
	public static void Run(DreadLevel level, DreadOptions options, DreadScratch scratch)
	{
		var centre = options.Centre && !options.OrderOnly;
		var inLine = options.EndsInLine && !options.OrderOnly;
		var narrow = options.Narrow && !options.OrderOnly;
		var choosePull = options.ChoosePull && !options.OrderOnly;
		var choice = centre || inLine || narrow || choosePull;
		if (!Order(level, options, scratch, choice))
		{
			return;
		}

		if (options.OrderOnly)
		{
			OrderOnly(level, options, scratch, scratch.Graph);
			return;
		}

		if (!choice)
		{
			Place(level, options, scratch, false, false, 0, true, false);
			return;
		}

		// The layout writes the offsets of the ends that are not held, so each layout starts from the given ones.
		var m = level.EdgeCount;
		var tailOffset = scratch.Arena.Doubles(m);
		var headOffset = scratch.Arena.Doubles(m);
		Array.Copy(level.EdgeTailOffset, tailOffset, m);
		Array.Copy(level.EdgeHeadOffset, headOffset, m);
		var best = Choose(level, options, scratch, tailOffset, headOffset, true);
		if (choosePull && scratch.Lines.Pulls)
		{
			best ??= new DreadLevelResult(level, scratch.Arena);
			Array.Copy(tailOffset, level.EdgeTailOffset, m);
			Array.Copy(headOffset, level.EdgeHeadOffset, m);
			var plain = Choose(level, options, scratch, tailOffset, headOffset, false) ?? new DreadLevelResult(level, scratch.Arena);
			if (plain.Straight > best.Straight || (plain.Straight == best.Straight && plain.Area < best.Area))
			{
				best = plain;
			}
		}

		best?.Restore(level);
	}

	// Lays the level out with our rules and without each that changed anything, with the pull towards held ends
	// when `pull`. Gives the best of them, or null when the one layout made is in the level.
	private static DreadLevelResult? Choose(DreadLevel level, DreadOptions options, DreadScratch scratch, double[] tailOffset, double[] headOffset, bool pull)
	{
		var centre = options.Centre;
		var inLine = options.EndsInLine;
		var m = level.EdgeCount;
		var centred = Place(level, options, scratch, centre, inLine, 0, pull, true);
		var settled = inLine && scratch.Ends.InLineMoved;
		var sides = 0;
		for (var side = 1; options.Narrow && side <= 4; side++)
		{
			if (scratch.Places.OneSidedWidth(side) <= MuchNarrower * scratch.Places.BalancedWidth)
			{
				sides |= 1 << side;
			}
		}

		if (!centred && !settled && sides == 0)
		{
			return null;
		}

		var best = new DreadLevelResult(level, scratch.Arena);
		if (settled)
		{
			Array.Copy(tailOffset, level.EdgeTailOffset, m);
			Array.Copy(headOffset, level.EdgeHeadOffset, m);
			centred |= Place(level, options, scratch, centre, false, 0, pull, true);
			best = Better(level, best, scratch.Arena);
		}

		if (centred)
		{
			Array.Copy(tailOffset, level.EdgeTailOffset, m);
			Array.Copy(headOffset, level.EdgeHeadOffset, m);
			Place(level, options, scratch, false, inLine, 0, pull, true);
			best = Better(level, best, scratch.Arena);
			if (inLine && scratch.Ends.InLineMoved)
			{
				Array.Copy(tailOffset, level.EdgeTailOffset, m);
				Array.Copy(headOffset, level.EdgeHeadOffset, m);
				Place(level, options, scratch, false, false, 0, pull, true);
				best = Better(level, best, scratch.Arena);
			}
		}

		// A one-sided layout whose places are much narrower is laid out too, and taken when the whole layout is much
		// smaller and loses no straight edge.
		var room = best.Area;
		var straight = best.Straight;
		for (var side = 1; side <= 4; side++)
		{
			if ((sides & (1 << side)) == 0)
			{
				continue;
			}

			Array.Copy(tailOffset, level.EdgeTailOffset, m);
			Array.Copy(headOffset, level.EdgeHeadOffset, m);
			Place(level, options, scratch, false, inLine, side, pull, true);
			if (Straight(level) >= straight && level.Width * level.Height <= MuchNarrower * room)
			{
				best = Better(level, best, scratch.Arena);
			}
		}

		return best;
	}

	/// <summary>The edges of a laid out level whose route keeps one place across the flow from end to end.</summary>
	public static int Straight(DreadLevel level)
	{
		var count = 0;
		for (var e = 0; e < level.EdgeCount; e++)
		{
			var from = level.EdgePointStart[e];
			var to = level.EdgePointStart[e + 1];
			var straight = to > from;
			for (var k = from + 2; k < to && straight; k += 2)
			{
				straight = Math.Abs(level.Points[k] - level.Points[from]) < DreadLines.InLine;
			}

			count += straight ? 1 : 0;
		}

		return count;
	}

	// The layout just written into the level when it has more straight edges than `best`, or as many in less room,
	// and `best` otherwise.
	private static DreadLevelResult Better(DreadLevel level, DreadLevelResult best, DreadArena arena)
	{
		var straight = Straight(level);
		return straight > best.Straight || (straight == best.Straight && level.Width * level.Height < best.Area) ? new DreadLevelResult(level, arena) : best;
	}

	// The stages whose answer does not depend on our rules: cycles, ranks, items and order. They leave the level's
	// graph in the scratch. With `keep`, what the later stages write over is kept, so that each of the layouts a
	// level's choice tries starts from it. False for a level with nothing to place, which is then done.
	private static bool Order(DreadLevel level, DreadOptions options, DreadScratch scratch, bool keep)
	{
		var real = level.NodeCount;
		var m = level.EdgeCount;
		level.Width = 0;
		level.Height = 0;
		scratch.Graph.Crossings = 0;
		scratch.Graph.Declared = 0;
		scratch.Order.Check = scratch.Check;
		scratch.Check?.Now();
		Array.Clear(level.EdgePointStart, 0, m + 1);
		if (real == 0)
		{
			return false;
		}

		if (real == 1 && m == 0 && level.NodeKind[0] == DreadKind.Node)
		{
			level.NodeRank[0] = 0;
			level.NodeX[0] = (level.NodeWidth[0] / 2) - level.NodeBias[0];
			level.NodeY[0] = level.NodeHeight[0] / 2;
			level.Width = level.NodeWidth[0];
			level.Height = level.NodeHeight[0];
			return false;
		}

		var step = m > 0 ? DreadRanks.Step(level, scratch) : 1;
		DreadCycles.Run(level, scratch);
		DreadRanks.Run(level, scratch, step);
		DreadItems.Build(level, options, scratch, step);
		var g = scratch.Graph;
		g.EdgeCount = m;
		if (g.Segments > 0 && g.MaxRank > 0)
		{
			scratch.Order.Keys = options.KeepOrder ? level.NodeKey : null;
			scratch.Order.Run(level, g);
			DreadItems.SetPositions(g);
		}

		if (options.KeepOrder)
		{
			DreadItems.KeepKeyOrder(level, scratch, g);
		}

		scratch.Check?.Now();

		// The order is final: from here on the neighbour lists are read left to right.
		DreadItems.SortNeighbours(scratch, g);
		if (keep)
		{
			// The end stage writes the offsets of the ends, and packing moves the parts of a rank.
			scratch.KeptOrder = DreadScratch.Ints(scratch.KeptOrder, g.N);
			scratch.KeptFromOffset = DreadScratch.Doubles(scratch.KeptFromOffset, g.Segments);
			scratch.KeptToOffset = DreadScratch.Doubles(scratch.KeptToOffset, g.Segments);
			Array.Copy(g.Order, scratch.KeptOrder, g.N);
			Array.Copy(g.FromOffset, scratch.KeptFromOffset, g.Segments);
			Array.Copy(g.ToOffset, scratch.KeptToOffset, g.Segments);
		}

		return true;
	}

	// Places the ordered level and routes its edges, with the parents centred when `centre` and the ends of a side
	// settled in line when `inLine`. With `kept` it starts from what `Order` kept. True when centring moved an item.
	private static bool Place(DreadLevel level, DreadOptions options, DreadScratch scratch, bool centre, bool inLine, int oneSided, bool pull, bool kept)
	{
		var g = scratch.Graph;
		level.Width = 0;
		level.Height = 0;
		scratch.Ends.InLineMoved = false;
		scratch.Places.OneSided = oneSided;
		Array.Clear(level.EdgePointStart, 0, level.EdgeCount + 1);
		if (kept)
		{
			Array.Copy(scratch.KeptOrder, g.Order, g.N);
			Array.Copy(scratch.KeptFromOffset, g.FromOffset, g.Segments);
			Array.Copy(scratch.KeptToOffset, g.ToOffset, g.Segments);
			DreadItems.SetPositions(g);
		}

		if (g.HasEnds)
		{
			scratch.Ends.Spread(level, g, options.Metrics);
		}

		var xs = scratch.Places.Run(g, options);
		var moved = centre && scratch.Places.Centre(g, xs);
		if (moved)
		{
			scratch.Places.Repack(g, xs);
		}

		if (pull)
		{
			scratch.Lines.PullToHeld(g, options, xs);
		}

		scratch.Lines.EmptyRanks(g);
		if (g.HasEnds)
		{
			scratch.Ends.CountFree(g);
			scratch.Lines.AlignLabels(level, g, scratch.Ends, options, xs);
			scratch.Ends.InLineFirst = inLine;
			scratch.Ends.Settle(level, g, scratch.Lines, options.Metrics, xs);
			scratch.Lines.Snap(g, options, xs);
			DreadEnds.WriteBack(level, g);
		}

		scratch.Lines.AlignPorts(g, xs);
		scratch.Check?.Now();
		scratch.Routes.Run(level, options, scratch, xs);
		return moved;
	}

	// The places across the flow alone. Each edge's points are a rank and a place for each of its ends and bends.
	private static void OrderOnly(DreadLevel level, DreadOptions options, DreadScratch scratch, DreadGraph g)
	{
		var at = scratch.Places.Run(g, options);
		for (var i = 0; i < g.Real; i++)
		{
			level.NodeX[i] = at[i];
		}

		var count = 0;
		for (var ei = 0; ei < level.EdgeCount; ei++)
		{
			count += 2 * (2 + (g.Direct[ei] == 0 && g.FirstBend[ei] >= 0 ? g.Span[ei] - 1 : 0));
		}

		if (level.Points.Length < count)
		{
			level.Points = new double[count];
		}

		var points = level.Points;
		var next = 0;
		for (var ei = 0; ei < level.EdgeCount; ei++)
		{
			level.EdgePointStart[ei] = next;
			var a = level.EdgeTurned[ei] ? level.EdgeHead[ei] : level.EdgeTail[ei];
			var b = level.EdgeTurned[ei] ? level.EdgeTail[ei] : level.EdgeHead[ei];
			points[next++] = g.Rank[a];
			points[next++] = at[a];
			if (g.Direct[ei] == 0 && g.FirstBend[ei] >= 0)
			{
				for (var d = g.FirstBend[ei]; d < g.FirstBend[ei] + g.Span[ei] - 1; d++)
				{
					points[next++] = g.Rank[d];
					points[next++] = at[d];
				}
			}

			points[next++] = g.Rank[b];
			points[next++] = at[b];
		}

		level.EdgePointStart[level.EdgeCount] = next;
	}
}
