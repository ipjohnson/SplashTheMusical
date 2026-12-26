namespace SplashTheMusical.Layout.Pele;

/// <summary>
/// The layout of one level: cycles, ranks, items, order, places, ends, lines, tracks and routes, in that order. It
/// writes each node's place and rank and each edge's route and label into the <see cref="PeleLevel"/>.
/// </summary>
/// <remarks>
/// The order of the stages is that of <c>layOut</c> in <c>layered.ts</c> of pele 1.13.0 and of <c>@mermaid-js/core</c>
/// 13.0.0, both MIT. The choice between the layouts with and without our rules is our own, from the owner's picks of
/// 2026-12-26: in each of the five pairs of the centring page where the two drawings differed in their number of
/// straight edges, the pick was the one with more, no pick was for a centred drawing that took more room without
/// one, and the one pick against the in-line rule was for a drawing where the rule had bent a straight edge.
/// </remarks>
internal static class PeleLayout
{
	// The share of the room a one-sided layout may take to be worth what it costs in symmetry.
	private const double MuchNarrower = 0.8;

	/// <summary>
	/// Lays out <paramref name="level"/>. Two rules of ours are tried and kept only where they help: a parent over the
	/// middle of its children, <see cref="PeleOptions.Centre"/>, and the ends of a side settled where the most of them
	/// are in line, <see cref="PeleOptions.EndsInLine"/>. The level is laid out with both, and again without each one
	/// that changed anything. The layout with the most edges that run straight from end to end is kept, then the one
	/// that takes the least room, then the one with the rules on. With <see cref="PeleOptions.Narrow"/> a one-sided
	/// layout of the place stage is tried as well where its places are a fifth narrower, and kept where the whole
	/// layout is a fifth smaller and has no fewer straight edges. With <see cref="PeleOptions.ChoosePull"/> a level
	/// with a held end makes the same choice again without mermaid 13's pull towards held ends, and keeps the better.
	/// </summary>
	public static void Run(PeleLevel level, PeleOptions options, PeleScratch scratch)
	{
		var centre = options.Centre && !options.OrderOnly;
		var inLine = options.EndsInLine && !options.OrderOnly;
		var narrow = options.Narrow && !options.OrderOnly;
		var choosePull = options.ChoosePull && !options.OrderOnly;
		if (!centre && !inLine && !narrow && !choosePull)
		{
			RunOnce(level, options, scratch, false, false, 0, true);
			return;
		}

		// The layout writes the offsets of the ends that are not held, so each layout starts from the given ones.
		var m = level.EdgeCount;
		var tailOffset = new double[m];
		var headOffset = new double[m];
		Array.Copy(level.EdgeTailOffset, tailOffset, m);
		Array.Copy(level.EdgeHeadOffset, headOffset, m);
		var best = Choose(level, options, scratch, tailOffset, headOffset, true);
		if (choosePull && scratch.Lines.Pulls)
		{
			best ??= new PeleLevelResult(level);
			Array.Copy(tailOffset, level.EdgeTailOffset, m);
			Array.Copy(headOffset, level.EdgeHeadOffset, m);
			var plain = Choose(level, options, scratch, tailOffset, headOffset, false) ?? new PeleLevelResult(level);
			if (plain.Straight > best.Straight || (plain.Straight == best.Straight && plain.Area < best.Area))
			{
				best = plain;
			}
		}

		best?.Restore(level);
	}

