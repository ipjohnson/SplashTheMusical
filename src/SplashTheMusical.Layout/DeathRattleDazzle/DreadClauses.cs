namespace SplashTheMusical.Layout.DeathRattleDazzle;

/// <summary>
/// Whether the items of every list can take gaps between the bands of their list, in the bands' order, so that no
/// segment passes a band that holds neither end of its edge, and the gaps when they can. Each gap is the one its key
/// gave the item wherever the clauses leave that free.
/// </summary>
/// <remarks>
/// <para>
/// This is our own. Whether an item lies before band t of its list is a variable, and lying before band t means lying
/// before every band after it, which is a clause of two variables. A segment that may not pass a band asks that its two
/// ends lie on the same side of it. The side of an end that lies in the band's list is its variable, the side of an end
/// inside another band of the list is fixed by the bands' order, and the side of an end outside the list is the side
/// of the list's band in the list where the two part, which is again a variable or fixed. So each ask is a clause of
/// two variables, and the whole is 2-satisfiability. The variables are set in order, each to the side of its key first,
/// and a choice whose consequences contradict one already made is taken back and the other side set, which for clauses
/// of two variables never needs to go further back. That limited backtracking is from Even, Itai and Shamir, "On the
/// complexity of timetable and multicommodity flow problems", SIAM Journal on Computing 5(4), 1976, which gives it for
/// timetables of teachers with two choices and notes at the end of its section 2 that it applies to 2-satisfiability.
/// </para>
/// <para>
/// The consequences of a choice are found by following the clauses, and the steps of one layout stop at
/// <see cref="DreadOptions.SideWorkLimit"/>, after which the clauses count as unsolved.
/// </para>
/// </remarks>
internal static class DreadClauses
{
	/// <summary>The side of an end that lies before the band whatever the order of the items.</summary>
	private const int Before = -1;

	/// <summary>The side of an end that lies after the band whatever the order of the items.</summary>
	private const int After = -2;

	/// <summary>
	/// Solves the clauses of the bands' order in <see cref="DreadScratch.GroupPlace"/>, and when they are solved gives
	/// each item its gap in <see cref="DreadScratch.ItemGap"/> and gives true. The gaps the keys gave the items are in
	/// <see cref="DreadScratch.ItemStartGap"/>.
	/// </summary>
	public static bool Solve(DreadScratch scratch)
	{
		var items = scratch.ItemCount;
		scratch.ItemVar = DreadScratch.Ints(scratch.ItemVar, items);
		var vars = 0;
		for (var i = 0; i < items; i++)
		{
			scratch.Check.Tick();
			scratch.ItemVar[i] = -1;
			if (scratch.ItemKind[i] == DreadItemKind.Top || scratch.ItemKind[i] == DreadItemKind.Bottom)
			{
				continue;
			}

			var count = Children(scratch, scratch.ItemBand[i]);
			if (count > 0)
			{
				scratch.ItemVar[i] = vars;
				vars += count;
			}
		}

		var literals = 2 * vars;
		scratch.ImplyStart = DreadScratch.Ints(scratch.ImplyStart, literals + 1);
		Array.Clear(scratch.ImplyStart, 0, literals + 1);
		var implications = Clauses(scratch, false);
		if (implications < 0)
		{
			return false;
		}

		for (var l = 0; l < literals; l++)
		{
			scratch.ImplyStart[l + 1] += scratch.ImplyStart[l];
		}

		scratch.ImplyTo = DreadScratch.Ints(scratch.ImplyTo, implications);
		Clauses(scratch, true);

		// Each literal's start counted on while its implications were written, and steps back one literal.
		for (var l = literals; l > 0; l--)
		{
			scratch.ImplyStart[l] = scratch.ImplyStart[l - 1];
		}

		scratch.ImplyStart[0] = 0;
		scratch.LiteralValue = DreadScratch.Ints(scratch.LiteralValue, literals);
		scratch.Trail = DreadScratch.Ints(scratch.Trail, literals);
		Array.Clear(scratch.LiteralValue, 0, literals);
		scratch.TrailLength = 0;
		for (var i = 0; i < items; i++)
		{
			var first = scratch.ItemVar[i];
			if (first < 0)
			{
				continue;
			}

			var count = Children(scratch, scratch.ItemBand[i]);
			for (var t = 0; t < count; t++)
			{
				var before = 2 * (first + t);
				if (scratch.LiteralValue[before] != 0)
				{
					continue;
				}

				var wanted = scratch.ItemStartGap[i] <= t ? before : before + 1;
				var mark = scratch.TrailLength;
				if (!Set(scratch, wanted))
				{
					Undo(scratch, mark);
					if (!Set(scratch, wanted ^ 1))
					{
						return false;
					}
				}

				if (scratch.SidesWork > scratch.SideWorkLimit)
				{
					return false;
				}
			}
		}

		for (var i = 0; i < items; i++)
		{
			var first = scratch.ItemVar[i];
			if (first < 0)
			{
				continue;
			}

			var count = Children(scratch, scratch.ItemBand[i]);
			var gap = 0;
			while (gap < count && scratch.LiteralValue[2 * (first + gap)] != 1)
			{
				gap++;
			}

			scratch.ItemGap[i] = gap;
		}

		return true;
	}