	// Lays the level out with our rules and without each that changed anything, with the pull towards held ends
	// when `pull`. Gives the best of them, or null when the one layout made is in the level.
	private static PeleLevelResult? Choose(PeleLevel level, PeleOptions options, PeleScratch scratch, double[] tailOffset, double[] headOffset, bool pull)
	{
		var centre = options.Centre;
		var inLine = options.EndsInLine;
		var m = level.EdgeCount;
		var centred = RunOnce(level, options, scratch, centre, inLine, 0, pull);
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

		var best = new PeleLevelResult(level);
		if (settled)
		{
			Array.Copy(tailOffset, level.EdgeTailOffset, m);
			Array.Copy(headOffset, level.EdgeHeadOffset, m);
			centred |= RunOnce(level, options, scratch, centre, false, 0, pull);
			best = Better(level, best);
		}

		if (centred)
		{
			Array.Copy(tailOffset, level.EdgeTailOffset, m);
			Array.Copy(headOffset, level.EdgeHeadOffset, m);
			RunOnce(level, options, scratch, false, inLine, 0, pull);
			best = Better(level, best);
			if (inLine && scratch.Ends.InLineMoved)
			{
				Array.Copy(tailOffset, level.EdgeTailOffset, m);
				Array.Copy(headOffset, level.EdgeHeadOffset, m);
				RunOnce(level, options, scratch, false, false, 0, pull);
				best = Better(level, best);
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
			RunOnce(level, options, scratch, false, inLine, side, pull);
			if (Straight(level) >= straight && level.Width * level.Height <= MuchNarrower * room)
			{
				best = Better(level, best);
			}
		}

		return best;
	}

	/// <summary>The edges of a laid out level whose route keeps one place across the flow from end to end.</summary>
	public static int Straight(PeleLevel level)
	{
		var count = 0;
		for (var e = 0; e < level.EdgeCount; e++)
		{
			var from = level.EdgePointStart[e];
			var to = level.EdgePointStart[e + 1];
			var straight = to > from;
			for (var k = from + 2; k < to && straight; k += 2)
			{
				straight = Math.Abs(level.Points[k] - level.Points[from]) < PeleLines.InLine;
			}

			count += straight ? 1 : 0;
		}

		return count;
	}

	// The layout just written into the level when it has more straight edges than `best`, or as many in less room,
	// and `best` otherwise.
	private static PeleLevelResult Better(PeleLevel level, PeleLevelResult best)
	{
		var straight = Straight(level);
		return straight > best.Straight || (straight == best.Straight && level.Width * level.Height < best.Area) ? new PeleLevelResult(level) : best;
	}

	// Lays out the level once, with the parents centred when `centre` and the ends of a side settled in line when
	// `inLine`. True when centring moved an item.
	private static bool RunOnce(PeleLevel level, PeleOptions options, PeleScratch scratch, bool centre, bool inLine, int oneSided, bool pull)
	{
		var real = level.NodeCount;
		var m = level.EdgeCount;
		level.Width = 0;
		level.Height = 0;
		scratch.Graph.Crossings = 0;
		scratch.Graph.Declared = 0;
		scratch.Ends.InLineMoved = false;
		scratch.Places.OneSided = oneSided;
		scratch.Order.Check = scratch.Check;
		scratch.Check?.Now();
		Array.Clear(level.EdgePointStart, 0, m + 1);
		if (real == 0)
		{
			return false;
		}

		if (real == 1 && m == 0 && level.NodeKind[0] == PeleKind.Node)
		{
			level.NodeRank[0] = 0;
			level.NodeX[0] = (level.NodeWidth[0] / 2) - level.NodeBias[0];
			level.NodeY[0] = level.NodeHeight[0] / 2;
			level.Width = level.NodeWidth[0];
			level.Height = level.NodeHeight[0];
			return false;
		}

		var step = m > 0 ? PeleRanks.Step(level, scratch) : 1;
		PeleCycles.Run(level, scratch);
		PeleRanks.Run(level, scratch, step);
		PeleItems.Build(level, options, scratch, step);
		var g = scratch.Graph;
		g.EdgeCount = m;
		if (g.Segments > 0 && g.MaxRank > 0)
		{
			scratch.Order.Run(level, g);
			PeleItems.SetPositions(g);
		}

		if (options.KeepOrder)
		{
			PeleItems.KeepKeyOrder(level, scratch, g);
		}

		scratch.Check?.Now();

		// The order is final: from here on the neighbour lists are read left to right.
		PeleItems.SortNeighbours(scratch, g);
		if (options.OrderOnly)
		{
			OrderOnly(level, options, scratch, g);
			return false;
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
			PeleEnds.WriteBack(level, g);
		}

		scratch.Lines.AlignPorts(g, xs);
		scratch.Check?.Now();
		scratch.Routes.Run(level, options, scratch, xs);
		return moved;
	}

	// The places across the flow alone. Each edge's points are a rank and a place for each of its ends and bends.
	private static void OrderOnly(PeleLevel level, PeleOptions options, PeleScratch scratch, PeleGraph g)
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