	/// <summary>
	/// Counts the implications of the clauses into <see cref="DreadScratch.ImplyStart"/>, or writes them when
	/// <paramref name="write"/> is set, and gives their count, or -1 when two fixed sides contradict each other or the
	/// work ran out.
	/// </summary>
	private static int Clauses(DreadScratch scratch, bool write)
	{
		var count = 0;
		for (var i = 0; i < scratch.ItemCount; i++)
		{
			var first = scratch.ItemVar[i];
			if (first < 0)
			{
				continue;
			}

			var bands = Children(scratch, scratch.ItemBand[i]);
			for (var t = 0; t + 1 < bands; t++)
			{
				count += Imply(scratch, write, 2 * (first + t), 2 * (first + t + 1));
			}
		}

		for (var s = 0; s < scratch.SegmentCount; s++)
		{
			var a = scratch.SegmentFrom[s];
			var c = scratch.SegmentTo[s];
			var r = scratch.ItemRank[a];
			var e = scratch.SegmentEdge[s];
			for (var b = 0; b < scratch.BandCount; b++)
			{
				scratch.Check.Tick();
				scratch.SidesWork++;
				if (scratch.BandFirst[b] > r || scratch.BandLast[b] <= r || !DreadCost.IsForeign(scratch, b, e))
				{
					continue;
				}

				var sideA = Side(scratch, a, b);
				var sideC = Side(scratch, c, b);
				if (sideA < 0 && sideC < 0)
				{
					if (sideA != sideC)
					{
						return -1;
					}
				}
				else if (sideA >= 0 && sideC >= 0)
				{
					count += Imply(scratch, write, sideA, sideC);
					count += Imply(scratch, write, sideC, sideA);
				}
				else
				{
					// A literal that must hold is implied by its own negation.
					var literal = sideA >= 0 ? sideA : sideC;
					var fixedSide = sideA >= 0 ? sideC : sideA;
					literal = fixedSide == Before ? literal : literal ^ 1;
					count += Once(scratch, write, literal ^ 1, literal);
				}
			}

			if (scratch.SidesWork > scratch.SideWorkLimit)
			{
				return -1;
			}
		}

		return count;
	}

	/// <summary>Adds the implication and its contrapositive, and gives 2.</summary>
	private static int Imply(DreadScratch scratch, bool write, int from, int to)
	{
		Once(scratch, write, from, to);
		Once(scratch, write, to ^ 1, from ^ 1);
		return 2;
	}

	/// <summary>Counts or writes one implication, and gives 1.</summary>
	private static int Once(DreadScratch scratch, bool write, int from, int to)
	{
		if (write)
		{
			scratch.ImplyTo[scratch.ImplyStart[from]++] = to;
		}
		else
		{
			scratch.ImplyStart[from + 1]++;
		}

		return 1;
	}

	/// <summary>
	/// The side of band <paramref name="band"/> that item <paramref name="item"/>, which it does not hold, lies on: the
	/// literal that it lies before the band, or <see cref="Before"/> or <see cref="After"/> when the bands' order fixes it.
	/// </summary>
	private static int Side(DreadScratch scratch, int item, int band)
	{
		var child = band;
		var parent = scratch.BandParent[band];
		while (true)
		{
			var under = DreadSides.Under(scratch, scratch.ItemBand[item], parent);
			if (under == -1)
			{
				return 2 * (scratch.ItemVar[item] + scratch.GroupPlace[child]);
			}

			if (under >= 0)
			{
				return scratch.GroupPlace[under] < scratch.GroupPlace[child] ? Before : After;
			}

			child = parent;
			parent = scratch.BandParent[parent];
		}
	}

	/// <summary>Makes <paramref name="literal"/> true with all it implies, and gives false when that contradicts a value already set.</summary>
	private static bool Set(DreadScratch scratch, int literal)
	{
		var value = scratch.LiteralValue;
		if (value[literal] != 0)
		{
			return value[literal] == 1;
		}

		var trail = scratch.Trail;
		var at = scratch.TrailLength;
		Assign(scratch, literal);
		while (at < scratch.TrailLength)
		{
			var from = trail[at++];
			for (var x = scratch.ImplyStart[from]; x < scratch.ImplyStart[from + 1]; x++)
			{
				scratch.Check.Tick();
				scratch.SidesWork++;
				var to = scratch.ImplyTo[x];
				if (value[to] == -1)
				{
					return false;
				}

				if (value[to] == 0)
				{
					Assign(scratch, to);
				}
			}
		}

		return true;
	}

	private static void Assign(DreadScratch scratch, int literal)
	{
		scratch.LiteralValue[literal] = 1;
		scratch.LiteralValue[literal ^ 1] = -1;
		scratch.Trail[scratch.TrailLength++] = literal;
	}

	/// <summary>Clears the values set since the trail was <paramref name="mark"/> long.</summary>
	private static void Undo(DreadScratch scratch, int mark)
	{
		for (var x = mark; x < scratch.TrailLength; x++)
		{
			scratch.LiteralValue[scratch.Trail[x]] = 0;
			scratch.LiteralValue[scratch.Trail[x] ^ 1] = 0;
		}

		scratch.TrailLength = mark;
	}

	/// <summary>The bands band <paramref name="parent"/> holds directly, or the outermost bands for -1.</summary>
	private static int Children(DreadScratch scratch, int parent) =>
		scratch.GroupChildStart[parent + 2] - scratch.GroupChildStart[parent + 1];
}
